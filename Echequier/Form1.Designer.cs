using System;
using System.Drawing;
using System.Drawing.Text;
using System.IO;
using System.Windows.Forms;
using System.Reflection;
using System.Runtime.InteropServices;

namespace Echequier
{
    partial class Form1
    {
        /// <summary>
        /// Variable nécessaire au concepteur.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Nettoyage des ressources utilisées.
        /// </summary>
        /// <param name="disposing">true si les ressources managées doivent être supprimées ; sinon, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Code généré par le Concepteur Windows Form

        /// <summary>
        /// Méthode requise pour la prise en charge du concepteur - ne modifiez pas
        /// le contenu de cette méthode avec l'éditeur de code.
        /// </summary>
        private void InitializeComponent()
        {
            this.panel1 = new System.Windows.Forms.Panel();
            this.chekBtn = new System.Windows.Forms.Button();
            this.resultText = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.j2Text = new System.Windows.Forms.TextBox();
            this.pièceCB = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.i2Text = new System.Windows.Forms.NumericUpDown();
            this.consumBlackLabel = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.consumWhiteLabel = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.chekBtn2 = new System.Windows.Forms.Button();
            this.label6 = new System.Windows.Forms.Label();
            this.resultText2 = new System.Windows.Forms.Label();
            this.pièceCB2 = new System.Windows.Forms.ComboBox();
            this.label8 = new System.Windows.Forms.Label();
            this.j1Text = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.i1Text = new System.Windows.Forms.NumericUpDown();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.i2Text)).BeginInit();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.i1Text)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Location = new System.Drawing.Point(28, 35);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(555, 565);
            this.panel1.TabIndex = 0;
            // 
            // chekBtn
            // 
            this.chekBtn.Location = new System.Drawing.Point(163, 107);
            this.chekBtn.Name = "chekBtn";
            this.chekBtn.Size = new System.Drawing.Size(75, 33);
            this.chekBtn.TabIndex = 5;
            this.chekBtn.Text = "Verifier";
            this.chekBtn.UseVisualStyleBackColor = true;
            this.chekBtn.Click += new System.EventHandler(this.chekBtn_Click);
            // 
            // resultText
            // 
            this.resultText.AutoSize = true;
            this.resultText.Location = new System.Drawing.Point(205, 164);
            this.resultText.Name = "resultText";
            this.resultText.Size = new System.Drawing.Size(0, 20);
            this.resultText.TabIndex = 6;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(13, 149);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(51, 20);
            this.label3.TabIndex = 10;
            this.label3.Text = "Lettre";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(233, 152);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(56, 20);
            this.label4.TabIndex = 9;
            this.label4.Text = "Chiffre";
            // 
            // j2Text
            // 
            this.j2Text.Location = new System.Drawing.Point(69, 146);
            this.j2Text.Name = "j2Text";
            this.j2Text.Size = new System.Drawing.Size(88, 26);
            this.j2Text.TabIndex = 8;
            // 
            // pièceCB
            // 
            this.pièceCB.FormattingEnabled = true;
            this.pièceCB.Location = new System.Drawing.Point(141, 76);
            this.pièceCB.Name = "pièceCB";
            this.pièceCB.Size = new System.Drawing.Size(148, 28);
            this.pièceCB.TabIndex = 11;
            this.pièceCB.SelectedIndexChanged += new System.EventHandler(this.pièceCB_SelectedIndexChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(51, 83);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(51, 20);
            this.label5.TabIndex = 12;
            this.label5.Text = "pièce:";
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.i2Text);
            this.panel2.Controls.Add(this.consumBlackLabel);
            this.panel2.Controls.Add(this.label1);
            this.panel2.Controls.Add(this.chekBtn);
            this.panel2.Controls.Add(this.label5);
            this.panel2.Controls.Add(this.resultText);
            this.panel2.Controls.Add(this.pièceCB);
            this.panel2.Controls.Add(this.label3);
            this.panel2.Controls.Add(this.j2Text);
            this.panel2.Controls.Add(this.label4);
            this.panel2.Location = new System.Drawing.Point(605, 35);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(413, 254);
            this.panel2.TabIndex = 13;
            this.panel2.Paint += new System.Windows.Forms.PaintEventHandler(this.panel2_Paint);
            // 
            // i2Text
            // 
            this.i2Text.Location = new System.Drawing.Point(295, 149);
            this.i2Text.Name = "i2Text";
            this.i2Text.Size = new System.Drawing.Size(73, 26);
            this.i2Text.TabIndex = 15;
            // 
            // consumBlackLabel
            // 
            this.consumBlackLabel.AutoSize = true;
            this.consumBlackLabel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.consumBlackLabel.Location = new System.Drawing.Point(25, 205);
            this.consumBlackLabel.Name = "consumBlackLabel";
            this.consumBlackLabel.Size = new System.Drawing.Size(0, 20);
            this.consumBlackLabel.TabIndex = 14;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(135, 13);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(118, 32);
            this.label1.TabIndex = 13;
            this.label1.Text = "Player 2";
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.i1Text);
            this.panel3.Controls.Add(this.consumWhiteLabel);
            this.panel3.Controls.Add(this.label2);
            this.panel3.Controls.Add(this.chekBtn2);
            this.panel3.Controls.Add(this.label6);
            this.panel3.Controls.Add(this.resultText2);
            this.panel3.Controls.Add(this.pièceCB2);
            this.panel3.Controls.Add(this.label8);
            this.panel3.Controls.Add(this.j1Text);
            this.panel3.Controls.Add(this.label9);
            this.panel3.Location = new System.Drawing.Point(605, 412);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(413, 275);
            this.panel3.TabIndex = 14;
            // 
            // consumWhiteLabel
            // 
            this.consumWhiteLabel.AutoSize = true;
            this.consumWhiteLabel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.consumWhiteLabel.Location = new System.Drawing.Point(25, 212);
            this.consumWhiteLabel.Name = "consumWhiteLabel";
            this.consumWhiteLabel.Size = new System.Drawing.Size(0, 20);
            this.consumWhiteLabel.TabIndex = 14;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(135, 13);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(118, 32);
            this.label2.TabIndex = 13;
            this.label2.Text = "Player 1";
            // 
            // chekBtn2
            // 
            this.chekBtn2.Location = new System.Drawing.Point(173, 113);
            this.chekBtn2.Name = "chekBtn2";
            this.chekBtn2.Size = new System.Drawing.Size(75, 33);
            this.chekBtn2.TabIndex = 5;
            this.chekBtn2.Text = "Verifier";
            this.chekBtn2.UseVisualStyleBackColor = true;
            this.chekBtn2.Click += new System.EventHandler(this.chekBtn2_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(51, 83);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(51, 20);
            this.label6.TabIndex = 12;
            this.label6.Text = "pièce:";
            // 
            // resultText2
            // 
            this.resultText2.AutoSize = true;
            this.resultText2.Location = new System.Drawing.Point(195, 168);
            this.resultText2.Name = "resultText2";
            this.resultText2.Size = new System.Drawing.Size(0, 20);
            this.resultText2.TabIndex = 6;
            // 
            // pièceCB2
            // 
            this.pièceCB2.FormattingEnabled = true;
            this.pièceCB2.Location = new System.Drawing.Point(141, 76);
            this.pièceCB2.Name = "pièceCB2";
            this.pièceCB2.Size = new System.Drawing.Size(148, 28);
            this.pièceCB2.TabIndex = 11;
            this.pièceCB2.SelectedIndexChanged += new System.EventHandler(this.pièceCB2_SelectedIndexChanged);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(13, 168);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(51, 20);
            this.label8.TabIndex = 10;
            this.label8.Text = "Lettre";
            // 
            // j1Text
            // 
            this.j1Text.Location = new System.Drawing.Point(69, 168);
            this.j1Text.Name = "j1Text";
            this.j1Text.Size = new System.Drawing.Size(88, 26);
            this.j1Text.TabIndex = 8;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(256, 171);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(56, 20);
            this.label9.TabIndex = 9;
            this.label9.Text = "Chiffre";
            // 
            // i1Text
            // 
            this.i1Text.Location = new System.Drawing.Point(318, 169);
            this.i1Text.Name = "i1Text";
            this.i1Text.Size = new System.Drawing.Size(73, 26);
            this.i1Text.TabIndex = 15;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1030, 699);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Name = "Form1";
            this.Text = " Devoir C# ";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.i2Text)).EndInit();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.i1Text)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private void InitialiserEchiquier()
        {
            int tailleCase = panel1.Width / 8;

            // Ajout des lettres (A-H) en haut
            for (int i = 0; i < 8; i++)
            {
                Label labelLettre = new Label
                {
                    Text = ((char)('A' + i)).ToString(),
                    Location = new Point(20 + i * tailleCase, 5),
                    Size = new Size(tailleCase, 20),
                    TextAlign = ContentAlignment.MiddleCenter
                };
                this.Controls.Add(labelLettre);
            }

            // Ajout des chiffres (1-8) sur le côté gauche
            for (int i = 0; i < 8; i++)
            {
                Label labelChiffre = new Label
                {
                    Text = (8 - i).ToString(),
                    Location = new Point(5, 20 + i * tailleCase),
                    Size = new Size(20, tailleCase),
                    TextAlign = ContentAlignment.MiddleCenter
                };
                this.Controls.Add(labelChiffre);
            }

            // Création de l'échiquier
            int k = 0;
            for (int i = 0; i < 8; i++)
            {
                for (int j = 0; j < 8; j++)
                {
                    Panel caseEchiquier = new Panel
                    {
                        Size = new Size(tailleCase, tailleCase),
                        Location = new Point(j * tailleCase, i * tailleCase),
                        BackColor = (i + j) % 2 == 0 ? Color.White : Color.Black,
                    };
                    cases[i, j] = caseEchiquier;
                    for (k = 0; k < pieces.Length; k++)
                    {
                        if (i == pieces[k].i && j == pieces[k].j && pieces[k].estEnVie)
                        {
                            constructPiece(pieces[k].uniCode, i, j, caseEchiquier, p1.color);
                        } else if (i == pieces2[k].i && j == pieces2[k].j && pieces2[k].estEnVie)
                        {
                            constructPiece(pieces2[k].uniCode, i, j, caseEchiquier, p2.color);
                        }
                    }
                    panel1.Controls.Add(caseEchiquier);
                }
            }
            
            consumBlackLabel.Font = font;
            consumBlackLabel.ForeColor = p1.color;
            consumWhiteLabel.Font = font;
            consumWhiteLabel.ForeColor = p2.color;
        }

        // Construidre une pièce sur une case
        private void constructPiece(String name, int i, int j, Panel panne, Color color)
        {
            Label label = new Label();
            label.Text = name;
            label.ForeColor = color;
            label.Size = panne.Size;
            label.TextAlign = ContentAlignment.MiddleCenter;
            label.Font = font;
            label.Click += newDeolacement;
            panne.Controls.Add(label);
        }
        // Deconstruire une pièce sur une case
        private void deconstructPiece(Panel panne)
        {
            panne.Controls.Clear();
        }
        private void InitialiserPiece()
        {
            Tour tour1 = new Tour("T1", 0, 0, "\u265C");
            Tour tour2 = new Tour("T2", 0, 7, "\u265C");
            Cavalier cavalier1 = new Cavalier("C1", 0, 1, "\u265E");
            Cavalier cavalier2 = new Cavalier("C2", 0, 6, "\u265E");
            Fou fou1 = new Fou("F1", 0, 2, "\u265A");
            Fou fou2 = new Fou("F2", 0, 5, "\u265D");
            Dame dame = new Dame("D", 0, 3, "\u265B");
            Roi roi = new Roi("R", 0, 4, "\u265A");
            pieces[0] = tour1;
            pieces[1] = tour2;
            pieces[2] = fou1;
            pieces[3] = fou2;
            pieces[4] = cavalier1;
            pieces[5] = cavalier2;
            pieces[6] = dame;
            pieces[7] = roi;
            for (int i = 8; i < 16; i++)
            {
                pieces[i] = new Pion("P"+(i-7), 1, i-8, "\u265F");
            }
            p1 = new Player(Color.Red, pieces);
            for (int i = 0; i < pieces.Length; i++)
            {
                pièceCB.Items.Add(pieces[i].type);
            }
            Tour tour3 = new Tour("T1", 7, 0, "\u2656");
            Tour tour4 = new Tour("T2", 7, 7, "\u2656");
            Cavalier cavalier3 = new Cavalier("C1", 7, 1, "\u2658");
            Cavalier cavalier4 = new Cavalier("C2", 7, 6, "\u2658");
            Fou fou3 = new Fou("F1", 7, 2, "\u2657");
            Fou fou4 = new Fou("F2", 7, 5, "\u2657");
            Dame dame1 = new Dame("D", 7, 3, "\u2655");
            Roi roi1 = new Roi("R", 7, 4, "\u2654");
            pieces2[0] = tour3;
            pieces2[1] = tour4;
            pieces2[2] = fou3;
            pieces2[3] = fou4;
            pieces2[4] = cavalier3;
            pieces2[5] = cavalier4;
            pieces2[6] = dame1;
            pieces2[7] = roi1;
            for (int i = 8; i < 16; i++)
            {
                pieces2[i] = new Pion("P" + (i - 7), 6, i - 8, "\u2659");
            }
            p2 = new Player(Color.Blue, pieces2);
            for (int i = 0; i < pieces.Length; i++)
            {
                pièceCB2.Items.Add(pieces[i].type);
            }
        }

        private static Font LoadCustomFont(float size)
        {
            var pfc = new PrivateFontCollection();

            //Charger depuis les ressources embarquees
            string ressourceName = "Echequier.Resources.Fonts.segoe-ui-symbol.ttf";
            using (Stream fontStream = Assembly.GetExecutingAssembly().GetManifestResourceStream(ressourceName))
            {
                if (fontStream == null)
                    throw new Exception("Police non trouvee dans les ressources.");
                byte[] fontData = new byte[fontStream.Length];
                fontStream.Read(fontData, 0, fontData.Length);

                unsafe
                {
                    fixed (byte* ptr = fontData)
                    {
                        pfc.AddMemoryFont((IntPtr)ptr, fontData.Length);
                    }
                }
            }
            if (pfc.Families.Length == 0)
            {
                throw new Exception("Aucune police trouve");
            }
            return new Font(pfc.Families[0], size);
        }

        private System.Windows.Forms.Panel panel1;
        private Button chekBtn;
        private Label resultText;
        private Label label3;
        private Label label4;
        private TextBox j2Text;
        private ComboBox pièceCB;
        private Label label5;
        public Panel panel2;
        private Label label1;
        public Panel panel3;
        private Label label2;
        private Button chekBtn2;
        private Label label6;
        private Label resultText2;
        private ComboBox pièceCB2;
        private Label label8;
        private TextBox j1Text;
        private Label label9;
        private Label consumBlackLabel;
        private Label consumWhiteLabel;
        private NumericUpDown i2Text;
        private NumericUpDown i1Text;
    }
}

