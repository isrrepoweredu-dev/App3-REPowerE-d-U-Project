using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;


public class DialogueManager : MonoBehaviour
{
    [Header("UI References")]
    public GameObject dialoguePanel;
    public TextMeshProUGUI dialogueText;
    public Button nextButton;
    public TextMeshProUGUI nextButtonText;

    [Header("Typewriter Effect")]
    public float typingSpeed = 0.05f;

    [Header("Dialogue Content")]
    [TextArea(3, 10)]
    public string[] dialogues;

    [Header("Info Panels (assign in Inspector)")]
    public GameObject infoacPanel;
    public GameObject infowashPanel;
    public GameObject infochargPanel;
    public GameObject infoevPanel;
    public GameObject inforefriPanel;
    public GameObject infodishPanel;

    [Header("Materials")]
    public Material defaultMaterial;
    public Material specialMaterial;

    private int currentDialogueIndex = 0;
    private bool isTyping = false;
    private Coroutine typingCoroutine;

    private Dictionary<string, GameObject> tagToPanel;
    private GameObject currentlyHighlighted;

    private bool allowInfoInteraction = false;

    public static DialogueManager Instance { get; private set; }

    void Start()
    {
        Instance = this;

        if (nextButton != null)
            nextButton.onClick.AddListener(NextDialogue);

        StartDialogue();

        // Set up tag to panel mapping
        tagToPanel = new Dictionary<string, GameObject>
        {
            { "infoac", infoacPanel },
            { "infowash", infowashPanel },
            { "infocharg", infochargPanel },
            { "inforefri", inforefriPanel },
            { "infodish", infodishPanel }
        };

        foreach (var panel in tagToPanel.Values)
            panel.SetActive(false);
    }

    void Update()
    {
        if (!allowInfoInteraction) return;

        if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began)
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.GetTouch(0).position);
            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                GameObject hitObj = hit.collider.gameObject;

                // Check if any parent has the "spawned" tag
                if (IsChildOfTag(hitObj.transform, "spawned") && tagToPanel.ContainsKey(hitObj.tag))
                {
                    HandleInfoSelection(hitObj);
                }
            }
        }

        // Allow keyboard skip for testing
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return))
            NextDialogue();
    }

    // Utility: check if obj is child (or grandchild, etc) of something tagged "spawned"
    private bool IsChildOfTag(Transform obj, string tag)
    {
        while (obj != null)
        {
            if (obj.CompareTag(tag))
                return true;
            obj = obj.parent;
        }
        return false;
    }

    private void HandleInfoSelection(GameObject selectedObj)
    {
        // Reset previous highlight
        if (currentlyHighlighted != null && currentlyHighlighted != selectedObj)
        {
            Renderer prevRenderer = currentlyHighlighted.GetComponent<Renderer>();
            if (prevRenderer != null)
                prevRenderer.material = defaultMaterial;
        }

        // Set selected to special
        Renderer renderer = selectedObj.GetComponent<Renderer>();
        if (renderer != null)
            renderer.material = specialMaterial;

        currentlyHighlighted = selectedObj;

        // Show only selected panel
        foreach (var panel in tagToPanel.Values)
            panel.SetActive(false);

        if (tagToPanel.TryGetValue(selectedObj.tag, out GameObject panelToShow))
            panelToShow.SetActive(true);
    }

    public void StartDialogue()
    {
        dialoguePanel.SetActive(true);
        currentDialogueIndex = 0;
        ShowDialogue(currentDialogueIndex);
    }

    private void ShowDialogue(int index)
    {
        if (dialogues == null || index < 0 || index >= dialogues.Length)
        {
            Debug.LogError("Invalid dialogue index");
            return;
        }

        if (nextButton != null)
        {
            //nextButton.interactable = false;
        }

        if (typingCoroutine != null)
            StopCoroutine(typingCoroutine);

        typingCoroutine = StartCoroutine(TypeText(dialogues[index]));
    }

    private IEnumerator TypeText(string text)
    {
        isTyping = true;
        dialogueText.text = "";

        string visibleText = "";
        string richTextTag = "";
        bool insideTag = false;

        foreach (char letter in text)
        {
            if (letter == '<')
            {
                insideTag = true;
                richTextTag += letter;
                continue;
            }
            else if (letter == '>')
            {
                insideTag = false;
                richTextTag += letter;
                visibleText += richTextTag;
                richTextTag = "";
                dialogueText.text = visibleText;
                yield return new WaitForSeconds(typingSpeed);
                continue;
            }

            if (insideTag)
            {
                richTextTag += letter;
            }
            else
            {
                visibleText += letter;
                dialogueText.text = visibleText;
                yield return new WaitForSeconds(typingSpeed);
            }
        }

        isTyping = false;

        if (nextButton != null)
            nextButton.interactable = true;

        OnDialogueDisplayed(currentDialogueIndex);
    }

    public void NextDialogue()
    {
        if (isTyping)
        {
            CompleteText();
            return;
        }

        currentDialogueIndex++;

        if (currentDialogueIndex >= dialogues.Length)
        {
            EndDialogue();
            return;
        }

        ShowDialogue(currentDialogueIndex);
    }

    private void CompleteText()
    {
        if (typingCoroutine != null)
            StopCoroutine(typingCoroutine);

        dialogueText.text = dialogues[currentDialogueIndex];
        isTyping = false;

        if (nextButton != null)
            nextButton.interactable = true;

        OnDialogueDisplayed(currentDialogueIndex);
    }

    private void EndDialogue()
    {
        dialoguePanel.SetActive(false);
        OnDialogueEnd();
    }

    protected virtual void OnDialogueDisplayed(int dialogueIndex)
    {
        Debug.Log($"Dialogue {dialogueIndex + 1} displayed.");

        // Enable interaction after Dialogue 1 (index 1 = second dialogue)
        if (dialogueIndex == 1)
        {
            allowInfoInteraction = true;
        }
    }

    protected virtual void OnDialogueEnd()
    {
        Debug.Log("Dialogue ended.");
    }
}
