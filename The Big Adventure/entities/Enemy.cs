using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using The_Big_Adventure.entities.baseEntity;

namespace The_Big_Adventure.entities
{
    public class Enemy : Character
    {

        int Attack;
        int Defence;

        int rewardMoney;
        int rewardXP;

        public Enemy(string Name, int Level) : base(Name, Level)
        {
            Random rand = new Random();

            this.Attack = 20 + this.Level * 5 + rand.Next(-5, 5);
            this.Defence = 20 + this.Level * 10 + rand.Next(-5, 5); ;

            this.resetHealth(500 + this.Level * 100 + rand.Next(-50, 200));

            this.rewardMoney = this.Level * 20 + rand.Next(-20, 20);
            this.rewardXP = this.Level * 50;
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
}
