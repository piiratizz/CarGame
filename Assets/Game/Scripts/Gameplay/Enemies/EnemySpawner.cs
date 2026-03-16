using System.Collections.Generic;
using GlobalSystems;
using Signals;
using UnityEngine;
using Zenject;
using UnityEngine.Pool;


namespace Enemies
{
    public class EnemySpawner : IInitializable
    {
        private readonly SignalBus _signalBus;
        private readonly DiContainer _container;
        private readonly Enemy _enemyPrefab;

        private IObjectPool<Enemy> _pool;
        private GameState _gameState;

        private Dictionary<long, EnemyChunk> _enemyChunks = new();

        public EnemySpawner(DiContainer container, SignalBus signalBus, Enemy enemyPrefab)
        {
            _container = container;
            _enemyPrefab = enemyPrefab;
            _signalBus = signalBus;
        }

        public void Initialize()
        {
            _pool = new ObjectPool<Enemy>(
                createFunc: () => _container.InstantiatePrefabForComponent<Enemy>(_enemyPrefab),
                actionOnGet: (enemy) => enemy.gameObject.SetActive(true),
                actionOnRelease: (enemy) => enemy.gameObject.SetActive(false),
                actionOnDestroy: (enemy) => Object.Destroy(enemy.gameObject),
                collectionCheck: false,
                defaultCapacity: 50,
                maxSize: 1000
            );

            _signalBus.Subscribe<SpawnEnemySignal>(OnSpawnRequested);
            _signalBus.Subscribe<DespawnEnemiesSignal>(OnDespawnRequested);
            _signalBus.Subscribe<GameStateChangedSignal>(OnGameStateChanged);
        }

        private void OnGameStateChanged(GameStateChangedSignal signal) => _gameState = signal.NewState;

        private void OnSpawnRequested(SpawnEnemySignal obj) =>
            SpawnGroup(obj.ChunkId, obj.Point, obj.Radius, obj.Count);

        private void OnDespawnRequested(DespawnEnemiesSignal obj) => CleanupChunk(obj.ChunkId);

        public void SpawnGroup(long id, Vector3 center, float radius, int count)
        {
            if (!_enemyChunks.ContainsKey(id))
                _enemyChunks.Add(id, new EnemyChunk());

            for (int i = 0; i < count; i++)
            {
                Vector2 randomPos = Random.insideUnitCircle * radius;
                Vector3 spawnPos = center + new Vector3(randomPos.x, 0, randomPos.y);

                Enemy enemy = _pool.Get();
                enemy.transform.position = spawnPos;
                enemy.transform.rotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0);

                enemy.Init(e =>
                {
                    if (_enemyChunks.TryGetValue(id, out var chunk))
                        chunk.Enemies.Remove(e);
                    _pool.Release(e);
                }, _gameState);

                _enemyChunks[id].Enemies.Add(enemy);
            }
        }

        public void CleanupChunk(long id)
        {
            if (_enemyChunks.TryGetValue(id, out var chunk))
            {
                var enemiesToRemove = chunk.Enemies.ToArray();
                foreach (var enemy in enemiesToRemove)
                {
                    if (enemy != null && enemy.gameObject.activeSelf)
                        enemy.ReturnToPool();
                }

                _enemyChunks.Remove(id);
            }
        }
    }

    public class EnemyChunk
    {
        public List<Enemy> Enemies = new();
    }
}