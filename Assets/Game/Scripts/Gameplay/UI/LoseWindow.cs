using Car.Input;
using UnityEngine;
using UnityEngine.SceneManagement;
using Zenject;

namespace UI
{
    public class LoseWindow : UIWindow
    {
        private MobileInputProvider _input;

        [Inject]
        public void Construct(MobileInputProvider input)
        {
            _input = input;
        }

        private void Update()
        {
            if (content.activeSelf)
            {
                if (_input.IsInputActive)
                {
                    RestartScene();
                }
            }
        }

        private void RestartScene()
        {
            _input.Reset();
            int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
            SceneManager.LoadScene(currentSceneIndex);
        }
    }
}