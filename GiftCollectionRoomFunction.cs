using JetBrains.Annotations;
using MidiPlayerTK;
using NilLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace NullscapeinBB
{
    
    class SpecialGift : MonoBehaviour 
    {
        public GiftCollectionPylon RF;
        public SoundObject sndcollect;
        public Sprite[] sheet;
        public SpriteRenderer renderer;
        public int Ytp = 0;
        public bool canAnimate = false;
        public float timeanim = 0f; 

        public void Init() {
            renderer.sprite = sheet[0];
            canAnimate = true;
            timeanim = UnityEngine.Random.Range(-500f, 500f);
            transform.position += Vector3.up * 1.5f;
            GetComponent<BoxCollider>().size = Vector3.one * (6.5f + NullscapeInBB.UpgradesCount(Upgrades.BiggerGiftHitbox) * 0.8f) + Vector3.up * 100;
        }

        void Update() {
            if (canAnimate) {
                timeanim += Time.deltaTime * 15.5f;
                renderer.sprite = sheet[Mathf.FloorToInt(Mathf.Repeat(timeanim,sheet.Length))];
            }
        }

        void OnTriggerEnter(Collider other) {
            if (other.GetComponent<PlayerManager>()) {
                Singleton<CoreGameManager>.Instance.audMan.PlaySingle(sndcollect);
                RF.GiftsToCollect.Remove(this);
                RF.UpdateState();
                Destroy(gameObject);
            }
        }


    }


    class GiftCollectionPylon : RoomFunction
    {
        public Sprite[] sprGiftSheet;
        public SoundObject sndCollectNormal;
        public GameObject ThisUhPinkThingie;
        public Door DoorPre;
        public GameObject giftPre;

        public List<SpecialGift> GiftsToCollect;
        public void SpawnGifts(bool golden) {
            GiftsToCollect = new();
            foreach (var item in room.objectObject.GetComponentsInChildren<ActivityGiftPlacementHint>(true))
            {
                var dupe = Instantiate(giftPre);
                dupe.transform.SetParent(room.objectObject.transform);
                dupe.transform.localPosition = item.transform.localPosition;
                dupe.transform.localPosition += Vector3.up * 1.5f;
                
                dupe.GetComponent<SpecialGift>().sheet = sprGiftSheet;
               dupe.GetComponent<SpecialGift>().sndcollect = sndCollectNormal;
               
                
                dupe.GetComponent<SpecialGift>().RF = this;
                GiftsToCollect.Add(dupe.GetComponent<SpecialGift>());

            }
            foreach (var item in GiftsToCollect)
            {
                item.Init();
            }
             
        }
        public void Open() {
            foreach (var item in Room.doors)
            {
                var mdoor = item.GetComponent<MysteryDoor>();
                mdoor.HideDoor(false);
                item.Unlock();
            }
            ThisUhPinkThingie = GameObject.CreatePrimitive(PrimitiveType.Cube);
            ThisUhPinkThingie.transform.localScale = Vector3.one + (Vector3.up * 5000);
            ThisUhPinkThingie.transform.position = Room.ec.RealRoomMid(room) + (Vector3.up * 2500) + (Vector3.up * 10) ;
            Destroy(ThisUhPinkThingie.GetComponent<Collider>());
            ThisUhPinkThingie.GetComponent<MeshRenderer>().material.shader = Shader.Find("Unlit/Color");
            ThisUhPinkThingie.GetComponent<MeshRenderer>().material.color = UsefulHelpers.GetColorFromRgb(225, 0, 255);
        }
        public override void Build(LevelBuilder builder, System.Random rng)
        {
            

            base.Build(builder, rng);
            Room.doorPre = DoorPre;

            
        }
        void UpdateDoors() {
            foreach (var item in Room.doors)
            {
                var mdoor = item.GetComponent<MysteryDoor>();
                MaterialModifier.SetBase(mdoor.Cover, item.bTile.room.wallTex);
                mdoor.HideDoor(true);
            }
        }
        public override void OnGenerationFinished()
        {
         
            base.OnGenerationFinished();
            UpdateDoors();
            SpawnGifts(false);
        }
            
        
        public void CleanGifts() {
            foreach (var item in GiftsToCollect)
            {
                Destroy(item.gameObject);

            }
            GiftsToCollect.Clear();
        }
        public void UpdateState() {
            if (GiftsToCollect.Count <= 0) {
                if (Singleton<BaseGameManager>.Instance is MainInfiniteGameManager M) {
                    M.FinishedPylon();
                    if (ThisUhPinkThingie) {
                        Destroy(ThisUhPinkThingie);
                        ThisUhPinkThingie = null;
                    }
                }
                CleanGifts();
            }
        }
        
        
    }
}
