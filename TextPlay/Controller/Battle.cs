using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TextPlay.Interfases;

namespace TextPlay.Controller
{
    public class Battle
    {
        static Random random;

        static Battle()
        {
            random = new Random();
        }

        public static eResult Attack(IBattleable actor, IBattleable target)
        {
            eResult result = eResult.UnknownFailure;

            do
            {
                var attacker = (actor != null) ? actor.GetStats() : null;
                if (attacker == null)
                {
                    result = eResult.Controller_Battle_InvalidAttacker;
                    break;
                }

                var defencer = (target != null) ? target.GetStats() : null;
                if (defencer == null)
                {
                    result = eResult.Controller_Battle_InvalidDefencer;
                    break;
                }

                if (!defencer.IsAlive())
                {
                    result = eResult.Controller_Battle_TargetDeadAlready;
                    break;
                }

                var damageAmount = attacker.damage;
                damageAmount += random.Next(attacker.damage_add);
                damageAmount -= defencer.armor;

                defencer.Inc_HP_cur(-damageAmount);

                Console.WriteLine("Attack~! => actor : {0},  damage : {1},  target : {2},  target remain HP : {3}", actor.GetID(), damageAmount, target.GetID(), defencer.HP_cur);

                // 반격 실패 결과를 공격 결과에 반영하지 않는다.
                if (defencer.IsAlive())
                {
                    CounterAttack(target, actor);
                }

                result = eResult.Succeed;
            } while (false);

            return result;
        }

        public static eResult CounterAttack(IBattleable actor, IBattleable target)
        {
            eResult result = eResult.UnknownFailure;

            do
            {
                var attacker = (actor != null) ? actor.GetStats() : null;
                if (attacker == null)
                {
                    result = eResult.Controller_Battle_InvalidAttacker;
                    break;
                }

                var defencer = (target != null) ? target.GetStats() : null;
                if (defencer == null)
                {
                    result = eResult.Controller_Battle_InvalidDefencer;
                    break;
                }

                if (!defencer.IsAlive())
                {
                    result = eResult.Controller_Battle_TargetDeadAlready;
                    break;
                }

                // 반격의 경우 공격력의 25% 를 적용.
                var damageAmount = attacker.damage / 4;
                damageAmount -= defencer.armor;

                defencer.Inc_HP_cur(-damageAmount);

                Console.WriteLine("CounterAttack~! => actor : {0},  damage : {1},  target : {2},  target remain HP : {3}", actor.GetID(), damageAmount, target.GetID(), defencer.HP_cur);

                result = eResult.Succeed;
            } while (false);

            return result;
        }
    }
}
