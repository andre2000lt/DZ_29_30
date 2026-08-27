using System;
using UnityEngine;

namespace _Enemies
{
    [Serializable]
    public class DragonSettings : Settings
    {
        [field: SerializeField]
        [field: Range(1, 10)]
        public float Speed { get; private set; }
        [field: SerializeField]
        [field: Range(1, 100)]
        public int Mana { get; private set; }
    }
}