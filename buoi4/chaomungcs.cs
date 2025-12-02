using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace buoi4
{
    public partial class chaomungcs : Form
    {
        public chaomungcs()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        // Public helper so other forms can set the displayed user safely.
        public void SetUser(string userName)
        {
            if (this.IsHandleCreated && this.InvokeRequired)
            {
                this.Invoke(new Action<string>(SetUser), userName);
                return;
            }

            lbluser.Text = userName ?? string.Empty;
        }
    }
}
