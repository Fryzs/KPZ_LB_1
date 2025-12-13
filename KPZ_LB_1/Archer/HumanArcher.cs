using KPZ_LB_1.Races;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KPZ_LB_1.Archer
{
    class HumanArcher : Human
    {
        public HumanArcher()
        {
            HP = 100;
            Damage = 22;
        }
        public override void Attack() => Console.WriteLine($"Human Archer shoots an arrow! (HP: {HP}, Damage: {Damage})");
    }

}
