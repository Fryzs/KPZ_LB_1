using KPZ_LB_1.Factory;
using KPZ_LB_1.Races;
using System.Diagnostics;

namespace KPZ_LB_1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
           string type = comboBox1.SelectedItem.ToString();
           string race = comboBox2.SelectedItem.ToString();


            HeroFactory factory = null;

            if (type == "Mage")
                factory = new MageFactory();
            else if (type == "Warrior")
                factory = new WarriorFactory();
            else if (type == "Archer")
                factory = new ArcherFactory();

        
            if (race == "Human")
            {
                Human h = factory.CreateHuman();
                textBox1.AppendText($"Створено {race} {type}: HP={h.HP}, Damage={h.Damage}\r\n");
                h.Attack();
            }
            else if (race == "Elf")
            {
                Elf elf = factory.CreateElf();
                textBox1.AppendText($"Створено {race} {type}: HP={elf.HP}, Damage={elf.Damage}\r\n");
                elf.Attack();
            }
            else if (race == "Orc")
            {
                Orc o = factory.CreateOrc();
                textBox1.AppendText($"Створено {race} {type}: HP={o.HP}, Damage={o.Damage}\r\n");
                o.Attack();
            }

        }
    }
}
