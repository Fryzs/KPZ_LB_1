using KPZ_LB_1.Races;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KPZ_LB_1.Factory
{
    abstract class HeroFactory
    {
        public abstract Human CreateHuman();
        public abstract Elf CreateElf();
        public abstract Orc CreateOrc();
    }
}
