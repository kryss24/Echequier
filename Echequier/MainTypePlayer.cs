using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Echequier
{
    public partial class MainTypePlayer: Form
    {
        private Form1 _form1;
        public MainTypePlayer(Form1 form1)
        {
            InitializeComponent();
            _form1 = form1;
        }
        private void btnServeur_Click(object sender, EventArgs e)
        {
            var serveurForm = new ServeurForm(_form1);
            _form1.panel3.Enabled = true;
            serveurForm.Show();
        }

        private void btnClient_Click(object sender, EventArgs e)
        {
            var clientForm = new ClientForm(_form1);
            _form1.panel2.Enabled = true;
            clientForm.Show();
        }
    }
}
