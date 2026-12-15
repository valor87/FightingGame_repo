using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[RequireComponent(typeof(PlayerInputController))]
[RequireComponent(typeof(Rigidbody))]

public class PlayerMovement : MonoBehaviour
{
    [Header("Player Movement")]
    [SerializeField] private float _movementSpeed = 3;
    [SerializeField] private float _characterRotationSpeed = 5;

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

        Vector3 movementValue = (_playerCamrea.forwadLookRotation() * _inputController.moveValue.y +
                                    _playerCamrea.rightLookRotation() * _inputController.moveValue.x);
        movementValue.y = 0;
        _thisRigidbody.position += movementValue * _moveSpeed * Time.fixedDeltaTime;
    }
    void rotateMovement()
    {
        if (dodgeState != dodge.beginDodge)
            return;

        // Get the vector direction of where the player is moving towards
        Vector3 _lookDirection = (_playerCamrea.forwadLookRotation() * _inputController.moveValue.y +
                                  _playerCamrea.rightLookRotation() * _inputController.moveValue.x);
        // zero out the y so the character does not rotation up
        _lookDirection.y = 0;

        // the rotate amount per frame
        float singleStep = _characterRotationSpeed * Time.fixedDeltaTime;
        // get the rotate value from the current rotation to the desired one
        Vector3 newDirection = Vector3.RotateTowards(transform.forward, _lookDirection, singleStep, 0.0f);
        // apply the rotation to the rigidbody
        _thisRigidbody.rotation = Quaternion.LookRotation(newDirection);
    }
    void preformDodge()
    {
        // Get the vector direction of where the player is moving towards
        Vector3 _lookDirection = (_playerCamrea.forwadLookRotation() * _inputController.moveValue.y +
                                  _playerCamrea.rightLookRotation() * _inputController.moveValue.x);
        // zero out the y so the character does not rotation up
        _lookDirection.y = 0;

        // Get the sample for the end of dodge location
        Vector3 _dodgeEndtransoform = transform.position + (_lookDirection * _dodgeAmount);
        // sample of the position is in another collider
        RaycastHit hit;
        if (Physics.Raycast(transform.position, _lookDirection, out hit, _dodgeAmount))
        {
            _dodgeEndtransoform = hit.point;
        }
        // preform dodge
        if (_inputController.isDodging() && dodgeState == dodge.beginDodge)
        {
            dodgeState = dodge.dodging;
            _thisRigidbody.rotation = Quaternion.LookRotation(_lookDirection);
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
