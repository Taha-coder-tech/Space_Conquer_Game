// Location: Assets/Scripts/Core/ObjectPool.cs
using UnityEngine;
using System.Collections.Generic;

namespace SpaceConquest
{
    /// <summary>
    /// Generic object pooling system for reusing GameObjects
    /// Reduces garbage collection and improves performance
    /// </summary>
    /// <typeparam name="T">Component type to pool</typeparam>
    public class ObjectPool<T> where T : Component
    {
        // ═══════════════════════════════════════════
        // FIELDS
        // ═══════════════════════════════════════════
        
        private T prefab;
        private Transform parent;
        private Queue<T> pool;
        private List<T> activeObjects;
        private int maxSize;
        private bool autoExpand;
        
        // ═══════════════════════════════════════════
        // PROPERTIES
        // ═══════════════════════════════════════════
        
        public int PooledCount => pool.Count;
        public int ActiveCount => activeObjects.Count;
        public int TotalCount => PooledCount + ActiveCount;
        
        // ═══════════════════════════════════════════
        // CONSTRUCTOR
        // ═══════════════════════════════════════════
        
        /// <summary>
        /// Create a new object pool
        /// </summary>
        /// <param name="prefab">Prefab to instantiate</param>
        /// <param name="initialSize">Initial pool size</param>
        /// <param name="maxSize">Maximum pool size (0 = unlimited)</param>
        /// <param name="parent">Parent transform for pooled objects</param>
        /// <param name="autoExpand">Auto-expand pool when empty</param>
        public ObjectPool(T prefab, int initialSize = 10, int maxSize = 0, Transform parent = null, bool autoExpand = true)
        {
            this.prefab = prefab;
            this.parent = parent;
            this.maxSize = maxSize;
            this.autoExpand = autoExpand;
            
            pool = new Queue<T>();
            activeObjects = new List<T>();
            
            // Pre-populate pool
            for (int i = 0; i < initialSize; i++)
            {
                T obj = CreateObject();
                obj.gameObject.SetActive(false);
                pool.Enqueue(obj);
            }
        }
        
        // ═══════════════════════════════════════════
        // POOL OPERATIONS
        // ═══════════════════════════════════════════
        
        /// <summary>
        /// Get an object from the pool
        /// </summary>
        public T Get()
        {
            T obj;
            
            if (pool.Count > 0)
            {
                obj = pool.Dequeue();
            }
            else if (autoExpand && (maxSize == 0 || TotalCount < maxSize))
            {
                obj = CreateObject();
            }
            else
            {
                // Pool exhausted
                Debug.LogWarning($"[ObjectPool] Pool exhausted for {typeof(T).Name}");
                return null;
            }
            
            obj.gameObject.SetActive(true);
            activeObjects.Add(obj);
            
            return obj;
        }
        
        /// <summary>
        /// Get an object and set its position
        /// </summary>
        public T Get(Vector3 position)
        {
            T obj = Get();
            if (obj != null)
            {
                obj.transform.position = position;
            }
            return obj;
        }
        
        /// <summary>
        /// Get an object and set its position and rotation
        /// </summary>
        public T Get(Vector3 position, Quaternion rotation)
        {
            T obj = Get();
            if (obj != null)
            {
                obj.transform.position = position;
                obj.transform.rotation = rotation;
            }
            return obj;
        }
        
        /// <summary>
        /// Return an object to the pool
        /// </summary>
        public void Return(T obj)
        {
            if (obj == null) return;
            
            obj.gameObject.SetActive(false);
            
            if (parent != null)
            {
                obj.transform.SetParent(parent);
            }
            
            obj.transform.localPosition = Vector3.zero;
            obj.transform.localRotation = Quaternion.identity;
            
            activeObjects.Remove(obj);
            pool.Enqueue(obj);
        }
        
        /// <summary>
        /// Return all active objects to the pool
        /// </summary>
        public void ReturnAll()
        {
            for (int i = activeObjects.Count - 1; i >= 0; i--)
            {
                Return(activeObjects[i]);
            }
        }
        
        /// <summary>
        /// Create a new pooled object
        /// </summary>
        private T CreateObject()
        {
            T obj = Object.Instantiate(prefab, parent);
            obj.name = $"{prefab.name}_{TotalCount}";
            return obj;
        }
        
        /// <summary>
        /// Clear the entire pool and destroy all objects
        /// </summary>
        public void Clear()
        {
            // Destroy pooled objects
            while (pool.Count > 0)
            {
                T obj = pool.Dequeue();
                if (obj != null)
                {
                    Object.Destroy(obj.gameObject);
                }
            }
            
            // Destroy active objects
            foreach (T obj in activeObjects)
            {
                if (obj != null)
                {
                    Object.Destroy(obj.gameObject);
                }
            }
            
            activeObjects.Clear();
        }
        
        /// <summary>
        /// Warm up the pool by creating additional objects
        /// </summary>
        public void WarmUp(int count)
        {
            for (int i = 0; i < count && (maxSize == 0 || TotalCount < maxSize); i++)
            {
                T obj = CreateObject();
                obj.gameObject.SetActive(false);
                pool.Enqueue(obj);
            }
        }
    }
    
    /// <summary>
    /// Non-generic object pool for MonoBehaviours
    /// </summary>
    public class GameObjectPool
    {
        private GameObject prefab;
        private Transform parent;
        private Queue<GameObject> pool;
        private List<GameObject> activeObjects;
        private int maxSize;
        private bool autoExpand;
        
        public int PooledCount => pool.Count;
        public int ActiveCount => activeObjects.Count;
        
        public GameObjectPool(GameObject prefab, int initialSize = 10, int maxSize = 0, Transform parent = null, bool autoExpand = true)
        {
            this.prefab = prefab;
            this.parent = parent;
            this.maxSize = maxSize;
            this.autoExpand = autoExpand;
            
            pool = new Queue<GameObject>();
            activeObjects = new List<GameObject>();
            
            for (int i = 0; i < initialSize; i++)
            {
                GameObject obj = Object.Instantiate(prefab, parent);
                obj.SetActive(false);
                pool.Enqueue(obj);
            }
        }
        
        public GameObject Get()
        {
            GameObject obj;
            
            if (pool.Count > 0)
            {
                obj = pool.Dequeue();
            }
            else if (autoExpand && (maxSize == 0 || PooledCount + ActiveCount < maxSize))
            {
                obj = Object.Instantiate(prefab, parent);
            }
            else
            {
                return null;
            }
            
            obj.SetActive(true);
            activeObjects.Add(obj);
            return obj;
        }
        
        public void Return(GameObject obj)
        {
            if (obj == null) return;
            
            obj.SetActive(false);
            obj.transform.SetParent(parent);
            
            activeObjects.Remove(obj);
            pool.Enqueue(obj);
        }
        
        public void ReturnAll()
        {
            for (int i = activeObjects.Count - 1; i >= 0; i--)
            {
                Return(activeObjects[i]);
            }
        }
        
        public void Clear()
        {
            while (pool.Count > 0)
            {
                Object.Destroy(pool.Dequeue());
            }
            
            foreach (GameObject obj in activeObjects)
            {
                Object.Destroy(obj);
            }
            
            activeObjects.Clear();
        }
    }
}