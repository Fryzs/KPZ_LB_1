using KPZ_LB_1.Races;
using KPZ_LB_1.Warrior;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KPZ_LB_1.Factory
{
    class WarriorFactory : HeroFactory
    {
        public override Human CreateHuman() => new HumanWarrior();
        public override Elf CreateElf() => new ElfWarrior();
        public override Orc CreateOrc() => new OrcWarrior();
    }
}
