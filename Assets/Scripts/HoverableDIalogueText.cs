
using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;

namespace Assets.Scripts
{
    public class HoverableDialogueText : MonoBehaviour,
        IPointerEnterHandler,
        IPointerExitHandler,
        IPointerMoveHandler
    {
        public bool allowHovers = true;
        private TextMeshProUGUI dialogueText;
        [SerializeField] RectTransform transformVals;
        [SerializeField] private TextMeshProUGUI popupText;

        private void Awake()
        {
            dialogueText = GetComponent<TextMeshProUGUI>();

            if (dialogueText == null)
            {
                dialogueText = GetComponentInChildren<TextMeshProUGUI>();
            }

            dialogueText.ForceMeshUpdate();
        }

        public void SetHoverEnabled(bool isEnabled)
        {
            allowHovers = isEnabled;
            if (!allowHovers && transformVals != null)
            {
                transformVals.gameObject.SetActive(false);
            }
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            CheckHoveredWord(eventData);
        }

        public void OnPointerMove(PointerEventData eventData)
        {
            CheckHoveredWord(eventData);
        }

        private void CheckHoveredWord(PointerEventData eventData)
        {
            if (!allowHovers)
            {
                transformVals.gameObject.SetActive(false);
                return;
            }
            Camera camera = eventData.enterEventCamera
                ?? dialogueText.canvas.worldCamera;

            int linkIndex = TMP_TextUtilities.FindIntersectingLink(
                dialogueText,
                eventData.position,
                camera
            );
            if (linkIndex != -1)
            {
                transformVals.gameObject.SetActive(true);
                TMP_LinkInfo link = dialogueText.textInfo.linkInfo[linkIndex];

                string word = link.GetLinkID();

                int start = link.linkTextfirstCharacterIndex;
                int length = link.linkTextLength;


                float bottomLeft = dialogueText.textInfo.characterInfo[start].bottomLeft.x;
                float bottomRight = dialogueText.textInfo.characterInfo[start+length-1].bottomRight.x;
                float top = Mathf.NegativeInfinity;
                for (int i= start; i < length+start; i++)
                {
                    top = Mathf.Max(top, dialogueText.textInfo.characterInfo[i].topLeft.y, dialogueText.textInfo.characterInfo[i].topRight.y);
                    
                }
                float xMidpoint = (bottomLeft + bottomRight) / 2;
                Vector3 dimension = new Vector3(xMidpoint, top, 0);
                Vector3 worldspace = dialogueText.transform.TransformPoint(dimension);

                transformVals.position = worldspace + dialogueText.transform.up * 0.15f - camera.transform.forward*0.4f;

                popupText.text = TranslationDIctionary.translations[word];
            }
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            transformVals.gameObject.SetActive(false);
        }
    }
}
