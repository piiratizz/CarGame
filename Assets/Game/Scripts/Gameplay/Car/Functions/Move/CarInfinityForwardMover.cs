using Car;
using UnityEngine;
using Zenject;

namespace Car.Move
{
    public class CarInfinityForwardMover : MonoBehaviour, ICarMover
    {
        [SerializeField] private CarEffector carEffector;
    
        [Inject] private CarSettings _settings; 
        private bool _isActive;

        public void SetMoveState(bool active)
        {
            _isActive = active;
            carEffector.SetWheelsRotation(active);
        }

        private void Update()
        {
            if (_isActive)
            {
                transform.Translate(Vector3.forward * _settings.Speed * Time.deltaTime);
            }
        }
    }
}

