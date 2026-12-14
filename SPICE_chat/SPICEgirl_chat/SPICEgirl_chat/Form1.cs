using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.Extensions.DependencyInjection;

namespace SPICEgirl_chat
{
    public partial class Form1 : Form
    {
        // Substituído os Sockets UDP e a Thread pela conexão do SignalR
        private HubConnection conexao;

        private Color corMinhaMensagem = ColorTranslator.FromHtml("#cc66a8");
        private Color corMensagemRecebida = ColorTranslator.FromHtml("#f2aeb6");

        public Form1()
        {
            InitializeComponent();

            // Configuração da conexão SignalR
            conexao = new HubConnectionBuilder()
                .WithUrl("https://servidorchat-1yd2.onrender.com/chat") // <-- Cole a sua URL do Render aqui mantendo o /chat
                .WithAutomaticReconnect()
                .Build();

            // Substitui o método "meuProcesso": escuta mensagens vindas do servidor
            conexao.On<string>("ReceberMensagem", (mensagemRecebida) =>
            {
                if (flowLayoutPanel1.IsHandleCreated)
                {
                    flowLayoutPanel1.Invoke((Action)delegate ()
                    {
                        AdicionarBalaoChat(mensagemRecebida, corMensagemRecebida, false);
                    });
                }
            });
        }

        private void AdicionarBalaoChat(string texto, Color corFundo, bool ehMinhaMensagem)
        {
            // Container da linha inteira do chat
            Panel container = new Panel();
            container.Width = flowLayoutPanel1.ClientSize.Width - 25; // Garante largura total descontando a scrollbar
            container.AutoSize = true;
            container.Margin = new Padding(3);

            // Label que representa o balão de fala
            Label lblMensagem = new Label();
            lblMensagem.Text = texto;
            lblMensagem.ForeColor = Color.Black;
            lblMensagem.BackColor = corFundo;
            lblMensagem.Font = new Font("Century Gothic", 12F, FontStyle.Regular);
            lblMensagem.Padding = new Padding(10, 8, 10, 8);
            lblMensagem.AutoSize = true;
            lblMensagem.MaximumSize = new Size((int)(container.Width * 0.70), 0); // Limita em 70% da largura da tela

            container.Controls.Add(lblMensagem);

            // Ajusta o alinhamento do balão (Direita = Minha Mensagem, Esquerda = Recebida)
            if (ehMinhaMensagem)
            {
                lblMensagem.Location = new Point(container.Width - lblMensagem.PreferredWidth, 0);
                lblMensagem.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            }
            else
            {
                lblMensagem.Location = new Point(0, 0);
                lblMensagem.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            }

            flowLayoutPanel1.Controls.Add(container);

            // Rola automaticamente até o final
            flowLayoutPanel1.ScrollControlIntoView(container);
        }

        private async void button_send_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text)) return;

            string texto = textBox1.Text;

            // Adiciona balão alinhado à direita (ehMinhaMensagem = true)
            AdicionarBalaoChat(texto, corMinhaMensagem, true);

            // Substitui o socketenviar.SendTo pelo envio via SignalR
            if (conexao.State == HubConnectionState.Connected)
            {
                await conexao.SendAsync("EnviarMensagem", texto);
            }

            textBox1.Clear();
        }

        private async void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Encerra a conexão do SignalR ao fechar a janela
            if (conexao != null)
            {
                await conexao.DisposeAsync();
            }
        }

        private async void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked)
            {
                checkBox1.Text = "online";
                checkBox1.BackColor = ColorTranslator.FromHtml("#d09cd6");
                checkBox1.ForeColor = Color.White;

                // Conecta ao servidor SignalR se estiver desconectado
                if (conexao.State == HubConnectionState.Disconnected)
                {
                    try
                    {
                        await conexao.StartAsync();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Erro ao conectar: " + ex.Message);
                        checkBox1.Checked = false;
                    }
                }
            }
            else
            {
                checkBox1.Text = "offline";
                checkBox1.UseVisualStyleBackColor = true; // Volta ao visual original
                checkBox1.ForeColor = Color.Black;

                // Desconecta do SignalR
                if (conexao.State == HubConnectionState.Connected)
                {
                    await conexao.StopAsync();
                }
            }
        }
    }
}