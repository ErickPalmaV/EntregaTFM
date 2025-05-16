using UnityEngine;

namespace _scritps.Core
{
    public abstract class StaticInstance<T> : MonoBehaviour where T : MonoBehaviour {
        public static T Instance { get; private set; }
        protected virtual void Awake() {
            if (Instance == null) {
                Instance = this as T;
            }
            else
            {
                Destroy(this.gameObject);
            }
        }
        protected virtual void OnApplicationQuit() {
            Instance = null;
            Destroy(gameObject);
        }
    }


}