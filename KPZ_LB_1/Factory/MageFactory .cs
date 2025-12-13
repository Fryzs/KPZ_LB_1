using KPZ_LB_1.Mage;
using KPZ_LB_1.Races;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KPZ_LB_1.Factory
{
    internal class MageFactory : HeroFactory
    {
        public override Human CreateHuman() => new HumanMage();
        public override Elf CreateElf() => new ElfMage();
        public override Orc CreateOrc() => new OrcMage();
    }
}
