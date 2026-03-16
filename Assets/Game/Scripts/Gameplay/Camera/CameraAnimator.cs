using Car.Signals;
using DG.Tweening;
using Unity.Cinemachine;
using UnityEngine;
using Zenject;

namespace CameraSystem
{
    public class CameraAnimator : MonoBehaviour
    {
        [SerializeField] private CinemachineCamera virtualCamera;
        [SerializeField] private float shakeFrequency;
        [SerializeField] private float shakeIntensity;
        [SerializeField] private float shakeDuration;
        
        private CinemachineBasicMultiChannelPerlin _noise;
        private Tween _shakeTween;
        [Inject] private SignalBus _signalBus;
        

        private void Awake()
        {
            _noise = virtualCamera.GetCinemachineComponent(CinemachineCore.Stage.Noise)
                as CinemachineBasicMultiChannelPerlin;    
            
            _signalBus.Subscribe<CarDamagedSignal>(OnCarDamaged);
        }

        private void OnCarDamaged(CarDamagedSignal signal)
        {
            _shakeTween?.Kill();
            
            _noise.FrequencyGain = shakeFrequency;
            
            _noise.AmplitudeGain = shakeIntensity;

            _shakeTween = DOTween.To(() => _noise.AmplitudeGain, 
                    x => _noise.AmplitudeGain = x, 
                    0, 
                    shakeDuration)
                .SetEase(Ease.OutQuad);
        }
    }
}