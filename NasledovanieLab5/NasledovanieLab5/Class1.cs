using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NasledovanieLab5
{
    internal class Class1
    {
        public class Animal
        {
            public virtual string Speak() => "Animal speaks";
        }
        public class Dog : Animal
        {
            public override string Speak() => "Dog barks";
        }
    }
}
