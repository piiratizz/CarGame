using System;
using UnityEngine;

namespace Car
{
    public class CarTurretBullet : MonoBehaviour
    {
        [SerializeField] private float speed = 40f;
        [SerializeField] private float lifeTime = 3f;
        
        private int _damage;
        private float _timer;
        private Action<CarTurretBullet> _onDeactivate;

        public void Init(Action<CarTurretBullet> onDeactivate, int damage)
        {
            _onDeactivate = onDeactivate;
            _timer = lifeTime;
            _damage = damage;
        }

        private void Update()
        {
            transform.Translate(Vector3.up * speed * Time.deltaTime);

            _timer -= Time.deltaTime;
            if (_timer <= 0) Deactivate();
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.TryGetComponent<IDamageable>(out var target))
            {
                target.ApplyDamage(_damage);
                Deactivate();
            }
            else if (other.gameObject.layer == LayerMask.NameToLayer("Environment"))
            {
                Deactivate();
            }
        }

        private void Deactivate()
        {
            if (_onDeactivate != null)
            {
                _onDeactivate.Invoke(this);
                _onDeactivate = null; 
            }
        }
    }
}