using KPZ_LB_1.Races;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KPZ_LB_1.Archer
{
    class ElfArcher : Elf
    {
        public ElfArcher()
        {
            HP = 85;
            Damage = 27;
        }
        public override void Attack() => Console.WriteLine($"Elf Archer fires a precise shot! (HP: {HP}, Damage: {Damage})");
    }
}
