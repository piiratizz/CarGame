using System;
using Car.Signals;
using UnityEngine;
using Zenject;

namespace Car.Gameplay.Car
{
    public class CarDistanceTracker : MonoBehaviour
    {
        [SerializeField] private float updateDelay = 0.2f;

        private SignalBus _signalBus;

        private Vector3 _lastPosition;
        private float _traveledDistance;
        private int _lastReportedDistance;
        private float _timer;
        
        private readonly CarDistanceChangedSignal _distanceSignal = new CarDistanceChangedSignal();

        [Inject]
        public void Construct(SignalBus signalBus)
        {
            _signalBus = signalBus;
        }

        private void Start()
        {
            _lastPosition = transform.position;
        }

        private void Update()
        {
            _timer += Time.deltaTime;
            if (_timer < updateDelay) return;

            _timer = 0;
            
            Vector3 currentPos = transform.position;
            float delta = Vector3.Distance(
                new Vector3(currentPos.x, 0, currentPos.z),
                new Vector3(_lastPosition.x, 0, _lastPosition.z)
            );

            if (delta > 0.01f)
            {
                _traveledDistance += delta;
                _lastPosition = currentPos;

                int currentMeters = Mathf.FloorToInt(_traveledDistance);
                
                if (currentMeters > _lastReportedDistance)
                {
                    _lastReportedDistance = currentMeters;
                    
                    _distanceSignal.TotalDistance = _lastReportedDistance;
                    _signalBus.Fire(_distanceSignal);
                }
            }
        }
    }
}