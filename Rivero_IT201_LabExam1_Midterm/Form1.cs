using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Rivero_IT201_LabExam1_Midterm
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void employeeInformationToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void pOSCashierToolStripMenuItem_Click(object sender, EventArgs e)
        {
          
        }

        private void logoutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();

        }

        private void jeePOSOrderingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            POSCashier newMDICHILD = new POSCashier();
            newMDICHILD.MdiParent = this;
            newMDICHILD.Show();
        }

        private void simplePOSToolStripMenuItem_Click(object sender, EventArgs e)
        {
            POSCashier newMDICHILD = new POSCashier();
            newMDICHILD.MdiParent = this;
            newMDICHILD.Show();
        }

        private void jeePOSIncToolStripMenuItem_Click(object sender, EventArgs e)
        {
            POSCashier newMDICHILD = new POSCashier();
            newMDICHILD.MdiParent = this;
            newMDICHILD.Show();
        }

        private void pOSAdministratorToolStripMenuItem_Click(object sender, EventArgs e)
        {
           
        }

        private void jeePOSIncToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            POS_Admin newMDICHILD = new POS_Admin();
            newMDICHILD.MdiParent = this;
            newMDICHILD.Show();
        }

        private void jeePOSOrderingToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            POS_Admin newMDICHILD = new POS_Admin();
            newMDICHILD.MdiParent = this;
            newMDICHILD.Show();
        }

        private void userAccountToolStripMenuItem_Click(object sender, EventArgs e)
        {
          
        }

        private void userAccountPageToolStripMenuItem_Click(object sender, EventArgs e)
        {
            User_AccountFrm newMDICHILD = new User_AccountFrm();
            newMDICHILD.MdiParent = this;
            newMDICHILD.Show();
        }

        private void windowToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void tileVerticalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileVertical);
        }

        private void tileHorizontalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileHorizontal);
        }

        private void cascadeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.Cascade);
        }
    }
}
