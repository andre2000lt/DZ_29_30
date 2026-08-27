using System;
using UnityEngine;

namespace _Enemies
{
    [Serializable]
    public class ElfSettings : Settings
    {
        [field: SerializeField]
        [field: Range(1, 100)]
        public float RangeAttack { get; private set; }
        [field: SerializeField]
        [field: Range(1, 50)]
        public float Range { get; private set; }
        [field: SerializeField]
        [field: Range(1, 10)]
        public int Intellect { get; private set; }
    }
}