using TMPro;
using UnityEngine;
[ExecuteInEditMode]
public class TextListCanvas : MonoBehaviour
{
    public TextMeshProUGUI[] texts;
    [SerializeField] int amount;
    [SerializeField] float offset;

    private void Update()
    {
        if(amount <= 0) amount = 1;

        if (texts.Length != amount)
        {
            TextMeshProUGUI[] tempTexts = texts;
            texts = new TextMeshProUGUI[amount];

            
            for (int i = 0; i < amount; i++)
            {
                if (tempTexts[i] != null)
                {
                    texts[i] = tempTexts[i];
                }
            }

            if(tempTexts.Length > amount)
            {
                for (int i = amount; i < texts.Length; i++)
                {
                    DestroyImmediate(texts[i]);
                }
            }
        }
        for (int i = 0; i < amount; i++)
        {
            if (texts[i] == null)
            {
                texts[i] = new GameObject().AddComponent<TextMeshProUGUI>();
                texts[i].text = "list text " + i;
                texts[i].transform.parent = transform;
            }

        }

        for (int i = 0; i < amount; i++)
        {
            if (i != 0)
            {
                texts[i].transform.position = texts[0].transform.position + -Vector3.up * offset * i;
                texts[i].rectTransform.sizeDelta = texts[0].rectTransform.sizeDelta;
            }
        }
    }
}
