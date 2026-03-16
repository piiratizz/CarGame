using UnityEngine;
using DG.Tweening;

namespace Enemies
{
    public class EnemyEffector : MonoBehaviour
    {
        [SerializeField] private Renderer renderer;
        [SerializeField] private Color targetColor = Color.red;
        [SerializeField] private float duration = 0.3f;
    
        [SerializeField] private string propertyName = "_SpecColor";

        private Color _initialColor;

        private void Awake()
        {
            _initialColor = renderer.material.GetColor(propertyName);
        }

        public void PlayFlash()
        {
            renderer.material.DOColor(targetColor, propertyName, duration)
                .OnComplete(() => 
                {
                    renderer.material.DOColor(_initialColor, propertyName, duration);
                });
        }
    }
}
