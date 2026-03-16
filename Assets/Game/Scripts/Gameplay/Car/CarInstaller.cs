using Car;
using Car.Move;
using UnityEngine;
using Zenject;

public class CarInstaller : MonoInstaller
{
    [SerializeField] private CarSettings _settings; 

    public override void InstallBindings()
    {
        Container.BindInstance(_settings).AsSingle();
        
        BindInterfaceFromRoot<ICarMover>();
        BindInterfaceFromRoot<ICarAttacker>();
        BindInterfaceFromRoot<ICarDamageable>();

        Container.Bind<CarFacade>().FromComponentOnRoot().AsSingle();
    }
    
    private void BindInterfaceFromRoot<T>() where T : class
    {
        var component = GetComponent<MonoBehaviour>() as T ?? GetComponentInChildren<T>();
    
        if (component != null)
        {
            Container.Bind<T>().FromInstance(component).AsSingle();
        }
    }
}