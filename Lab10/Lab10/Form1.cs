using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab10
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            Hero hero = new Hero();
            hero.Name = textBoxName.Text;
            hero.Level = 1;
            HeroFormatter formatter = new HeroFormatter();
            labelResult.Text = formatter.GetInfo(hero);
        }
    }
}
