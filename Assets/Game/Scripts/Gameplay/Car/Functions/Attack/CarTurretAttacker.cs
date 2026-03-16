using CameraSystem;
using Car.Attack;
using Car.Input;
using Car.Signals;
using GlobalSystems;
using Signals;
using UnityEngine;
using UnityEngine.Pool;
using Zenject;

namespace Car.Attack
{
    public class CarTurretAttacker : MonoBehaviour, ICarAttacker
    {
        [SerializeField] private float rotationSpeed = 10f;
        [SerializeField] private GameObject turretObject;
        [SerializeField] private Transform firePoint;
        
        [SerializeField] private CarTurretBullet bulletPrefab;
        
        private float _currentHeat;      
        private bool _isOverheated;      
        private bool _isAttacking;
        
        private IObjectPool<CarTurretBullet> _pool;
        private float _nextFireTime;
        private Camera _mainCamera;
        private MobileInputProvider _input; 
        private SignalBus _signalBus;
        private CarSettings _carSettings;
        
        [Inject]
        public void Construct(
            SignalBus signalBus,
            CameraHandler cameraHandler,
            MobileInputProvider input,
            CarSettings settings)
        {
            _mainCamera = cameraHandler.Camera;
            _input = input;
            _signalBus = signalBus;
            _carSettings = settings;
        }

        private void Awake()
        {
            _pool = new ObjectPool<CarTurretBullet>(
                createFunc: () => Instantiate(bulletPrefab),
                actionOnGet: (p) => p.gameObject.SetActive(true),
                actionOnRelease: (p) => p.gameObject.SetActive(false),
                actionOnDestroy: (p) => Destroy(p.gameObject),
                collectionCheck: false,
                defaultCapacity: 20,
                maxSize: 50
            );
            
            
        }

        private void Update()
        {
            HandleCooling();
            
            if(!_isAttacking) return;

            RotateTowardsTouch(_input.ScreenPosition);
                
            if (!_isOverheated)
            {
                TryShoot();
            }
        }

        private void HandleCooling()
        {
            if (_currentHeat > 0)
            {
                _currentHeat -= _carSettings.CoolingRate * Time.deltaTime;
                _currentHeat = Mathf.Max(_currentHeat, 0);
            }
            
            if (_isOverheated && _currentHeat <= 0)
            {
                _isOverheated = false;
            }
            
            _signalBus.Fire(new TurretHeatChangedSignal() {Heat = _currentHeat, IsOverheated = _isOverheated});
        }

        private void TryShoot()
        {
            if (Time.time >= _nextFireTime)
            {
                Shoot();
                _nextFireTime = Time.time + _carSettings.TurretFireRate;
            }
        }

        private void Shoot()
        {
            _currentHeat += _carSettings.HeatPerShot;
            _signalBus.Fire(new TurretHeatChangedSignal() {Heat = _currentHeat, IsOverheated = _isOverheated});
            
            if (_currentHeat >= _carSettings.MaxHeat)
            {
                _currentHeat = _carSettings.MaxHeat;
                _isOverheated = true; 
            }
            
            CarTurretBullet bullet = _pool.Get();
            bullet.transform.position = firePoint.position;
            bullet.transform.rotation = firePoint.rotation;
            
            bullet.Init(b => _pool.Release(b), _carSettings.TurretDamage);
        }

        private void RotateTowardsTouch(Vector2 screenPos)
        {
            if (_mainCamera == null) return;
            Ray ray = _mainCamera.ScreenPointToRay(screenPos);
    
            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                Vector3 direction = hit.point - turretObject.transform.position;
                direction.y = 0; 

                if (direction.sqrMagnitude > 0.01f)
                {
                    Quaternion targetRotation = Quaternion.LookRotation(direction);
                    turretObject.transform.rotation = Quaternion.RotateTowards(
                        turretObject.transform.rotation, 
                        targetRotation, 
                        rotationSpeed * Time.deltaTime
                    );
                }
            }
        }

        public void SetAttack(bool isAttacking)
        {
            _isAttacking = isAttacking;
        }
    }
}