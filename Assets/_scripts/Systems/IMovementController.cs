using UnityEngine;
using System;

namespace _scripts.Systems
{
    public interface IMovementController
    {
        public CharacterController GetCharacterController();
        float CurrentSpeed { get;}
<<<<<<< Updated upstream
        float DashSpeed { get;}
        float DashDuration { get;}
        event Action<Vector3> OnMove;
        event Action OnDash;
=======
        bool IsDashing { get; set; }
        float DashSpeed { get; }
        float DashDuration { get; }
        
        float InvincibilityDuration{ get;}
        
        bool IsInvincible { get; set; }

        Vector3 CurrentLookDirection { get; }
        event Action<Vector3> OnMove; 
        event Action HandleDashInput; 

>>>>>>> Stashed changes
    }
}