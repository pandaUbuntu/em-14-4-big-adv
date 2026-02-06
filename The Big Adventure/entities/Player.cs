using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using The_Big_Adventure.entities.baseEntity;

namespace The_Big_Adventure.entities
{
    public class Player : Character
    { 
        int Power;
        int Endurance;
        int Agility;
        int IQ;

        double criticalChance;

        int Mana;
        int MaxMana;

        int Money;
        int Experience;
        int ExperienceCup;

        Weapon weapon = null;
        Armor armor = null;

        public Player(string Name, int Power, int Endurance, int Agility, int IQ) : base(Name, 1)
        {
            this.Power = Power;
            this.Endurance = Endurance;
            this.Agility = Agility;
            this.IQ = IQ;

            this.resetHealth(this.Endurance * 10);
            this.Mana = this.MaxMana = this.IQ * 5;

            this.criticalChance = this.Agility * 0.5;

            this.Money = 100;
            this.Experience = 0;
            this.ExperienceCup = 1000;
        }

        public void EquipWeapon(Weapon newWeapon)
        {
            this.weapon = newWeapon;
        }

        public void EquipArmor(Armor newArmor)
        {
            this.armor = newArmor;
        }

        public Weapon GetEquippedWeapon()
        {
            return this.weapon;
        }

        public Armor GetEquippedArmor()
        {
            return this.armor;
        }


        public void AttackEnemy(Enemy enemy)
        {
            Random rand = new Random(); 
            int damage = this.Power;

            if (this.weapon != null)
            {
                damage += this.weapon.getAttack();
            }

            if (this.criticalChance <= rand.Next(0, 100))
            {
                damage *= 2;
            }

            enemy.TakeDamage(damage);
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
            while (this.Experience >= this.ExperienceCup)
            {
                this.Experience -= ExperienceCup;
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
            this.ExperienceCup *= 2;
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
}
