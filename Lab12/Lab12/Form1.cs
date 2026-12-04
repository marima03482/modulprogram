using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab12
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void ShowAttack(Fighter fighter)
        {
            int damage = fighter.Attack();
            labelResult.Text = "Уровень: " + damage;
        }

        private void btnKnight_Click(object sender, EventArgs e)
        {
            ShowAttack(new Knight());
        }

        private void btnArcher_Click(object sender, EventArgs e)
        {
            ShowAttack(new Archer());
        }
    }
}
