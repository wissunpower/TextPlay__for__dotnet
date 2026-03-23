using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TextPlay.GameEntities;

namespace TextPlay.Interfases
{
    public interface IItemUsable
    {
        long GetID();
        Stats GetStats();
        List<Item> GetInventory();
    }
}
