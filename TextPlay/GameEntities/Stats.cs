using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TextPlay.GameEntities
{
    public class StatsParam
    {
        public int HP_max { get; set; }

        public int damage { get; set; }
        public int damage_add { get; set; }

        public int armor { get; set; }
    }

    public class Stats
    {
        public int HP_max { get; private set; }
        public int HP_cur { get; private set; }

        public int damage;
        public int damage_add;

        public int armor;

        public void Init(StatsParam param)
        {
            HP_max = param.HP_max;
            HP_cur = HP_max;

            damage = param.damage;
            damage_add = param.damage_add;

            armor = param.armor;
        }

        public bool IsAlive()
        {
            return HP_cur > 0;
        }

        public void Inc_HP_cur(int amount)
        {
            HP_cur += amount;
            HP_cur = Math.Min(Math.Max(0, HP_cur), HP_max);
        }
    }
}
