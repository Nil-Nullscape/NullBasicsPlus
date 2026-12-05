using MTM101BaldAPI;
using NilLib;
using NilLib.Creators;
using NilLib.extension;
using NullscapeinBB.Intermissions;
using NullscapeinBB.Misc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;
using Object = UnityEngine.Object;

namespace NullscapeinBB
{
 
    public static class BlossomIntermission
    {
        public static void OnCollectIntermission(GameObject[] pickups, Pickup currpck, int plr, UpgradeItem ei)
        {
            Singleton<CoreGameManager>.Instance.GetHud(plr).PointsAnimator.ShowDisplay(false);

            PatchesJohn.IsSavingPossible = false;
            var upg = NullscapeInBB.Instance.AllUpgrades[ei.curse];
            NullscapeInBB.Instance.UpgradesBought.Add(upg);
            if (upg.OnUpgradeBought != null) upg.OnUpgradeBought();

            foreach (var item in pickups)
            {
                Object.Destroy(item);
            }
            NullscapeInBB.delay(() => { Extras.NextIntermission(); }, 0.5f);
        }

        public static void CreatePickupsUpgrade(ItemObject i1)
        {
            GameObject PickupPrefab = Resources.FindObjectsOfTypeAll<GameObject>().First(x => x.name == "Pickup" && x.GetInstanceID() > 0);
            var PickUp1 = Object.Instantiate(PickupPrefab, new Vector3(35, -0f, -40), Quaternion.identity);
            PickUp1.GetComponent<Pickup>().showDescription = true;
            PickUp1.GetComponent<Pickup>().AssignItem(i1);
            


            UpgradeItem enemItem1 = (UpgradeItem)i1.item;
            i1.descKey = $"{Singleton<LocalizationManager>.Instance.GetLocalizedText($"desc_{Enum.GetName(typeof(Upgrades), i1.item.ConvertType<UpgradeItem>().curse)}")}";
            PickUp1.transform.parent = Singleton<BaseGameManager>.Instance.Ec.transform;
            PickUp1.transform.localPosition = new Vector3(335, 5, 60);

            PickUp1.GetComponent<Pickup>().free = true;
            PickUp1.GetComponent<Pickup>().price = 0;

            
            var renderer = ObjectCreation.MakeRenderer(UsefulHelpers.GetLayerFromEnum(UsefulHelpers.Layers.Overlay), Singleton<BaseGameManager>.Instance.Ec.transform, true, "IntermissionRenderer_Enemies");
            renderer.sprite = NullscapeInBB.Am.Get<Sprite>("spr_intbloom");
            renderer.material.SetTexture("_LightMap", NullscapeInBB.Am.Get<Sprite>(ModAssetNames.tex_WhiteTex).texture);

            renderer.transform.localPosition = new Vector3(335, 12.5f, 60);
            renderer.gameObject.AddComponent<IntermissionMovementStuff>();
           




            // Add a small 3D text label above the middle pedestal indicating the intermission type



            // I do not even know what the fucking point of pckup is, I DONT EVEN USE IT :sob:
            PickUp1.GetComponent<Pickup>().OnItemCollected += (pckup, plr) =>
            {
                OnCollectIntermission(new GameObject[] { PickUp1, renderer.gameObject }, pckup, plr, enemItem1);
            };

            ;
        }

    }
    
}
