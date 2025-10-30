using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class RoutineSelector : MonoBehaviour
{

    // EV
    public void SelectEVRoutine1()
    {
        SelectionMemory.SaveChoice("infoev", "Routine A – Well done, you choose to use the E.V. charger when the electricity tariff is low. -> 58% cost/savings per month");
    }

    public void SelectEVRoutine2()
    {
        SelectionMemory.SaveChoice("infoev", "Routine B – Sorry but this is not the best choice. This routine uses the E.V. Charger when the electricity tariff is higher than in routines A or C. -> 93,6€/month");
    }

    public void SelectEVRoutine3()
    {
        SelectionMemory.SaveChoice("infoev", "Routine C - Well done, you choose to use the E.V. Charger when the electricity tariff is low. -> 58% cost/savings per month");
    }

    // Washing Machine
    public void SelectWashRoutine1()
    {
        SelectionMemory.SaveChoice("infowash", "Routine A – Well done, you choose to use the washing machine when the electricity tariff is low. -> 60% cost/savings per month");
    }

    public void SelectWashRoutine2()
    {
        SelectionMemory.SaveChoice("infowash", "Routine B – Excellent choice, you choose to use the washing machine when solar production is at its peak. You machine will only use solar to wash your clothes. -> 100% cost/savings per month");
    }

    public void SelectWashRoutine3()
    {
        SelectionMemory.SaveChoice("infowash", "Routine C – Sorry but this is not the best choice. This routine used the washing machine when the electricity tariff is higher than in routines A or B. -> 6,24€/month");
    }

    // Dishwasher
    public void SelectDishRoutine1()
    {
        SelectionMemory.SaveChoice("infodish", "Routine A – Well done, you choose to use the dishwasher when the electricity tariff is low. -> 60% cost/savings per month");
    }

    public void SelectDishRoutine2()
    {
        SelectionMemory.SaveChoice("infodish", "Routine B – Excellent choice, you choose to use the dishwasher when solar production is at its peak. You machine will only use solar to wash your dishes. -> 100% cost/savings per month");
    }

    public void SelectDishRoutine3()
    {
        SelectionMemory.SaveChoice("infodish", "Routine C – Sorry but this is not the best choice. This routine used the dishwasher when the electricity tariff is higher than in routines A or B. -> 8,32€/month");
    }

    // AC Unit
    public void SelectACRoutine1()
    {
        SelectionMemory.SaveChoice("infoac", "Routine A – Well done, you choose to use the heat pump when the electricity tariff is low. -> 55% cost/savings per month");
    }

    public void SelectACRoutine2()
    {
        SelectionMemory.SaveChoice("infoac", "Routine B – Sorry but this is not the best choice. This routine uses the heat pump when the electricity tariff is higher than in routines A or C. -> 20,8€/month");
    }

    public void SelectACRoutine3()
    {
        SelectionMemory.SaveChoice("infoac", "Routine C - Well done, you choose to use the heat pump when the electricity tariff is low. -> 55% cost/savings per month");
    }

    // Optional: go to results scene after final choice
    public void LoadResultsScene(string sceneName)
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(sceneName);
    }
}
