using Cysharp.Threading.Tasks;
using Car.Input;
using Car.Infrastructure;
using Car.Signals;
using Signals;
using UnityEngine;
using Zenject;

namespace GlobalSystems
{
    public class GameFlow : IInitializable, ITickable
    {
        private readonly SignalBus _signalBus;
        private readonly MobileInputProvider _input;
        private readonly LevelManager _levelManager;
    
        public GameState State { get; private set; }

        public GameFlow(SignalBus signalBus, MobileInputProvider input, LevelManager levelManager)
        {
            _signalBus = signalBus;
            _input = input;
            _levelManager = levelManager;
            State = GameState.Null;
        }

        public void Initialize()
        {
            _signalBus.Subscribe<CarDestroyedSignal>(OnCarDeath);
            _signalBus.Subscribe<CarDistanceChangedSignal>(OnCarDistanceChanged);
        }
    

        public async UniTaskVoid StartFlow()
        {
            ChangeState(GameState.WaitingToStart);
        
            await UniTask.WaitWhile(() => !_input.IsInputActive);
        
            ChangeState(GameState.Racing);
        }
    
        public void Tick()
        {
        
        }

        private void OnCarDistanceChanged(CarDistanceChangedSignal signal)
        {
            if (signal.TotalDistance >= _levelManager.CurrentLevel.LevelLengthInMeters)
            {
                ChangeState(GameState.Win);
            }
        }
    
        private void OnCarDeath()
        {
            ChangeState(GameState.Lost);
        }
    
        private void ChangeState(GameState next)
        {
            if (State == next) return;
            State = next;
            
            _signalBus.Fire(new GameStateChangedSignal() { NewState = next });
        }
    }
}

