using UnityEngine;
using UnityEditor;
using System.IO;

public class CSVtoScriptableObject : MonoBehaviour
{
    [MenuItem("Tools/Import Cat Data")]
    public static void ImportCatData()
    {
        string path = "Assets/Resources/CatDB_2.csv";
        string[] lines = File.ReadAllLines(path);

        foreach (string line in lines)
        {
            string[] fields = line.Split(';');

            CardData card = ScriptableObject.CreateInstance<CardData>();
            card.cardNickname = fields[0];
            card.title = fields[1];
            card.atk = int.Parse(fields[2]);
            card.hp = int.Parse(fields[3]);
            card.cost = fields[4];
            card.price = fields[5];
            card.traits = fields[6];

            AssetDatabase.CreateAsset(card, $"Assets/Editor/{card.cardNickname}.asset");
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
    }
}
