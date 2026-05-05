using System.Drawing;
using System.Windows.Forms;

namespace Echequier
{
    partial class ClientForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtServerIp = new TextBox();
            btnConnect = new Button();
            lblServerIp = new Label();
            lblStatus = new Label();
            txtGuess = new TextBox();
            btnSendGuess = new Button();
            SuspendLayout();
            // 
            // txtServerIp
            // 
            txtServerIp.Location = new Point(147, 18);
            txtServerIp.Name = "txtServerIp";
            txtServerIp.Size = new Size(200, 31);
            txtServerIp.TabIndex = 0;
            // 
            // btnConnect
            // 
            btnConnect.Location = new Point(353, 13);
            btnConnect.Name = "btnConnect";
            btnConnect.Size = new Size(165, 40);
            btnConnect.TabIndex = 1;
            btnConnect.Text = "Se connecter";
            btnConnect.UseVisualStyleBackColor = true;
            btnConnect.Click += btnConnect_Click;
            // 
            // lblServerIp
            // 
            lblServerIp.AutoSize = true;
            lblServerIp.Location = new Point(12, 15);
            lblServerIp.Name = "lblServerIp";
            lblServerIp.Size = new Size(124, 25);
            lblServerIp.TabIndex = 2;
            lblServerIp.Text = "IP du serveur :";
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(12, 135);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(167, 25);
            lblStatus.TabIndex = 3;
            lblStatus.Text = "Status : Déconnecté";
            // 
            // txtGuess
            // 
            txtGuess.Location = new Point(147, 83);
            txtGuess.Name = "txtGuess";
            txtGuess.Size = new Size(200, 31);
            txtGuess.TabIndex = 4;
            // 
            // btnSendGuess
            // 
            btnSendGuess.Enabled = false;
            btnSendGuess.Location = new Point(353, 79);
            btnSendGuess.Name = "btnSendGuess";
            btnSendGuess.Size = new Size(165, 39);
            btnSendGuess.TabIndex = 5;
            btnSendGuess.Text = "Envoyer";
            btnSendGuess.UseVisualStyleBackColor = true;
            btnSendGuess.Click += btnSendGuess_Click;
            // 
            // ClientForm
            // 
            ClientSize = new Size(560, 190);
            Controls.Add(btnSendGuess);
            Controls.Add(txtGuess);
            Controls.Add(lblStatus);
            Controls.Add(lblServerIp);
            Controls.Add(btnConnect);
            Controls.Add(txtServerIp);
            Name = "ClientForm";
            Text = "Client - Jeu de Devinette";
            FormClosing += ClientForm_FormClosing;
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion
        private System.Windows.Forms.TextBox txtServerIp;
        private System.Windows.Forms.Button btnConnect;
        private System.Windows.Forms.Label lblServerIp;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.TextBox txtGuess;
        private System.Windows.Forms.Button btnSendGuess;
    }
}