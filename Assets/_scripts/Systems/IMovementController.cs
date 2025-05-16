using UnityEngine;
using System;

namespace _scripts.Systems
{
    public interface IMovementController
    {
        public CharacterController GetCharacterController();
        float CurrentSpeed { get;}
        event Action<float> OnSpeedChanged;
        event Action<Vector3> OnMove; 
    }
}