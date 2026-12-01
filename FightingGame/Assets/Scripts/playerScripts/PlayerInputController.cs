using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputController : MonoBehaviour
{
    public Vector2 moveValue;
    public Vector2 lookValue;

    private bool _spintInput;
    public void moveEvent(InputAction.CallbackContext callBack)
    {
        lookValue = callBack.ReadValue<Vector2>();
    }

    public void sprintEvent(InputAction.CallbackContext callback)
    {
        _spintInput = callback.performed;
    }

    public void LookEvent(InputAction.CallbackContext callBack)
    {
        moveValue = callBack.ReadValue<Vector2>();
    }

    public void interactEvent()
    {
        Debug.Log("Player interact");
    }

    public void dodgeEvent()
    {
        Debug.Log("Player dodge");
    }

    public void attackEvent()
    {
        Debug.Log("Player attack");
    }

    public bool isSprinting()
    {
        return _spintInput;
    }
}
