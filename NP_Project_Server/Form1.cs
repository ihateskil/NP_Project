using System;
using System.IO;
using System.IO.Compression;
using System.Net;
using System.Net.Sockets;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NP_Project_Server
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private TcpListener listener;
        private bool isRunning = false;
        private const int PORT = 9000;

        private async void btn_Start_Click(object sender, EventArgs e)
        {
            if (!isRunning)
            {
                isRunning = true;
                btn_Start.Text = "Stop";
                txt_Conn.Text = "Listening on port " + PORT;

                listener = new TcpListener(IPAddress.Any, PORT);
                listener.Start();
                rtxt_Log.AppendText("Server started.\n");

                while (isRunning)
                {
                    try
                    {
                        TcpClient client = await listener.AcceptTcpClientAsync();
                        rtxt_Log.AppendText("Client connected.\n");
                        _ = HandleClientAsync(client);
                        txt_Conn.Text = "Connected To Client.";
                    }
                    catch
                    {
                        txt_Conn.Text = "Attempt to connect to client failed.";
                    }   
                }
            }
            else
            {
                isRunning = false;
                listener.Stop();
                btn_Start.Text = "Start";
                txt_Conn.Text = "Stopped";
                rtxt_Log.AppendText("Server stopped.\n");
            }
        }

        private async Task HandleClientAsync(TcpClient client)
        {
            try
            {
                using (client)
                using (NetworkStream net = client.GetStream())
                {
                    byte[] typeBuf = new byte[1];
                    await ReadExactAsync(net, typeBuf, 1);

                    if (typeBuf[0] == 0)
                    {
                        return;
                    }

                    byte[] sizeBuf = new byte[8];
                    await ReadExactAsync(net, sizeBuf, 8);
                    long fileSize = BitConverter.ToInt64(sizeBuf, 0);
                    rtxt_Log.AppendText("Receiving file (" + fileSize + " bytes)...\n");

                    byte[] fileData = new byte[fileSize];
                    await ReadExactAsync(net, fileData, (int)fileSize);
                    rtxt_Log.AppendText("Compressing...\n");

                    byte[] compressed = Compress(fileData);
                    rtxt_Log.AppendText("Sending back (" + compressed.Length + " bytes)...\n");

                    byte[] compSizeBuf = BitConverter.GetBytes((long)compressed.Length);
                    await net.WriteAsync(compSizeBuf, 0, 8);

                    await net.WriteAsync(compressed, 0, compressed.Length);
                    rtxt_Log.AppendText("Done.\n");
                }
            }
            catch (Exception ex)
            {
                rtxt_Log.AppendText("Error: " + ex.Message + "\n");
            }
        }

        private byte[] Compress(byte[] data)
        {
            using (MemoryStream ms = new MemoryStream())
            {
                using (GZipStream gz = new GZipStream(ms, CompressionMode.Compress))
                    gz.Write(data, 0, data.Length);
                return ms.ToArray();
            }
        }

        private async Task ReadExactAsync(NetworkStream stream, byte[] buffer, int count)
        {
            int received = 0;
            while (received < count)
            {
                int read = await stream.ReadAsync(buffer, received, count - received);
                if (read == 0) throw new IOException("Connection closed.");
                received += read;
            }
        }
    }
}
