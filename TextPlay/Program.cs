using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using TextPlay.GameEntities;

namespace TextPlay
{
    class Program
    {
        static bool isExit = false;

        static Zone _globalZone = null;

        static void UpdateZone()
        {
            while (!isExit)
            {
                _globalZone.Update();
            }
        }

        static void GameInitialize()
        {
            Controller.Item.InitializeUseHandler();
            _globalZone = new Zone();
        }

        static void Main(string[] args)
        {
            GameInitialize();

            Thread zoneThread = new Thread(new ThreadStart(UpdateZone));
            zoneThread.Start();

            while (!isExit)
            {
                var command = Console.ReadLine();

                switch (command)
                {
                    case PlayCmdStr.Exit:
                        isExit = true;
                        zoneThread.Join();
                        break;

                    default:
                        {
                            var fields = typeof(PlayCmdStr).GetFields();
                            var targets = fields.Where(x => x.Name == command);
                            if (targets != null && targets.Count() > 0)
                            {
                                var playCommand = new PlayCommand(command);
                                _globalZone.EnqueueCommand(playCommand);
                            }
                            else
                            {
                                Console.WriteLine("Invalid Play Command ...");
                            }
                        }
                        break;
                }
            }
        }
    }
}
