using System;
using System.IO;
using System.IO.Compression;
using System.Net.Sockets;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace NP_Project_Client
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            btn_Send.Enabled = false;
            btn_Save.Enabled = false;
        }

        private const string SERVER_IP = "127.0.0.1";
        private const int PORT = 9000;

        private string selectedFilePath = null;
        private byte[] compressedData = null;

        private async void btn_Connect_Click(object sender, EventArgs e)
        {
            try
            {
                using (TcpClient test = new TcpClient())
                {
                    await test.ConnectAsync(SERVER_IP, PORT);
                    NetworkStream net = test.GetStream();
                    await net.WriteAsync(new byte[] { 0 }, 0, 1);
                }
                txt_Conn.Text = "Connected To Server";
                rtxt_Log.AppendText("Server is reachable.\n");
            }
            catch
            {
                txt_Conn.Text = "Failed";
                rtxt_Log.AppendText("Could not reach server.\n");
            }
        }

        private void btn_Browse_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                selectedFilePath = ofd.FileName;
                txt_File.Text = Path.GetFileName(selectedFilePath);
                btn_Send.Enabled = true;
            }
        }

        private async void btn_Send_Click(object sender, EventArgs e)
        {
            try
            {
                btn_Send.Enabled = false;
                byte[] fileData = File.ReadAllBytes(selectedFilePath);

                using (TcpClient client = new TcpClient())
                {
                    await client.ConnectAsync(SERVER_IP, PORT);

                    using (NetworkStream net = client.GetStream())
                    {
                        await net.WriteAsync(new byte[] { 1 }, 0, 1);

                        byte[] sizeBuf = BitConverter.GetBytes((long)fileData.Length);
                        await net.WriteAsync(sizeBuf, 0, 8);

                        await net.WriteAsync(fileData, 0, fileData.Length);
                        rtxt_Log.AppendText("File sent. Waiting for response...\n");

                        byte[] compSizeBuf = new byte[8];
                        await ReadExactAsync(net, compSizeBuf, 8);
                        long compSize = BitConverter.ToInt64(compSizeBuf, 0);

                        compressedData = new byte[compSize];
                        await ReadExactAsync(net, compressedData, (int)compSize);
                        rtxt_Log.AppendText("Received compressed file (" + compSize + " bytes).\n");

                        btn_Save.Enabled = true;
                        btn_Send.Enabled = true;
                    }
                }
            }
            catch (Exception ex)
            {
                txt_Conn.Text = "Failed";
                rtxt_Log.AppendText("Error: " + ex.Message + "\n");
                btn_Send.Enabled = true;
            }
        }

        private void btn_Save_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.FileName = Path.GetFileName(selectedFilePath) + ".gz";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                File.WriteAllBytes(sfd.FileName, compressedData);
                rtxt_Log.AppendText("File saved: " + sfd.FileName + "\n");
            }
        }

        private async Task ReadExactAsync(NetworkStream stream, byte[] buffer, int count)
        {
            int received = 0;
            while (received < count)
            {
                int read = await stream.ReadAsync(buffer, received, count - received);
                if (read == 0) throw new IOException("Connection closed early.");
                received += read;
            }
        }

    }
}
