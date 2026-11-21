using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;
using System.Text.RegularExpressions;


namespace TMPro.Examples
{

    public class DialogueRender : MonoBehaviour
    {
        [SerializeField] private Button option1;
        [SerializeField] private Button option2;
        [SerializeField] private Button option3;
        [SerializeField] private Button option4;
        [SerializeField] private Button option5;
        [SerializeField] private TextMeshProUGUI text;

        private bool ChoseDrink;
        private bool ChoseFood;

        private Button[] options;

        private void Awake()
        {
            option1.onClick.AddListener(() => OnChoiceSelected(0));
            option2.onClick.AddListener(() => OnChoiceSelected(1));
            option3.onClick.AddListener(() => OnChoiceSelected(2));
            option4.onClick.AddListener(() => OnChoiceSelected(3));
            option5.onClick.AddListener(() => OnChoiceSelected(4));

            options = new[]
            {
                option1, option2, option3, option4, option5
            };
            ChoseDrink = false;
            ChoseFood = false;
        }

        public void Start()
        {
            InitialRender();
        }

        public void InitialRender()
        {


            RenderChoice("");

        }

        private Dialogue GetDialogue(string key)
        {
            Debug.Log("Looking for: [" + key + "]");

            if (DialogueOptions.choices.TryGetValue(key, out Dialogue option))
            {
                Debug.Log("Found!");
                return option;
            }

            Debug.LogError("Dictionary does not contain key: [" + key + "]");

            foreach (string k in DialogueOptions.choices.Keys)
            {
                Debug.Log("Available key: [" + k + "]");
            }

            return null;
        }
        private void SetChoice(string text, int button)
        {
            Button buttonToEdit = options[button];
            TMP_Text tmp = buttonToEdit.GetComponentInChildren<TMP_Text>();

            tmp.SetText(text);
            tmp.ForceMeshUpdate();
            buttonToEdit.gameObject.SetActive(true);

            //Get height
            float height = tmp.GetPreferredValues(tmp.text, 800, Mathf.Infinity).y;
            //transform option to fit the desired height
            RectTransform buttonRect = buttonToEdit.GetComponent<RectTransform>();
            buttonRect.sizeDelta = new Vector2(800, height + 20);

        }

        private void SetInvisible(int i)
        {
            Button buttonToEdit = options[i];
            buttonToEdit.gameObject.SetActive(false);
        }

        private void OnChoiceSelected(int index)
        {
            Debug.Log("Clicked button " + index);
            Button selectedButton = options[index];
            string selectedText = selectedButton.GetComponentInChildren<TMP_Text>().text;
            selectedText = Regex.Replace(selectedText, "<.*?>", "");
            Debug.Log(selectedText);
            if (selectedText.Equals("Pequeña") ||
                    selectedText.Equals("Medio") ||
                    selectedText.Equals("Grande"))
            {
                //drink chosen. Check if food has been chosen
                ChoseDrink = true;
                if (ChoseFood)
                {
                    Debug.Log("Done");
                    RenderChoice("Both");
                    //go to end text
                } else
                {
                    Debug.Log("Drink,NoFood");
                    RenderChoice("Drink,NoFood");
                    //go to food text
                }
            } else if (selectedText.Equals("Napolitana de chocolate, por favor") ||
                selectedText.Equals("Cruasán, por favor") ||
                selectedText.Equals("Magdalena, por favor"))
            {
                ChoseFood = true;
                if (ChoseDrink)
                {
                    Debug.Log("both");
                    RenderChoice("Both");
                } else
                {
                    Debug.Log("food, no drink");
                    RenderChoice("Food,NoDrink");
                }
            } else if (selectedText.Equals("¡Gracias! ¡Buenos días!"))
            {
                TriggerWin();
            } else
            {
                RenderChoice(selectedText);
            }
        }

        private void RenderChoice(string key)
        {
            Debug.Log("Made it to render");
            Dialogue dialogue = GetDialogue(key);
            Debug.Log("Rendered " + dialogue.Text);
            text.SetText(dialogue.Text);
            int i;
            for (i = 0; i < dialogue.Choices.Count; i++)
            {
                SetChoice(dialogue.Choices[i].ChoiceText, i);
            }
            while (i < 5)
            {
                SetInvisible(i);
                i++;
            }
        }

        private void TriggerWin()
        {

        }


    }
}
