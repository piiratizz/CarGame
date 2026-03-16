using System;
using Car;
using GlobalSystems;
using Signals;
using UnityEngine;
using Zenject;

namespace Enemies
{
    public class Enemy : MonoBehaviour, IDamageable
    {
        [SerializeField] private EnemyAnimator enemyAnimator;
        [SerializeField] private EnemyEffector enemyEffector;
        
        [SerializeField] private float speed = 3f;
        [SerializeField] private float visionRadius = 15f;
        [SerializeField] private float attackRadius = 2f;

        [SerializeField] private float damage = 10f;
        [SerializeField] private float attackCooldown = 1.5f;
        
        [SerializeField] private float maxHealth = 100f;

        private float _currentHealth;
        private float _nextAttackTime;
        private PlayerBase _target;
        private SignalBus _signalBus;
        private GameState _gameState = GameState.Null;
        private bool _isDead;
        
        private Action<Enemy> _onDespawn;

        [Inject]
        public void Construct(SignalBus signalBus, PlayerBase target)
        {
            _signalBus = signalBus;
            _target = target;
        }
        
        public void Init(Action<Enemy> onDespawn, GameState startGameState)
        {
            _onDespawn = onDespawn;
            _currentHealth = maxHealth;
            _nextAttackTime = 0;
            _gameState = startGameState;
            _isDead = false;
            
            enemyAnimator.PlayIdle(); 
        }

        private void Update()
        {
            if (_target == null || _isDead) return;
            if (_gameState == GameState.WaitingToStart) return;
            if (_gameState == GameState.Win) return;
            
            float distance = Vector3.Distance(transform.position, _target.transform.position);

            if (distance <= visionRadius)
            {
                MoveTowardsTarget(distance);
            }
            else
            {
                enemyAnimator.PlayIdle();
            }
        }

        private void MoveTowardsTarget(float distance)
        {
            Vector3 targetPos = _target.transform.position;
            Vector3 direction = (targetPos - transform.position).normalized;
            direction.y = 0;

            if (direction != Vector3.zero)
            {
                transform.forward = Vector3.Slerp(transform.forward, direction, Time.deltaTime * 10f);
            }

            if (distance > attackRadius)
            {
                transform.position += transform.forward * speed * Time.deltaTime;
                enemyAnimator.PlayRun();
            }
            else
            {
                TryAttack();
            }
        }

        private void TryAttack()
        {
            if (Time.time >= _nextAttackTime)
            {
                enemyAnimator.PlayAttack();

                if (_target.TryGetComponent<ICarDamageable>(out var damageable))
                {
                    damageable.TakeDamage(damage);
                }

                _nextAttackTime = Time.time + attackCooldown;
            }
        }

        public void ApplyDamage(int damage)
        {
            if (_isDead) return;

            _currentHealth -= damage;
            enemyEffector.PlayFlash();
            
            if (_currentHealth <= 0)
            {
                Die();
            }
        }

        private void Die()
        {
            if (_isDead) return;
            
            _isDead = true;
            enemyAnimator.PlayDeath();
            Invoke(nameof(ReturnToPool), 2f);
        }

        public void ReturnToPool()
        {
            if (_onDespawn != null)
            {
                var callback = _onDespawn;
                _onDespawn = null; 
                callback.Invoke(this);
            }
        }

        private void OnEnable()
        {
            _signalBus.Subscribe<GameStateChangedSignal>(OnGameStateChanged);
        }
        
        private void OnDisable()
        {
            _signalBus.Unsubscribe<GameStateChangedSignal>(OnGameStateChanged);
            CancelInvoke();
        }

        private void OnGameStateChanged(GameStateChangedSignal signal)
        {
            _gameState = signal.NewState;

            if (_gameState == GameState.Win)
            {
                enemyAnimator.PlayDance();
            }
        }
    }
}