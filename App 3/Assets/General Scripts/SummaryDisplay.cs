using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class SummaryDisplay : MonoBehaviour
{
    public TextMeshProUGUI evText;
    public TextMeshProUGUI washText;
    public TextMeshProUGUI acText;
    public TextMeshProUGUI dishText;
    string evLabel, washLabel, acLabel, dishLabel;
    void Start()
    {
        switch (LanguageSwap.Current)
        {
            case "PT":
                evLabel = "Carregador do VE";
                washLabel = "Máquina de lavar roupa";
                acLabel = "Ar condicionado";
                dishLabel = "Máquina de lavar loiça";
                break;

            case "ES":
                evLabel = "Cargador del VE";
                washLabel = "Lavadora";
                acLabel = "Aire acondicionado";
                dishLabel = "Lavavajillas";
                break;

            case "DE":
                evLabel = "EV-Ladegerät";
                washLabel = "Waschmaschine";
                acLabel = "Klimaanlage";
                dishLabel = "Geschirrspüler";
                break;

            case "SK":
                evLabel = "Nabíjačka EV";
                washLabel = "Práčka";
                acLabel = "Klimatizácia";
                dishLabel = "Umývačka riadu";
                break;

            default:
                evLabel = "EV Charger";
                washLabel = "Washing Machine";
                acLabel = "Air Conditioner";
                dishLabel = "Dishwasher";
                break;
        }

        evText.text = $"{evLabel}:\n{SelectionMemory.GetChoice("infoev")}";
        washText.text = $"{washLabel}:\n{SelectionMemory.GetChoice("infowash")}";
        acText.text = $"{acLabel}:\n{SelectionMemory.GetChoice("infoac")}";
        dishText.text = $"{dishLabel}:\n{SelectionMemory.GetChoice("infodish")}";
    }
}
