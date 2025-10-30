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

    void Start()
    {
        evText.text = $"EV Charger:\n{SelectionMemory.GetChoice("infoev")}";

        washText.text = $"Washing Machine:\n{SelectionMemory.GetChoice("infowash")}";

        acText.text = $"Air Conditioner:\n{SelectionMemory.GetChoice("infoac")}";

        dishText.text = $"Dishwasher:\n{SelectionMemory.GetChoice("infodish")}";
    }
}
