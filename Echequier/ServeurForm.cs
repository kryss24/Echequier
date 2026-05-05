using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Sockets;
using System.Net;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Echequier
{
    public partial class ServeurForm: Form
    {
        private bool isRunning = false;
        private TcpListener server;
        private Thread serverThread;
        private int numberToGuess = 42;
        private Form1 _form1;
        private CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();

        public ServeurForm(Form1 form1)
        {
            InitializeComponent();
            _form1 = form1;
        }
        private void ServeurForm_Load(object sender, EventArgs e)
        {
            // Démarre le serveur lorsque le formulaire est chargé
            StartServer();
        }

        private void StartServer()
        {
            _form1._serverForm = this; // Référence au formulaire serveur dans le formulaire principal
            try
            {
                isRunning = true;
                server = new TcpListener(IPAddress.Any, 8888); // Port 8888
                server.Start();
                serverThread = new Thread(ListenForClients);
                serverThread.Start();
                lblStatus.Text = "Serveur en attente de connexions...";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors du démarrage du serveur: {ex.Message}");
            }
        }
        TcpClient client;
        private void ListenForClients()
        {
            while (isRunning)
            {
                try
                {
                    client = server.AcceptTcpClient();
                    Thread clientThread = new Thread(() => HandleClientComm(client, cancellationTokenSource.Token));
                    clientThread.Start();
                }
                catch (Exception ex)
                {
                    if (isRunning)
                    {
                        MessageBox.Show($"Erreur de connexion client: {ex.Message}");
                    }
                }
            }
        }
        public void SendToClient(String str)
        {
            NetworkStream stream = client.GetStream();
            byte[] buffer = Encoding.UTF8.GetBytes(str);
            stream.Write(buffer, 0, buffer.Length);
        }

        private void HandleClientComm(TcpClient client, CancellationToken token)
        {
            try
            {
                NetworkStream stream = client.GetStream();
                byte[] buffer = new byte[1024];
                //int bytesRead;

                //while ((bytesRead = stream.Read(buffer, 0, buffer.Length)) > 0)
                //{
                //string clientMessage = Encoding.ASCII.GetString(buffer, 0, bytesRead);
                //_form1.MaskP1();
                //string[] morceaux = clientMessage.Split(',');
                //_form1.Deplacement(morceaux[1], morceaux[2], int.Parse(morceaux[0]));
                //    //lblStatus.Invoke((MethodInvoker)(() => lblStatus.Text = $"Message reçu: {clientMessage}"));

                //    // Vérifier la devinette
                //    //int guessedNumber;
                //    //if (int.TryParse(clientMessage, out guessedNumber))
                //    //{
                //    //    string response = guessedNumber == numberToGuess ? "Correct!" : "Incorrect.";
                //    //    byte[] responseBytes = Encoding.ASCII.GetBytes(response);
                //    //    stream.Write(responseBytes, 0, responseBytes.Length);
                //    //}
                //}
                while (!token.IsCancellationRequested)
                {
                    if (stream.DataAvailable)
                    {
                        int bytesRead = stream.Read(buffer, 0, buffer.Length);
                        if (bytesRead == 0)
                        {
                            break;
                        }

                        string clientMessage = Encoding.ASCII.GetString(buffer, 0, bytesRead);
                        this.Invoke((MethodInvoker)(() =>
                        {
                            string[] morceaux = clientMessage.Split(',');
                            _form1.Deplacement(morceaux[1], morceaux[2], int.Parse(morceaux[0]));
                            _form1.MaskP1();
                        }));
                    }
                    Thread.Sleep(100); // Éviter une boucle trop rapide
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur dans la gestion de la connexion: {ex.Message}");
            }
        }

        private void btnStopServer_Click(object sender, EventArgs e)
        {
            isRunning = false;
            server.Stop();
            lblStatus.Text = "Serveur arrêté.";
            _form1.panel3.Enabled = false;
        }
        private void ServeurForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!isRunning)
            {
                // Arrêter le serveur lors de la fermeture du formulaire
                isRunning = false;
                server?.Stop();
                _form1.panel3.Enabled = false;
            }
            else
            {
                MessageBox.Show("Please, first off the server.");
            }
        }
    }
}
