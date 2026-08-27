using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

namespace _Enemies
{
    public class EnemySpawner : MonoBehaviour
    {
        private const float XOffset = 3f;
        private const int CountOfSameTypeEnemies = 3;

        [SerializeField] private Ork _orkPrefab;
        [SerializeField] private Elf _elfPrefab;
        [SerializeField] private Dragon _dragonPrefab;

        private float _xPosition = -18f;

        public void SpawnEnemies<TSettings>(List<TSettings> settingsList) where TSettings : Settings
        {
            if (settingsList.Count == 0)
            {
                Debug.LogError("No Ork settings found");
            }

            for (int i = 0; i < CountOfSameTypeEnemies; i++)
            {
                int index = Random.Range(0, settingsList.Count);
                Spawn(settingsList[index]);
            }
        }

        private void Spawn(Settings settings)
        {
            switch (settings)
            {
                case OrkSettings orkSettings:
                    Ork ork = Instantiate(_orkPrefab);
                    ork.transform.position = new Vector3(_xPosition + XOffset, 0f, 0f);
                    _xPosition += XOffset;
                    ork.Initialize(orkSettings);
                    break;

                case ElfSettings elfSettings:
                    Elf elf = Instantiate(_elfPrefab);
                    elf.transform.position = new Vector3(_xPosition + XOffset, 0f, 0f);
                    _xPosition += XOffset;
                    elf.Initialize(elfSettings);
                    break;

                case DragonSettings dragonSettings:
                    Dragon dragon = Instantiate(_dragonPrefab);
                    dragon.transform.position = new Vector3(_xPosition + XOffset, 0f, 0f);
                    _xPosition += XOffset;
                    dragon.Initialize(dragonSettings);
                    break;
            }
        }
    }
}