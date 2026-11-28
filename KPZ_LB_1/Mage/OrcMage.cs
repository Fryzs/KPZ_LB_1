using KPZ_LB_1.Races;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KPZ_LB_1.Mage
{
    class OrcMage : Orc
    {
        public OrcMage()
        {
            HP = 100;
            Damage = 30;
        }
        public override string Attack() => $"Orc Mage uses dark magic! (HP: {HP}, Damage: {Damage})";
    }
}
