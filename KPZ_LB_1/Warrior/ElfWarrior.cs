using KPZ_LB_1.Races;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KPZ_LB_1.Warrior
{
    class ElfWarrior : Elf
    {
        public ElfWarrior()
        {
            HP = 100;
            Damage = 25;
        }
        public override void Attack() => Console.WriteLine($"Elf Warrior slashes gracefully! (HP: {HP}, Damage: {Damage})");
    }
}
