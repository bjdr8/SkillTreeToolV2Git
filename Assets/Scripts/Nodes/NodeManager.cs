using UnityEngine;

public class NodeManager : MonoBehaviour
{
    [SerializeField] private GameObject nodePrefab;
    [SerializeField] private Transform nodeEditMenu;
    [SerializeField] private MenuStateMachine menuStateMachine;
    [SerializeField] private Transform nodeHolder;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SpawnNode()
    {
        Vector3 spawnPosition = Camera.main.transform.position;
        spawnPosition.z = 0;
        NodeBase newNode = Instantiate(nodePrefab, spawnPosition, Quaternion.identity, nodeHolder).GetComponent<NodeBase>();
        newNode.SetupNode(this);
    }

    public void OpenNodeEditMenu(NodeBase nodebase)
    {
        menuStateMachine.ChangeState(new EditNodeMenu(nodeEditMenu, nodebase.data));
    }
}
