using GlobalSystems;
using Signals;
using UnityEngine;
using Zenject;

namespace UI
{
    public abstract class UIWindow : MonoBehaviour
    {
        [SerializeField] private GameState targetState;
        [SerializeField] protected GameObject content;
    
        [Inject] protected SignalBus SignalBus;
    
        protected virtual void OnEnable()
        {
            SignalBus.Subscribe<GameStateChangedSignal>(OnStateChanged);
        }

        protected virtual void OnDisable()
        {
            SignalBus.Unsubscribe<GameStateChangedSignal>(OnStateChanged);
        }

        private void OnStateChanged(GameStateChangedSignal signal)
        {
            content.SetActive(signal.NewState == targetState);
        }
    }
}
