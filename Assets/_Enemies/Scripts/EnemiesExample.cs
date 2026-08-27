using System.Collections.Generic;
using UnityEngine;

namespace _Enemies
{
    public class EnemiesExample : MonoBehaviour
    {
        [SerializeField] private EnemySpawner _enemySpawner;

        [SerializeField] private List<OrkSettings> _orkSettingsList;
        [SerializeField] private List<ElfSettings> _elfSettingsList;
        [SerializeField] private List<DragonSettings> _dragonSettingsList;

        private void Awake()
        {
            _enemySpawner.SpawnEnemies(_orkSettingsList);
            _enemySpawner.SpawnEnemies(_elfSettingsList);
            _enemySpawner.SpawnEnemies(_dragonSettingsList);
        }
    }
}