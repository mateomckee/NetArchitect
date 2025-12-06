using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;

public class NodeManager : MonoBehaviour
{
    public static NodeManager Instance;

    [Header("Node Gameplay")]
    private float money = 10000;
    private float incomePerSecond = 5;

    [SerializeField] private GameObject nodePrefab;
    
    [SerializeField] private GameObject nodePreview;
    [SerializeField] private LineRenderer connectionPreview;

    [Header("Mode Status UI")]
    [SerializeField] private GameObject modeStatusPanel;
    [SerializeField] private TMP_Text modeNameText;

    [Header("Side Panel Screens")]
    [SerializeField] private GameObject defaultPanel;
    [SerializeField] private GameObject addNodePanel;
    [SerializeField] private GameObject selectNodePanel;

    public enum BuildMode {
        None,
        Place,
        Delete,
        Move,
        Connect
    }

    private BuildMode currentBuildMode;
    
    private Node connectionFromNode;

    private Node draggedNode;
    private Vector3 draggedNodeOffset;
    private Vector3 draggedNodeOrigin;

    private NodeData nodeToPlace;

    private Vector3 mousePos;

    private void Awake() {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        if(currentBuildMode == null) currentBuildMode = BuildMode.None;

        CancelAllModes();
        ShowDefaultSidePanel();
    }

    private void Update()
    {
        mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mousePos.z = 50f;

        // Left click
        if (Input.GetMouseButtonDown(0)) 
        {
            HandleLeftClick();
        }
        // Right click
        else if (Input.GetMouseButtonDown(1)) 
        {   
            HandleRightClick();
        }

        //esc pressed
        if(Input.GetKeyDown(KeyCode.Escape))
        {
            CancelAllModes();
        }

        if (currentBuildMode == BuildMode.Move && draggedNode != null && Input.GetMouseButton(0))
        {
            draggedNode.transform.position = mousePos + draggedNodeOffset;
        }
        if (currentBuildMode == BuildMode.Move && draggedNode && Input.GetMouseButtonUp(0))
        {
            if(!CanNodeBePlacedHere(draggedNode.gameObject))
            {
                draggedNode.transform.position = draggedNodeOrigin;
                //show error visual
            }

            draggedNode = null;
        }

        //If we're placing a node, make the node preview follow the mouse
        if(currentBuildMode == BuildMode.Place)
        {
            nodePreview.transform.position = mousePos;
        }

        //If we're connecting a node, make the line follow the mouse
        if(connectionFromNode && currentBuildMode == BuildMode.Connect)
        {
            //update connection preview line renderer to mouse position
            connectionPreview.SetPosition(1, mousePos);
        }
    }

    private void HandleLeftClick()
    {
        //Left clicked on a world object
        if (!EventSystem.current.IsPointerOverGameObject())
        {
            HandleWorldLeftClick();
        }
        //Left clicked on UI
        else
        {
            HandleUILeftClick();
        }
    }

    private void HandleRightClick()
    {
        if(currentBuildMode == BuildMode.Connect)
        {
            TryRemoveConnection();
        }
    }

    private void HandleWorldLeftClick()
    {
        RaycastHit2D hit = Physics2D.Raycast(mousePos, Vector2.zero);

        //Check if we hit something and safely get Node component from hit collider's parent
        Node node = null;
        if (hit.collider != null && hit.collider.transform.parent != null)
        {
            node = hit.collider.transform.parent.gameObject.GetComponent<Node>();
        }

        //Left clicked on a Node
        if (node != null)
        {
            HandleNodeLeftClick(node);
        }
        // Left clicked empty space
        else
        {
            HandleWorldEmptySpaceLeftClick();
        }
    }

    private void HandleWorldEmptySpaceLeftClick()
    {
        //If clicked on an empty space while placing a node
        if (currentBuildMode == BuildMode.Place)
        {
            if(CanNodeBePlacedHere(nodePreview))
            {
                PlaceNode(nodeToPlace);
            }
        }
        else if(currentBuildMode == BuildMode.None)
        {
            ShowDefaultSidePanel();
        }
    }

    private void HandleUILeftClick()
    {
        //If we're in a build mode
        if(currentBuildMode != BuildMode.None)
        {
            //Cancel mode
            CancelAllModes();
        }
        else
        {

        }
    }

    private void HandleNodeLeftClick(Node clickedNode)
    {
        switch(currentBuildMode)
        {
            case BuildMode.Place:
                //If placing and a node is clicked, show placement error (placing so close to a node that a node was clicked)


                break;
            case BuildMode.Delete:
                //If deleting and a node is clicked
                money += clickedNode.nodeData.buyPrice / 2;
                NetworkManager.Instance.DeleteNode(clickedNode);
                break;
            case BuildMode.Move:
                //If moving and a node is clicked
                draggedNode = clickedNode;
                draggedNodeOrigin = draggedNode.transform.position;
                draggedNodeOffset = draggedNodeOrigin - mousePos;
                break;
            case BuildMode.Connect:
                //If connecting and a node is clicked
                HandleNodeConnect(clickedNode);
                break;
            default:
                //None
                ShowSelectNodePanel();
                break;
        }
    }

   private bool CanNodeBePlacedHere(GameObject nodeToCheck)
    {
        BoxCollider2D boxCollider = nodeToCheck.GetComponentInChildren<BoxCollider2D>();
        if (boxCollider == null)
        {
            Debug.LogWarning("Node missing BoxCollider2D");
            return false;
        }

        Vector2 size = boxCollider.bounds.size;

        //Perform BoxCast but ignore the nodeToCheck's own collider
        RaycastHit2D[] hits = Physics2D.BoxCastAll(mousePos, size, 0f, Vector2.zero);
        foreach (var hit in hits)
        {
            if (hit.collider != null && hit.collider != boxCollider)
            {
                //Found a collision with another object
                return false;
            }
        }

        //Nothing blocking
        return true;
    }


    private void HandleNodeConnect(Node clickedNode)
    {
        //If a connection FromNode exists, establish the connection between it and the recently clicked node
        if(connectionFromNode != null)
        {
            NetworkManager.Instance.CreateConnection(connectionFromNode, clickedNode);

            connectionFromNode = null;

            //disable visuals
            connectionPreview.gameObject.SetActive(false);
        }
        //If connection FromNode exists, that means the recently clicked node is the new FromNode
        else
        {
            connectionFromNode = clickedNode;

            //visuals
            connectionPreview.SetPosition(0, connectionFromNode.gameObject.transform.position);
            connectionPreview.SetPosition(1, Camera.main.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, 0f)));
            connectionPreview.gameObject.SetActive(true);
        }
    }

    private void TryRemoveConnection()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            var conn = hit.collider.GetComponentInParent<Connection>();
            if (conn != null)
            {
                NetworkManager.Instance.DeleteConnection(conn);
            }
        }
        else //if we right click on anything but a connection, cancel the placement
        {
            connectionFromNode = null;

            //disable visuals
            connectionPreview.gameObject.SetActive(false);
        }
    }
    
    public bool TryBuyNode(NodeData node) {
        if(currentBuildMode == BuildMode.Place) return false;
        //if not enough money, return false
        if(money < node.buyPrice) return false;

        //start placing process, and then pay for node once node is placed, giving the player the option of right clicking to cancel
        StartNodePlacement(node);

        return true;
    }

    private void PlaceNode(NodeData nodeData) {
        if(currentBuildMode != BuildMode.Place) return;
        if(nodeData == null) return;

        money -= nodeData.buyPrice;

        CancelAllModes(); //handles hiding nodePreview, resetting nodeToPlace, etc.

        NetworkManager.Instance.CreateNode(nodeData);
    }

    private void StartNodePlacement(NodeData node)
    {
        currentBuildMode = BuildMode.Place;

        UpdateModeStatus(true);
        ShowNodePreview(node);

        nodeToPlace = node;
    }

    private void ShowNodePreview(NodeData node)
    {
        nodePreview.SetActive(true);
        SpriteRenderer sr = nodePreview.GetComponent<SpriteRenderer>();
        BoxCollider2D col = nodePreview.GetComponent<BoxCollider2D>();
        sr.sprite = node.icon;
        sr.color = new Color32(255,255,255,128);
        sr.sortingOrder = 1;
        CanvasGroup cg = nodePreview.GetComponent<CanvasGroup>();
        cg.blocksRaycasts = true;
        nodePreview.transform.position = new Vector3(0, 0, 50f);
    }
    private void HideNodePreview()
    {
        nodePreview.SetActive(false);
    }

    private void CancelAllModes()
    {
        currentBuildMode = BuildMode.None;
        nodeToPlace = null;
        draggedNode = null;
        connectionFromNode = null;

        HideNodePreview();

        UpdateModeStatus(false);
    }

    #region UI

    //Build Buttons
    public void OnAddNodeClicked() {
        CancelAllModes();

        ShowAddNodeSidePanel();
    }  
    public void OnDeleteNodeClicked() {
        currentBuildMode = BuildMode.Delete;
        UpdateModeStatus(true);
    }    
    public void OnMoveNodeClicked() {
        currentBuildMode = BuildMode.Move;
        UpdateModeStatus(true);
    }  
    public void OnConnectNodeCLicked() {
        currentBuildMode = BuildMode.Connect;
        UpdateModeStatus(true);
    }  

    private void ShowDefaultSidePanel() {
        defaultPanel.SetActive(true);
        addNodePanel.SetActive(false);
        selectNodePanel.SetActive(false);
    }
    private void ShowAddNodeSidePanel() {
        defaultPanel.SetActive(false);
        addNodePanel.SetActive(true);
        selectNodePanel.SetActive(false);
    }
    private void ShowSelectNodePanel() {
        defaultPanel.SetActive(false);
        addNodePanel.SetActive(false);
        selectNodePanel.SetActive(true);
    }

    private void UpdateModeStatus(bool show) {
        modeStatusPanel.SetActive(show);
        if(!show) return;

        string newModeName = "";
        Color32 newModeClor = Color.white;

        switch(currentBuildMode)
        {
            case BuildMode.Place:
                newModeName = "place_node";
                newModeClor = Color.green;
                break;
            case BuildMode.Delete:
                newModeName = "delete_node";
                newModeClor = Color.red;
                break;
            case BuildMode.Move:
                newModeName = "move_node";
                newModeClor = Color.yellow;
                break;
            case BuildMode.Connect:
                newModeName = "connect_node";
                newModeClor = Color.blue;
                break;
            default:
                newModeName = "none";
                newModeClor = Color.white;
                break;
        }

        modeNameText.text = newModeName;
        modeNameText.color = newModeClor;
    }

    #endregion
}
