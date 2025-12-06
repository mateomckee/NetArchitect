using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class Connection : MonoBehaviour
{
    public Node nodeA;
    public Node nodeB;

    private LineRenderer lr;
    private MeshCollider meshCollider;

    [SerializeField] private float meshAdditionalWidth = 0.2f;

    private Vector3[] currentEndpointPositions;
    private Vector3[] lastEndpointPositions;

    public void Awake()
    {
        lr = GetComponent<LineRenderer>();
        lr.positionCount = 2;
        lr.useWorldSpace = true;

        meshCollider = GetComponent<MeshCollider>();

        //Initialize lastEndpointPositions
        lastEndpointPositions = new Vector3[lr.positionCount];
        currentEndpointPositions = new Vector3[lr.positionCount];
    }

    public void SetNodes(Node a, Node b)
    {
        nodeA = a;
        nodeB = b;
        name = $"Line_{a.nodeID}_{b.nodeID}";
    }

    public void Refresh()
    {
        if (nodeA == null || nodeB == null)
        {
            Disconnect();
            return;
        }

        lr.SetPosition(0, nodeA.transform.position);
        lr.SetPosition(1, nodeB.transform.position);

        //

        //Get current endpoint positions
        lr.GetPositions(lastEndpointPositions);

        //If endpoint positions have changed this frame, then rebake mesh
        if(currentEndpointPositions != lastEndpointPositions);
            RebakeMesh();

        //Save endpoint positions at the end of this frame to compare with the next frame
        lr.GetPositions(lastEndpointPositions);
    }

    public void Disconnect() {
        NetworkManager.Instance.UnregisterConnection(this); //unregister itself from NetWorkManager connections list
        if(nodeA && nodeB) nodeA.DisconnectFrom(nodeB); //if connected nodes still exist, update both nodes connection status properly
        Destroy(gameObject); // finally, destroy itself
    }

    private void RebakeMesh() {
        //save values temporarily
        float startW = lr.startWidth;
        float endW   = lr.endWidth;

        //widen temporarily
        lr.startWidth += meshAdditionalWidth;
        lr.endWidth   += meshAdditionalWidth;

        //bake mesh
        Mesh mesh = new Mesh();
        lr.BakeMesh(mesh, Camera.main, true);

        //restore original width value
        lr.startWidth = startW;
        lr.endWidth   = endW;

        meshCollider.sharedMesh = null;
        meshCollider.sharedMesh = mesh;
    }
}
