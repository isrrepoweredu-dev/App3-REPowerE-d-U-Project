using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EditModeHouse : MonoBehaviour
{
    [Tooltip("Assign exactly 4 subparts (e.g., roof, walls, base, etc.)")]
    public GameObject[] subparts;

    public GameObject interactableObjects;

    [Tooltip("How far each part should rise")]
    public float riseHeight = 0.5f;

    [Tooltip("How fast the parts should move upwards")]
    public float riseSpeed = 1f;

    void Start()
    {
        // Optional: Automatically start disassembly at scene load
        // StartDisassembly();
    }

    public void StartDisassembly()
    {
        if (subparts.Length != 6)
        {
            Debug.LogError("You must assign exactly 4 subparts.");
            return;
        }

        StartCoroutine(DisassembleSequence());
    }

    private IEnumerator DisassembleSequence()
    {
        // Move parts 0 and 1 together
        StartCoroutine(RiseAndDeactivate(subparts[0]));
        StartCoroutine(RiseAndDeactivate(subparts[1]));
        StartCoroutine(RiseAndDeactivate(subparts[2]));

        yield return new WaitForSeconds(2f); // slight delay before starting next

        // Part 2
        StartCoroutine(RiseAndDeactivate(subparts[3]));
        StartCoroutine(RiseAndDeactivate(subparts[4]));

        yield return new WaitForSeconds(2f);
        // Part 3
        yield return StartCoroutine(RiseAndDeactivate(subparts[5]));

        yield return StartCoroutine(ActivateInteractableAssets(interactableObjects));
    }

    private IEnumerator ActivateInteractableAssets(GameObject interactables)
    {
        interactableObjects.SetActive(true);
        yield return new WaitForSeconds(1f);
    }

    private IEnumerator RiseAndDeactivate(GameObject obj)
    {
        Vector3 startPos = obj.transform.position;
        Vector3 targetPos = startPos + Vector3.up * riseHeight;

        float elapsed = 0f;
        while (elapsed < riseHeight / riseSpeed)
        {
            obj.transform.position = Vector3.Lerp(startPos, targetPos, elapsed / (riseHeight / riseSpeed));
            elapsed += Time.deltaTime;
            yield return null;
        }

        obj.transform.position = targetPos;
        yield return new WaitForSeconds(0.5f);
        obj.SetActive(false);
    }
}
