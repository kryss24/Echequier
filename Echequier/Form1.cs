using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;
using Echequier;

namespace Echequier
{
    public partial class Form1 : Form
    {
        PieceEchecs[] pieces = new PieceEchecs[16];
        PieceEchecs[] pieces2 = new PieceEchecs[16];
        // Obtenir l'emsemble des cases pour eviter de redessiner a chaque fois le tableau
        Panel[,] cases = new Panel[8, 8];
        Font font = LoadCustomFont(20);
        Player p1;
        Player p2;
        Player whoShouldPlay;
        Dictionary<char, int> dict1 = new Dictionary<char, int>();
        public ClientForm _clientForm;
        public ServeurForm _serverForm;
        public Form1()
        {
            InitializeComponent();
            InitialiserPiece();
            InitialiserEchiquier();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            CheckPlayer(p1);
            for (int i = 0; i < 8; i++)
            {
                dict1.Add(((char)('A' + i)), i);
            }
            MainTypePlayer mtp = new MainTypePlayer(this);
            panel2.Enabled = false;
            panel3.Enabled = false;
            mtp.Show();
        }

        private bool EstCaseNoire(int i, int j)
        {
            return (i + j) % 2 == 0;
        }

        private void chekBtn_Click(object sender, EventArgs e)
        {
            int _dep = -1;
            _dep = Deplacement(i2Text.Text, j2Text.Text, _dep);
            if (_dep !=  -1)
            {
                String str = _dep +"," + i2Text.Text + "," + j2Text.Text;
                _clientForm.SendDeplacement(str);
            }
            //panel1.Controls.Clear();
            //InitialiserEchiquier();
        }
        public int Deplacement(String nbr, String str, int dep)
        {
            int iTmp = 8 - int.Parse(nbr);
            int jTmp = dict1[Char.Parse(str)];
            for (int i = 0; i < 8; i++)
            {
                for (int j = 0; j < 8; j++)
                {
                    if (i == iTmp && j == jTmp)
                    {
                        panel1.Controls[i * 8 + j].BackColor = Color.Green;
                    }
                    else
                    {
                        panel1.Controls[i * 8 + j].BackColor = EstCaseNoire(i, j) ? Color.White : Color.Black;
                    }
                }
            }
            PieceEchecs pieceEchecsTmp;
            if (dep == -1)
            {
                pieceEchecsTmp = pieces[pièceCB.SelectedIndex];
            }
            else
            {
                pieceEchecsTmp = pieces[dep];
            }
            if (VerifierDeplacement(pieceEchecsTmp, iTmp, jTmp))
            {

                //resultText.Text = "Oui";
                foreach (PieceEchecs item in pieces2)
                {
                    if (item.i == iTmp && item.j == jTmp)
                    {
                        item.estEnVie = false;
                        deconstructPiece(cases[item.i, item.j]);
                        consumWhiteLabel.Text += item.uniCode;
                        item.i = -1;
                        item.j = -1;
                    }
                }
                deconstructPiece(cases[pieceEchecsTmp.i, pieceEchecsTmp.j]);
                dep = pièceCB.SelectedIndex;
                pieceEchecsTmp.i = iTmp;
                pieceEchecsTmp.j = jTmp;
                constructPiece(pieceEchecsTmp.uniCode, iTmp, jTmp, cases[iTmp, jTmp], p1.color);
                if (pieceEchecsTmp.GetType().Name == "Pion")
                {
                    ((Pion)pieceEchecsTmp).estPremierPassage = false;
                }
                CheckPlayer(p1);
                return dep;
            }
            //else
            //{
            //    resultText.Text = "Non";
            //}
            return -1;
        }
        private bool VerifierDeplacement(PieceEchecs pieceEchecs, int iDest, int jDest)
        {
            if (EstCaseOccupee(iDest, jDest))
            {
                return false;
            }
            if (!EstCheminLibre(pieceEchecs, iDest, jDest))
            {
                return false;
            }
            return pieceEchecs.PeutDeplacer(iDest, jDest);
        }
        private bool VerifierDeplacement2(PieceEchecs pieceEchecs, int iDest, int jDest)
        {
            if (EstCaseOccupee2(iDest, jDest))
            {
                return false;
            }
            if (!EstCheminLibre2(pieceEchecs, iDest, jDest))
            {
                return false;
            }
            return pieceEchecs.PeutDeplacer(iDest, jDest);
        }

            //`
        //private bool PeutTourDeplacer(int i1, int j1, int i2, int j2)
        //{
        //    // La tour se déplace en ligne droite (même ligne ou même colonne)
        //    return i1 == i2 || j1 == j2;
        //}
        //private bool PeutFouDeplacer(int i1, int j1, int i2, int j2)
        //{
        //    // Le fou se déplace en diagonale (même différence entre les lignes et les colonnes)
        //    return Math.Abs(i1 - i2) == Math.Abs(j1 - j2);
        //}
        //private bool PeutDameDeplacer(int i1, int j1, int i2, int j2)
        //{
        //    // La dame se déplace comme une tour ou un fou (en ligne droite ou en diagonale)
        //    return PeutTourDeplacer(i1, j1, i2, j2) || PeutFouDeplacer(i1, j1, i2, j2);
        //}
        //private bool PeutRoiDeplacer(int i1, int j1, int i2, int j2)
        //{
        //    // Le roi se déplace d'une case dans n'importe quelle direction (horizontale, verticale ou diagonale)
        //    return Math.Max(Math.Abs(i1 - i2), Math.Abs(j1 - j2)) == 1;
        //}

        private void label3_Click(object sender, EventArgs e)
        {

        }
        private bool EstCaseOccupee(int i, int j)
        {
            return pieces.Any(p => p.i == i && p.j == j);
        }
        private bool EstCaseOccupee2(int i, int j)
        {
            return pieces2.Any(p => p.i == i && p.j == j);
        }
        private bool EstCheminLibre(PieceEchecs piece, int iDest, int jDest)
        {
            if (piece is Cavalier) // Le cavalier peut sauter par-dessus les pièces
            {
                return true;
            }

            int i = piece.i;
            int j = piece.j;

            // Deplacement vertical
            int di = 0;
            // Deplacement horizontal
            int dj = 0;

            // Calculer le pas de déplacement
            if (iDest - i < 0)
            {
                di = -1;
            }
            else if (iDest - i > 0)
            {
                di = 1;
            }
            else
            {
                di = 0;
            }
            if (jDest - j < 0)
            {
                dj = -1;
            }
            else if (jDest - j > 0)
            {
                dj = 1;
            }
            else
            {
                dj = 0;
            }

            i += di;
            j += dj;

            while (i != iDest || j != jDest)
            {
                if (EstCaseOccupee(i, j))
                {
                    return false;
                }
                i += di;
                j += dj;
            }

            return true;
        }
        private bool EstCheminLibre2(PieceEchecs piece, int iDest, int jDest)
        {
            if (piece is Cavalier) // Le cavalier peut sauter par-dessus les pièces
            {
                return true;
            }

            int i = piece.i;
            int j = piece.j;

            // Deplacement vertical
            int di = 0;
            // Deplacement horizontal
            int dj = 0;

            // Calculer le pas de déplacement
            if (iDest - i < 0)
            {
                di = -1;
            }
            else if (iDest - i > 0)
            {
                di = 1;
            }
            else
            {
                di = 0;
            }
            if (jDest - j < 0)
            {
                dj = -1;
            }
            else if (jDest - j > 0)
            {
                dj = 1;
            }
            else
            {
                dj = 0;
            }

            i += di;
            j += dj;

            while (i != iDest || j != jDest)
            {
                if (EstCaseOccupee2(i, j))
                {
                    return false;
                }
                i += di;
                j += dj;
            }

            return true;
        }

        private void pièceCB_SelectedIndexChanged(object sender, EventArgs e)
        {
            ComboBox cb = (ComboBox)sender;
            estDeplacabeA(pieces[cb.SelectedIndex]);
        }
        private void estDeplacabeA(PieceEchecs _piece)
        {
            for (int i = 0; i < 8; i++)
            {
                for (int j = 0; j < 8; j++)
                {
                    if (_piece.PeutDeplacer(i,j))
                    {
                        if(EstCaseOccupee(i, j) || !EstCheminLibre(_piece, i, j))
                        {
                            break;
                        }
                        if (!EstCheminLibre2(_piece, i, j))
                        {
                            break;
                        }
                        cases[i, j].BackColor = Color.Green;
                    } else
                    {
                        panel1.Controls[i * 8 + j].BackColor = EstCaseNoire(i, j) ? Color.White : Color.Black;
                    }
                }
            }
        }
        private void estDeplacabeA2(PieceEchecs _piece)
        {
            for (int i = 0; i < 8; i++)
            {
                for (int j = 0; j < 8; j++)
                {
                    if (_piece.PeutDeplacer(i, j))
                    {
                        if (EstCaseOccupee2(i, j) || !EstCheminLibre2(_piece, i, j))
                        {
                            break;
                        }
                        if (!EstCheminLibre(_piece, i, j))
                        {
                            break;
                        }
                        cases[i, j].BackColor = Color.Green;
                    }
                    else
                    {
                        panel1.Controls[i * 8 + j].BackColor = EstCaseNoire(i, j) ? Color.White : Color.Black;
                    }
                }
            }
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void chekBtn2_Click(object sender, EventArgs e)
        {
            String iTmp = i1Text.Text;
            String jTmp = j1Text.Text;
            int _dep = -1;
            _dep = Deplacement2(iTmp, jTmp, _dep);
            if (_dep != -1)
            {
                String str = _dep + "," + i1Text.Text + "," + j1Text.Text;
                //_clientForm.SendDeplacement(str);
                _serverForm.SendToClient(str);
            }
            //panel1.Controls.Clear();
            //InitialiserEchiquier();
        }
        public int Deplacement2(String nbr, String str, int dep)
        {
            int iTmp = 8 - int.Parse(nbr);
            int jTmp = dict1[Char.Parse(str)];
            for (int i = 0; i < 8; i++)
            {
                for (int j = 0; j < 8; j++)
                {
                    if (i == iTmp && j == jTmp)
                    {
                        panel1.Controls[i * 8 + j].BackColor = Color.Red;
                    }
                    else
                    {
                        panel1.Controls[i * 8 + j].BackColor = EstCaseNoire(i, j) ? Color.White : Color.Black;
                    }
                }
            }

            PieceEchecs pieceEchecsTmp;
            if (dep == -1)
            {
                pieceEchecsTmp = pieces2[pièceCB2.SelectedIndex];
            } else
            {
                pieceEchecsTmp = pieces2[dep];
            }
            if (VerifierDeplacement2(pieceEchecsTmp, iTmp, jTmp))
            {
                
                foreach (PieceEchecs item in pieces)
                {
                    if (item.i == iTmp && item.j == jTmp)
                    {
                        item.estEnVie = false;
                        deconstructPiece(cases[item.i, item.j]);
                        consumBlackLabel.Text += item.uniCode;
                        item.i = -1;
                        item.j = -1;
                    }
                }
                if(dep == -1)
                    dep = pièceCB2.SelectedIndex;
                deconstructPiece(cases[pieceEchecsTmp.i, pieceEchecsTmp.j]);
                pieceEchecsTmp.i = iTmp;
                pieceEchecsTmp.j = jTmp;
                constructPiece(pieceEchecsTmp.uniCode, iTmp, jTmp, cases[iTmp, jTmp], p2.color);
                if (pieceEchecsTmp.GetType().Name == "Pion")
                {
                    ((Pion)pieceEchecsTmp).estPremierPassage = false;
                }
                CheckPlayer(p2);
                return dep;
            }
            //else
            //{
            //    resultText2.Text = "Non";
            //}
            return -1;
        }

        private void pièceCB2_SelectedIndexChanged(object sender, EventArgs e)
        {
            ComboBox cb = (ComboBox)sender;
            estDeplacabeA2(pieces2[cb.SelectedIndex]);
        }
        private void newDeolacement(object sender, EventArgs e)
        {
            Label lab = (Label)sender;
            Panel pan = (Panel)lab.Parent;
            //MessageBox.Show(pan.);
        }
        private void CheckPlayer(Player player)
        {
            //if (whoShouldPlay == null) 
            //    pièceCB.Enabled = false;
            if (whoShouldPlay == player && player == p1 || whoShouldPlay == null)
            {
               MaskP1();
            }
            if (whoShouldPlay == player && player == p2)
            {
                MaskP2();
            }
        }
        public void MaskP1()
        {
            pièceCB.Enabled = false;
            pièceCB2.Enabled = true;
            whoShouldPlay = p2;
        }
        public void MaskP2()
        {
            pièceCB.Enabled = true;
            pièceCB2.Enabled = false;
            whoShouldPlay = p1;
        }
    }
}
