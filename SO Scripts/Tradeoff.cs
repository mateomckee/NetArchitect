using UnityEngine;
using UnityEngine.UI;

[CreateAssetMenu(fileName = "NewTradeoff", menuName = "Game/Tradeoff")]
public class Tradeoff : ScriptableObject
{
    public string tradeoffName;
    public Sprite tradeoffIcon;
    [TextArea] public string description;
}
