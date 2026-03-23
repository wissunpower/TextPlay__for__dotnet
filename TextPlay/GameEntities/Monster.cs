using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TextPlay.Interfases;
using TextPlay.Literals;

namespace TextPlay.GameEntities
{
    class Monster : IBattleable, IRewardGiveable
    {
        static Random _random = new Random();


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

        public Monster(long Id, StatsParam param)
        {
            ID = Id;

            stats = new Stats();
            stats.Init(param);

            InitializeReward();
        }


        List<Item> _rewardList = new List<Item>();

        void InitializeReward()
        {
            _rewardList.Clear();

            var rewardCount = _random.Next(Config.MaxRewardCount) + 1;
            for (int i = 0; i < rewardCount; ++i)
            {
                ItemParam param = new ItemParam();
                param.ID = ItemID.Consume.Potion.HP;
                param.funcType = ItemFuncType.Consume.Potion.HP;
                param.funcValue = 50;

                _rewardList.Add(new Item(param));
            }
        }

        public List<Item> GetReward()
        {
            return _rewardList;
        }
    }
}
