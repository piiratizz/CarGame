using Car;
using UnityEngine;

namespace Settings
{
    [CreateAssetMenu(menuName = "GameplaySettings/Game Settings")]
    public class GameSettings : ScriptableObject
    {
        public PlayerBase playerPrefab;
    }
}