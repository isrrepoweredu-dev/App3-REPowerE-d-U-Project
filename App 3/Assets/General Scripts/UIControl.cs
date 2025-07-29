using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIControl : MonoBehaviour
{
    public Button disassembleButton; // Assign your button in the Inspector

    private EditModeHouse editModeHouse;

    // Call this from your placement system once the house is placed
    public void SetHouse(GameObject house)
    {
        editModeHouse = house.GetComponent<EditModeHouse>();
        disassembleButton.interactable = (editModeHouse != null);
    }

    public void OnDisassembleButtonClicked()
    {
        if (editModeHouse != null)
        {
            editModeHouse.StartDisassembly();
        }
    }
}
