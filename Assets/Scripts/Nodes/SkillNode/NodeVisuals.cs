using TMPro;
using UnityEngine;

public class NodeVisuals : MonoBehaviour    // class for handeling the visual parts
{
    [SerializeField] private TMP_Text nodeName;
    public string GetNodeName() { return nodeName.text; }

    public void SetNodeName(string newName)
    {
        this.nodeName.text = newName;
    }

}
