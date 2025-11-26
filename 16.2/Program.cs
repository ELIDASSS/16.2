using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _16._2
{
    using System;

    public class Phone
    {
        public virtual void Ring()
        {
            Console.WriteLine("Звонок...");
        }
    }

    public class iPhone : Phone
    {
        public override void Ring()
        {
            Console.WriteLine("Динь-динь!");
        }
    }

    public class Android : Phone
    {
        public override void Ring()
        {
            Console.WriteLine("Бззз-бззз!");
        }
    }

    class Program
    {
        static void Main()
        {
            Phone[] phones = { new iPhone(), new Android(), new Phone() };

            foreach (var phone in phones)
            {
                phone.Ring();
            }
        }
    }
}