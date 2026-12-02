using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputController : MonoBehaviour
{
    [HideInInspector] public Vector2 moveValue;
    [HideInInspector] public Vector2 lookValue;

    private bool _spintInput;
    private bool _doegeInput;


    #region Input Events
    /*
     * Input events that are only called form the InputActions
     * Conponet, these methods are not to be called within any script
     */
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

    public void interactEvent(InputAction.CallbackContext callBack)
    {
        Debug.Log("Player interact");
    }

    public void dodgeEvent(InputAction.CallbackContext callBack)
    {
        _doegeInput = callBack.performed; 
    }

    public void attackEvent(InputAction.CallbackContext callBack)
    {
        Debug.Log("Player attack");
    }
    #endregion


    #region Action Triggers
    /*
    * Bool triggers that get used as inputs by other scripts
    */
    public bool isSprinting()
    {
        return _spintInput;
    }
    public bool isDodging()
    {
        return _doegeInput;
    }

    #endregion
}
