using UnityEngine;
using DG.Tweening; 

namespace UI
{
    public class TextPulsationEffect : MonoBehaviour
    {
        [SerializeField] private float targetScale = 1.2f; 
        [SerializeField] private float duration = 0.5f;   

        private void Start()
        {
            transform.DOScale(targetScale, duration)
                .SetLoops(-1, LoopType.Yoyo)
                .SetEase(Ease.InOutSine);
        }

        private void OnDestroy()
        {
            transform.DOKill();
        }
    }
}