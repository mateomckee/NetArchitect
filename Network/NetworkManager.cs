using System.Collections.Generic;
using UnityEngine;

public class NetworkManager : MonoBehaviour
{
    public static NetworkManager Instance;

    public Node internetNode;

    public GameObject nodePrefab;
    public GameObject connectionPrefab;

    [SerializeField] private List<Node> nodes = new();
    [SerializeField] private List<Connection> connections = new();

    private Dictionary<Node, int> nodeToComponent = new(); // Connectivity table

    public event System.Action OnNetworkChangeAction;

    private void Awake()
    {
        if (Instance != null && Instance != this)
            Destroy(gameObject);
        else
            Instance = this;
    }

    private void Start()
    {
        OnNetworkChange();
    }

    private void LateUpdate()
    {
        foreach (var connection in connections)
        {
            connection.Refresh();
        }
    }

    private void OnNetworkChange()
    {
        UpdateConnectivity(); //recompute connectivity when the network changes
        OnNetworkChangeAction?.Invoke();
    }

    public void RegisterNode(Node node)
    {
        if (!nodes.Contains(node))
        {
            nodes.Add(node);
        }
    }

    public void UnregisterNode(Node node)
    {
        nodes.Remove(node);
    }

    public void RegisterConnection(Connection connection)
    {
        if (!connections.Contains(connection))
        {
            connections.Add(connection);
        }
    }

    public void UnregisterConnection(Connection connection)
    {
        connections.Remove(connection);
    }

    public void CreateNode(NodeData nodeData)
    {
        GameObject newNode = Instantiate(nodePrefab, Camera.main.ScreenToWorldPoint(Input.mousePosition), Quaternion.identity);
        newNode.transform.position = new Vector3(newNode.transform.position.x, newNode.transform.position.y, 50f);
        Node n = newNode.GetComponent<Node>();

        n.Initialize(nodeData);
    }

    public void DeleteNode(Node node)
    {
        if (node == null) return;
        if (node.nodeData.nodeType == NodeData.NodeType.Internet)
        {
            Terminal.Instance.Print("Cannot delete the Internet node", "System", Color.red);
            return;
        }

        node.Delete();
        OnNetworkChange();
    }

    public void CreateConnection(Node a, Node b)
    {
        if(!CanConnectionBeMade(a, b)) return;

        a.ConnectTo(b);

        GameObject go = Instantiate(connectionPrefab);
        Connection vis = go.GetComponent<Connection>();
        vis.SetNodes(a, b);
        connections.Add(vis);

        OnNetworkChange();
    }

    public void DeleteConnection(Connection connection)
    {
        if (connection == null) return;

        connection.Disconnect();
        OnNetworkChange();
    }

    //update connectivity table by assigning component IDs
    private void UpdateConnectivity()
    {
        Dictionary<Node, int> newNodeToComponent = new Dictionary<Node, int>();
        int componentID = 0;
        HashSet<Node> visited = new HashSet<Node>();

        //perform BFS to assign component IDs
        foreach (Node node in nodes)
        {
            if (!visited.Contains(node))
            {
                BFSForConnectivity(node, componentID, visited, newNodeToComponent);
                componentID++;
            }
        }

        nodeToComponent = newNodeToComponent;
    }

    private bool CanConnectionBeMade(Node a, Node b)
    {
        if (a == b) { Terminal.Instance.Print("Cannot connect node to itself", "System", Color.red); return false; }
        if (a.connectedNodes.Contains(b)) { Terminal.Instance.Print("Connection already exists", "System", Color.red); return false; }

        List<NodeData.ConnectionType> nodeTypes = new List<NodeData.ConnectionType> { a.nodeData.connectionType, b.nodeData.connectionType };
        List<string> nodeNames = new List<string> { a.nodeData.nodeName.ToLower(), b.nodeData.nodeName.ToLower() };

        if (nodeTypes.Contains(NodeData.ConnectionType.Internet) && (nodeNames.Contains("switch") || nodeNames.Contains("ap") || !nodeTypes.Contains(NodeData.ConnectionType.Infrastructure)) )
        { 
            Terminal.Instance.Print("Connection to the Internet node must be from an Infrastructure node with routing capabilities", "System", Color.red); 
            return false; 
        }

        if (nodeTypes.Contains(NodeData.ConnectionType.Host) && nodeTypes[0] == nodeTypes[1])
        { 
            Terminal.Instance.Print("Cannot connect two hosts", "System", Color.red); 
            return false; 
        }

        if (a.connectedNodes.Count >= a.nodeData.maxConnections) { Terminal.Instance.Print($"{a.name} has reached connection limit of {a.nodeData.maxConnections}", "System", Color.red); return false; }
        if (b.connectedNodes.Count >= b.nodeData.maxConnections) { Terminal.Instance.Print($"{b.name} has reached connection limit of {b.nodeData.maxConnections}", "System", Color.red); return false; }

        return true;
    }

    //BFS to assign component IDs (connected components)
    private void BFSForConnectivity(Node startNode, int componentID, HashSet<Node> visited, Dictionary<Node, int> newNodeToComponent)
    {
        Queue<Node> queue = new Queue<Node>();
        queue.Enqueue(startNode);
        visited.Add(startNode);
        newNodeToComponent[startNode] = componentID;

        while (queue.Count > 0)
        {
            Node currentNode = queue.Dequeue();
            foreach (Node neighbor in currentNode.connectedNodes)
            {
                if (!visited.Contains(neighbor))
                {
                    visited.Add(neighbor);
                    queue.Enqueue(neighbor);
                    newNodeToComponent[neighbor] = componentID;
                }
            }
        }
    }

    //get the shortest path between two nodes using BFS
    public List<Node> GetShortestPath(Node startNode, Node endNode)
    {
        if (startNode == endNode) return new List<Node> { startNode };

        Queue<Node> queue = new Queue<Node>();
        Dictionary<Node, Node> parent = new Dictionary<Node, Node>(); //track parent nodes for path reconstruction
        HashSet<Node> visited = new HashSet<Node>();

        queue.Enqueue(startNode);
        visited.Add(startNode);

        //perform BFS to find the shortest path
        while (queue.Count > 0)
        {
            Node currentNode = queue.Dequeue();

            //if we reached the endNode, backtrack to reconstruct the path
            if (currentNode == endNode)
            {
                return ReconstructPath(startNode, endNode, parent);
            }

            foreach (Node neighbor in currentNode.connectedNodes)
            {
                if (!visited.Contains(neighbor))
                {
                    visited.Add(neighbor);
                    queue.Enqueue(neighbor);
                    parent[neighbor] = currentNode; // Track parent for backtracking
                }
            }
        }

        //if no path found, return an empty list
        return new List<Node>();
    }

    //reconstruct the path from the start node to the end node
    private List<Node> ReconstructPath(Node startNode, Node endNode, Dictionary<Node, Node> parent)
    {
        List<Node> path = new List<Node>();
        Node current = endNode;

        while (current != null)
        {
            path.Insert(0, current);
            parent.TryGetValue(current, out current);
        }

        return path;
    }

    //check if two nodes are in the same connected component
    public bool AreNodesConnected(Node a, Node b)
    {
        if (nodeToComponent.ContainsKey(a) && nodeToComponent.ContainsKey(b))
        {
            return nodeToComponent[a] == nodeToComponent[b];
        }

        return false;
    }

    //check if a node has internet access by verifying if it belongs to the same component as the Internet node
    public bool HasInternetAccess(Node node)
    {
        if (internetNode == null)
        {
            Debug.LogWarning("No Internet node available in the network.");
            return false;
        }

        return AreNodesConnected(internetNode, node);
    }
}
