using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace The_Big_Adventure
{
    class Player
    {
        string Name;
        int Power;
        int Endurance;
        int Agility;
        int IQ;

        int Health;
        int MaxHealth;

        int Mana;
        int MaxMana;

        int Money;
        int Level;
        int Experience;

        public Player(string Name, int Power, int Endurance, int Agility, int IQ, int Health,
                      int MaxHealth, int Mana, int MaxMana, int Money, int Level, int Experience)
        {
            this.Name = Name;
            this.Power = Power;
            this.Endurance = Endurance;
            this.Agility = Agility;
            this.IQ = IQ;

            this.Health = Health;
            this.MaxHealth = MaxHealth;

            this.Mana = Mana;
            this.MaxMana = MaxMana;

            this.Money = Money;
            this.Level = Level;
            this.Experience = Experience;
        }

            public void AttackEnemy(Enemy enemy)
            {
                int damage = this.Power;
                enemy.TakeDamage(damage);
            }

            public void TakeDamage(int damage)
            {
                this.Health -= damage;

                if (this.Health < 0) this.Health = 0;
            }

            public void Heal(int amount)
            {
                this.Health += amount;
                if (this.Health > this.MaxHealth) this.Health = this.MaxHealth;
            }

            public bool UseMana(int amount)
            {
                if (this.Mana >= amount)
                {
                    this.Mana -= amount;
                    return true;
                }
                return false;
            }

            public void RestoreMana(int amount)
            {
                this.Mana += amount;
                if (this.Mana > this.MaxMana) this.Mana = this.MaxMana;
            }

            public void AddExperience(int amount)
            {
                this.Experience += amount;
                while (this.Experience >= 100)
                {
                    this.Experience -= 100;
                    LevelUp();
                }
            }

            private void LevelUp()
            {
                this.Level++;
                this.MaxHealth += 20;
                this.MaxMana += 10;
                this.Power += 5;
                this.Health = this.MaxHealth;
                this.Mana = this.MaxMana;
            }

            public void AddMoney(int amount)
            {
                this.Money += amount;
            }

            public bool SpendMoney(int amount)
                {
                    if (this.Money >= amount)
                    {
                        this.Money -= amount;
                        return true;
                    }
                    return false;
                }
            }

    

    class Enemy
    {
        string Name;
        int Level;

        int Attack;
        int Defence;

        int Health;
        int MaxHealth;

        int rewardMoney;
        int rewardXP;

        public Enemy(string Name, int Level, int Attack, int Defence, int Health,
                     int MaxHealth, int rewardMoney, int rewardXP)
        {
            this.Name = Name;
            this.Level = Level;

            this.Attack = Attack;
            this.Defence = Defence;

            this.Health = Health;
            this.MaxHealth = MaxHealth;

            this.rewardMoney = rewardMoney;
            this.rewardXP = rewardXP;
        }

            public void TakeDamage(int damage)
            {
                this.Health -= damage;
                if (this.Health < 0) this.Health = 0;
            }

            public void AttackPlayer(Player player)
            {
                player.TakeDamage(this.Attack);
            }
    }

    class Armor
    {
        string Name;
        int Price;
        int Defence;

        public Armor(string Name, int Price, int Defence)
        {
            this.Name = Name;
            this.Price = Price;
            this.Defence = Defence;
        }
    }

    class Weapon
    {
        string Name;
        int Price;
        int Attack;

        public Weapon(string Name, int Price, int Attack)
        {
            this.Name = Name;
            this.Price = Price;
            this.Attack = Attack;
        }
    }

    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());
        }
    }
}
