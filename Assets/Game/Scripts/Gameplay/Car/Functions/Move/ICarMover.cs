using UnityEngine;

namespace Car.Move
{
    public interface ICarMover
    {
        void SetMoveState(bool active);
    }
}