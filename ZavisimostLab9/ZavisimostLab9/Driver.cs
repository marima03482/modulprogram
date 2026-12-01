using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ZavisimostLab9
{
    public class Driver
    {
        public void Drive(Car car)
        {
            MessageBox.Show("Drivung a" + car.Model);
        }
    }
}
