using UnityEngine;
using UnityEngine.UI;
using System.Text.RegularExpressions;
using Assets.Scripts;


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
        [SerializeField] private Image background;

        private bool ChoseDrink;
        private bool ChoseFood;

        private bool displayHovers;
        private HoverableDialogueText[] hoverableTexts;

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

            hoverableTexts = GetComponentsInChildren<HoverableDialogueText>(true);
        }

        public void Start()
        {
            InitialRender();
        }

        public void InitialRender()
        {
            background.color = new Color(255, 255,255);
            ChoseDrink = false;
            ChoseFood = false;
            RenderChoice("Start");
            SetDisplayHovers(false);

        }

        private void SetDisplayHovers(bool enabled)
        {
            displayHovers = enabled;
            foreach (HoverableDialogueText hoverable in hoverableTexts)
            {
                hoverable.SetHoverEnabled(displayHovers);
            }
        }

        private Dialogue GetDialogue(string key)
        {
            return DialogueOptions.choices[key];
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
            Button selectedButton = options[index];
            string selectedText = selectedButton.GetComponentInChildren<TMP_Text>().text;
            selectedText = Regex.Replace(selectedText, "<.*?>", "");
            if (selectedText.Equals("Easy") || selectedText.Equals("Hard"))
            {
                if (selectedText.Equals("Easy"))
                {
                    SetDisplayHovers(true);
                } else
                {
                    SetDisplayHovers(false);
                }
                RenderChoice("");
            }
            else if (selectedText.Equals("Pequeña") ||
                    selectedText.Equals("Medio") ||
                    selectedText.Equals("Grande"))
            {
                //drink chosen. Check if food has been chosen
                ChoseDrink = true;
                if (ChoseFood)
                {
                    RenderChoice("Both");
                    //go to end text
                }
                else
                {
                    RenderChoice("Drink,NoFood");
                    //go to food text
                }
            }
            else if (selectedText.Equals("Napolitana de chocolate, por favor") ||
                selectedText.Equals("Cruasán, por favor") ||
                selectedText.Equals("Magdalena, por favor"))
            {
                ChoseFood = true;
                if (ChoseDrink)
                {
                    RenderChoice("Both");
                }
                else
                {
                    RenderChoice("Food,NoDrink");
                }
            }
            else if (selectedText.Equals("Con tarjeta") || selectedText.Equals("En efectivo"))
            {
                TriggerWin();
            }
            else if (selectedText.Equals("Play again"))
            {
                ResetGame();
            }
            else
            {
                RenderChoice(selectedText);
            }
        }

        private void RenderChoice(string key)
        {
            Dialogue dialogue = GetDialogue(key);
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
            text.SetText("Congratulations! You've successfully ordered a drink and food in Spanish. Want to try again?");
            background.color = Color.lightGreen;
            SetChoice("Play again", 0);
            for (int i =1; i<5; i++)
            {
                SetInvisible(i);
            }
        }

        private void ResetGame()
        {
            InitialRender();

        }


    }
}
