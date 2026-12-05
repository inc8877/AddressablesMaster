using System;
using UnityEngine;

namespace AddressablesMaster
{
    [DisallowMultipleComponent]
    public class ReleaseHandleOnDestroy : MonoBehaviour
    {
        public void OnDestroy()
        {
            OnDestroyEvent?.Invoke();
        }

        public event Action OnDestroyEvent;

        // In the editor GetComponent returns a fake null that ?? treats as a live component
        public static ReleaseHandleOnDestroy GetOrAdd(GameObject target) =>
            target.TryGetComponent(out ReleaseHandleOnDestroy trigger) ? trigger : target.AddComponent<ReleaseHandleOnDestroy>();
    }
}