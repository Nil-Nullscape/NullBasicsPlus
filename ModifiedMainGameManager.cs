using MTM101BaldAPI;
using MTM101BaldAPI.Components;
using MTM101BaldAPI.PlusExtensions;
using MTM101BaldAPI.Reflection;
using NilLib;
using NilLib.Creators;
using NilLib.extension;
using NullscapeinBB.Misc;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

namespace NullscapeinBB
{
    class MainInfiniteGameManager : MainGameManager
    {
        public enum StatusEffectsTypes {
            TimeSlow,
            TimeFast,
            Invicibility,
            SpeedUp
        }
        public class StatusEffect(StatusEffectsTypes type, float maxTime = 5f)
        {
            private HudGauge gauge;
            private float Timeleft = 0f;
            private readonly float MaxTime = maxTime;
            private bool isdone = false;
            public bool IsDone => isdone;
            public readonly StatusEffectsTypes EffectType = type;
            public void Init() {
                var sprite = NullscapeInBB.Am.Get<Sprite>($"Status_{EffectType.ToString()}");
                Timeleft = MaxTime;
                gauge = Singleton<CoreGameManager>.Instance.GetHud(0).gaugeManager.ActivateNewGauge(sprite, MaxTime);

            }




            public void UpdateGaugeTimer() {
                if (isdone) return;
                Timeleft -= Time.deltaTime;
                gauge.SetValue(MaxTime, Timeleft);

                if (Timeleft <= 0) {
                    gauge.Deactivate();
                    isdone = true;
                }
            }


        }
        private List<StatusEffect> StatusEffects = new();
        private IngameSong Song;
        private bool spoopmode = false;
        private int BonusactivitiesLeft = 0;
        private int BonusactivitiesMax = 0;
        int pylons = 0;
        int NumberofPylons = 0;
        public int TempShieldRemaining = 0;
        public float shieldtimeleft = 0f;
        private HudGauge ShieldGauge;
        private HudGauge AbilityGauge;
        static SoundObject Wind;
        public float AbilityGaugeMaxTime = 0f;
        public float AbilityTimeLeft = 0f;
        public bool AbilityEnabled = false;
        public TimeScaleModifier SlowMo;
        public bool isSlowed = false;
        public bool FindyourflameIsPlaying = false;
        public float MaxTime = 5f;

        public void NewStatusEffect(StatusEffectsTypes type, float EffectTime) {
            var statusEffect = new StatusEffect(type, EffectTime);
            statusEffect.Init();
            StatusEffects.Add(statusEffect);
        }

        public StatusEffect GetFirstStatusEffect(StatusEffectsTypes type) => StatusEffects.FirstOrDefault(x => x.EffectType == type);
     

        public bool IsStatusEffectDone(StatusEffectsTypes type) {
            var status = GetFirstStatusEffect(type);
            if (status != null) {
                return status.IsDone;
            } else {
                return true;
            }
        } 
        public bool CheckMultipleStatusEffectsIfDone(params StatusEffectsTypes[] type) {
            bool isalldone = true;
            foreach (var item in type)
            {
                if (!IsStatusEffectDone(item)) isalldone = false;
            }
            return isalldone;
        }

        public override void AngerBaldi(float val)
        {
            
            var baseAngerValue = 6.5f / ec.notebookTotal;
            base.AngerBaldi(val * baseAngerValue * (1 + NullscapeInBB.CurseCount(Curses.AngrierBaldi) * 0.25f)  - (NullscapeInBB.UpgradesCount(Upgrades.SlowerBaldi) * 0.1f));
        }

        public bool canDie(Baldi inst) {
            if (shieldtimeleft > 0 || !IsStatusEffectDone(StatusEffectsTypes.Invicibility)) {
                return false;
            }
            
            if (TempShieldRemaining > 0 || NullscapeInBB.Instance.shields > 0) {
                if (NullscapeInBB.GreaterCurseCount(GreaterCurses.LessShield) > 0)
                {
                    MaxTime = 2f;
                    shieldtimeleft = 2f;
                    
                }
                else {
                    MaxTime = 5f;
                    shieldtimeleft = 5f;
                }

                bool lostFrom = false;
                if (TempShieldRemaining > 0) { 
                TempShieldRemaining--;
                    lostFrom = true;
                }
                else NullscapeInBB.Instance.shields--;
                NullscapeInBB.ShieldEventNotifier($"shld_{inst.gameObject.GetComponent<NPC>().Character.ToStringExtended()}",TempShieldRemaining,lostFrom);
                if (NullscapeInBB.Instance.shields == 0 && TempShieldRemaining == 0 && NotebookTotal >= 10 && FoundNotebooks < Mathf.FloorToInt(NotebookTotal / 1.5f)) {
                    FindyourflameIsPlaying = true;
                    if (NullscapeInBB.Instance.FloorCounter < 30)
                    {
                        Singleton<CoreGameManager>.Instance.musicMan.QueueaudioViaAssetManExt(NullscapeInBB.Am, "mus_findyourflame", true, true, true);
                    } else {
                        Singleton<CoreGameManager>.Instance.musicMan.QueueaudioViaAssetManExt(NullscapeInBB.Am, "mus_ideh", true, true, true);
                    }
                    }
                return false;
            }
            return true;
        }

        protected override void AwakeFunction()
        {
            defaultLives = 0;
            Song = NullscapeInBB.Instance.IngameSongs.ToArray().GetRandomSongInRange(NullscapeInBB.Instance.FloorCounter);
            TempShieldRemaining = NullscapeInBB.UpgradesCount(Upgrades.TempShield);
            if (Wind == null) {
                Wind = Resources.FindObjectsOfTypeAll<SoundObject>().First(x => x.name == "CampfireToss");
            }

            
            base.AwakeFunction();
        }
        public override void BeginSpoopMode()
        {
            spoopmode = true;
            if (!FindyourflameIsPlaying)
            {
                if (allNotebooksFound)
                {
                    Singleton<CoreGameManager>.Instance.musicMan.FlushQueue(true);
                    Singleton<CoreGameManager>.Instance.musicMan.QueueAudio(Song.allnbSongAsset, true);
                    Singleton<CoreGameManager>.Instance.musicMan.SetLoop(true);
                }
                else
                {
                    Singleton<CoreGameManager>.Instance.musicMan.FlushQueue(true);
                    Singleton<CoreGameManager>.Instance.musicMan.QueueAudio(Song.SongAsset, true);
                    Singleton<CoreGameManager>.Instance.musicMan.SetLoop(true);
                }
            }
            base.BeginSpoopMode();
        }

        public IEnumerator SpeedTemp() {
            var speed = new ValueModifier(1, 25);
            Singleton<CoreGameManager>.Instance.GetPlayer(0).GetMovementStatModifier().AddModifier("walkSpeed", speed);
            Singleton<CoreGameManager>.Instance.GetPlayer(0).GetMovementStatModifier().AddModifier("runSpeed", speed);
            yield return new WaitForSeconds(45);
            Singleton<CoreGameManager>.Instance.GetPlayer(0).GetMovementStatModifier().RemoveModifier(speed);
        }
        bool Lapped = false;
        public Notebook lastNB;
        public override void CollectNotebook(Notebook notebook)
        {
            lastNB = notebook;
            base.CollectNotebook(notebook);
        }

        public void FinishedPylon() {
            pylons++;
            if (pylons >= NumberofPylons) {
                NullscapeInBB.Instance.IsCelestialQueuedForNextPitstop = true;
            }
        }
        public Dictionary<Activity, SpriteRenderer> BonusActivitiesRenderer = new();
        public Dictionary<Activity, MapIcon> BonusActivityIcon = new();
        protected override void AllNotebooks()
        {
            if (!Lapped && NullscapeInBB.GreaterCurseCount(GreaterCurses.ActualLap2) >= 1) {
                Lapped = true;
                foreach (var item in ec.notebooks)
                {
                    if (item != lastNB) {
                        item.activity.ReInit();
                        AddNotebookTotal(1);
                    }
                }
                return;
            }

            if (!allNotebooksFound && spoopmode && !FindyourflameIsPlaying) {
                Singleton<CoreGameManager>.Instance.musicMan.FlushQueue(true);
                Singleton<CoreGameManager>.Instance.musicMan.QueueAudio(Song.allnbSongAsset, true);
                Singleton<CoreGameManager>.Instance.musicMan.SetLoop(true);
            }

            base.AllNotebooks();

            foreach (var item in ec.rooms)
            {
             #if !SCC
                var func = item.functions.GetCachedReflection<List<RoomFunction>>("functions").FirstOrDefault(x => x is GiftCollectionPylon) as GiftCollectionPylon;
                if ( func != null) {
                    func.Open();
                }
                #endif
            }

            if (NullscapeInBB.UpgradesCount(Upgrades.AllNotebooksPower) > 0) {
                NewStatusEffect(StatusEffectsTypes.Invicibility, 10);
                NewStatusEffect(StatusEffectsTypes.SpeedUp, 45);
                StartCoroutine(SpeedTemp());
                
            }

            if (NullscapeInBB.CurseCount(Curses.Lap2) >= 1) {
                NullscapeInBB.Instance.YtpMultipliers.Add(2f + 2f * NullscapeInBB.DelusionsCount(Delusions.ForcedLap2ButMoreYTPs));
            } 

            foreach (var item in ec.Npcs)
            {
                if (item is MartNPC mart && mart.CurrentState == MartNPC.MartState.Idle) {
                    mart.QueueMartState(MartNPC.MartState.WowStart, true);
                    mart.QueueMartState(MartNPC.MartState.WowIdle, false);
                }
            }
            
            foreach (var activity in ec.activities)
            {
                if (activity is not NoActivity && activity.InBonusMode && NullscapeInBB.GreaterCurseCount(GreaterCurses.TimedActivities) >= 1) {
                    List<RoomFunction> roomfuncs = (List<RoomFunction>)activity.room.functions.ReflectionGetVariable("functions");
                    TimedActivityRoomFunctions TARF = (TimedActivityRoomFunctions)roomfuncs.First(x => x is TimedActivityRoomFunctions);
                    if (TARF) {
                        TARF?.ResetFunction();
                    }
                }
                if (activity is not NoActivity && activity.InBonusMode) {
                    
                    BonusactivitiesMax += 1;
                    if (NullscapeInBB.UpgradesCount(Upgrades.BonusQuestionDisplayer) >= 1) {
                        var renderer = ObjectCreation.MakeRenderer(UsefulHelpers.GetLayerFromEnum(UsefulHelpers.Layers.Overlay), true, "BonusQuestion");
                        renderer.transform.SetParent(activity.room.objectObject.transform);
                        renderer.transform.position = ec.RealRoomMid(activity.room) + Vector3.up * 25;
                        renderer.sprite = NullscapeInBB.Am.Get<Sprite>(ModAssetNames.SprBonusQuestion3D);
                        renderer.material.SetTexture("_LightMap", NullscapeInBB.Am.Get<Sprite>(ModAssetNames.tex_WhiteTex).texture);
                        BonusActivitiesRenderer.Add(activity, renderer);
                        BonusActivityIcon.Add(activity, ec.map.AddIcon(NullscapeInBB.Am.Get<MapIcon>(ModAssetNames.MapIcon_Bonus),activity.transform,Color.white));
                    }
                }
            }
            BonusactivitiesLeft = BonusactivitiesMax;
            if (NullscapeInBB.CurseCount(Curses.Lap2) >= 1 && BonusactivitiesLeft > 0)
            {
                ec.ElevatorManager.SetAllElevators(ElevatorState.NoPower);
            }

        }
        public override void ActivityCompleted(bool correct, Activity activity)
        {
            if (BonusActivitiesRenderer.TryGetValue(activity, out var e))
            {
                Destroy(e.gameObject);
                BonusActivitiesRenderer.Remove(activity);
            }
            if (BonusActivityIcon.TryGetValue(activity, out var ee))
            {
                ee.gameObject.SetActive(false);
                BonusActivityIcon.Remove(activity);
            }

            if (correct) {
                if (NullscapeInBB.Instance.SelectedClass == Classes.TimeController) {
                    AbilityTimeLeft = Mathf.Clamp(AbilityTimeLeft + 1.5f, 0, AbilityGaugeMaxTime);
                }
            }
            if (!correct && NullscapeInBB.CurseCount(Curses.IncorrectActivityMeansLessYTPs) > 0) {
                NullscapeInBB.Instance.YtpMultipliers.Add(-(0.15f * NullscapeInBB.CurseCount(Curses.IncorrectActivityMeansLessYTPs)));
            }


            if (allNotebooksFound && NullscapeInBB.CurseCount(Curses.Lap2) >= 1) {
                BonusactivitiesLeft -= 1;
                if (BonusactivitiesLeft <= 0) {
                    ec.ElevatorManager.SetAllElevators(ElevatorState.OpenForExit);
                }
                if (activity is MathMachine) {
                    TMP_Text val1 = (TMP_Text)((MathMachine)activity).ReflectionGetVariable("val1Text");
                    TMP_Text val2 = (TMP_Text)((MathMachine)activity).ReflectionGetVariable("val2Text");
                    TMP_Text sign = (TMP_Text)((MathMachine)activity).ReflectionGetVariable("signText");
                    TMP_Text answer = (TMP_Text)((MathMachine)activity).ReflectionGetVariable("answerText");
                    val1.text = $"{BonusactivitiesMax - BonusactivitiesLeft}";
                    val2.text = $"{BonusactivitiesMax}";
                    sign.text = $"/";
                    answer.text = "!";
                } else if (activity is BalloonBuster) {
                    TMP_Text val1 = (TMP_Text)((BalloonBuster)activity).ReflectionGetVariable("countTmp");
                    TMP_Text val2 = (TMP_Text)((BalloonBuster)activity).ReflectionGetVariable("solutionTmp");
                    val1.text = $"{BonusactivitiesMax - BonusactivitiesLeft}";
                    val2.text = $"{BonusactivitiesMax}";

                }
            }

            if (Random.Range(0, 100) > (100 - NullscapeInBB.UpgradesCount(Upgrades.TeleportRandomInCompletedActivityRoom) * 10)) {
                RoomController nextRoom = null;
                foreach (var item in ec.rooms)
                {
                    if (item.HasIncompleteActivity && ec.activities.FirstOrDefault(x => x.room == item))
                    {
                        nextRoom = item;
                        break;
                    }
                }
                if (nextRoom) {
                    CollectNotebook(activity.GetCachedReflection<Notebook>("notebook"));
                    activity.GetCachedReflection<Notebook>("notebook").SetCachedReflection("collected", true);
                    activity.GetCachedReflection<Notebook>("notebook").Hide(true);
                    
                    Singleton<CoreGameManager>.Instance.GetPlayer(0).Teleport(nextRoom.RandomEntitySafeCellNoGarbage().CenterWorldPosition);
                    shieldtimeleft += 2.5f;
                }
            }
            base.ActivityCompleted(correct, activity);
        }
        public void BetterPleaseBaldi(float time) {
            foreach (NPC npc in ec.Npcs)
            {
                if (npc.Character == Character.Baldi)
                {
                    npc.GetComponent<Baldi>().Praise(time + NullscapeInBB.UpgradesCount(Upgrades.BaldiPraise) * 0.5f,false);
                }
            }
        }
        public override void BeginPlay()
        {
            for (int i = 0; i < NullscapeInBB.CurseCount(Curses.RandomTilesAreSilenced)*10; i++)
            {
                var cell = ec.RandomCell(true, true, true);
                while (cell.Silent)
                {
                    cell = ec.RandomCell(true, true, true);
                }
                cell.SetSilence(true);
            }
            ec.AddTimeScale(new(1 + (NullscapeInBB.CurseCount(Curses.FasterNPCs) * 0.25f), 1 + (NullscapeInBB.CurseCount(Curses.FasterEnviromnent) * 0.25f), 1));
            if (NullscapeInBB.Instance.SelectedClass == Classes.TimeController) {
                AbilityGaugeMaxTime = 20f;
                AbilityTimeLeft = 10f;
                AbilityGauge = Singleton<CoreGameManager>.Instance.GetHud(0).gaugeManager.ActivateNewGauge(NullscapeInBB.Am.Get<Sprite>("spr_slowtime"), 10f);
                SlowMo = new(0.1f, 0.1f, 1f);
            }
            if (NullscapeInBB.Instance.SelectedClass == Classes.Dasher)
            {
                AbilityGaugeMaxTime = 3;
                AbilityTimeLeft = 0;
                AbilityGauge = Singleton<CoreGameManager>.Instance.GetHud(0).gaugeManager.ActivateNewGauge(NullscapeInBB.Am.Get<Sprite>("spr_dashability"), 2f);
            }
            foreach (var item in ec.rooms)
            {
                var func = item.functions.GetCachedReflection<List<RoomFunction>>("functions").FirstOrDefault(x => x is GiftCollectionPylon) as GiftCollectionPylon;
                if (func != null)
                {
                    NumberofPylons++;
                }
            }
            base.BeginPlay();

            
        }
        bool ShouldForceOpenExit = false;
        public float inputCooldown = 0f;
        public float timeBeforeNextCollapse = 5f;


        public IEnumerator Collapse() {
            List<GameObject> Lasers = new();
            List<Cell> Cells = new();

            for (int i = 0; i < 24 * (NullscapeInBB.Instance.CelestialintermissionCount+1); i++)
            {
                Cell RandomCell = null;

                while (RandomCell == null || Cells.Contains(RandomCell)) 
                {
                    RandomCell = ec.RandomCell(true, true, true);

                }
                Cells.Add(RandomCell);

            }

            var shader = Shader.Find("Unlit/Color");
            foreach (var item in Cells)
            {
                var ls = GameObject.CreatePrimitive(PrimitiveType.Cube);
                ls.transform.position = item.FloorWorldPosition;
                ls.transform.localScale = new(0.01f, 0.01f, 0.01f);
                ls.layer = UsefulHelpers.GetLayerFromEnum(UsefulHelpers.Layers.Overlay);
                ls.GetComponent<Collider>().isTrigger = true;
                ls.GetComponent<MeshRenderer>().material.color = Color.black;
                ls.GetComponent<MeshRenderer>().material.shader = shader;

                var p = GameObject.CreatePrimitive(PrimitiveType.Cube);
                Destroy(p.GetComponent<Collider>());
                p.transform.SetParent(ls.transform);
                p.transform.localPosition = Vector3.zero;
                p.transform.localScale = Vector3.one * 1.015f;
                p.GetComponent<MeshRenderer>().material.color = UsefulHelpers.GetColorFromRgb(225,0,255);
                p.GetComponent<MeshRenderer>().material.shader = shader;
                Lasers.Add(ls);
            }

            var t = 0f;
            Singleton<CoreGameManager>.Instance.audMan.PlaySingleViaAssetMan(NullscapeInBB.Am, ModAssetNames.Celestial.Cutter_Charge);
            while (t<1f) {
                t += Time.deltaTime;
                var a = Easing.Lerp(0.01f, 10f, t, EaseType.Quad, EaseDirection.Out);
                foreach (var item in Lasers)
                {
                    item.transform.localScale = new(a, 0.01f, a);
                }

                yield return null;
            }

            yield return new WaitForSeconds(0.5f);

            Singleton<CoreGameManager>.Instance.audMan.PlaySingleViaAssetMan(NullscapeInBB.Am, ModAssetNames.Celestial.Cutter_Shoot);
            foreach (var item in Lasers)
            {
                item.transform.localScale = new(10, 150f, 10);
                item.AddComponent<RealityCollapseLaser>();
            }
            t = 0;
            while (t < 1f)
            {
                t += Time.deltaTime;
                var a = Easing.Lerp(50, 0.1f, t, EaseType.Quad, EaseDirection.Out);
                foreach (var item in Lasers)
                {
                    item.transform.localScale = new(10,a,10);
                }

                yield return null;
            }

            foreach (var item in Lasers)
            {
                Destroy(item);
            }

        }
        protected override void VirtualUpdate()
        {
            timeBeforeNextCollapse -= Time.deltaTime;

            if (timeBeforeNextCollapse < 0 && (NullscapeInBB.Instance.CelestialintermissionCount > 0 || pylons > 0)) {
                StartCoroutine(Collapse());
                timeBeforeNextCollapse = (25f - (NullscapeInBB.Instance.CelestialintermissionCount * 2.5f)) * (1f + pylons * 0.2f);
            }

            if (pylons > 0) {
                Singleton<CoreGameManager>.Instance.GetHud(0).UpdateNotebookText(0, $"<color=#cc00ff>{pylons}/{NumberofPylons}</color>\n<color=blue><size=12>{Mathf.Round(Singleton<CoreGameManager>.Instance.YtpMultiplier * 100) / 100f}x YTPs</size></color>", false);

            }
            else {
                Singleton<CoreGameManager>.Instance.GetHud(0).UpdateNotebookText(0, $"{(NullscapeInBB.GreaterCurseCount(GreaterCurses.IforgotHowManyNotebooksIHad) >= 1 ? "??" : FoundNotebooks)}/{(NullscapeInBB.GreaterCurseCount(GreaterCurses.IforgotHowManyNotebooksIHad) >= 2 ? "??" : NotebookTotal)}\n<color=blue><size=12>{Mathf.Round(Singleton<CoreGameManager>.Instance.YtpMultiplier * 100) / 100f}x YTPs</size></color>", false);

            }

            inputCooldown -= Time.deltaTime;

            if (spoopmode) Singleton<MusicManager>.Instance.StopMidi();
            var plr = Singleton<CoreGameManager>.Instance.GetPlayer(0);
            if (NullscapeInBB.GreaterCurseCount(GreaterCurses.OmniscientBaldi) > 0)
            {

                foreach (NPC npc in ec.Npcs)
                {
                    if (npc.Character == Character.Baldi)
                    {
                        npc.GetComponent<Baldi>().Hear(plr.gameObject, plr.transform.position, 127, false);
                    }
                }
            }
            if (!ShieldGauge && shieldtimeleft >0) {
                ShieldGauge = Singleton<CoreGameManager>.Instance.GetHud(0).gaugeManager.ActivateNewGauge(NullscapeInBB.Am.Get<Sprite>("spr_brokenshield"),5f);

            }
            if (NullscapeInBB.CurseCount(Curses.Lap2) >= 1 && BonusactivitiesMax > 0 && !ShouldForceOpenExit) {
                var unpoweredActivities = 0;
                foreach (var activities in ec.activities)
                {
                    if (activities.InBonusMode && !activities.room.Powered && activities is not NoActivity) {
                        unpoweredActivities += 1;
                    }
                }
                if (BonusactivitiesMax - unpoweredActivities <= 0) {
                    ShouldForceOpenExit = true;
                    ec.ElevatorManager.SetAllElevators(ElevatorState.OpenForExit);
                }

            }
            if (ShieldGauge) {
                if (shieldtimeleft > 0) {
                    ShieldGauge.SetValue(MaxTime, shieldtimeleft);
                   
                    shieldtimeleft -= Time.deltaTime * (1 + 1.75f * NullscapeInBB.DelusionsCount(Delusions.MoreShieldButLessShield));
                } else {
                    shieldtimeleft = -1;
                    ShieldGauge.Deactivate();
                    ShieldGauge = null;
                }
            }

            

            if (AbilityTimeLeft <= 0) {
                AbilityEnabled = false;
            }
            if (AbilityEnabled) {
                if (NullscapeInBB.Instance.SelectedClass == Classes.TimeController)
                {
                    AbilityTimeLeft -= Time.deltaTime;
                    if (!isSlowed)
                    {
                        isSlowed = true;
                        ec.AddTimeScale(SlowMo);
                    }
                }
                if (NullscapeInBB.Instance.SelectedClass == Classes.Dasher)
                {
                    AbilityTimeLeft -= 1.25f;
                    AbilityEnabled = false;
                    var ee = Singleton<CoreGameManager>.Instance.GetPlayer(0);
                    var force = new Force(ee.transform.forward, 60,60, -15f);
                    ee.plm.Entity.AddForce(force);
                   
                    Singleton<CoreGameManager>.Instance.audMan.PlaySingle(Wind);
                    UsefulHelpers.delay(() =>
                    {
                        ee.plm.Entity.RemoveForce(force);

                    }, 0.5f);

                }
            } else {
                if (NullscapeInBB.Instance.SelectedClass == Classes.TimeController)
                {
                    if (isSlowed)
                    {
                        isSlowed = false;
                        ec.RemoveTimeScale(SlowMo);
                    }
                }
                if (NullscapeInBB.Instance.SelectedClass == Classes.Dasher)
                {
                    AbilityTimeLeft = Mathf.Clamp(AbilityTimeLeft >= 0.5f ? AbilityTimeLeft + Time.deltaTime * 1.5f : AbilityTimeLeft + Time.deltaTime * 0.25f, 0,3);
                }
                }

            if (AbilityGauge)
            {
                AbilityGauge.SetValue(AbilityGaugeMaxTime, AbilityTimeLeft);
            }
            if (Input.GetKeyDown(NullscapeInBB.Instance.KeyAbility.Value) && inputCooldown < 0) {
                inputCooldown = 0.15f;
                if (AbilityTimeLeft > 0 && NullscapeInBB.Instance.SelectedClass == Classes.TimeController) AbilityEnabled = !AbilityEnabled;
                if (AbilityTimeLeft >= 0.5f && NullscapeInBB.Instance.SelectedClass == Classes.Dasher) AbilityEnabled = !AbilityEnabled;
            }


            foreach (var item in StatusEffects.ToList())
            {
                if (item.IsDone) {
                    StatusEffects.Remove(item);
                    continue;
                } else {
                    item.UpdateGaugeTimer();
                }


            }

            base.VirtualUpdate();
        }

    }
}