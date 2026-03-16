using CameraSystem;
using Car;
using Car.Input;
using Cysharp.Threading.Tasks;
using Car.Signals;
using Enemies;
using GlobalSystems;
using Settings;
using Signals;
using UnityEngine;
using Zenject;

public class GameplayInstaller : MonoInstaller
{
    [SerializeField] private GameSettings gameSettings;
    [SerializeField] private CameraHandler cameraHandler;
    [SerializeField] private Enemy enemyPrefab;
    [SerializeField] private WorldGenerator worldGenerator;
     
    public override void InstallBindings()
    {
        SignalBusInstaller.Install(Container);
        Container.DeclareSignal<GameStateChangedSignal>();
        Container.DeclareSignal<SpawnEnemySignal>();
        Container.DeclareSignal<DespawnEnemiesSignal>();
        Container.DeclareSignal<CarDamagedSignal>();
        Container.DeclareSignal<CarDestroyedSignal>();
        Container.DeclareSignal<TurretHeatChangedSignal>();
        Container.DeclareSignal<CarDistanceChangedSignal>();
        
        Container.BindInstance(cameraHandler).AsSingle();
        
        Container.BindInterfacesAndSelfTo<MobileInputProvider>().AsSingle();
        
        var playerInstance = Container.InstantiatePrefabForComponent<PlayerBase>(gameSettings.playerPrefab);
        Container.BindInstance(playerInstance).AsSingle();

        Container.Bind<WorldGenerator>().FromInstance(worldGenerator);
        
        Container.Bind<Enemy>().FromInstance(enemyPrefab);
        Container.BindInterfacesAndSelfTo<EnemySpawner>().AsSingle();
        
        Container.BindInterfacesAndSelfTo<GameFlow>().AsSingle();

        StartGame().Forget();
    }

    private async UniTaskVoid StartGame()
    {
        await UniTask.Yield();
        
        var gameFlowInstance = Container.Resolve<GameFlow>();
        gameFlowInstance.StartFlow().Forget();
    }
}