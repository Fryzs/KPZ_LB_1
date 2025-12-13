using KPZ_LB_1.Races;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KPZ_LB_1.Archer
{
    class OrcArcher : Orc
    {
        public OrcArcher()
        {
            HP = 120;
            Damage = 20;
        }
        public override void Attack() => Console.WriteLine($"Orc Archer launches a brutal arrow! (HP: {HP}, Damage: {Damage})");
    }
}
