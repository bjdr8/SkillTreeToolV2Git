using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class Background : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private MenuStateMachine menuStateMachine;
    public void OnPointerClick(PointerEventData eventData)
    {
        if (menuStateMachine.currentMenuState != new MenuStateBase())
        {
            menuStateMachine.ChangeState(new MenuStateBase());
        }
    }
}
