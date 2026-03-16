using UnityEngine;

namespace Enemies
{
    public class EnemyAnimator : MonoBehaviour
    {
        private static readonly int Idle = Animator.StringToHash("Idle");
        private static readonly int Run = Animator.StringToHash("Run");
        private static readonly int Attack = Animator.StringToHash("Attack");
        private static readonly int Death = Animator.StringToHash("Death");
        private static readonly int Dance = Animator.StringToHash("Dance");

        [SerializeField] private Animator animator;
        [SerializeField] private float crossFadeDuration = 0.2f;

        private int _currentState;

        public void PlayIdle() => PlayState(Idle);
        public void PlayRun() => PlayState(Run);
        public void PlayAttack() => PlayState(Attack);
        public void PlayDeath() => PlayState(Death);
        public void PlayDance() => PlayState(Dance);

        private void PlayState(int stateHash)
        {
            if (_currentState == stateHash) return;

            animator.CrossFade(stateHash, crossFadeDuration);
            _currentState = stateHash;
        }
    }
}