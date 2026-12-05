using HarmonyLib;
using JetBrains.Annotations;
using MTM101BaldAPI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace NullscapeinBB
{
    public static class GenerationStuff
    {
        public static float DifficultyMultiplier => (NullscapeInBB.Instance.EnableQuickStart.Value && NullscapeInBB.Instance.FloorCounter < 19) || (NullscapeInBB.Instance.EnableQuickStartPlus.Value) ? 1.5f : 1f;

        public static void RestoreNPCSfromNpcCount() {
            NullscapeInBB.Instance.potentialNPCs.Clear();
            foreach (var item in NullscapeInBB.Instance.selectedNPCCounts)
            {
                var npc = NullscapeInBB.Instance.AllEnemies[item.Key].NPCToUse;
                for (int i = 0; i < item.Value; i++)
                {
                    NullscapeInBB.Instance.potentialNPCs.Add(npc);
                    
                }
                Debug.Log($"Restored {EnumExtensions.GetExtendedName<Character>((int)item.Key)} x{item.Value}");
            }
        }
        public static void GenStuff(SceneObject toModify)
        {
            Debug.Log($"Gen stuff for {toModify.levelTitle}");
            NullscapeInBB main = NullscapeInBB.Instance;



            toModify.previousLevels = [];






            toModify.forcedNpcs = main.potentialNPCs.ToArray();
            
            toModify.mapPrice = main.mapprice;
            toModify.levelTitle = "F" + main.FloorCounter;
            CustomLevelObject[] customLevelObjects = toModify.GetCustomLevelObjects();
            foreach (CustomLevelObject cuslevob in customLevelObjects)
            {
                cuslevob.timeLimit = GetTimeLimit();
                cuslevob.maxSize = main.levelsize;
                cuslevob.minSize = main.levelsize;
                cuslevob.forcedStructures = main.ForcedStructures.ToArray();
                cuslevob.roomGroup.First(x => x.name == "Class").maxRooms = main.notebookcount + 1 ;
                cuslevob.roomGroup.First(x => x.name == "Class").minRooms = Mathf.Clamp(main.notebookcount - 1,1,999);
                cuslevob.roomGroup.First(x => x.name == "Class").potentialRooms = main.rooms.ToArray();
                cuslevob.roomGroup.First(x => x.name == "Faculty").maxRooms = main.facultycount + 2;
                cuslevob.roomGroup.First(x => x.name == "Faculty").minRooms = main.facultycount - 2;
                cuslevob.maxItemValue = main.itembudget;
                cuslevob.maxPlots = main.plotcount + 1;
                cuslevob.minPlots = main.plotcount - 1;
                cuslevob.randomEvents.Clear();
                foreach (var item in NullscapeInBB.Instance.EventsList)
                {
                    cuslevob.randomEvents.Add(new()
                    {
                        selection = item,
                        weight = 100
                    });
                }

                if (main.FloorCounter < 30)
                {
                    cuslevob.exitCount = 1 +Mathf.FloorToInt(main.FloorCounter / 10f);
                }
                else
                {
                    cuslevob.exitCount = 4 + Mathf.FloorToInt((main.FloorCounter-30) / 5f);
                }

            }
        }
        public static float GetTimeLimit() {
            var currFloor = NullscapeInBB.Instance.FloorCounter;
            if (currFloor <= 4) {
                return 60 + currFloor * 20 + GetNumberOfNotebooks() * 6.5f;
            } else {
                return 60 + (currFloor * 10 + GetNumberOfNotebooks() * 5f) * Mathf.Clamp(1 - Mathf.Floor(currFloor / 8f)*0.05f,0.01f,0.85f);
            }


        }

        public static int GetNumberOfNotebooks() {
            NullscapeInBB main = NullscapeInBB.Instance;
            if (main.FloorCounter <= 4) {
                return 1 + (main.FloorCounter - 1) * 2;
            } else {
                return 7 + Mathf.FloorToInt((main.FloorCounter - 4) / 2.5f * (1 - NullscapeInBB.UpgradesCount(Upgrades.LessNotebooks) * 0.1f));
            }
        }
        public static int GetNumberOfFaculty() {
            NullscapeInBB main = NullscapeInBB.Instance;
            return Mathf.Clamp(Mathf.FloorToInt(1 * (main.FloorCounter - (main.FloorCounter*0.60f))),1,30);
        }
        public static int GetItemBudget()
        {
            NullscapeInBB main = NullscapeInBB.Instance;
            return 40 + Mathf.RoundToInt((main.FloorCounter * (Mathf.PI * GetNumberOfNotebooks())) * 0.8f);
        }
        public static int GetPlots() {
            NullscapeInBB main = NullscapeInBB.Instance;
            return 4+ Mathf.FloorToInt(main.FloorCounter / 2f);
        }
        public static IntVector2 GetLevelSize()
        {
            NullscapeInBB main = NullscapeInBB.Instance;

            // Scales linearly: +16 at F10 (30x30) and +66 at F100 (80x80)
            int num = Mathf.Clamp(Mathf.RoundToInt(10.44f + main.FloorCounter * 0.556f), 0, 239);

            // Apply curse reduction and prevent negative sizes
            num = Mathf.Max(0, Mathf.FloorToInt(num * (1f - NullscapeInBB.CurseCount(Curses.SmallerMap) * 0.15f)));

            return new(14 + num, 14 + num);
        }


        public static CustomLevelObject[] GetAllLevelObjectsFromBothFloor() {
            List<CustomLevelObject> e =
            [
                .. NullscapeInBB.Instance.F1.GetCustomLevelObjects(),
                .. NullscapeInBB.Instance.F2.GetCustomLevelObjects(),
            ];
            return e.ToArray();
        }


        public static void GlobalGenStuff()
        {
            Debug.Log("Global gen Executed");
            NullscapeInBB main = NullscapeInBB.Instance;
            main.notebookcount = Mathf.FloorToInt(GetNumberOfNotebooks() * DifficultyMultiplier);
            main.levelsize = GetLevelSize();
            main.facultycount = Mathf.FloorToInt(GetNumberOfFaculty() * DifficultyMultiplier);
            main.itembudget = GetItemBudget();
            main.plotcount = Mathf.FloorToInt(GetPlots() * DifficultyMultiplier);


            if (main.FloorCounter >= 35 && main.FloorCounter < 50 && !NullscapeInBB.Instance.EnableQuickStartPlus.Value)
            {
                foreach (var itm in GetAllLevelObjectsFromBothFloor())
                {
                    if (itm.roomGroup.FirstOrDefault(x => x.name == "PylonRoom") == null)
                    {
                        itm.roomGroup = itm.roomGroup.AddToArray(new()
                        {
                            name = "PylonRoom",
                            ceilingTexture = [
                                new() {
                                        selection = Resources.FindObjectsOfTypeAll<Texture2D>().First(x => x.name == "Transparent" && x.IsPrefab() && x.isReadable),
                                            weight = 500
                                        }
                            ],
                            wallTexture = [
                                new() {
                                        selection = Resources.FindObjectsOfTypeAll<Texture2D>().First(x => x.name == "SaloonWall"),
                                            weight = 500
                                        }
                            ],
                            floorTexture = [
                                new() {
                                        selection = Resources.FindObjectsOfTypeAll<Texture2D>().First(x => x.name == "Carpet"),
                                            weight = 500
                                        }
                            ],
                            light = [
                                new() {
                                            selection = Resources.FindObjectsOfTypeAll<GameObject>().First(x => x.name == "FluorescentLight").transform,
                                            weight = 500
                                        }
                            ],
                            maxRooms = 4,
                            minRooms = 4,
                            potentialRooms = [
                                new() {
                                            selection = NullscapeInBB.Instance.PylonGiftActivityRooms[0],
                                            weight = 100
                                        },
                                        new() {
                                            selection = NullscapeInBB.Instance.PylonGiftActivityRooms[1],
                                            weight = 100
                                        },
                                        new() {
                                            selection = NullscapeInBB.Instance.PylonGiftActivityRooms[2],
                                            weight = 100
                                        },
                                        new() {
                                            selection = NullscapeInBB.Instance.PylonGiftActivityRooms[3],
                                            weight = 100
                                        }
                            ]

                        });
                    }
                }
            } else {
                foreach (var itm in GetAllLevelObjectsFromBothFloor())
                {
                    if (itm.roomGroup.FirstOrDefault(x => x.name == "PylonRoom") != null)
                    {
                        itm.roomGroup= itm.roomGroup.Where(rg => rg.name != "PylonRoom").ToArray();
                    }
                }
            }

            if (main.FloorCounter % 5 == 0)
            {
                main.ForcedStructures.Add(new()
                {
                    parameters = new()
                    {
                        minMax = [new(1, 1)]
                    },
                    prefab = Resources.FindObjectsOfTypeAll<Structure_StudentSpawner>().First()
                });

                foreach (var item in main.F1.GetCustomLevelObjects())
                {
                    if (item.roomGroup.FirstOrDefault(x => x.name == "LockedRoom") == null)
                    {
                        item.roomGroup = item.roomGroup.AddToArray(new()
                        {
                            name = "LockedRoom",
                            ceilingTexture = [
                                new() {
                                        selection = Resources.FindObjectsOfTypeAll<Texture2D>().First(x => x.name == "CeilingNoLight"),
                                            weight = 500
                                        }
                            ],
                            wallTexture = [
                                new() {
                                        selection = Resources.FindObjectsOfTypeAll<Texture2D>().First(x => x.name == "SaloonWall"),
                                            weight = 500
                                        }
                            ],
                            floorTexture = [
                                new() {
                                        selection = Resources.FindObjectsOfTypeAll<Texture2D>().First(x => x.name == "Carpet"),
                                            weight = 500
                                        }
                            ],
                            light = [
                                new() {
                                            selection = Resources.FindObjectsOfTypeAll<GameObject>().First(x => x.name == "FluorescentLight").transform,
                                            weight = 500
                                        }
                            ],
                            maxRooms = 1,
                            minRooms = 1,
                            potentialRooms = [
                                new() {
                                            selection = Resources.FindObjectsOfTypeAll<RoomAsset>().First(x => ((UnityEngine.Object)x).name == "Room_Faculty_School_Locked_0_HighEndItems"),
                                            weight = 100
                                        }
                            ]
                        });
                    }
                    else
                    {
                        item.roomGroup.First(x => x.name == "LockedRoom").maxRooms += 1;
                    }
                }
                foreach (var itemm in main.F2.GetCustomLevelObjects())
                {
                    if (itemm.roomGroup.FirstOrDefault(x => x.name == "LockedRoom") == null)
                    {
                        itemm.roomGroup = itemm.roomGroup.AddToArray(new()
                        {
                            name = "LockedRoom",
                            ceilingTexture = [
                                new() {
                                        selection = Resources.FindObjectsOfTypeAll<Texture2D>().First(x => x.name == "CeilingNoLight"),
                                            weight = 500
                                        }
                            ],
                            wallTexture = [
                                new() {
                                        selection = Resources.FindObjectsOfTypeAll<Texture2D>().First(x => x.name == "SaloonWall"),
                                            weight = 500
                                        }
                            ],
                            floorTexture = [
                                new() {
                                        selection = Resources.FindObjectsOfTypeAll<Texture2D>().First(x => x.name == "Carpet"),
                                            weight = 500
                                        }
                            ],
                            light = [
                                new() {
                                            selection = Resources.FindObjectsOfTypeAll<Transform>().First(x => x.name == "FluorescentLight"),
                                            weight = 500
                                        }
                            ],
                            maxRooms = 1,
                            minRooms = 1,
                            potentialRooms = [
                                new() {
                                            selection = Resources.FindObjectsOfTypeAll<RoomAsset>().First(x => ((UnityEngine.Object)x).name == "Room_Faculty_School_Locked_0_HighEndItems"),
                                            weight = 100
                                        }
                            ]
                        });
                    }
                    else
                    {
                        itemm.roomGroup.First(x => x.name == "LockedRoom").maxRooms += 1;
                    }
                }
            }
        }
    }
}

