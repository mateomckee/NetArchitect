using UnityEngine;

[CreateAssetMenu(fileName = "NewNode", menuName = "Game/NodeData")]
public class NodeData : ScriptableObject
{
    public enum ConnectionType {
        Host,
        Infrastructure,
        Internet
    }

    public enum NodeType {
        Host,
        Infrastructure,
        Security,
        Utility,
        Internet
    }

    [Header("General")]
    public string nodeName;
    public NodeType nodeType;
    public ConnectionType connectionType;


    [Header("Purchase Data")]
    public float buyPrice;
    [TextArea]
    public string description;
    
    [Header("UI")]
    public Sprite icon;

    [Header("Gameplay Stats")]
    public float bootupTime;
    public int maxConnections;
    public float incomePerSecond = 0f;
}
