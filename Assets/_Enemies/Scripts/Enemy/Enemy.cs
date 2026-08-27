using System.Reflection;
using TMPro;
using UnityEngine;

namespace _Enemies
{
    public abstract class Enemy<T> : Enemy where T : class
    {
        [SerializeField] private TMP_Text _output;
        private T _enemySettings;

        public void Initialize(T settings)
        {
            _enemySettings = settings;
            ShowInfo();
        }

        protected virtual void ShowInfo()
        {
            _output.text = "";

            foreach (PropertyInfo property in typeof(T).GetProperties())
            {
                _output.text += property.Name + ": " + property.GetValue(_enemySettings) + "\n";
                //_output.text += property.Name + ": " + property.GetValue(this) + "\n";
            }
        }
    }

    public class Enemy : MonoBehaviour
    {
    }
}