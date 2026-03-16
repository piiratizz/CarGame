using System;
using System.Collections.Generic;
using Car.Signals;
using UnityEngine;
using Zenject;

public class CarEffector : MonoBehaviour
{
    [SerializeField] private List<GameObject> wheels;
    [SerializeField] private float rotationSpeed = 500f;
    [SerializeField] private GameObject fireVFX;
    [SerializeField] private GameObject smokeVFX;

    [Inject] private SignalBus _signalBus;
    
    private bool _canRotate;

    private void Start()
    {
        SetSmoke(false);
        SetFire(false);
    }

    public void SetWheelsRotation(bool status)
    {
        _canRotate = status;
    }

    public void SetSmoke(bool visibility)
    {
        smokeVFX.SetActive(visibility);
    }
    
    public void SetFire(bool visibility)
    {
        fireVFX.SetActive(visibility);
    }
    
    private void Update()
    {
        if (!_canRotate) return;
        
        float step = rotationSpeed * Time.deltaTime;
        
        foreach (var wheel in wheels)
        {
            wheel.transform.Rotate(step, 0, 0);
        }
    }
    
    private void OnCarDestroyed(CarDestroyedSignal signal)
    {
        SetSmoke(true);
    }
    
    private void OnTurretHeatChanged(TurretHeatChangedSignal signal)
    {
        SetFire(signal.IsOverheated);
    }
    
    private void OnEnable()
    {
        _signalBus.Subscribe<CarDestroyedSignal>(OnCarDestroyed);
        _signalBus.Subscribe<TurretHeatChangedSignal>(OnTurretHeatChanged);
    }
    
    private void OnDisable()
    {
        _signalBus.Unsubscribe<CarDestroyedSignal>(OnCarDestroyed);
        _signalBus.Unsubscribe<TurretHeatChangedSignal>(OnTurretHeatChanged);
    }
}