using System.Collections.Generic;
using UnityEngine;

namespace ShatteredLight.Utils
{
    public class ObjectPool : MonoBehaviour
    {
        [SerializeField] private GameObject prefab;
        [SerializeField] private int initialSize = 10;
        [SerializeField] private bool expandable = true;

        private Queue<GameObject> _pool = new Queue<GameObject>();
        private Transform _container;

        private void Awake()
        {
            _container = new GameObject($"Pool_{prefab.name}").transform;
            _container.SetParent(transform);

            for (int i = 0; i < initialSize; i++)
                CreateInstance();
        }

        private GameObject CreateInstance()
        {
            var obj = Instantiate(prefab, _container);
            obj.SetActive(false);
            _pool.Enqueue(obj);
            return obj;
        }

        public GameObject Get(Vector3 position, Quaternion rotation)
        {
            GameObject obj;

            if (_pool.Count > 0)
                obj = _pool.Dequeue();
            else if (expandable)
                obj = CreateInstance();
            else
                return null;

            obj.transform.SetPositionAndRotation(position, rotation);
            obj.SetActive(true);
            return obj;
        }

        public void Return(GameObject obj)
        {
            obj.SetActive(false);
            obj.transform.SetParent(_container);
            _pool.Enqueue(obj);
        }
    }
}
