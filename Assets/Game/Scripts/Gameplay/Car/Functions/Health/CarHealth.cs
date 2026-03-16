using Car.Signals;
using UnityEngine;
using Zenject;

namespace Car.Health
{
    public class CarHealth : MonoBehaviour, ICarDamageable
    {
        private CarSettings _settings;
        private SignalBus _signalBus;
        private float _currentHp;
        
        [Inject]
        public void Construct(SignalBus signalBus, CarSettings settings)
        {
            _settings = settings;
            _signalBus = signalBus;
            _currentHp = _settings.MaxHp;
        }
        
        public void TakeDamage(float amount)
        {
            if (_currentHp > 0)
            {
                _currentHp -= amount;
                _signalBus.Fire(new CarDamagedSignal() {CurrentHp = _currentHp, MaxHp = _settings.MaxHp});
            }
            
            if (_currentHp <= 0)
            {
                _signalBus.Fire(new CarDestroyedSignal());
            }
        }
    }
}