using UnityEngine;

namespace _scritps.Core
{
    public class CoreSystem : PersistentSingleton<CoreSystem>
    {
      [SerializeField] private  GameSettings _gameSettings;

      public float GetGravity()
      {
          return _gameSettings.Gravity;
      }
      
    }
}
