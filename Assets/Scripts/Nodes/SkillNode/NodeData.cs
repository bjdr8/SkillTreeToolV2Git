using Microsoft.Unity.VisualStudio.Editor;
using UnityEngine;

public class NodeData : MonoBehaviour   // class for storing all the data of the nodes
{
    // for all the variables later put them on private setters with public getters
    //[field: Header("SkillInfo")]
    [SerializeField] private NodeVisuals nodeVisuals;
    public string nodeName;
    public string variable; // for now a inputfield but later add a dropdown so u can search in the dropdown
    public int arthimeticChange;
    public float variableChangeValue;
    public float nodeCost;
    //public Image image;
    //public string imagePath;

    public void CheckCurrentValues()
    {
        nodeName = nodeVisuals.GetNodeName();
    }

    public void ChangeNodeName(string newName)
    {
        if (newName == null) { Debug.Log("New name is null"); return; }
        this.nodeName = newName;
        nodeVisuals.SetNodeName(newName);
    }

    public void ChangePosition(Vector2 newPosition)
    {
        this.transform.position = newPosition;
    }

    public void ChangeCost(float newCost)
    {
        this.nodeCost = newCost;
    }

    public void ChangeVariable(string newVariable)
    {
        this.variable = newVariable;
    }

}
