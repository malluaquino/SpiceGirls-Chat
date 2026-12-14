using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.AspNetCore.SignalR.Client;

namespace spceGIRL_chat
{
    public partial class Form1 : Form
    {
        // Conexão SignalR compartilhada com o mesmo servidor na nuvem
        private HubConnection conexao;

        private Color corMinhaMensagem = ColorTranslator.FromHtml("#767fdb");
        private Color corMensagemRecebida = ColorTranslator.FromHtml("#aed8f2");

        public Form1()
        {
            InitializeComponent();

            // Configura a conexão apontando para o servidor no Render
            conexao = new HubConnectionBuilder()
                .WithUrl("https://servidorchat-1yd2.onrender.com/chat")
                .WithAutomaticReconnect()
                .Build();

            // Escuta as mensagens vindas do servidor SignalR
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
            Panel container = new Panel();
            container.Width = flowLayoutPanel1.ClientSize.Width - 25;
            container.AutoSize = true;
            container.Margin = new Padding(3);

            Label lblMensagem = new Label();
            lblMensagem.Text = texto;
            lblMensagem.ForeColor = Color.Black;
            lblMensagem.BackColor = corFundo;
            lblMensagem.Font = new Font("Century Gothic", 12F, FontStyle.Regular);
            lblMensagem.Padding = new Padding(10, 8, 10, 8);
            lblMensagem.AutoSize = true;
            lblMensagem.MaximumSize = new Size((int)(container.Width * 0.70), 0);

            container.Controls.Add(lblMensagem);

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
            flowLayoutPanel1.ScrollControlIntoView(container);
        }

        private async void button_send_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text)) return;

            string texto = textBox1.Text;

            // Exibe a própria mensagem enviada do lado direito
            AdicionarBalaoChat(texto, corMinhaMensagem, true);

            // Envia para a nuvem via SignalR
            try
            {
                if (conexao.State == HubConnectionState.Connected)
                {
                    await conexao.SendAsync("EnviarMensagem", texto);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao enviar: " + ex.Message);
            }

            textBox1.Clear();
        }

        private async void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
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
                checkBox1.BackColor = ColorTranslator.FromHtml("#9cd6cb");
                checkBox1.ForeColor = Color.White;

                if (conexao.State == HubConnectionState.Disconnected)
                {
                    try
                    {
                        await conexao.StartAsync();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Erro ao conectar ao servidor: " + ex.Message);
                        checkBox1.Checked = false;
                    }
                }
            }
            else
            {
                checkBox1.Text = "offline";
                checkBox1.UseVisualStyleBackColor = true;
                checkBox1.ForeColor = Color.Black;

                if (conexao.State == HubConnectionState.Connected)
                {
                    await conexao.StopAsync();
                }
            }
        }
    }
}