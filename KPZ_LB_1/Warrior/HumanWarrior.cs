using KPZ_LB_1.Races;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KPZ_LB_1.Warrior
{
    class HumanWarrior : Human
    {
        public HumanWarrior()
        {
            HP = 130;
            Damage = 20;
        }
        public override void Attack() => Console.WriteLine($"Human Warrior swings a sword! (HP: {HP}, Damage: {Damage})");
    }

}
