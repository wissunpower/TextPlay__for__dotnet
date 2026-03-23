
namespace TextPlay
{
    public class PlayCmdStr
    {
        public const string Exit = "Exit";

        public const string Attack = "Attack";

        public const string UseItem = "UseItem";
    }

    // 단위는 milli second
    public enum eCoolTimeSpan : long
    {
        Span_0      = 0,
        Span_1000   = 1000,
        Span_30000  = 30000,
    }

    public class Config
    {
        public const int MaxMonsterCountInZone = 100;
        public const int MaxRewardCount = 3;
    }

    public enum eResult
    {
        Succeed = 0,

        UnknownFailure = 1,

        Zone_InvalidMonster                     = 1000000,
        Zone_NotFoundMonster                    = 1000001,

        Controller_Battle_InvalidAttacker       = 2000000,
        Controller_Battle_InvalidDefencer       = 2000001,
        Controller_Battle_TargetDeadAlready     = 2000002,

        Controller_Item_InvalidReward           = 2100000,
        Controller_Item_InvalidInventory        = 2100001,
        Controller_Item_InventoryIsEmpty        = 2100002,
        Controller_Item_IncorrectActorImplType  = 2100003,
        Controller_Item_InvalidItem             = 2100004,
        Controller_Item_InvalidUseHandler       = 2100005,
    }
}