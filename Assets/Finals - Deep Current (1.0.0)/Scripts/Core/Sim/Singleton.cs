using UnityEngine;

namespace DeepCurrent
{
    // Things to remember:
    //  A scene service that the game may only have one of.
    //  Subclasses still do their own setup in Awake, they just call base.Awake() first.
    public abstract class Singleton<T> : MonoBehaviour where T : MonoBehaviour
    {
        public static T Instance { get; private set; }

        protected virtual void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Debug.LogWarning("[DEEPCURRENT] Duplicate " + typeof(T).Name + " in the scene, keeping the first one.");
                enabled = false;
                return;
            }
            Instance = (T)(object)this;
        }

        protected virtual void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }
    }
}
