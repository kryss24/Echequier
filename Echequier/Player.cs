using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Echequier;

namespace Echequier
{
    class Player
    {
        public Color color {  get; set; }
        public PieceEchecs[] pieceEchecs = new PieceEchecs[16];

        public Player(Color color, PieceEchecs[] pieceEchecs)
        {
            this.color = color;
            this.pieceEchecs = pieceEchecs;
        }
    }
}
