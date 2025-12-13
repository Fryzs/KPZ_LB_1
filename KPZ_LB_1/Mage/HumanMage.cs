using KPZ_LB_1.Races;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KPZ_LB_1.Mage
{
    class HumanMage : Human
    {
        public HumanMage()
        {
            HP = 90;
            Damage = 25;
        }
        public override void Attack() => Console.WriteLine($"Human Mage casts a spell! (HP: {HP}, Damage: {Damage})");
    }
}
