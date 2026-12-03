using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class NodeManager : MonoBehaviour
{
    [SerializeField] private GameObject nodePrefab;
    [SerializeField] private Transform nodeEditMenu;
    [SerializeField] private MenuStateMachine menuStateMachine;
    [SerializeField] private Transform nodeHolder;
    [SerializeField] private List<NodeBase> nodeList = new List<NodeBase>();
    private int nodeCount = 1;

    public void SpawnNode()
    {
        Vector3 spawnPosition = Camera.main.transform.position;
        spawnPosition.z = 0;
        NodeBase newNode = Instantiate(nodePrefab, spawnPosition, Quaternion.identity, nodeHolder).GetComponent<NodeBase>();
        newNode.SetupNode(this, nodeCount);
        nodeList.Add(newNode);
        nodeCount++;
    }

    public void OpenNodeEditMenu(NodeBase nodebase)
    {
        menuStateMachine.ChangeState(new EditNodeMenu(nodeEditMenu, nodebase.data));
    }
}
