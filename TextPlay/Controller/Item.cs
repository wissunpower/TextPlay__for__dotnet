using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using TextPlay.GameEntities;
using TextPlay.Interfases;
using TextPlay.Literals;

namespace TextPlay.Controller
{
    public class Item
    {
        delegate eResult UseHandler(GameEntities.Item item, object actor);

        static Dictionary<int, UseHandler> _useHandlerMap = new Dictionary<int, UseHandler>();

        public static void InitializeUseHandler()
        {
            foreach (var elem in typeof(Item).GetMethods(BindingFlags.Static | BindingFlags.NonPublic))
            {
                var attribute = elem.GetCustomAttribute<UseItemAttribute>();
                if (attribute == null)
                {
                    continue;
                }

                _useHandlerMap.Add(attribute.ID, (UseHandler)elem.CreateDelegate(typeof(UseHandler)));
            }
        }

        public static eResult GiveReward(IRewardGiveable actor, IRewardTakeable target)
        {
            eResult result = eResult.UnknownFailure;

            do
            {
                var rewardList = (actor != null) ? actor.GetReward() : null;
                if (rewardList == null)
                {
                    result = eResult.Controller_Item_InvalidReward;
                    break;
                }

                var takerInventory = (target != null) ? target.GetInventory() : null;
                if (takerInventory == null)
                {
                    result = eResult.Controller_Item_InvalidInventory;
                    break;
                }

                Console.WriteLine("GiveReward~! => giver : {0},  taker : {1}", actor.GetID(), target.GetID());
                foreach (var reward in rewardList)
                {
                    takerInventory.Add(reward);
                    Console.WriteLine("\tItem : {0}", reward.ID);
                }

                result = eResult.Succeed;
            } while (false);

            return result;
        }

        public static eResult Use(IItemUsable actor)
        {
            eResult result = eResult.UnknownFailure;

            do
            {
                var inventory = (actor != null) ? actor.GetInventory() : null;
                if (inventory == null)
                {
                    result = eResult.Controller_Item_InvalidReward;
                    break;
                }

                if (inventory.Count <= 0)
                {
                    result = eResult.Controller_Item_InventoryIsEmpty;
                    break;
                }

                var useItem = inventory.First();
                if (useItem == null)
                {
                    result = eResult.Controller_Item_InvalidItem;
                    break;
                }

                UseHandler handler = null;
                if (!_useHandlerMap.TryGetValue(useItem.ID, out handler) || handler == null)
                {
                    result = eResult.Controller_Item_InvalidUseHandler;
                    break;
                }

                result = handler.Invoke(useItem, actor);
                if (result != eResult.Succeed)
                {
                    Console.WriteLine("Failure Occurred in Item Use Handler. => item ID : {0},  result : {1}", useItem.ID, result);
                    break;
                }

                Console.WriteLine("UseItem~! => user : {0},  item : {1}", actor.GetID(), useItem.ID);
                inventory.RemoveAt(0);
            } while (false);

            return result;
        }

        [UseItem(ItemID.Consume.Potion.HP, typeof(IBattleable))]
        static eResult UsePotionItemHandler(GameEntities.Item item, object actor)
        {
            eResult result = eResult.UnknownFailure;

            do
            {
                var actorImpl = actor as IBattleable;
                if (actorImpl == null)
                {
                    result = eResult.Controller_Item_IncorrectActorImplType;
                    break;
                }

                actorImpl.GetStats().Inc_HP_cur(item.funcValue);

                result = eResult.Succeed;
            } while (false);

            return result;
        }
    }
}
