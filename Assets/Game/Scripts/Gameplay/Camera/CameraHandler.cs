using Car;
using Unity.Cinemachine;
using UnityEngine;

namespace CameraSystem
{
    public class CameraHandler : MonoBehaviour
    {
        [SerializeField] private CinemachineCamera cinemachineCamera;
        [SerializeField] private Camera mainCamera;
        
        public Camera Camera => mainCamera;
    
        public void AttachPlayerToCamera(PlayerBase player)
        {
            cinemachineCamera.Follow = player.transform;
            cinemachineCamera.LookAt = player.transform;
        }
    }
}
