using UnityEngine;

public class EditNodeMenu : MenuStateBase
{
    public Transform editNodeMenu;
    public NodeEditInformation nodeEditMenu;

    public EditNodeMenu(Transform editNodeMenu, NodeData nodeData)
    {
        this.editNodeMenu = editNodeMenu;
        this.nodeEditMenu = editNodeMenu.GetComponent<NodeEditInformation>();
        this.nodeEditMenu.SetCurrentNode(nodeData);
    }

    public override void Enter()
    {
        editNodeMenu.gameObject.SetActive(true);
    }

    public override void Execute()
    {
        base.Execute();
    }

    public override void Exit()
    {
        editNodeMenu.gameObject.SetActive(false);
    }
}
