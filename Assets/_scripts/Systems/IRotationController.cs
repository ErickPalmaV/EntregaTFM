using UnityEngine;
using System;
using _scripts.Core;

namespace _scripts.Systems
{
    public interface IRotationController
    {
         Transform BodyTransform { get;}
         event Action<Vector2> OnRotate;   
         event Action<Device> OnDeviceChanged;   

    }
}