using System.Collections.Generic;
using System.Linq;
using Settings;
using UnityEngine;

namespace Car.Infrastructure
{
    public class LevelManager
    {
        private readonly List<LevelSettings> _levels;
        private int _currentLevelIndex;

        public LevelSettings CurrentLevel { get; private set; }

        public LevelManager()
        {
            _levels = Resources.LoadAll<LevelSettings>("Levels")
                .OrderBy(l => l.name) 
                .ToList();

            if (_levels.Count == 0)
            {
                Debug.LogError("No levels founded");
            }

            LoadProgress();
            UpdateCurrentLevel();
        }

        private void UpdateCurrentLevel()
        {
            int index = Mathf.Clamp(_currentLevelIndex, 0, _levels.Count - 1);
            CurrentLevel = _levels[index];
        }

        public void ProgressToNextLevel()
        {
            _currentLevelIndex++;
            SaveProgress();
            UpdateCurrentLevel();
        }

        private void SaveProgress() => PlayerPrefs.SetInt("CurrentLevelIndex", _currentLevelIndex);
        private void LoadProgress() => _currentLevelIndex = PlayerPrefs.GetInt("CurrentLevelIndex", 0);
    }
}