using UnityEngine;
using UnityEngine.Pool;
using System.Collections.Generic;
using Car;
using Car.Infrastructure;
using Settings;
using Signals;
using Zenject;

namespace GlobalSystems
{
    public class WorldGenerator : MonoBehaviour
    {
        [SerializeField] private int viewX = 1;
        [SerializeField] private int viewZ = 3;

        private IObjectPool<GameObject> _pool;
        private Dictionary<Vector3, TileData> _activeTiles = new();
        private long _nextChunkId = 0;
        private Transform _player;

        private SignalBus _signalBus;
        private LevelManager _levelManager;
        private LevelSettings _settings;

        [Inject]
        public void Construct(PlayerBase car, SignalBus signalBus, LevelManager levelManager)
        {
            _player = car.transform;
            _signalBus = signalBus;
            _levelManager = levelManager;
            _settings = _levelManager.CurrentLevel;
        }

        private struct TileData
        {
            public GameObject TileObject;
            public long ChunkId;
        }

        private void Awake()
        {
            _pool = new ObjectPool<GameObject>(
                createFunc: () => Instantiate(_settings.TilePrefab),
                actionOnGet: (obj) => obj.SetActive(true),
                actionOnRelease: (obj) => obj.SetActive(false),
                actionOnDestroy: (obj) => Destroy(obj)
            );
        }

        private void Update()
        {
            if (_player == null || _settings == null) return;

            float size = _settings.TileSize;
            Vector3 currentCoord = new Vector3(
                Mathf.RoundToInt(_player.position.x / size),
                0,
                Mathf.RoundToInt(_player.position.z / size)
            );

            for (int x = -viewX; x <= viewX; x++)
            {
                for (int z = -viewZ; z <= viewZ; z++)
                {
                    Vector3 coord = currentCoord + new Vector3(x, 0, z);

                    if (coord.z < 0) continue;

                    if (!_activeTiles.ContainsKey(coord))
                    {
                        SpawnTile(coord, size);
                    }
                }
            }

            CleanupTiles(currentCoord);
        }

        private void SpawnTile(Vector3 coord, float size)
        {
            var tile = _pool.Get();
            tile.transform.position = new Vector3(coord.x * size, 0, coord.z * size);

            // Расчет сложности
            float progress = (coord.z * size) / _settings.LevelLengthInMeters;
            int enemyCount = (progress >= 1f)
                ? _settings.MaxEnemiesPerTile
                : Mathf.RoundToInt(Mathf.Lerp(_settings.MinEnemiesPerTile, _settings.MaxEnemiesPerTile,
                    _settings.DifficultyCurve.Evaluate(progress)));

            long id = _nextChunkId++;
            _activeTiles.Add(coord, new TileData { TileObject = tile, ChunkId = id });

            _signalBus.Fire(new SpawnEnemySignal()
            {
                ChunkId = id,
                Point = tile.transform.position,
                Radius = _settings.SpawnRadius,
                Count = enemyCount
            });
        }

        private void CleanupTiles(Vector3 currentCoord)
        {
            List<Vector3> toRemove = new();
            foreach (var coord in _activeTiles.Keys)
            {
                if (Mathf.Abs(coord.x - currentCoord.x) > viewX ||
                    Mathf.Abs(coord.z - currentCoord.z) > viewZ)
                {
                    toRemove.Add(coord);
                }
            }

            foreach (var coord in toRemove)
            {
                TileData data = _activeTiles[coord];
                _signalBus.Fire(new DespawnEnemiesSignal() { ChunkId = data.ChunkId });
                _pool.Release(data.TileObject);
                _activeTiles.Remove(coord);
            }
        }
    }
}