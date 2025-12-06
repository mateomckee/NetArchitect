using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class Node : MonoBehaviour
{
    [Header("Identification")]
    public string nodeID;
    public NodeData nodeData;
    
    [Header("Connections")]
    public List<Node> connectedNodes = new();

    [Header("Status")]
    public bool isPowered = false;
    public bool hasInternetAccess = false;
    public bool isCompromised = false;

    [Header("Stats")]
    public float bufferCapacity = 100f;
    public float currentLoad = 0f;
    public float securityStrength = 1f;

    [Header("UI")]
    [SerializeField] private SpriteRenderer icon;

    public interface ITickable { void OnTick(float dt, Node node); }
    public interface IIncomeSource  { float IncomePerSecond { get; } }       // PC/Server

    // cached behaviors
    ITickable[] _tickables;
    IIncomeSource[] _incomeSources;


    private void Start()
    {
        NetworkManager.Instance.OnNetworkChangeAction += OnNetworkChange;

        Initialize(nodeData);

        BootupSequence(); //called to start/restart device, this is part of the gameplay loop, Initialize() is not
    }

    private void OnDestroy() {
        NetworkManager.Instance.OnNetworkChangeAction -= OnNetworkChange;
    }

    public void Initialize(NodeData nodeData)
    {
        this.nodeData = nodeData;
        
        NetworkManager.Instance.RegisterNode(this);

        isPowered = true;

        icon.sprite = nodeData.icon;
        name = nodeData.nodeName;

        _tickables     = GetComponents<ITickable>();
        _incomeSources = GetComponents<IIncomeSource>();
    }

    private void BootupSequence()
    {
        
    }

    public void ConnectTo(Node other)
    {
        if (!connectedNodes.Contains(other))
            connectedNodes.Add(other);

        if (!other.connectedNodes.Contains(this))
            other.connectedNodes.Add(this);
    }

    public void DisconnectFrom(Node other)
    {
        connectedNodes.Remove(other);
        other.connectedNodes.Remove(this);
    }

    private void OnNetworkChange() {
        if(nodeData.connectionType == NodeData.ConnectionType.Host)
        {
            bool hadInternetAccess = hasInternetAccess;
            hasInternetAccess = NetworkManager.Instance.HasInternetAccess(this);
            if(!hadInternetAccess && hasInternetAccess)
            {
                Terminal.Instance.Print($"Gained internet connectivity", $"{gameObject.name}");
            }
            else if(hadInternetAccess && !hasInternetAccess)
            {
                Terminal.Instance.Print($"Lost internet connectivity", $"{gameObject.name}", Color.red);
            }
        }
    }

    public void OnTick()
    {
        // Example logic
        if (isPowered && !isCompromised)
        {
            currentLoad = Mathf.Clamp(currentLoad - 5f, 0, bufferCapacity);
        }
    }

    public void Compromise()
    {
        isCompromised = true;
        // Trigger UI effects, alarms, gameplay penalties
    }

    public void Restore()
    {
        isCompromised = false;
    }

    public void Delete()
    {
        NetworkManager.Instance.UnregisterNode(this);

        int len = connectedNodes.Count-1;
        for(int i = len; i >= 0; i--)
        {
            DisconnectFrom(connectedNodes[i]);
        }

        Destroy(gameObject);
    }
}
