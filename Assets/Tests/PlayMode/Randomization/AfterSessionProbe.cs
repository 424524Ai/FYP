// Observes the session after its Awake but before default-order Spawn Point enable callbacks.
using System;
using UnityEngine;

namespace EscapeTheOffice.Randomization.Tests
{
    [DefaultExecutionOrder(-1999)]
    public sealed class AfterSessionProbe : MonoBehaviour
    {
        public Action Capture;
        private void Awake() => Capture?.Invoke();
    }
}
