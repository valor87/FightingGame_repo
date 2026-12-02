using UnityEngine;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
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

    void preformDodge()
    {
        if (_inputController.isDodging() && dodgeState == dodge.beginDodge)
        {
            dodgeState = dodge.dodging;
        }

        float timer = 0;

        while (dodgeState == dodge.dodging)
        {
            _thisRigidbody.position += transform.forward * (_movementSpeed / _dodgeAmount);
            timer += Time.deltaTime;

            if (timer >= _dodgeTime)
            {
                dodgeState = dodge.endDodge;
            }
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


}
