using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TextPlay.GameEntities
{
    [AttributeUsage(AttributeTargets.Method)]
    public class UseItemAttribute : Attribute
    {
        public UseItemAttribute(int Id, Type type)
        {
            ID = Id;
            paramType = type;
        }

        public int ID { get; private set; }
        public Type paramType { get; private set; }
    }

    public class ItemParam
    {
        public int ID { get; set; }
        public int funcType { get; set; }
        public int funcValue { get; set; }
    }

    public class Item
    {
        public int ID { get; private set; }
        public int funcType { get; private set; }
        public int funcValue { get; private set; }

        public Item(ItemParam param)
        {
            ID = param.ID;
            funcType = param.funcType;
            funcValue = param.funcValue;
        }
    }
}
