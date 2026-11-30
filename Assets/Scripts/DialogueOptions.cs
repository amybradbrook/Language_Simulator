using System.Collections.Generic;
public class Dialogue
{
    public string Text { get; set; }
    public List<Choice> Choices { get; set; } = new List<Choice>();
}

public class Choice
{
    public string ChoiceText { get; set; }
}
public class DialogueOptions
{
    public static Dialogue Start = new()
    {
        Text = "Welcome to Language Simulator! In this game, you will get a chance to practice ordering food in Spanish. Select a difficulty to get started. Easy allows you to see translations of the dialogue, whereas Hard removes these options.",
        Choices = new List<Choice>()
        {
            new() {ChoiceText="Easy"},
            new() {ChoiceText="Hard"}
        }
    };
    public static Dialogue Initial = new()
    {
        Text = " <link=\"hola\">¡Hola!</link> Welcome to our café! Let me know when you're ready to order. In the meantime, feel free to explore! Hover over any object to discover its Spanish translation, or click on the menu to see what we have to offer. Hovering over the menu text will show you the English translations.",
        Choices = new List<Choice>{
            new() { ChoiceText = "<link=\"estoy\">Estoy</link> <link=\"listo\">listo</link> <link=\"para pedir\">para pedir</link>" }
        }
    };
    public static Dialogue StarterText = new()
    {
        Text = "<link=\"hola\">¡Hola!</link> <link=\"en qué\">¿En qué</link> <link=\"puedo\">puedo</link> <link=\"ayudarte\">ayudarte</link> <link=\"hoy\">hoy?</link>",
        Choices = new List<Choice>
                {
                    new() {ChoiceText="<link=\"hola\">¡Hola!</link> <link=\"me das\">¿Me das</link> un <link=\"cafe\">café?</link>"},
                    new() {ChoiceText="<link=\"hola\">¡Hola!</link> <link=\"me das\">¿Me das</link> un <link=\"te\">té?</link>"},
                    new() {ChoiceText="<link=\"hola\">¡Hola!</link> <link=\"me gustaria\">Me gustaría</link> <link=\"comer\">comer</link> <link=\"algo\">algo</link>"}
                }
    };

    public static Dialogue UserWantsCoffee = new()
    {
        Text = "<link=\"claro que sí\">¡Claro que sí!</link> <link=\"cual\">¿Cuál</link> le <link=\"gustaria\">gustaría?</link>",
        Choices = new List<Choice>
        {
            new() {ChoiceText="<link=\"tomare\">Tomaré</link> un <link=\"cafe\">café</link> <link=\"con\">con</link> <link=\"leche\">leche</link>"},
            new() {ChoiceText="<link=\"tomare\">Tomaré</link> un <link=\"cafe solo\">café solo</link>"},
            new() {ChoiceText="<link=\"tomare\">Tomaré</link> un <link=\"cafe americano\">café americano</link>"},
            new() {ChoiceText="<link=\"tomare\">Tomaré</link> un <link=\"cafe cortado\">café cortado</link>"},
            new() {ChoiceText="<link=\"tomare\">Tomaré</link> un <link=\"cafe\">café</link> <link=\"descafeinado\">descafeinado</link>"},
        }
    };

    public static Dialogue DrinkTemperature = new()
    {
        Text = "<link=\"caliente\">¿Caliente</link> o <link=\"frio\">frío?</link>",
        Choices = new List<Choice>
        {
            new() {ChoiceText="<link=\"caliente\">Caliente</link>, <link=\"por favor\">por favor</link>"},
            new() {ChoiceText="<link=\"frio\">Frío</link>, <link=\"por favor\">por favor</link>"},
        }
    };

    public static Dialogue Size = new()
    {
        Text = "¿<link=\"que\">Qué</link> <link=\"talla\">talla?</link>",
        Choices = new List<Choice>
        {
            new() {ChoiceText="<link=\"pequena\">Pequeña</link>"},
            new() {ChoiceText="<link=\"medio\">Medio</link>"},
            new() {ChoiceText="<link=\"grande\">Grande</link>"},
        }
    };

    public static Dialogue Food = new()
    {
        Text = "<link=\"te gustaria\">¿Te gustaría</link> un <link=\"napolitana de chocolate\">napolitana de chocolate</link>, un <link=\"cruasan\">cruasán</link> o una <link=\"magdalena\">Magdalena?</link>",
        Choices = new List<Choice>
        {
            new() {ChoiceText="<link=\"napolitana de chocolate\">Napolitana de chocolate</link>, <link=\"por favor\">por favor</link>"},
            new() {ChoiceText="<link=\"cruasan\">Cruasán</link>, <link=\"por favor\">por favor</link>"},
            new() {ChoiceText="<link=\"magdalena\">Magdalena</link>, <link=\"por favor\">por favor</link>"}
        }
    };

    public static Dialogue DrinkOptions = new()
    {
        Text = "<link=\"te gustaria\">¿Te gustaría</link> un <link=\"cafe\">café</link> o <link=\"te\">té</link>",
        Choices = new List<Choice>
        {
            new() {ChoiceText="<link=\"me das\">¿Me das</link> un <link=\"cafe\">café?</link>"},
            new() {ChoiceText="<link=\"me das\">¿Me das</link> un <link=\"te\">té?</link>"},
        }
    };

    public static Dialogue Payment = new()
    {
        Text = "¿<link=\"como\">Cómo</link> <link=\"va a\">va a</link> <link=\"pagar\">pagar?</link>",
        Choices = new List<Choice>
        {
            new() {ChoiceText="<link=\"con\">Con</link> <link=\"tarjeta\">tarjeta</link>"},
            new() {ChoiceText="<link=\"en efectivo\">En efectivo</link>"},
        }
    };

    public static Dialogue Bye = new()
    {
        Text = "<link=\"gracias\">¡Gracias!</link> <link=\"buenos dias\">¡Buenos días!</link>",
    };


    public static Dictionary<string, Dialogue> choices = new()
    {
        ["Start"] = Start,
        [""] = Initial,

        ["Estoy listo para pedir"] = StarterText,
        
        ["¡Hola! ¿Me das un café?"] = UserWantsCoffee,
        ["¡Hola! ¿Me das un té?"] = DrinkTemperature,
        ["¡Hola! Me gustaría comer algo"] = Food,

        ["Tomaré un café con leche"] = DrinkTemperature,
        ["Tomaré un café solo"] = DrinkTemperature,
        ["Tomaré un café americano"] = DrinkTemperature,
        ["Tomaré un café cortado"] = DrinkTemperature,
        ["Tomaré un café descafeinado"] = DrinkTemperature,

        ["Caliente, por favor"] = Size,
        ["Frío, por favor"] = Size,

        ["Drink,NoFood"] = Food,
        ["Food,NoDrink"] = DrinkOptions,

        ["¿Me das un café?"] = UserWantsCoffee,
        ["¿Me das un té?"] = DrinkTemperature,

        ["Both"] = Payment,

        ["Con tarjeta"] = Bye,
        ["En efectivo"] = Bye

    };
}
