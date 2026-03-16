using UnityEngine;

namespace Settings
{
    [CreateAssetMenu(fileName = "LevelSettings", menuName = "Game/LevelSettings")]
    public class LevelSettings : ScriptableObject
    {
        public int LevelLengthInMeters = 500;
        public GameObject TilePrefab;
        public float TileSize = 20f;
    
        public float SpawnRadius = 5f;
        public int MinEnemiesPerTile = 1;
        public int MaxEnemiesPerTile = 10;
    
        public AnimationCurve DifficultyCurve = AnimationCurve.Linear(0, 0, 1, 1);
    }
}
