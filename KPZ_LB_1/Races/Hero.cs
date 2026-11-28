namespace KPZ_LB_1.Races
{
    /// <summary>Спільна основа героїв усіх рас: здоров'я, шкода та атака.</summary>
    abstract class Hero
    {
        public int HP { get; set; }
        public int Damage { get; set; }

        /// <summary>Опис атаки (раніше писався в консоль, якої у WinForms не видно).</summary>
        public abstract string Attack();
    }
}
