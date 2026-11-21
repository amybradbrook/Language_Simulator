using System.Collections.Generic;
using UnityEngine;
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
    public static Dialogue StarterText = new()
    {
        Text = "¡Hola! ¿En qué puedo ayudarte hoy?",
        Choices = new List<Choice>
                {
                    new() {ChoiceText="¡Hola! ¿Me das un café?"},
                    new() {ChoiceText="¡Hola! ¿Me das un té?"},
                    new() {ChoiceText="¡Hola! Me gustaría comer algo."}
                }
    };

    public static Dialogue UserWantsCoffee = new()
    {
        Text = "¡Claro que sí! ¿Cuál le gustaría?",
        Choices = new List<Choice>
        {
            new() {ChoiceText="Tomaré un café con leche"},
            new() {ChoiceText="Tomaré un café solo"},
            new() {ChoiceText="Tomaré un café americano"},
            new() {ChoiceText="Tomaré un café cortado"},
            new() {ChoiceText="Tomaré un café descafeinado"},
        }
    };

    public static Dialogue DrinkTemperature = new()
    {
        Text = "¿Caliente o frío?",
        Choices = new List<Choice>
        {
            new() {ChoiceText="Caliente, por favor"},
            new() {ChoiceText="Frío, por favor"},
        }
    };

    public static Dialogue Size = new()
    {
        Text = "¿Qué talla?",
        Choices = new List<Choice>
        {
            new() {ChoiceText="Pequeña"},
            new() {ChoiceText="Medio"},
            new() {ChoiceText="Grande"},
        }
    };

    public static Dialogue Food = new()
    {
        Text = "¿Te gustaría un napolitana de chocolate, un cruasán o una Magdalena?",
        Choices = new List<Choice>
        {
            new() {ChoiceText="Napolitana de chocolate, por favor"},
            new() {ChoiceText="Cruasán, por favor."},
            new() {ChoiceText="Magdalena, por favor."}
        }
    };

    public static Dialogue DrinkOptions = new()
    {
        Text = "¿Te gustaría un café o té",
        Choices = new List<Choice>
        {
            new() {ChoiceText="¿Me das un café?"},
            new() {ChoiceText="¿Me das un té?"},
        }
    };

    public static Dialogue Payment = new()
    {
        Text = "¿Cómo va a pagar?",
        Choices = new List<Choice>
        {
            new() {ChoiceText="Con tarjeta"},
            new() {ChoiceText="En efectivo"},
        }
    };

    public static Dialogue Bye = new()
    {
        Text = "¡Gracias! ¡Buenos días!",
    };


    public static Dictionary<string, Dialogue> choices = new()
    {
        [""] = StarterText,
        
        ["¡Hola! ¿Me das un café?"] = UserWantsCoffee,
        ["¡Hola! ¿Me das un té?"] = DrinkTemperature,
        ["¡Hola! Me gustaría comer algo."] = Food,

        ["Tomaré un café con leche"] = DrinkTemperature,
        ["Tomaré un café solo"] = DrinkTemperature,
        ["Tomaré un café americano"] = DrinkTemperature,
        ["Tomaré un café cortado"] = DrinkTemperature,
        ["Tomaré un café descafeinado"] = DrinkTemperature,

        ["Caliente, por favor"] = Size,
        ["Frío, por favor."] = Size,

        ["Drink,NoFood"] = Food,
        ["Food,NoDrink"] = DrinkOptions,

        ["Both"] = Payment,

        ["Con tarjeta"] = Bye,
        ["En efectivo"] = Bye

    };
}
