using UnityEngine;
using UnityEngine.UI;

[CreateAssetMenu(fileName = "NewPerk", menuName = "Game/Perk")]
public class Perk : ScriptableObject
{
    public string perkName;
    public Sprite perkIcon;
    [TextArea] public string description;
}
