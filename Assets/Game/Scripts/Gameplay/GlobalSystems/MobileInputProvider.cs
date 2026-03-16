using UnityEngine;
using UnityEngine.InputSystem;
using Zenject;

namespace Car.Input
{
    public class MobileInputProvider : ITickable
    {
        public bool IsInputActive { get; private set; }
        public Vector2 ScreenPosition { get; private set; }

        public void Tick()
        {
            if (Pointer.current == null) return;

            IsInputActive = Pointer.current.press.isPressed;
            ScreenPosition = Pointer.current.position.ReadValue();
        }

        public void Reset()
        {
            InputSystem.ResetDevice(Pointer.current);
        }
    }
}