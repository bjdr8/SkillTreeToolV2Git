using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class NodeBase : MonoBehaviour, IPointerClickHandler, IDragHandler
{
    public NodeManager nodeManager; // make this private later when the start node base is gone
    [SerializeField] private NodeConnector nodeConnector;
    public NodeData data;
    public void SetupNode(NodeManager nodeManager, int nodeID)
    {
        this.nodeManager = nodeManager;
        data.SetUpData(nodeID);
    }

    public NodeConnector GetNodeConnector()
    {
        return nodeConnector;
    }

    public void OnDrag(PointerEventData eventData)
    {
        Vector2 screenPos = Mouse.current.position.value;       // gets current mouse position
        this.transform.position = Camera.main.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, 10f));   // tansfers mouse pos to screen/world pos
        // make the offset later but not important now
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        nodeManager.OpenNodeEditMenu(this);
    }
}
