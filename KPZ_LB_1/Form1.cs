using KPZ_LB_1.Factory;
using KPZ_LB_1.Races;

namespace KPZ_LB_1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            UiTheme.Theme.Apply(this);
            comboBox1.SelectedIndex = 0;
            comboBox2.SelectedIndex = 0;
        }

        private static HeroFactory? CreateFactory(string type) => type switch
        {
            "Mage" => new MageFactory(),
            "Warrior" => new WarriorFactory(),
            "Archer" => new ArcherFactory(),
            _ => null,
        };

        private static Hero? CreateHero(HeroFactory factory, string race) => race switch
        {
            "Human" => factory.CreateHuman(),
            "Elf" => factory.CreateElf(),
            "Orc" => factory.CreateOrc(),
            _ => null,
        };

        private void button1_Click(object sender, EventArgs e)
        {
            // Раніше без вибраного класу чи раси програма падала (NullReferenceException).
            var type = comboBox1.SelectedItem as string;
            var race = comboBox2.SelectedItem as string;
            var factory = type == null ? null : CreateFactory(type);
            var hero = factory == null || race == null ? null : CreateHero(factory, race);
            if (hero == null)
            {
                MessageBox.Show(this, "Оберіть клас і расу героя.", "Герой", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            textBox1.AppendText($"Створено {race} {type}: HP={hero.HP}, Damage={hero.Damage}{Environment.NewLine}");
            textBox1.AppendText($"  {hero.Attack()}{Environment.NewLine}");
        }
    }
}
