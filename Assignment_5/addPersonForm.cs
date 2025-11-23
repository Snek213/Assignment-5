using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace Assignment_5
{
   
    public partial class addPersonForm : Form
    {
        public addPersonForm()
        {
            InitializeComponent();
        }

        private void lblPersonName_Click(object sender, EventArgs e)
        {

        }

        private void lblPersonPhone_Click(object sender, EventArgs e)
        {

        }

        public string PersonName { get; set; }
        public string PersonPhone { get; set; }

        private void button1_Click(object sender, EventArgs e)
        {
            PersonName = txtPersonName.Text;
            PersonPhone = txtPersonPhone.Text;
        }

        private void addPersonForm_Load(object sender, EventArgs e)
        {

        }

        private void txtPersonName_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
