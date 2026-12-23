// Records the default-order enable phase without replacing the real ItemSpawnPoint component.
using System;
using UnityEngine;

namespace EscapeTheOffice.Randomization.Tests
{
    public sealed class SpawnEnableProbe : MonoBehaviour
    {
        public Action Capture;
        private void OnEnable() => Capture?.Invoke();
    }
}
