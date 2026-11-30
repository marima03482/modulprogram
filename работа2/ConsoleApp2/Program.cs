using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    internal class Program
    {
        static void Main(string[] args)
        {

        }
            class Transport
        {
            public string capacity;
            public string speed;
            public void show()
            {
                Console WriteLine("Автобус едет")
            }
        }
        class Bus : Transport
        {
            string movement;
            public void  drive()
            {
                Console WriteLine("Поезд едет")
            }
    }
    class Train : Transport
    {
        string movement;
        public  void go()
            {
                Console WriteLine("Самолет летит")
            }
    }
        class Airplane : Transport
        {
            string movement;
            public void fly()
        }
}

        }
