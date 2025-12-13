using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KPZ_LB_1.Races
{
    class Elf
    {
        public int HP { get; set; }
        public int Damage { get; set; }
        public virtual void Attack()
        {
            Console.WriteLine("Elf attacks!");
        }
    }
}
