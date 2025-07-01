using UnityEngine;
using System;

namespace _scripts.Systems
{
    public interface IMovementController
    {
        public CharacterController GetCharacterController();
        float CurrentSpeed { get;}
        float DashSpeed { get;}
        float DashDuration { get;}
        event Action<Vector3> OnMove;
        event Action OnDash;
    }
}