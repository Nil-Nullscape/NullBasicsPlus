using JetBrains.Annotations;
using MTM101BaldAPI.UI;
using NilLib.Creators;
using NilLib.extension;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

namespace NullscapeinBB.Misc
{
    public class CelestialDialog {
        public string TextKey;
        public float Duration;

        public static implicit operator CelestialDialog(string str) => new() { Duration = 5, TextKey = str };
    }
    class CelestialTextImageDelete:MonoBehaviour {
        float time = 0.5f;
        void Update() {
            transform.SetAsFirstSibling();
            time -= Time.deltaTime;
            if (time < 0) Destroy(gameObject);
        }
    }
    
    internal class CelestialIntermission : MonoBehaviour
    {
        public Queue<CelestialDialog> Dialogues;
        public float TimeLeft = 1.5f;
        public CelestialDialog CurrentDialog;
        public AudioManager AudMan;
        public AudioManager AudMan2;
        public Canvas CelestialCanv;
        TextMeshProUGUI TMPText;


        private readonly float Amount = 1.5f;

        private readonly float Speed = 20f;
        public float timeleftBeforeSquareSpawn = 0.05f;
        public Color texcol = new Color(0.9568628f, 86f / 255f, 0.5490196f);
        public SoundObject[] CelestialSND;
        static public void CreateCelestialIntermissionHelper(GameObject Celestial, params CelestialDialog[] Dialogue) {
            var c = Celestial.AddComponent<CelestialIntermission>();
            c.Dialogues = new();
            foreach (var item in Dialogue)
            {
                c.Dialogues.Enqueue(item);
            }
        }


        void Start() {

            AudMan = ObjectCreation.CreateAudioManager(1, 1, false);
            AudMan2 = ObjectCreation.CreateAudioManager(40, 150, true);
            AudMan2.transform.SetParent(transform);
            AudMan2.transform.localPosition = Vector3.zero;

            CelestialCanv = UIHelpers.CreateBlankUIScreen("canv",true);
            CelestialSND = [
                NullscapeInBB.Am.Get<SoundObject>("Celestial_Talk_1"),
                NullscapeInBB.Am.Get<SoundObject>("Celestial_Talk_2"),
                NullscapeInBB.Am.Get<SoundObject>("Celestial_Talk_3"),
                NullscapeInBB.Am.Get<SoundObject>("Celestial_Talk_4")
            ];

            AudMan2.QueueaudioViaAssetManExt(NullscapeInBB.Am, ModAssetNames.Celestial.AudCelestialRadius,true,true,true);
        }
        
        void TextUpdate() {
            if (TMPText == null)
                return;

            if (string.IsNullOrEmpty(((TMP_Text)TMPText).text))
            {
                TMPText.ClearMesh();
                return;
            }
            TMPText.ForceMeshUpdate(false, false);

            TMP_TextInfo textInfo = TMPText.textInfo;
            for (int i = 0; i < textInfo.characterCount; i++)
            {
                if (textInfo.characterInfo[i].isVisible)
                {
                    int materialIndex = textInfo.characterInfo[i].materialReferenceIndex;
                    int vertexIndex = textInfo.characterInfo[i].vertexIndex;

                    Vector3[] vertices = textInfo.meshInfo[materialIndex].vertices;
                    Vector3 val = (vertices[vertexIndex] + vertices[vertexIndex + 2]) / 2f;
                    Vector2 val2 = new Vector2(Mathf.PerlinNoise(Time.time * Speed, i) - 0.5f, 0f) * Amount;

                    val2.y = Mathf.Sin(Time.time) - 0.5f;
                    float num = (Mathf.PerlinNoise(Time.time - 0.5f, (float)(i + 100)) - 0.5f) * 45f;
                    Quaternion val3 = Quaternion.Euler(0f, 0f, num);
                    for (int j = 0; j < 4; j++)
                    {
                        Vector3 val4 = vertices[vertexIndex + j];
                        Vector3 val5 = val3 * (val4 - val) + val;
                        vertices[vertexIndex + j] = val5 + (Vector3)val2 ;
                    }
                }
            }
            for (int k = 0; k < textInfo.materialCount; k++)
            {
                if (textInfo.meshInfo[k].mesh != null)
                {
                    TMPText.UpdateVertexData((TMP_VertexDataUpdateFlags)1);
                }
            }
        }

        void Update() {
            
            TimeLeft -= Time.deltaTime;
            if (TimeLeft < 0 && Dialogues.Count > 0) {
                CurrentDialog = Dialogues.Dequeue();
                TimeLeft = CurrentDialog.Duration;
                StartCoroutine(ShowText(CurrentDialog.TextKey, CurrentDialog.Duration));

            } else if (TimeLeft < 0 && Dialogues.Count <= 0) {
                AudMan.PlaySingleViaAssetMan(NullscapeInBB.Am, ModAssetNames.Celestial.AudCelestialTP);
                Destroy(gameObject);
            }
            timeleftBeforeSquareSpawn -= Time.deltaTime;
            if (TMPText && timeleftBeforeSquareSpawn < 0) {
                var e = new GameObject();
                e.transform.SetParent(CelestialCanv.transform);
                var img = e.AddComponent<RawImage>();
                img.color = new Color(0, 0, 0, Random.Range(0.1f, 0.9f));
                e.transform.position = TMPText.transform.position + new Vector3(Random.Range(-500f, 500f), Random.Range(-75f, 75f),0);
                e.GetComponent<RectTransform>().sizeDelta = new(64, 64);
                e.transform.localScale = new(Random.Range(0.05f, 1.25f), Random.Range(0.05f, 1.25f), 1);
                e.AddComponent<CelestialTextImageDelete>();
            }


            TextUpdate();
        }

        private IEnumerator ShowText(string text, float duration) {
            AudMan.PlaySingleViaAssetMan(NullscapeInBB.Am, ModAssetNames.Celestial.AudCelestialTextOn);
            TMPText = UIHelpers.CreateText<TextMeshProUGUI>(BaldiFonts.ComicSans18, Singleton<LocalizationManager>.Instance.GetLocalizedText(text), CelestialCanv.transform,Vector3.zero);
            TMPText.font = NullscapeInBB.Am.Get<TMP_FontAsset>("celestial");
            TMPText.transform.localPosition = Vector3.zero;
            TMPText.rectTransform.anchorMax = new(0.5f, 0.35f);
            TMPText.rectTransform.anchorMin = new(0.5f, 0.35f);
            TMPText.rectTransform.sizeDelta = new(450, 100);
            TMPText.color = texcol;
            TMPText.horizontalAlignment = HorizontalAlignmentOptions.Center;
            TMPText.transform.localScale = new(80, 1,1);
            TMPText.fontSize = 40;
            yield return new WaitForSeconds(0.25f);

            TMPText.transform.localScale = new(1, 1,1);

            AudMan.PlaySingle(CelestialSND[Random.Range(0, CelestialSND.Length)]);
            yield return new WaitForSeconds(duration - 0.3f);

            AudMan.PlaySingleViaAssetMan(NullscapeInBB.Am, ModAssetNames.Celestial.AudCelestialTextOff);
            Destroy(TMPText.gameObject);
            TMPText = null; 
        }



    }
}
