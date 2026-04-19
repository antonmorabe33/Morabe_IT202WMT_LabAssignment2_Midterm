using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Morabe_IT202WMT_LabAssignment2_Midterm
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

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
		}

        private void dToolStripMenuItem_Click(object sender, EventArgs e)
        {
			DailyPlanner();
		}

        private void DailyPlanner()
        {
            DailyPlannerForm dp = new DailyPlannerForm();
            dp.MdiParent = this;
            dp.Show();
		}
		private void HabitTracker()
		{
			HabitTrackerForm ht = new HabitTrackerForm();
			ht.MdiParent = this;
			ht.Show();
		}
		private void Notes()
		{
			NoteForm n = new NoteForm();
			n.MdiParent = this;
			n.Show();
		}
		private void FocusTimer()
		{
			FocusTimerForm ft = new FocusTimerForm();
			ft.MdiParent = this;
			ft.Show();
		}
		private void About()
		{
			AboutForm a = new AboutForm();
			a.MdiParent = this;
			a.Show();
		}

        private void habiToolStripMenuItem_Click(object sender, EventArgs e)
        {
			HabitTracker();
		}

        private void notesToolStripMenuItem_Click(object sender, EventArgs e)
        {
			Notes();
        }

        private void focusTimerToolStripMenuItem_Click(object sender, EventArgs e)
        {
			FocusTimer();
		}

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
			About();
		}

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
			DailyPlanner();
		}

        private void toolStripButton2_Click(object sender, EventArgs e)
        {
			HabitTracker();
		}

        private void toolStripButton3_Click(object sender, EventArgs e)
        {
			Notes();
		}

        private void toolStripButton4_Click(object sender, EventArgs e)
        {
			FocusTimer();
		}

        private void toolStripButton5_Click(object sender, EventArgs e)
        {
			About();
        }

        private void cascadeToolStripMenuItem_Click(object sender, EventArgs e)
        {
			this.LayoutMdi(MdiLayout.Cascade);
		}

        private void tileVerticalToolStripMenuItem_Click(object sender, EventArgs e)
        {
			this.LayoutMdi(MdiLayout.TileVertical);
		}

        private void tileHorizontalToolStripMenuItem_Click(object sender, EventArgs e)
        {
			this.LayoutMdi(MdiLayout.TileHorizontal);
		}

        private void helpToolStripMenuItem_Click(object sender, EventArgs e)
        {
			MessageBox.Show("We are here for our beloved users! If you have any questions or concerns, please don't hesitate to reach out to us. You can contact us through our website or social media channels, and we will do our best to assist you in any way we can. Thank you for using our application!");
        }
    }
}
