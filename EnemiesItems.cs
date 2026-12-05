using System;

namespace NullscapeinBB
{
    public class EnemItem : Item
    {
        public Character Enemy;
        public override bool Use(PlayerManager pm)
        {
            return base.Use(pm);
        }

        
    }
    public class CurseItem : Item
    {
        public Curses curse;
        public override bool Use(PlayerManager pm)
        {
            return base.Use(pm);
        }

        
    }
    public class GreaterCurseItem : Item
    {
        public GreaterCurses curse;
        public override bool Use(PlayerManager pm)
        {
            return base.Use(pm);
        }


    }
    public class UpgradeItem : Item
    {
        public Upgrades curse;
        public override bool Use(PlayerManager pm)
        {
            Singleton<CoreGameManager>.Instance.GetHud(0).PointsAnimator.ShowDisplay(false);
            return base.Use(pm);
        }


    }

    /// <summary>
    /// only useful if it does nothing on its own, cuz yeah
    /// </summary>
    public class ShowYtpCounterItem : Item {
        public override bool Use(PlayerManager pm)
        {
            Singleton<CoreGameManager>.Instance.GetHud(0).PointsAnimator.ShowDisplay(false);
            return base.Use(pm);
        }
    }
    public class DelusionsItem : Item
    {
        public Delusions curse;
        public override bool Use(PlayerManager pm)
        {
            return base.Use(pm);
        }


    }
    public class ChaosItem : Item
    {
        public enum ChaosType
        {
            Curse,
            GreaterCurse,
            Enemy
        }
        public ChaosCurseData data;
        public override bool Use(PlayerManager pm)
        {
            return base.Use(pm);
        }


    }
}