using UnityEngine;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Collections;
[RequireComponent(typeof(PlayerInputController))]
[RequireComponent(typeof(Rigidbody))]

public class PlayerMovement : MonoBehaviour
{
    [Header("Player Movement")]
    [SerializeField] private float _movementSpeed = 3;


    [Header("Player Rotation")]
    [SerializeField] float _rotationSpeed;
    [SerializeField] int _amountOfPoints = 12;
    [SerializeField] float _laserSize = 5;

    [Header("Player Dodging")]
    [SerializeField] private float _dodgeAmount = 40;
    [SerializeField] private float _dodgeTime = 1;

    private PlayerInputController _inputController;
    private PlayerCamera _playerCamrea;
    private Rigidbody _thisRigidbody;


    private enum dodge
    {
        beginDodge,
        dodging,
        endDodge,
    }

    private dodge dodgeState;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _inputController = GetComponent<PlayerInputController>();
        _playerCamrea = GetComponent<PlayerCamera>();
        _thisRigidbody = GetComponent<Rigidbody>();
    }
    private void Update()
    {
        debugDrawRoatation(_amountOfPoints, transform.position, _laserSize);
    }
    void FixedUpdate()
    {
        preformMovementInput(_movementSpeed);
        rotateMovement();
        preformDodge();
    }

    void preformMovementInput(float _moveSpeed)
    {
        if (_inputController.isSprinting())
        {
            _moveSpeed = _moveSpeed * 2;
        }

        _thisRigidbody.position += (_playerCamrea.forwadLookRotation() * (_inputController.moveValue.y) +
                                    _playerCamrea.rightLookRotation() * (_inputController.moveValue.x)) * _moveSpeed * Time.fixedDeltaTime;
    }
    void rotateMovement()
    {
       // change the roation form following the camerea to rotate based on
       // the players direction of movement
        Vector3 _roationInput = Vector3.zero;
        _roationInput.x = _inputController.moveValue.x;
        _roationInput.z = _inputController.moveValue.y;
        float stepValue = _rotationSpeed * Time.deltaTime;
        Vector3 cameraForward = _playerCamrea.transform.position;
        
        _roationInput = cameraForward + _roationInput;
        Vector3 inputDirection = (transform.position + _roationInput) - transform.position;
        Vector3 newDirection = Vector3.RotateTowards(transform.forward, inputDirection, stepValue, 0.0f);
        
        Debug.DrawRay(transform.position, newDirection);
        newDirection.y = 0.0f;
        Quaternion rotation = Quaternion.LookRotation(newDirection);
        _thisRigidbody.rotation = Quaternion.RotateTowards(_thisRigidbody.rotation, rotation, stepValue);
    }
    void preformDodge()
    {
        // before starting the roll sample the position that they player is
        //going to, if its in a collider have the end position be the face of
        // the collider

        Vector3 _dodgeEndtransoform = transform.position + (transform.forward * _dodgeAmount);

        if (_inputController.isDodging() && dodgeState == dodge.beginDodge)
        {
            dodgeState = dodge.dodging;
            StartCoroutine(preformDodgeAni(_dodgeEndtransoform, _dodgeTime));
        }

        if (!_inputController.isDodging() && dodgeState == dodge.endDodge)
        {
            dodgeState = dodge.beginDodge;
        }
    }

    void debugDrawRoatation(int _amountOfPoint, Vector3 playerPos, float laserSize)
    {
        Color lineColor = Color.green;
        float angleStep = 360f / _amountOfPoint;
        float radius = angleStep * Mathf.Deg2Rad;
        List<Vector3> points = new List<Vector3>();

        for (int i = 0; i < _amountOfPoint; i++)
        {
            float adjustment = radius * i;
            points.Add(new Vector3(Mathf.Cos(radius + adjustment) * laserSize, playerPos.y, Mathf.Sin(radius + adjustment) * laserSize));
        }

        for (int i = 0; i < points.Count - 1; i++)
        {
            Debug.DrawLine(transform.position + points[points.Count - 1], transform.position + points[0], lineColor);

            Debug.DrawLine(transform.position + points[i], transform.position + points[i + 1], lineColor);
        }
    }

    IEnumerator preformDodgeAni(Vector3 _endTransform, float _dodgeTime)
    {
        float timer = 0;
        Vector3 startPosition = _thisRigidbody.position;
        while (true)
        {
            _thisRigidbody.position = Vector3.Lerp(startPosition, _endTransform, (timer / _dodgeTime));
            timer += Time.fixedDeltaTime;

            if (timer >= _dodgeTime)
            {
                dodgeState = dodge.endDodge;
                break;
            }
            yield return new WaitForEndOfFrame();
        }
    }

}
