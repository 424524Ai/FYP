// Authors one stable, dedicated candidate; its Transform represents the world item's pivot pose.
using UnityEngine;

namespace EscapeTheOffice.Randomization.Unity
{
    [DisallowMultipleComponent]
    public sealed class ItemSpawnPoint : MonoBehaviour
    {
        [SerializeField] private string spawnPointId;
        [SerializeField] private ItemData dedicatedItem;
        [SerializeField] private string roomId;
        public string SpawnPointId => spawnPointId;
        public ItemData DedicatedItem => dedicatedItem;

        public SpawnCandidate ToCandidate()
        {
            return new SpawnCandidate(spawnPointId, dedicatedItem == null ? null : dedicatedItem.itemId, roomId);
        }
    }
}
