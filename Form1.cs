
using System.Text;

using System.Net;
using System.Net.Sockets;
using System.Diagnostics;

namespace Chat_Applicaiton_Kadir_Karaoglu
{
    public partial class Form1 : Form
    {
        Socket sck;
        EndPoint lokalIp, karsiIp;
        byte[] buffer;

        public Form1()
        {
            InitializeComponent();
        }


        private void Form1_Load(object sender, EventArgs e)
        {
            
            sck = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
            sck.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, false);
            
            if (Process.GetProcessesByName(Process.GetCurrentProcess().ProcessName).Length == 1)
            {
                Process.Start(Application.ExecutablePath);
            }
            int karsiPort;

            try
            {
                lokalIp = new IPEndPoint(IPAddress.Parse("127.0.0.1"), 8080);
                sck.Bind(lokalIp);

                karsiPort = 8081; 
                this.Text = "Kadir Karaoðlu"; 
            }
            catch (Exception)
            {
                
                lokalIp = new IPEndPoint(IPAddress.Parse("127.0.0.1"), 8081);
                sck.Bind(lokalIp);

                karsiPort = 8080; 
                this.Text = "Cem Baydoðan";
            }

          
            karsiIp = new IPEndPoint(IPAddress.Parse("127.0.0.1"), karsiPort);

            
            buffer = new byte[1500]; 
            sck.BeginReceiveFrom(buffer, 0, buffer.Length, SocketFlags.None, ref karsiIp, new AsyncCallback(MesajAl), buffer);
        }
        private void MesajEkle(string mesaj, bool bendenMi)
        {
           
            flowLayoutPanel1.Invoke((MethodInvoker)delegate {
                Label balon = new Label();
                balon.Text = mesaj;
                balon.AutoSize = true;
                balon.MaximumSize = new Size(flowLayoutPanel1.Width - 40, 0); 
                balon.Padding = new Padding(10); 
                balon.Font = new Font("Segoe UI", 10);

                if (bendenMi)
                {
                    
                    balon.BackColor = Color.FromArgb(220, 248, 198);
                   
                    int solBosluk = flowLayoutPanel1.Width - balon.PreferredWidth - 25;
                    if (solBosluk < 0) solBosluk = 0;
                    balon.Margin = new Padding(solBosluk, 5, 5, 5);
                }
                else
                {
                    
                    balon.BackColor = Color.White;
                    balon.Margin = new Padding(5, 5, 5, 5);
                }

                flowLayoutPanel1.Controls.Add(balon); 
                flowLayoutPanel1.ScrollControlIntoView(balon); /
            });
        }
        private void MesajAl(IAsyncResult aResult)
        {
            try
            {
                int boyut = sck.EndReceiveFrom(aResult, ref karsiIp);

                if (boyut > 0)
                {
                    byte[] alinanVeri = new byte[1500];
                    alinanVeri = (byte[])aResult.AsyncState;

                    
                    UTF8Encoding encoding = new UTF8Encoding();
                    string mesaj = encoding.GetString(alinanVeri, 0, boyut);

                    
                    MesajEkle(mesaj, false);
                }

                
                buffer = new byte[1500];
                sck.BeginReceiveFrom(buffer, 0, buffer.Length, SocketFlags.None, ref karsiIp, new AsyncCallback(MesajAl), buffer);
            }
            catch (Exception)
            {
                
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
               
                if (string.IsNullOrWhiteSpace(textBox1.Text)) return;

                
                UTF8Encoding encoding = new UTF8Encoding();
                byte[] msg = new byte[1500];
                msg = encoding.GetBytes(textBox1.Text);

                
                sck.SendTo(msg, karsiIp);

              
                MesajEkle(textBox1.Text, true);

                
                textBox1.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Mesaj gönderilirken bir hata oluþtu: " + ex.Message);
            }
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                button1.PerformClick(); 
                e.SuppressKeyPress = true; 
        }
    }
}