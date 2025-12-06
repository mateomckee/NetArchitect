using UnityEngine;

[CreateAssetMenu(fileName = "NewClassData", menuName = "Game/Class")]
public class ClassData : ScriptableObject
{
    public string className;
    
    [TextArea]
    public string quote;
    [TextArea]
    public string description;

    public Perk[] perks;
    public Tradeoff[] tradeoffs;

    [Header("Optional UI Stuff")]
    public Sprite icon;
    public Color classColor = Color.white;
    public string difficulty; // e.g. "Easy", "Advanced", etc.
}
