using UnityEngine;
using System.Collections.Generic;

public class DisplayDocument : MonoBehaviour
{
    public CardData[] cardDatas;
    private HashSet<string> createdObjects = new HashSet<string>();

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.K))
        {
            foreach (CardData data in cardDatas)
            {
                if (!createdObjects.Contains(data.cardNickname))
                {
                    CreateGameObject(data);
                    createdObjects.Add(data.cardNickname);
                    Debug.Log("K ye basýldý ve obje yaratýldý: " + data.cardNickname);
                }
                else
                {
                    Debug.Log("Obje zaten yaratýlmýþ: " + data.cardNickname);
                }
            }
        }
    }

    void CreateGameObject(CardData data)
    {
        if (data.prefab != null)
        {
            GameObject newObject = Instantiate(data.prefab, Vector3.zero, Quaternion.identity);
            newObject.name = data.cardNickname;

            // Assuming the prefab has a SpriteRenderer component
            SpriteRenderer renderer = newObject.GetComponent<SpriteRenderer>();
            if (renderer != null)
            {
                renderer.sprite = data.objectImage;
            }
            else
            {
                Debug.LogWarning("SpriteRenderer component is missing on the prefab for " + data.cardNickname);
            }
        }
        else
        {
            Debug.LogWarning("Prefab is missing for " + data.cardNickname);
        }
    }
}
