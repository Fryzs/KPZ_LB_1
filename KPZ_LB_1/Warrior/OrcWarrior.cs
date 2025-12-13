using KPZ_LB_1.Races;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KPZ_LB_1.Warrior
{

    class OrcWarrior : Orc
    {
        public OrcWarrior()
        {
            HP = 150;
            Damage = 28;
        }
        public override void Attack() => Console.WriteLine($"Orc Warrior crushes enemies! (HP: {HP}, Damage: {Damage})");
    }
}
