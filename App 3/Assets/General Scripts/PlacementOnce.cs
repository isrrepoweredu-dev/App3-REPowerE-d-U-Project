using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARSubsystems;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.Interaction.Toolkit.AR;

public class PlacementOnce : MonoBehaviour
{
    public ARPlacementInteractable placementInteractable;
    public ARPlaneManager planeManager;


    public ToggleHouseManipulation manipulationToggle;


    private bool hasPlaced = false;

    public GameObject housePrefab; // assign in Inspector
    private GameObject placedHouse;

    //// Reference to the EditModeHouse script (for the UI button)
    public UIControl uiController;




    void OnEnable()
    {
        placementInteractable.objectPlaced.AddListener(OnPlaced);
    }

    void OnDisable()
    {
        placementInteractable.objectPlaced.RemoveListener(OnPlaced);
    }

    void OnPlaced(ARObjectPlacementEventArgs args)
    {
        if (hasPlaced) return;
        hasPlaced = true;

        placementInteractable.placementPrefab = null;

        // Stop plane detection and hide all planes
        if (planeManager != null)
        {
            planeManager.enabled = false;
            foreach (var plane in planeManager.trackables)
            {
                plane.gameObject.SetActive(false);
            }
        }

        // Store the placed house
        placedHouse = args.placementObject;

        // Assign placed house to the manipulation toggle
        manipulationToggle.houseObject = placedHouse;

        // Pass the placed house to the UI controller
        uiController.SetHouse(placedHouse);

        // (Optional) Hide placement visuals here (e.g., reticle)
    }
}
