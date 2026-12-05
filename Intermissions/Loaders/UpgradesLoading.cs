using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace NullscapeinBB
{
    public static partial class StuffCreation
    {
        public static float GetInflationPercentage() { return 1 + ((NullscapeInBB.Instance.FloorCounter +2) / 10) * 0.2f; }
        public static void AddUpgrades() {
            NullscapeInBB.Instance.AllUpgrades.Add(Upgrades.MoreYtps, new()
            {
                Cost = () => {
                    return Mathf.RoundToInt(750 * (NullscapeInBB.UpgradesCount(Upgrades.MoreYtps) * 0.5f + 1) * GetInflationPercentage());
                },
                canGetExtraStacks = true,
                curse = Upgrades.MoreYtps,
                MaxUpgrades = 10,
                MinFloor = 0


            });
            NullscapeInBB.Instance.AllUpgrades.Add(Upgrades.MoreSpeed, new()
            {
                Cost = () => {
                    return Mathf.RoundToInt(250 * (NullscapeInBB.UpgradesCount(Upgrades.MoreSpeed) + 1) * GetInflationPercentage());
                },
                curse = Upgrades.MoreSpeed,
                MaxUpgrades = 6,
                canGetExtraStacks = true,
                MinFloor = 0,
                Requirements = () => {
                    return NullscapeInBB.Instance.SelectedClass != Classes.Prisoner;
                }


            });
            NullscapeInBB.Instance.AllUpgrades.Add(Upgrades.BaldiPraise, new()
            {
                Cost = () => {
                    return Mathf.RoundToInt(500 * (NullscapeInBB.UpgradesCount(Upgrades.BaldiPraise) + 1) * GetInflationPercentage());
                },
                curse = Upgrades.BaldiPraise,
                canGetExtraStacks = true,
                MaxUpgrades = 8,
                MinFloor = 0


            });
            NullscapeInBB.Instance.AllUpgrades.Add(Upgrades.PlusOneInventorySlot, new()
            {
                Cost = () => {
                    return Mathf.CeilToInt(850 * (NullscapeInBB.UpgradesCount(Upgrades.PlusOneInventorySlot) * 1.5f + 1) * GetInflationPercentage()) ;
                },
                curse = Upgrades.PlusOneInventorySlot,
                MaxUpgrades = 4,
                MinFloor = 9,
                canGetExtraStacks = false,
                OnUpgradeBought = () => {
                    Singleton<CoreGameManager>.Instance.GetPlayer(0).itm.UpdateTargetInventorySize();
                },
                Requirements = () => {
                    return NullscapeInBB.Instance.SelectedClass != Classes.Prisoner;
                }


            });
            NullscapeInBB.Instance.AllUpgrades.Add(Upgrades.TempShield, new()
            {
                Cost = () => {
                    return Mathf.CeilToInt(15000 * (NullscapeInBB.UpgradesCount(Upgrades.TempShield) + 1) * GetInflationPercentage()) ;
                },
                curse = Upgrades.TempShield,
                canGetExtraStacks = true,
                MaxUpgrades = 2,
                MinFloor = 9,
                OnUpgradeBought = () => {
                },
                Requirements = () => {
                    return NullscapeInBB.Instance.SelectedClass != Classes.Prisoner;
                }


            });
            NullscapeInBB.Instance.AllUpgrades.Add(Upgrades.LongerReach, new()
            {
                Cost = () => {
                    return Mathf.CeilToInt(1250 * (NullscapeInBB.UpgradesCount(Upgrades.LongerReach) + 1) * (NullscapeInBB.UpgradesCount(Upgrades.LongerReach) / 10f + 1) * GetInflationPercentage());
                },
                curse = Upgrades.LongerReach,
                canGetExtraStacks = true,
                MaxUpgrades = 10,
                MinFloor = 9,
                OnUpgradeBought = () => {
                },
                Requirements = () => {
                    return NullscapeInBB.Instance.SelectedClass != Classes.Prisoner;
                }


            });

            NullscapeInBB.Instance.AllUpgrades.Add(Upgrades.ExtraMoreYtps, new()
            {
                Cost = () => {
                    return Mathf.CeilToInt(5000 * (NullscapeInBB.UpgradesCount(Upgrades.ExtraMoreYtps) + 1) * GetInflationPercentage());
                },
                curse = Upgrades.ExtraMoreYtps,
                canGetExtraStacks = true,
                MaxUpgrades = 10,
                MinFloor = 19,
                OnUpgradeBought = () => {
                },
                Requirements = () => {
                    return NullscapeInBB.UpgradesCount(Upgrades.MoreYtps) > 0;
                }


            });

            NullscapeInBB.Instance.AllUpgrades.Add(Upgrades.AllNotebooksPower, new()
            {
                Cost = () => {
                    return Mathf.CeilToInt(10000 * GetInflationPercentage());
                },
                curse = Upgrades.AllNotebooksPower,
                MaxUpgrades = 1,
                MinFloor = 24,
                OnUpgradeBought = () => {
                }


            });


            NullscapeInBB.Instance.AllUpgrades.Add(Upgrades.TeleportRandomInCompletedActivityRoom, new()
            {
                Cost = () => {
                    return Mathf.CeilToInt(5000 * (NullscapeInBB.UpgradesCount(Upgrades.TeleportRandomInCompletedActivityRoom) + 1) * GetInflationPercentage());
                },
                curse = Upgrades.TeleportRandomInCompletedActivityRoom,
                MaxUpgrades = 4,
                MinFloor = 99999,
                OnUpgradeBought = () => {
                }


            });

            NullscapeInBB.Instance.AllUpgrades.Add(Upgrades.SlowerBaldi, new()
            {
                Cost = () => {
                    return Mathf.CeilToInt(Mathf.Pow(1500, 1.1f + NullscapeInBB.UpgradesCount(Upgrades.SlowerBaldi) * 0.1f) * GetInflationPercentage());
                },
                curse = Upgrades.SlowerBaldi,
                canGetExtraStacks = true,
                MaxUpgrades = 5,
                MinFloor = 24,
                OnUpgradeBought = () => {
                }


            });
            NullscapeInBB.Instance.AllUpgrades.Add(Upgrades.LessNotebooks, new()
            {
                Cost = () => {
                    return Mathf.CeilToInt(Mathf.Pow(1500, 1.1f + NullscapeInBB.UpgradesCount(Upgrades.LessNotebooks) * 0.05f) * GetInflationPercentage());
                },
                curse = Upgrades.LessNotebooks,
                canGetExtraStacks = true,
                MaxUpgrades = 5,
                MinFloor = 24,
                OnUpgradeBought = () => {
                }


            });

            NullscapeInBB.Instance.AllUpgrades.Add(Upgrades.RadarNPCs, new()
            {
                Cost = () => {
                    return Mathf.CeilToInt(12500 * GetInflationPercentage());
                },
                curse = Upgrades.RadarNPCs,
                canGetExtraStacks = false,
                MaxUpgrades = 1,
                MinFloor = 19,
                OnUpgradeBought = () => {
                }


            });

            NullscapeInBB.Instance.AllUpgrades.Add(Upgrades.BonusQuestionDisplayer, new()
            {
                Cost = () => {
                    return Mathf.CeilToInt(5000 * GetInflationPercentage());
                },
                curse = Upgrades.BonusQuestionDisplayer,
                canGetExtraStacks = false,
                MaxUpgrades = 1,
                MinFloor = 9,
                OnUpgradeBought = () => {
                }


            });
            NullscapeInBB.Instance.AllUpgrades.Add(Upgrades.BiggerGiftHitbox, new()
            {
                Cost = () => {
                    return Mathf.CeilToInt(7500 * (NullscapeInBB.UpgradesCount(Upgrades.BiggerGiftHitbox) + 1) * GetInflationPercentage());
                },
                curse = Upgrades.BiggerGiftHitbox,
                canGetExtraStacks = true,
                MaxUpgrades = 5,
                MinFloor = 19,
                OnUpgradeBought = () => {
                },
                Requirements = () => {
                    return NullscapeInBB.CurseCount(Curses.GiftActivity) > 0;
                }


            });

            NullscapeInBB.Instance.AllUpgrades.Add(Upgrades.Blossom, new() // dont mention this either
            {
                Cost = () => {
                    return 0;
                },
                curse = Upgrades.Blossom,
                MaxUpgrades = 1,
                MinFloor = 99999999,
                OnUpgradeBought = () => {
                }


            });

        }
    }
}
