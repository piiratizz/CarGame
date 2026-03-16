using System;
using Car.Infrastructure;
using Car.Signals;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace UI
{
    public class RacingWindow : UIWindow
    {
        [SerializeField] private Slider hpSlider;
        [SerializeField] private Slider heatSlider;
        [SerializeField] private Slider distanceSlider;
        [SerializeField] private TMP_Text distanceText;
        
        [Inject] private LevelManager _levelManager;

        private void Start()
        {
            distanceSlider.maxValue = _levelManager.CurrentLevel.LevelLengthInMeters;
        }

        protected override void OnEnable()
        {
            base.OnEnable();
            SignalBus.Subscribe<CarDamagedSignal>(OnCarDamaged);
            SignalBus.Subscribe<TurretHeatChangedSignal>(OnTurretHeatChanged);
            SignalBus.Subscribe<CarDistanceChangedSignal>(OnDistanceChanged);
        }

        private void OnDistanceChanged(CarDistanceChangedSignal signal)
        {
            distanceText.text = signal.TotalDistance.ToString();
            distanceSlider.value = signal.TotalDistance;
        }

        private void OnTurretHeatChanged(TurretHeatChangedSignal signal)
        {
            heatSlider.value = signal.Heat;
        }

        private void OnCarDamaged(CarDamagedSignal signal)
        {
            hpSlider.maxValue = signal.MaxHp;
            hpSlider.value = signal.CurrentHp;
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            SignalBus.Unsubscribe<CarDamagedSignal>(OnCarDamaged);
            SignalBus.Unsubscribe<TurretHeatChangedSignal>(OnTurretHeatChanged);
            SignalBus.Unsubscribe<CarDistanceChangedSignal>(OnDistanceChanged);
        }
    }
}