// Observes native activation immediately before GameSessionManager's -2000 Awake.
using System;
using UnityEngine;

namespace EscapeTheOffice.Randomization.Tests
{
    [DefaultExecutionOrder(-2001)]
    public sealed class BeforeSessionProbe : MonoBehaviour
    {
        public Action Capture;
        private void Awake() => Capture?.Invoke();
    }
}
