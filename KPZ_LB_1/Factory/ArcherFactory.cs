using KPZ_LB_1.Archer;
using KPZ_LB_1.Races;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KPZ_LB_1.Factory
{
    class ArcherFactory : HeroFactory
    {
        public override Human CreateHuman() => new HumanArcher();
        public override Elf CreateElf() => new ElfArcher();
        public override Orc CreateOrc() => new OrcArcher();
    }
}
