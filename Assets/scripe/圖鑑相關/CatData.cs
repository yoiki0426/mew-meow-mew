using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "¹ÏÅ²¸ê®Æ", menuName = "¤ò¿ß")]
[System.Serializable]
public class CatData : ScriptableObject
{
    public int ID,Count,rare;
    public bool HasCat;
    public Sprite sprite;
    public string Name;

    [TextArea(1, 5)]
    public string Phrase;
    [TextArea(1, 10)]
    public string information;

    public RuntimeAnimatorController animator;
}
