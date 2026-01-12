using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Pool;
using Object = UnityEngine.Object;

namespace Runtime.Utils
{
    public class GameObjectPool<T> : IObjectPool<T> where T : MonoBehaviour
    {
        private readonly List<T> _activeObjects = new();
        private readonly IObjectPool<T> _pool;
        private readonly T _prefab;
        private Transform _poolParent;

        public GameObjectPool(T prefab, Transform poolParent = null, int maxSize = 100)
        {
            _prefab = prefab;
            _poolParent = poolParent;
            _pool = new ObjectPool<T>(CreateSync, OnGetObject, OnReleaseObject, null, false, 0, maxSize);
        }

        public bool UseSetActiveOnStateChange { get; set; } = true;
        public bool ReturnToParentOnRelease { get; set; } = true;

        public int CountInactive => _pool.CountInactive;

        public PooledObject<T> Get(out T v) => _pool.Get(out v);

        public T Get() => _pool.Get();

        public void Release(T element) => _pool.Release(element);

        public void Clear() => _pool.Clear();

        public async UniTask InitializeAsync(int initialCount)
        {
            CreateParentIfNeeded();

            for (int i = 0; i < initialCount; i++)
            {
                T poolElement = await CreateAsync();
                poolElement.transform.SetParent(_poolParent, false);
                _pool.Release(poolElement);
            }
        }

        public void InitializeSync(int initialCount)
        {
            CreateParentIfNeeded();

            for (int i = 0; i < initialCount; i++)
            {
                T poolElement = CreateSync();
                poolElement.transform.SetParent(_poolParent, false);
                _pool.Release(poolElement);
            }
        }

        private void CreateParentIfNeeded()
        {
            if (_poolParent == null)
            {
                string typeName = typeof(T).Name;
                _poolParent = new GameObject($"Pool_{typeName}").transform;
            }
        }

        public void ReleaseAll()
        {
            for (int i = _activeObjects.Count - 1; i >= 0; i--)
            {
                Release(_activeObjects[i]);
            }
        }

        private T CreateSync()
        {
            T result = Object.Instantiate(_prefab, _poolParent);
            return result;
        }

        private async UniTask<T> CreateAsync()
        {
            AsyncInstantiateOperation<T> operation = Object.InstantiateAsync(_prefab);
            T[] result = await operation.ToUniTask();
            return result[0];
        }

        private void OnReleaseObject(T view)
        {
            if (UseSetActiveOnStateChange)
            {
                view.gameObject.SetActive(false);
            }

            if (ReturnToParentOnRelease && _poolParent != null)
            {
                view.transform.SetParent(_poolParent, false);
            }

            _activeObjects.Remove(view);
        }

        private void OnGetObject(T view)
        {
            if (UseSetActiveOnStateChange)
            {
                view.gameObject.SetActive(true);
            }

            _activeObjects.Add(view);
        }
    }
}
