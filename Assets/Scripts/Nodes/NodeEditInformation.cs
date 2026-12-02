using System;
using TMPro;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Windows;

public class NodeEditInformation : MonoBehaviour
{
    private NodeData currentNode;
    [SerializeField] private TMP_InputField nodeNameInput;  // input for the new name
    [SerializeField] private TMP_InputField xPosition, yPosition;
    [SerializeField] private TMP_InputField nodeCostInput;
    [SerializeField] private TMP_InputField nodeVariableInput;  // change the variable input later so i can use a dropdown menu
    private Vector2 position;
    public void Start() // in start add new listeners when new editable node information is added
    {
        this.gameObject.SetActive(false);
        nodeNameInput.onEndEdit.AddListener(UpdateName);
        xPosition.onEndEdit.AddListener(UpdateXPosition);
        yPosition.onEndEdit.AddListener(UpdateYPosition);
        nodeCostInput.onEndEdit.AddListener(UpdateCost);
        nodeVariableInput.onEndEdit.AddListener(UpdateVariable);
    }

    public void SetCurrentNode(NodeData newNode)    // add every new editable piece of information here
    {
        this.currentNode = newNode;
        this.currentNode.CheckCurrentValues();
        this.nodeNameInput.text = newNode.nodeName;
        this.position = newNode.transform.position;
        this.xPosition.text = this.position.x.ToString();
        this.yPosition.text = this.position.y.ToString();
        this.nodeCostInput.text = newNode.nodeCost.ToString();
        this.nodeVariableInput.text = newNode.variable;
    }

    private void UpdateName(string newNodeName)      // update only the name of the node
    {
        Debug.Log(newNodeName);
        currentNode.ChangeNodeName(newNodeName);
    }

    private void UpdateXPosition(string newValue)
    {
        newValue = CheckIfStringIsEmpty(newValue, this.xPosition);
        this.position = new Vector2(float.Parse(newValue), position.y);
        UpdatePosition();
    }
    private void UpdateYPosition(string newValue)
    {
        newValue = CheckIfStringIsEmpty(newValue, this.yPosition);
        this.position = new Vector2(position.x, float.Parse(newValue));
        UpdatePosition();
    }
    private void UpdatePosition()
    {
        currentNode.ChangePosition(position);
    }

    private void UpdateCost(string newCost)
    {
        newCost = CheckIfStringIsEmpty(newCost, this.nodeCostInput);
        currentNode.ChangeCost(float.Parse(newCost));
    }

    private void UpdateVariable(string newVariable)
    {
        currentNode.ChangeVariable(newVariable);
    }

    private string CheckIfStringIsEmpty(string newString, TMP_InputField inputField)
    {
        if (newString == "")
        { 
            newString = "0"; 
            inputField.text = "0"; 
        }
            return newString;
    }
}
