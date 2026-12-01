using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace kompaziLab8
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnShowRooms_Click(object sender, EventArgs e)
        {
            House house = new House();
            MessageBox.Show("Rooms:" + house.GetRoomsInfo());
        }
    }
}
