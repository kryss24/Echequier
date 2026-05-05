using System.Windows.Forms;

namespace Echequier
{
    partial class MainTypePlayer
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
            this.btnServeur = new System.Windows.Forms.Button();
            this.btnClient = new System.Windows.Forms.Button();
            this.labelChoix = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // labelChoix
            // 
            this.labelChoix.AutoSize = true;
            this.labelChoix.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.labelChoix.Location = new System.Drawing.Point(90, 30);
            this.labelChoix.Name = "labelChoix";
            this.labelChoix.Size = new System.Drawing.Size(176, 25);
            this.labelChoix.Text = "Choisissez le mode";
            // 
            // btnServeur
            // 
            this.btnServeur.Location = new System.Drawing.Point(90, 80);
            this.btnServeur.Name = "btnServeur";
            this.btnServeur.Size = new System.Drawing.Size(180, 40);
            this.btnServeur.Text = "Démarrer en tant que Serveur";
            this.btnServeur.Click += new System.EventHandler(this.btnServeur_Click);
            // 
            // btnClient
            // 
            this.btnClient.Location = new System.Drawing.Point(90, 140);
            this.btnClient.Name = "btnClient";
            this.btnClient.Size = new System.Drawing.Size(180, 40);
            this.btnClient.Text = "Démarrer en tant que Client";
            this.btnClient.Click += new System.EventHandler(this.btnClient_Click);
            // 
            // MainForm
            // 
            this.ClientSize = new System.Drawing.Size(384, 221);
            this.Controls.Add(this.labelChoix);
            this.Controls.Add(this.btnServeur);
            this.Controls.Add(this.btnClient);
            this.Name = "MainForm";
            this.Text = "Jeu en Réseau - Accueil";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion
        private Button btnServeur;
        private Button btnClient;
        private Label labelChoix;
    }
}