using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Echequier
{
    class PieceEchecs
    {
        public String type { get; set; }
        public String uniCode { get; set; }
        public int i { get; set; }
        public int j { get; set; }
        public bool estEnVie { get; set; }
        public List<int[]> deplacement = new List<int[]>();
        public PieceEchecs(String type, int i, int j, string uniCode)
        {
            this.type = type;
            this.i = i;
            this.j = j;
            this.uniCode = uniCode;
            this.estEnVie = true;
        }

        public virtual bool PeutDeplacer(int iDest, int jDest)
        {
            // Par défaut, une pièce ne peut pas se déplacer
            return Math.Abs(i + iDest) <= 2;
        }
        public virtual void CalculDesDepPoss()
        {
            int[] dep = new int[2] {i+1, j};
            deplacement.Add(dep);
        }
    }
    class Cavalier : PieceEchecs
    {
        public Cavalier(String name,int i, int j, String uniCode) : base(name, i, j, uniCode)
        {
        }
        public override bool PeutDeplacer(int iDest, int jDest)
        {
            // Le cavalier se déplace en L (2 cases dans une direction et 1 case dans une autre direction)
            return Math.Abs(i - iDest) * Math.Abs(j - jDest) == 2;
        }
        public override void CalculDesDepPoss()
        {
            for (int k = 0; k < 8; k++)
            {
                for (int l = 0; l < 8; l++)
                {
                    if (this.PeutDeplacer(k, l))
                    {
                        int[] dep = new int[2] { k, l };
                        deplacement.Add(dep);
                    }
                }
            }
        }
    }
    class Tour : PieceEchecs
    {
        public Tour(String name, int i, int j,String uniCode) : base(name, i, j, uniCode)
        {
        }
        public override bool PeutDeplacer(int iDest, int jDest)
        {
            return i == iDest || j == jDest;
        }
        public override void CalculDesDepPoss()
        {
            for (int k = 0; k < 8; k++)
            {
                for (int l = 0; l < 8; l++)
                {
                    if (this.PeutDeplacer(k, l))
                    {
                        int[] dep = new int[2] { k, l };
                        deplacement.Add(dep);
                    }
                }
            }
        }
    }
    class Fou : PieceEchecs
    {
        public Fou(String name, int i, int j, String uniCode) : base(name, i, j, uniCode)
        {
        }
        public override bool PeutDeplacer(int iDest, int jDest)
        {
            return Math.Abs(i - iDest) == Math.Abs(j - jDest);
        }
        public override void CalculDesDepPoss()
        {
            for (int k = 0; k < 8; k++)
            {
                for (int l = 0; l < 8; l++)
                {
                    if (this.PeutDeplacer(k, l))
                    {
                        int[] dep = new int[2] { k, l };
                        deplacement.Add(dep);
                    }
                }
            }
        }
    }
    class Dame : PieceEchecs
    {
        public Dame(String name, int i, int j, String uniCode) : base(name, i, j, uniCode)
        {
        }
        public override bool PeutDeplacer(int iDest, int jDest)
        {
            return i == iDest || j == jDest || Math.Abs(i - iDest) == Math.Abs(j - jDest);
        }
    }
    class Roi : PieceEchecs
    {
        public Roi(String name, int i, int j, String uniCode) : base(name, i, j, uniCode)
        {
        }
        public override bool PeutDeplacer(int iDest, int jDest)
        {
            return Math.Max(Math.Abs(i - iDest), Math.Abs(j - jDest)) == 1;
        }
    }
    class Pion : PieceEchecs
    {
        public bool estPremierPassage { get; set; }
        public Pion(string type, int i, int j, String uniCode) : base(type, i, j, uniCode)
        {
            estPremierPassage = true;
        }
        public bool EstBlanc()
        {
            return this.uniCode == "\u2659";
        }
        public override bool PeutDeplacer(int iDest, int jDest)
        {
            //int direction = EstBlanc() ? -1 : 1;
            if (!EstBlanc())
            {
                if (estPremierPassage)
                    return (jDest == j && iDest == i + 2) || (jDest == j && iDest == i + 1);
                return (jDest == j && iDest == i + 1);
            }else
            {
                if (estPremierPassage)
                    return (jDest == j && iDest == i - 2) || (jDest == j && iDest == i - 1);
                return (jDest == j && iDest == i - 1);
            }
        }
    }
}
