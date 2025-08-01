using UnityEngine;

namespace _scripts.UI
{
    public class FollowCamera : MonoBehaviour
    {
        void Update()
        {
            transform.forward = Camera.main.transform.forward;
        }
    }
}