using NUnit.Framework;
using UnityEngine;

public class MenuStateMachine : MonoBehaviour
{
    public MenuStateBase currentMenuState {  get; private set; }

    public void ChangeState(MenuStateBase newState)
    {
        if (currentMenuState != null) 
        {
            currentMenuState.Exit();
        }
        currentMenuState = newState;
        currentMenuState.Enter();
    }

    public void Update()
    {
        if (currentMenuState != null)
        {
            currentMenuState.Execute();
        }
    }
}
