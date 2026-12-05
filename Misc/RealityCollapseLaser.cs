using MTM101BaldAPI;
using NilLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace NullscapeinBB.Misc
{
    internal class RealityCollapseLaser : MonoBehaviour
    {
        bool d = false;
        void Update() {
            var distance = (transform.position - Singleton<CoreGameManager>.Instance.GetPlayer(0).transform.position);
            distance.y = 0;
            if (distance.magnitude <= 5 && !d)
            {
                d = true;
                UsefulHelpers.KillPlayer(EnumExtensions.GetFromExtendedName<Character>("???"), [
                    new() {
                        weight = 99,
                        selection = NullscapeInBB.Am.Get<SoundObject>(ModAssetNames.Celestial.AudCelestialTP)
                    }
                ]);
            }
        }

    }
}
