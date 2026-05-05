using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Echequier
{
    public partial class ClientForm: Form
    {
        private TcpClient client;
        private NetworkStream stream;
        private byte[] buffer = new byte[1024];
        private Thread listenerThread;
        Form1 _form1;

        public ClientForm(Form1 form1)
        {
            InitializeComponent();
            _form1 = form1;
        }

        private void btnConnect_Click(object sender, EventArgs e)
        {
            string serverIp = txtServerIp.Text;  // IP du serveur
            int serverPort = 8888; // Le même port que celui du serveur
            _form1._clientForm = this; // Référence au formulaire client dans le formulaire principal
            try
            {
                client = new TcpClient(serverIp, serverPort);  // Connexion au serveur
                stream = client.GetStream();
                lblStatus.Text = "Connecté au serveur!";
                btnConnect.Enabled = false;  // Désactiver le bouton une fois connecté
                txtServerIp.Enabled = false; // Désactiver le champ IP une fois connecté
                btnSendGuess.Enabled = true; // Activer le bouton pour envoyer une devinette
                listenerThread = new Thread(EcouterServeur);
                listenerThread.IsBackground = true;
                listenerThread.Start();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur de connexion: {ex.Message}");
            }
        }
        private void EcouterServeur()
        {
            try
            {
                byte[] buffer = new byte[1024];
                while (true)
                {
                    int bytesLus = stream.Read(buffer, 0, buffer.Length);
                    if (bytesLus == 0)
                    {
                        Console.WriteLine("Connexion fermée par le serveur.");
                        break;
                    }

                    string message = Encoding.UTF8.GetString(buffer, 0, bytesLus);
                    this.Invoke((MethodInvoker)(() =>
                    {
                        string[] morceaux = message.Split(',');
                        //MessageBox.Show("Message du serveur : " + morceaux[0] + ", " + morceaux[1] + ", " + morceaux[2]);
                        _form1.Deplacement2(morceaux[1], morceaux[2], int.Parse(morceaux[0]));
                        _form1.MaskP2();
                        Console.WriteLine("Message du serveur : " + message);
                    }));
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erreur dans le thread d'écoute : " + ex.Message);
            }
        }
        private void btnSendGuess_Click(object sender, EventArgs e)
        {
            string guess = txtGuess.Text;  // La devinette de l'utilisateur
            if (string.IsNullOrEmpty(guess))
            {
                MessageBox.Show("Veuillez entrer une devinette.");
                return;
            }
            SendDeplacement(guess);
        }

        public void SendDeplacement(String guess)
        {
            try
            {
                byte[] guessBytes = Encoding.ASCII.GetBytes(guess);
                stream.Write(guessBytes, 0, guessBytes.Length);  // Envoi de la nouvelle position
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de l'envoi de la devinette: {ex.Message}");
            }
        }

        private void ClientForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Fermer la connexion lorsque le formulaire est fermé
            client?.Close();
        }
    }
}
