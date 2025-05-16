using UnityEngine;
using System;

namespace _scripts.Systems
{
    public interface IRotationController
    {
         Transform BodyTransform { get;}
         event Action<Vector2, bool> OnRotate;   
    }
}