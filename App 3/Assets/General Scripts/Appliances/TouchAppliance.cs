using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TouchAppliance : MonoBehaviour
{
    public Camera arCamera; // Assign your AR Camera here in Inspector
    public GameObject iconPrefab; // Assign the icon prefab here

    private GameObject currentIconInstance;
    private Transform currentAppliance;

    // Only interact with objects on this layer
    public LayerMask interactableLayer; // Set to "InteractableAppliance" in Inspector or via code

    void Update()
    {
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);

            if (touch.phase == TouchPhase.Began)
            {
                Ray ray = arCamera.ScreenPointToRay(touch.position);
                RaycastHit hit;

                // Use the layer mask here
                if (Physics.Raycast(ray, out hit, Mathf.Infinity, interactableLayer))
                {
                    if (hit.collider.CompareTag("InteractableAppliance"))
                    {
                        if (currentAppliance == hit.collider.transform)
                        {
                            // Same appliance tapped - toggle icon visibility
                            if (currentIconInstance != null)
                            {
                                bool isActive = currentIconInstance.activeSelf;
                                currentIconInstance.SetActive(!isActive);
                            }
                        }
                        else
                        {
                            // Different appliance tapped - move icon to new appliance
                            currentAppliance = hit.collider.transform;
                            ShowIconAt(currentAppliance);
                        }
                    }
                }
                else
                {
                    // Tapped non-appliance or empty space - hide icon
                    HideIcon();
                }
            }
        }
    }

    void ShowIconAt(Transform appliance)
    {
        if (currentIconInstance == null)
        {
            currentIconInstance = Instantiate(iconPrefab);
        }

        currentIconInstance.SetActive(true);

        Vector3 iconPosition = appliance.position + Vector3.up * 0.3f;
        currentIconInstance.transform.position = iconPosition;

        // Make icon face the camera
        currentIconInstance.transform.LookAt(arCamera.transform);
        currentIconInstance.transform.Rotate(0, 180, 0);
    }

    void HideIcon()
    {
        if (currentIconInstance != null)
        {
            currentIconInstance.SetActive(false);
            currentAppliance = null;
        }
    }
}
