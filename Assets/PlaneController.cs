using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PlaneController : MonoBehaviour
{
    [Header("Plane Controller")]
    [Tooltip("The amount of time between each throttle increment")]
    [SerializeField] private float throttleIncrement;
    [Tooltip("The maximum amount of thrust")]
    [SerializeField] private float maxThrust;
    [Tooltip("How responsive the plane is")]
    [SerializeField] private float responsiveness;
    
    private float _throttle;
    private float _throttleDirection;
    private float _pitch;
    private float _yaw;
    private float _roll;

    [Tooltip("How much lift force plane generates as it gains speed")]
    public float lift = 135f;
    
    private Rigidbody _rb;
    
    [SerializeField] private TextMeshProUGUI hud;

    [SerializeField] private Transform propeller;

    private float ResponseModifier => (_rb.mass / 10f) * responsiveness;

    public void PitchInput(InputAction.CallbackContext context)
    {
        _pitch = context.ReadValue<float>();
    }
    public void YawInput(InputAction.CallbackContext context)
    {
        _yaw = context.ReadValue<float>();
        
    }
    public void RollInput(InputAction.CallbackContext context)
    {
        _roll = context.ReadValue<float>();
    }
    public void ThrottleInput(InputAction.CallbackContext context)
    {
        _throttleDirection = context.ReadValue<float>();
    }

    public void Restart(InputAction.CallbackContext context)
    {
        if(context.performed)
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // Start is called before the first frame update
    void Start()
    {
        _rb = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        propeller.Rotate(Vector3.right * _throttle);
        UpdateHUD();
    }
    
    private void FixedUpdate()
    {
        _throttle += _throttleDirection * throttleIncrement;
        _throttle = Mathf.Clamp(_throttle, 0, 100);

        _rb.AddForce(transform.right * (_throttle * maxThrust));
        _rb.AddTorque(transform.up * (_yaw * ResponseModifier));
        _rb.AddTorque(-transform.right * (_roll * ResponseModifier));
        _rb.AddTorque(-transform.forward * (_pitch * ResponseModifier));

        _rb.AddForce(Vector3.up * (_rb.velocity.magnitude * lift));
    }
    
    private void UpdateHUD()
    {
        hud.text = "Throttle: " + _throttle.ToString("F0") + "%\n" +
                   "Airspeed: " + (_rb.velocity.magnitude * 3.6f).ToString("F0") + " km/h \n" +
                   "Altitude: " + transform.position.y.ToString("F0") + " m";
    }
}
