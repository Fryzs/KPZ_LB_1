using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KPZ_LB_1.Races
{
    class Human
    {
        public int HP { get; set; }
        public int Damage { get; set; }
        public virtual void Attack()
        {
            Console.WriteLine("Human attacks!");
        }
    }
}
