using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace UniProject
{
    public partial class PerfTracker : Form
    {

        public PerfTracker(string username)
        {
            InitializeComponent();
            label1.Text = $"Logged in as: {username}";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Courses form = new Courses();
            form.Show();
            this.Hide();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void PerfTracker_Load(object sender, EventArgs e)
        {

        }
    }
}
