using System;
using CameraSystem;
using Car.Input;
using Car.Move;
using GlobalSystems;
using Signals;
using Zenject;

namespace Car
{
    public class CarFacade : PlayerBase
    {
        private CameraHandler _cameraHandler;
    
        private MobileInputProvider _inputProvider;
        
        private ICarMover _mover;
        private ICarAttacker _attacker;
        private ICarDamageable _health;

        private bool _isCanAttack;
        
        [Inject] private SignalBus _signalBus;
    
        [Inject]
        public void Construct(
            CameraHandler cameraHandler,
            MobileInputProvider inputProvider,
            ICarMover mover,
            ICarAttacker attacker,
            ICarDamageable health)
        {
            _cameraHandler = cameraHandler;
        
            _inputProvider = inputProvider;
            
            _mover = mover;
            _attacker = attacker;
            _health = health;
            
            _signalBus.Subscribe<GameStateChangedSignal>(OnGameStateChanged);
        }

        private void Start()
        {
            _cameraHandler.AttachPlayerToCamera(this);
        }

        private void Update()
        {
            if(!_isCanAttack) return;
            
            _attacker.SetAttack(_inputProvider.IsInputActive);
        }

        public void StartEngine() => _mover.SetMoveState(true);
        public void StopEngine() => _mover.SetMoveState(false);
    
        private void OnGameStateChanged(GameStateChangedSignal signal)
        {
            switch (signal.NewState)
            {
                case GameState.Racing:
                    _isCanAttack = true;
                    StartEngine();
                    break;
                case GameState.Win:
                case GameState.Lost:
                    _isCanAttack = false;
                    StopEngine();
                    break;
            }
        }
    }
}




