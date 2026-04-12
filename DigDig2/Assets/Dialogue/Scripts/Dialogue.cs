using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
[System.Serializable]
public struct DialogueData
{
    public string text;
    public int image;
}

public class Dialogue : MonoBehaviour, IInteractable
{
    [Header("Dialogue Variables")]

    public TextMeshProUGUI textComponent;
    public GameObject dialogueManager;
    public float textSpeed = .1f;

    [SerializeField] Boss boss;

    [Space(10)]

    public DialogueData[] dialogue = new DialogueData[0];

    int index;
    bool isTalking = false;

    void Start()
    {
        textComponent.text = string.Empty;
    }

    public void OnNextDialogue(InputAction.CallbackContext context)
    {
        if (context.performed && isTalking)
        {
            if (textComponent.text == dialogue[index].text)
            {
                NextDialogue();
            }
            else
            {
                StopAllCoroutines();
                textComponent.text = dialogue[index].text;
            }
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player" && !isTalking)
        {
            StartDialogue();
        }
    }

    void StartDialogue()
    {
        isTalking = true;
        textComponent.text = string.Empty;
        index = 0;
        textComponent.gameObject.SetActive(true);
        
        HighManager.instance.isTalking = true;
        StartCoroutine(TypeDialogue());
    }

    IEnumerator TypeDialogue()
    {
        foreach (char c in dialogue[index].text.ToCharArray())
        {
            textComponent.text += c;
            yield return new WaitForSeconds(textSpeed);
        }
        yield return new WaitForSeconds(2);
        NextDialogue();
    }

    void NextDialogue()
    {
        if (index < dialogue.Length - 1)
        {
            index++;
            textComponent.text = string.Empty;
            boss.LoadSprite(dialogue[index].image);
            StartCoroutine(TypeDialogue());
        }
        else
        {
            isTalking = false;
            textComponent.gameObject.SetActive(false);
            HighManager.instance.isFinished = true;
            FindFirstObjectByType<PlayerHealth>().EndGame();
        }
    }

    public void Interact()
    {
        if (!isTalking)
        {
            StartDialogue();
        }
    }
}