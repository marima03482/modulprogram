using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        class Sport
        {
            string name;
            string wid;
            string tip;
            public Sport (string name, string wid, string tip)
            {
                this.name = name;
                this.wid = wid;
                this .tip = tip;
            }
        }
        static void Main(string[] args)
        {
            Sport Sportmen1 = new Sport("box", "fighting", "contact");
            Sport Sportmen2 = new Sport("grappling", "fedhting", "contact");
        }
    }
}
class Sport
{
    public string Name { get; set; }
    public string wid { get; set; }
    public string tip { get; set; }
    public Sport(string name,string wid,string tip)
    {
        Name = name;
        wid = wid;
        tip = tip;
    }

}
