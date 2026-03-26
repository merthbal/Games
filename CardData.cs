using UnityEngine;

[CreateAssetMenu(fileName = "Card", menuName = "Card/Attributes",order = 1)]
public class CardData : ScriptableObject
{   
    // Attributes
    public string cardNickname;
    public string title;
    public int atk;
    public int hp;
    public string cost;
    public string price;
    public string traits;
    // UI
    public Texture2D documentTexture;
    public Sprite objectImage;
    public GameObject prefab;
}
