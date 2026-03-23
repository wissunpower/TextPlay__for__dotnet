using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using TextPlay.Controller;

namespace TextPlay.GameEntities
{
    class Zone
    {
        delegate void updater();
        delegate eResult CommandHandler();


        long    _curObjectId;

        public long GetNewObjectId()
        {
            return ++_curObjectId;
        }

        Stopwatch _stopwatch;
        long _lastUpdateMS;
        Dictionary<long, long> _lastCoolTimeMap = new Dictionary<long, long>();
        Dictionary<long, updater> _updater = new Dictionary<long, updater>();

        Random _random;


        User _ownerUser;
        ConcurrentDictionary<long, Monster> _monsterMap = new ConcurrentDictionary<long, Monster>();

        ConcurrentQueue<PlayCommand> _commandQueue = new ConcurrentQueue<PlayCommand>();

        Dictionary<string, CommandHandler> _commandHandlerMap = new Dictionary<string, CommandHandler>();

        public Zone()
        {
            Reset();

            InitializeCommandHandler();
        }

        void InitializeCommandHandler()
        {
            foreach (var elem in typeof(Zone).GetMethods(BindingFlags.Instance | BindingFlags.NonPublic))
            {
                var attribute = elem.GetCustomAttribute<PlayCommandAttribute>();
                if (attribute == null)
                {
                    continue;
                }

                _commandHandlerMap.Add(attribute.Keyword, (CommandHandler)elem.CreateDelegate(typeof(CommandHandler), this));
            }
        }

        void InitializeUser()
        {
            var statsParam = new StatsParam();
            statsParam.HP_max       = 1000;
            statsParam.damage       = 20;
            statsParam.damage_add   = 5;
            statsParam.armor        = 2;

            _ownerUser = new User(GetNewObjectId(), statsParam);
        }

        public void Reset()
        {
            _curObjectId = 0;

            ResetUpdater();

            _stopwatch = Stopwatch.StartNew();
            _lastUpdateMS = _stopwatch.ElapsedMilliseconds;
            _lastCoolTimeMap.Clear();

            foreach (var coolSpan in Enum.GetValues(typeof(eCoolTimeSpan)))
            {
                _lastCoolTimeMap.Add((long)coolSpan, 0);
            }

            _random = new Random();

            InitializeUser();
        }

        public void ResetUpdater()
        {
            // 매번 갱신해야하는 사항
            updater updater_0ms = null;
            updater_0ms += RemoveDeadMonster;
            _updater.Add((long)eCoolTimeSpan.Span_0, updater_0ms);

            // 30초 마다 갱신해야하는 사항
            updater updater_30000ms = null;
            updater_30000ms += SpawnMonster;
            _updater.Add((long)eCoolTimeSpan.Span_30000, updater_30000ms);
        }

        public void Update()
        {
            var curUpdateMS = _stopwatch.ElapsedMilliseconds;
            var elapsedMS = curUpdateMS - _lastUpdateMS;

            _lastUpdateMS = curUpdateMS;

            // 일정한 특정 시간 간격마다 실행되는 update
            foreach (var coolSpanObject in Enum.GetValues(typeof(eCoolTimeSpan)))
            {
                long coolSpan = (long)coolSpanObject;
                long remainUpdateMS = 0;
                if (_lastCoolTimeMap.TryGetValue(coolSpan, out remainUpdateMS))
                {
                    var tempElapse = remainUpdateMS + elapsedMS;

                    if (coolSpan <= tempElapse)
                    {
                        if (_updater.ContainsKey(coolSpan))
                        {
                            _updater[coolSpan].Invoke();
                        }

                        tempElapse -= coolSpan;
                    }

                    _lastCoolTimeMap[coolSpan] = tempElapse;
                }
            }

            // 유저의 command 처리
            PlayCommand command = null;
            while (_commandQueue.TryDequeue(out command))
            {
                if (command == null)
                {
                    continue;
                }

                CommandHandler handler = null;
                if (_commandHandlerMap.TryGetValue(command.Keyword, out handler))
                {
                    var result = handler?.Invoke();
                    if (result != eResult.Succeed)
                    {
                        Console.WriteLine("Failure Occurred in Command Handler. => command : {0},  result : {1}", command.Keyword, result);
                    }
                }
            }
        }

        public void EnqueueCommand(PlayCommand command)
        {
            _commandQueue.Enqueue(command);
        }

        public void RemoveDeadMonster()
        {
            var deadMonsterList = _monsterMap.Values.Where(x => !x.stats.IsAlive()).ToList();

            foreach (var deadMonster in deadMonsterList)
            {
                Controller.Item.GiveReward(deadMonster, _ownerUser);

                Monster delMonster = null;
                _monsterMap.TryRemove(deadMonster.ID, out delMonster);
            }
        }

        public void SpawnMonster()
        {
            if (_monsterMap.Count() >= Config.MaxMonsterCountInZone)
            {
                return;
            }

            var statsParam = new StatsParam();
            statsParam.HP_max = 100;
            statsParam.damage = 12;
            statsParam.damage_add = 1;
            statsParam.armor = 0;

            var monster = new Monster(GetNewObjectId(), statsParam);
            _monsterMap.TryAdd(monster.ID, monster);
        }

        [PlayCommand(PlayCmdStr.Attack)]
        eResult AttackCommandHandler()
        {
            eResult result = eResult.UnknownFailure;

            do
            {
                var monsterList = _monsterMap.Keys.ToArray();
                var targetIndex = _random.Next(monsterList.Length);

                Monster target = null;
                if (_monsterMap.Count <= 0 || !_monsterMap.TryGetValue(monsterList[targetIndex], out target))
                {
                    result = eResult.Zone_NotFoundMonster;
                    break;
                }

                if (target == null)
                {
                    result = eResult.Zone_InvalidMonster;
                    break;
                }

                result = Battle.Attack(_ownerUser, target);
            } while (false);

            return result;
        }

        [PlayCommand(PlayCmdStr.UseItem)]
        eResult UseItemCommandHandler()
        {
            eResult result = eResult.UnknownFailure;

            do
            {
                result = Controller.Item.Use(_ownerUser);
            } while (false);

            return result;
        }
    }
}
