using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TextPlay.Interfases;

namespace TextPlay.GameEntities
{
    class User : IBattleable, IItemUsable, IRewardTakeable
    {
        public long ID { get; private set; }

        public Stats stats;

        public long GetID()
        {
            return ID;
        }

        public Stats GetStats()
        {
            return stats;
        }

        public List<Item> GetInventory()
        {
            return _inventory;
        }

        public User(long Id, StatsParam param)
        {
            ID = Id;

            stats = new Stats();
            stats.Init(param);
        }


        List<Item> _inventory = new List<Item>();
    }
}
