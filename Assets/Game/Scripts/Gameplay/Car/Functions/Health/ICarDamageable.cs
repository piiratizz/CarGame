using System;
using UnityEngine;

namespace Car
{
    public interface ICarDamageable
    {
        void TakeDamage(float amount);
    }
}