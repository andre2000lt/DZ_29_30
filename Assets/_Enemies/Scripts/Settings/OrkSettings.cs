using System;
using UnityEngine;

namespace _Enemies
{
    [Serializable]
    public class OrkSettings : Settings
    {
        [field: SerializeField]
        [field: Range(1, 100)]
        public float MeleeAttack { get; private set; }
        [field: SerializeField]
        [field: Range(1, 10)]
        public int Power { get; private set; }
    }
}