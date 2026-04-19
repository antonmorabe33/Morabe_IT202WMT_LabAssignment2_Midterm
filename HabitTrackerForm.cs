using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Morabe_IT202WMT_LabAssignment2_Midterm
{
    public partial class HabitTrackerForm : Form
    {
        public HabitTrackerForm()
        {
            InitializeComponent();
        }


        private void button1_Click(object sender, EventArgs e)
        {
			this.Close();
		}


        private void btnAddHabit_Click_1(object sender, EventArgs e)
        {
			string habitName = txtHabitName.Text.Trim();

			if (!string.IsNullOrEmpty(habitName))
			{
				// 1. Create the CheckBox
				CheckBox cb = new CheckBox();
				cb.Text = habitName;

				// 2. Formatting for Vertical List
				cb.AutoSize = false;
				cb.Width = flowLayoutPanelHabits.Width - 25; // Leave room for a scrollbar
				cb.Height = 30;
				cb.Padding = new Padding(10, 0, 0, 0);
				cb.TextAlign = ContentAlignment.MiddleLeft;
				cb.Font = new Font("Segoe UI", 10);

				// 3. Add to the vertical panel
				flowLayoutPanelHabits.Controls.Add(cb);

				// Clear for next entry
				txtHabitName.Clear();
			}
			else
			{
				MessageBox.Show("Please enter a habit name.");
			}
		}

        private void txtTask_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
