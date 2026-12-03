using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;

public class NodeConnector : MonoBehaviour, IDragHandler, IBeginDragHandler, IEndDragHandler, IPointerClickHandler
{
    public GameObject linePrefab;
    private List<LineRenderControler> lineList = new List<LineRenderControler>();
    public LineRenderControler lineRenderer;
    private RectTransform rectTransform;
    public NodeBase node;
    //public NodeData nodeData;
    public bool hoveringOver;

    void Start()
    {
        rectTransform = (RectTransform)transform;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        lineRenderer = Instantiate(linePrefab, rectTransform.position, Quaternion.identity, rectTransform).GetComponent<LineRenderControler>();
    }
    public void OnDrag(PointerEventData eventData)
    {
        lineRenderer.SetPoints(new RectTransform[] { rectTransform }, true);
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        var results = new List<RaycastResult>();
        EventSystem.current.RaycastAll(eventData, results);

        if (results.Count == 1) 
        {
            Destroy(lineRenderer.gameObject);
            return;
        }

        foreach (var hit in results)
        {
            NodeBase otherNode = hit.gameObject.GetComponent<NodeBase>();

            if (otherNode != null && otherNode.data.nodeID != node.data.nodeID)
            {
                Debug.Log("Created line between " + node.data.nodeID + " and " + otherNode.data.nodeID);
                Debug.Log(transform + " & " + otherNode.transform);
                if (otherNode == null)
                {
                    Debug.LogError("LineRenderControler ontbreekt op linePrefab!");
                    return;
                }
                lineRenderer.SetPoints(new RectTransform[] { rectTransform, otherNode.GetNodeConnector().GetRectTransform() });
                lineList.Add(lineRenderer);
                AddSkillNodeChild(otherNode);

                Debug.Log("parented " + node.data.nodeID + " to " + otherNode.data.nodeID);
                break;
            }
        }
    }

    public void AddSkillNodeChild(NodeBase childNode)
    {
        if (!node.data.childerenList.Contains(childNode))
        {
            node.data.AddChildNode(childNode);
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        ClearAllConnections();
        Debug.Log("Cleared all connections for skill node " + node.data.nodeID);
    }

    public void ClearAllConnections() // future implementation
    {
        foreach (LineRenderControler line in lineList)
        {
            lineList.Remove(line);
            Destroy(line);
        }
    }

    public RectTransform GetRectTransform()
    {
        return rectTransform;
    }

    public int GetNodeID()
    {
        return node.data.nodeID;
    }
}
