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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void personBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.personBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.dbPhoneBookDataSet);

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'dbPhoneBookDataSet.Person' table. You can move, or remove it, as needed.
            this.personTableAdapter.Fill(this.dbPhoneBookDataSet.Person);

        }

        private void personDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            this.Validate();    
            this.personBindingSource.EndEdit();     
            this.tableAdapterManager.UpdateAll(this.dbPhoneBookDataSet);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (personBindingSource.Current != null)
            {
                personBindingSource.RemoveCurrent();
                this.personBindingSource.EndEdit();
                this.tableAdapterManager.UpdateAll(this.dbPhoneBookDataSet);
            }
        }

        private void txtPhone_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (addPersonForm addForm = new addPersonForm())
            {
                if (addForm.ShowDialog() == DialogResult.OK)
                {
                   dbPhoneBookDataSet.Person.AddPersonRow(addForm.PersonName, addForm.PersonPhone);
                    this.Validate();
                    this.personBindingSource.EndEdit();
                    this.personTableAdapter.Update(this.dbPhoneBookDataSet.Person);

                }
            }
        }
    }
}
