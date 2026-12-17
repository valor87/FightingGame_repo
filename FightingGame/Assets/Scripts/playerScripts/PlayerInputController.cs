using System.Runtime.InteropServices.WindowsRuntime;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputController : MonoBehaviour
{
    [SerializeField] EventInput _playerInput;
    [HideInInspector] public Vector2 moveValue;
    [HideInInspector] public Vector2 lookValue;

    private bool _spintInput;
    private bool _doegeInput;

    #region Input Events
    /*
     * Input events that are only called form the InputActions
     * Conponet, these methods are not to be called within any script
     */
    public void lookEvent(InputAction.CallbackContext callBack)
    {
        _playerInput = getPlayerInput();
        lookValue = callBack.ReadValue<Vector2>();
    }

    public void sprintEvent(InputAction.CallbackContext callback)
    {
        _playerInput = getPlayerInput();
        _spintInput = callback.performed;
    }

    public void moveEvent(InputAction.CallbackContext callBack)
    {
        _playerInput = getPlayerInput();
        moveValue = callBack.ReadValue<Vector2>();
    }

    public void interactEvent(InputAction.CallbackContext callBack)
    {
        _playerInput = getPlayerInput();
        Debug.Log("Player interact");
    }

    public void dodgeEvent(InputAction.CallbackContext callBack)
    {
        _playerInput = getPlayerInput();
        _doegeInput = callBack.performed;
    }

    public void attackEvent(InputAction.CallbackContext callBack)
    {
        _playerInput = getPlayerInput();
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

    private EventInput getPlayerInput()
    {
        Gamepad gamePad = Gamepad.current;
        Mouse mouse = Mouse.current;
        Keyboard keyboard = Keyboard.current;
        EventInput temp = EventInput.None;

        if (gamePad != null)
        {
            temp = EventInput.Gamepad;
        }
        else if (mouse != null || keyboard != null)
        {
            temp = EventInput.KeyboardAndMouse;
        }

        return temp;
    }
}
