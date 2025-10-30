using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class SelectionMemory
{
    // Holds appliance tag -> user-chosen routine name
    public static Dictionary<string, string> ChosenOptions = new Dictionary<string, string>();

    public static void SaveChoice(string tag, string choice)
    {
        ChosenOptions[tag] = choice; // Will overwrite if tag already exists
    }

    public static string GetChoice(string tag)
    {
        return ChosenOptions.ContainsKey(tag) ? ChosenOptions[tag] : "No routine chosen";
    }
}
