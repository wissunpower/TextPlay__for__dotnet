using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TextPlay.GameEntities
{
    enum ePlayCommand
    {
        Attack,
    }

    [AttributeUsage(AttributeTargets.Method)]
    public class PlayCommandAttribute : Attribute
    {
        public PlayCommandAttribute(string keyword)
        {
            Keyword = keyword;
        }

        public string Keyword { get; private set; }
    }

    public class PlayCommand
    {
        public PlayCommand(string keyword)
        {
            Keyword = keyword;
        }

        public string Keyword { get; private set; }
    }
}
