using UnityEngine;

namespace _scritps.Core
{
    [CreateAssetMenu(fileName = "GameSettings", menuName = "Systems/Game Settings", order = 0)]
    public class GameSettings : ScriptableObject
    {
        [Header("Physics")]
        public float Gravity = -9.81f;
    }
}