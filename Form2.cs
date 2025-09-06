using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace karamov_pr31
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        public bool stop = false;

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void buttonStop_Click(object sender, EventArgs e)
        {
            stop = true;
            this.Close();
        }
    }
}
