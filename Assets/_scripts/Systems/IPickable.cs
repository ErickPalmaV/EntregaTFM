using System;
using UnityEngine;


namespace _scripts.Systems
{
    public interface IPickable 
{
        bool CanPick();
        void Pick();
    }
}
