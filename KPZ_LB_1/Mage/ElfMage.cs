using KPZ_LB_1.Races;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KPZ_LB_1.Mage
{

    class ElfMage : Elf
    {
        public ElfMage()
        {
            HP = 70;
            Damage = 35;
        }
        public override string Attack() => $"Elf Mage launches fireball! (HP: {HP}, Damage: {Damage})";
    }

}
