using System.Collections.Generic;
using UnityEngine;

namespace DeepCurrent
{
    // Things to remember:
    //  One pool per prefab.
    //  The HTML build kept every bullet in an array and recycled it; this is the same idea with GameObjects, so nothing allocates during a wave.
    public class ObjectPool
    {
        readonly GameObject template;
        readonly Transform parent;
        readonly Stack<GameObject> free = new Stack<GameObject>();

        public int LiveCount { get; private set; }

        public ObjectPool(GameObject prefab, Transform poolParent, int prewarm)
        {
            template = prefab;
            parent = poolParent;

            for (int i = 0; i < prewarm; i++) free.Push(Create());
        }

        GameObject Create()
        {
            GameObject instance = Object.Instantiate(template, parent);
            instance.name = template.name;
            instance.SetActive(false);
            return instance;
        }

        public GameObject Get()
        {
            GameObject instance = free.Count > 0 ? free.Pop() : Create();
            instance.SetActive(true);
            LiveCount++;
            return instance;
        }

        public void Release(GameObject instance)
        {
            if (instance == null) return;

            // A body handed back twice would sit in the free stack twice, and the next two Get calls would hand the same object to two owners.
            // Releasing is idempotent.
            if (free.Contains(instance)) return;

            instance.SetActive(false);
            free.Push(instance);
            if (LiveCount > 0) LiveCount--;
        }
    }
}
