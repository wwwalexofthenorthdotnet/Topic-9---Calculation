using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Topic_9___Calculation
{
    public partial class mainForm : Form
    {
        public mainForm()
        {
            InitializeComponent();
            
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            lblSubtract.Visible = false;
            lblMulti.Visible = false;
            lblDivide.Visible = false;

            lblAdd.Text = "8 + 8 = " + (8 + 8);
            lblAdd.Visible = true;
            btnAdd.Enabled = false;
        }

        private void btnSubtract_Click(object sender, EventArgs e)
        {
            lblAdd.Visible = false;
            lblMulti.Visible = false;
            lblDivide.Visible = false;

            lblSubtract.Text = "8 - 8 = " + (8 - 8);
            lblSubtract.Visible = true;
            btnSubtract.Enabled = false;
        }

        private void btnMulti_Click(object sender, EventArgs e)
        {
            lblAdd.Visible = false;
            lblSubtract.Visible = false;
            lblDivide.Visible = false;

            lblMulti.Text = "8 * 8 = " + (8 * 8);
            lblMulti.Visible = true;
            btnMulti.Enabled = false;
        }

        private void btnDivide_Click(object sender, EventArgs e)
        {
            lblAdd.Visible = false;
            lblSubtract.Visible = false;
            lblMulti.Visible = false;

            lblDivide.Text = "8 / 8 = " + (8 / 8);
            lblDivide.Visible = true;
            btnDivide.Enabled = false;
        }
    }
}
