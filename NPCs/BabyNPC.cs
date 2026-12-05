using NilLib;
using NilLib.Creators;
using NilLib.extension;
using NullscapeinBB.Misc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using Random = UnityEngine.Random;

namespace NullscapeinBB.NPCs
{
    public class BabyNPC : NPC
    {
        public AudioManager AudMan;
        public GameObject[] Lines;
        public AnimatorBBP Anim;
        public override void Initialize()
        {
            base.Initialize();
            AudMan = ObjectCreation.CreateAudioManager(40, 200, true, gameObject);
            Anim = AnimatorBBP.Setup(spriteRenderer[0], NullscapeInBB.Am.Get<Sprite[]>(ModAssetNames.SprSheetBabyIdle), 12.5f);
            Anim.AddAnimationToStorage("Dash", NullscapeInBB.Am.Get<Sprite[]>(ModAssetNames.SprSheetBabyDash), 12.5f);
            Anim.AddAnimationToStorage("Locked", NullscapeInBB.Am.Get<Sprite[]>(ModAssetNames.SprSheetBabyLocked), 12.5f);
            Anim.AddAnimationToStorage("Trans", NullscapeInBB.Am.Get<Sprite[]>(ModAssetNames.SprSheetBabyTrans), 12.5f);
            Lines = new GameObject[Baby_Dash.AmountOfLine];
            for (int i = 0; i < Lines.Length; i++)
            {
                var renderer = ObjectCreation.MakeRenderer(UsefulHelpers.GetLayerFromEnum(UsefulHelpers.Layers.Billboard), true, "line");
                renderer.sprite = NullscapeInBB.Am.Get<Sprite>(ModAssetNames.tex_WhiteTex);
                renderer.transform.localScale = Vector3.one * 0.025f;
                renderer.color = new(1.5f, 0, 0, 0.5f);
                Lines[i] = renderer.gameObject;
            }
            behaviorStateMachine.ChangeState(new Baby_Cooldown(this));
        }
    }

    public class Baby_BaseState(BabyNPC npc) : NpcState(npc)
    {
        public readonly BabyNPC baby = npc;
    }

    public class Baby_Cooldown(BabyNPC npc) : Baby_BaseState(npc)
    {
        public float cooldown = 0.75f;

        public override void Enter()
        {
            cooldown += Random.Range(-0.2f, 0.2f);
        }
        public override void Update()
        {
            cooldown -= Time.deltaTime * npc.ec.NpcTimeScale;
            if (cooldown < 0) baby.behaviorStateMachine.ChangeState(new Baby_Dash(baby));
        }
    }

    public class Baby_Dash(BabyNPC npc) : Baby_BaseState(npc)
    {
        public Vector3 Direction = Vector3.left;
        public Vector3 NewPos;
        public Vector3 Oldpos;
        public bool Locked = false;
        public bool Dashed = false;
        public float totalTimeLeft = 1.5f;
        public List<GameObject> Line = new();
        public const int AmountOfLine = 45;
        public override void Enter()
        {
            base.Enter();
            baby.AudMan.PlaySingleViaAssetMan(NullscapeInBB.Am, ModAssetNames.SndBabyWarn);
            Direction = (Singleton<CoreGameManager>.Instance.GetPlayer(0).transform.position - baby.transform.position).normalized;
            NewPos = baby.transform.position + Direction * 45;
            Oldpos = baby.transform.position;
            baby.Anim.QueueAnimation("Locked", true, true);

            for (int i = 0; i < AmountOfLine; i++)
            {
                var renderer = baby.Lines[i].gameObject;
                renderer.SetActive(true);
                renderer.transform.position = Vector3.Lerp(Oldpos + Vector3.down * 2.5f, NewPos + Vector3.down * 2.5f, (float)i / AmountOfLine);
            }

            Debug.Log("Dashing");

        }
        public override void Update()
        {
            totalTimeLeft -= Time.deltaTime * npc.ec.NpcTimeScale;
            if (totalTimeLeft < 0.75f)
            {
                if (!Dashed)
                {
                    Dashed = true;
                    baby.Anim.QueueAnimation("Trans", true, true);
                    baby.Anim.QueueAnimation("Dash");
                    baby.AudMan.PlaySingleViaAssetMan(NullscapeInBB.Am, ModAssetNames.SndBabyDash);
                }
                baby.transform.position = Vector3.Lerp(Oldpos, NewPos, (0.75f - totalTimeLeft) / 0.75f);
            }
            if (totalTimeLeft < -0.1f)
            {
                baby.behaviorStateMachine.ChangeState(new Baby_Cooldown(baby));

            }
            base.Update();
        }

        public override void Exit()
        {
            base.Exit();
            for (int i = 0; i < AmountOfLine; i++)
            {
                var renderer = baby.Lines[i].gameObject;
                renderer.SetActive(false);
            }
            Line.Clear();
            baby.Anim.QueueAnimation("Trans", true, true);
            baby.Anim.QueueAnimation(AnimatorBBP.DefaultAnimation);
        }
        public override void OnStateTriggerEnter(Entity otherEntity, Collider other, bool validCollision)
        {
            if (otherEntity.GetComponent<PlayerManager>())
            {
                UsefulHelpers.KillPlayer(baby, [new() {
                selection = NullscapeInBB.Am.Get<SoundObject>("snd_NilKill"),
                weight = 99
            }]);
            }
        }
    }
}
