using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AgregaLab7
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnAddDepartment_Click(object sender, EventArgs e)
        {
            Department department = new Department { Name = "HR" };

            Company company = new Company();
            company.Department = department;

            MessageBox.Show("Department added: " + company.Department.Name);
        }
    }
}
