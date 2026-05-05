using System.Drawing;
using System;
using System.Windows.Forms;

namespace Echequier
{
    partial class ServeurForm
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
            lblStatus = new Label();
            btnStopServer = new Button();
            SuspendLayout();
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(105, 26);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(59, 25);
            lblStatus.TabIndex = 0;
            lblStatus.Text = "";
            // 
            // btnStopServer
            // 
            btnStopServer.Location = new Point(80, 173);
            btnStopServer.Name = "btnStopServer";
            btnStopServer.Size = new Size(112, 34);
            btnStopServer.TabIndex = 1;
            btnStopServer.Text = "Stop";
            btnStopServer.Click += new EventHandler(btnStopServer_Click);
            btnStopServer.UseVisualStyleBackColor = true;
            // 
            // ServeurForm
            // 
            ClientSize = new Size(278, 244);
            Load += new EventHandler(ServeurForm_Load);
            Controls.Add(btnStopServer);
            Controls.Add(lblStatus);
            Name = "ServeurForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label lblStatus;
        private Button btnStopServer;
    }
}