// Preflights all bindings and moves existing world items only; it never duplicates items or changes scale.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace EscapeTheOffice.Randomization.Unity
{
    [Serializable]
    public sealed class SceneItemBinding
    {
        public ItemData itemData;
        public Transform worldItem;
    }

    [DisallowMultipleComponent]
    public sealed class ItemSpawner : MonoBehaviour
    {
        [SerializeField] private ItemSpawnPoint[] spawnPoints = new ItemSpawnPoint[0];
        [SerializeField] private SceneItemBinding[] items = new SceneItemBinding[0];

        public SpawnCatalogue CaptureCatalogue()
        {
            if (spawnPoints == null || spawnPoints.Any(p => p == null))
                throw new InvalidOperationException("Spawn Point references are missing.");
            if (items == null || items.Length == 0 || items.Any(i => i == null || i.itemData == null))
                throw new InvalidOperationException("Item bindings are missing.");
            return new SpawnCatalogue(spawnPoints.Select(p => p.ToCandidate()),
                items.Select(i => i.itemData.itemId));
        }

        private sealed class Placement
        {
            public Transform Target;
            public Vector3 Position;
            public Quaternion Rotation;
            public Vector3 OriginalPosition;
            public Quaternion OriginalRotation;
        }

        public bool TryPreflight(RunConfiguration config, out string error)
        {
            List<Placement> plan;
            return TryBuildPlan(config, out plan, out error);
        }

        private bool TryBuildPlan(RunConfiguration config, out List<Placement> plan, out string error)
        {
            error = null;
            plan = new List<Placement>();
            try
            {
                var catalogue = CaptureCatalogue();
                var validation = RunConfigurationValidator.Validate(config, catalogue);
                if (!validation.IsValid) throw new InvalidOperationException(string.Join(" ", validation.Errors));
                if (items.Select(i => i.worldItem).Distinct().Count() != items.Length)
                    throw new InvalidOperationException("World item targets must be unique.");
                // Resolve every target before the first Transform mutation.
                foreach (var assignment in config.Placements)
                {
                    var binding = items.First(i => i.itemData.itemId == assignment.ItemId);
                    var point = spawnPoints.First(p => p.SpawnPointId == assignment.SpawnPointId);
                    if (binding.worldItem == null || !binding.worldItem.gameObject.activeInHierarchy ||
                        binding.worldItem.GetComponent<ItemPickup>() == null ||
                        binding.worldItem.GetComponent<Collider>() == null ||
                        !binding.worldItem.GetComponent<Collider>().enabled)
                        throw new InvalidOperationException("World pickup binding is unavailable.");
                    // Early session Awake precedes default-order OnEnable; check eligibility, not callback state.
                    if (point.DedicatedItem != binding.itemData || !point.enabled || !point.gameObject.activeInHierarchy ||
                        point.gameObject.scene != binding.worldItem.gameObject.scene ||
                        !Finite(point.transform.position) || !Finite(point.transform.rotation))
                        throw new InvalidOperationException("Spawn Point binding or pose is invalid.");
                    plan.Add(new Placement
                    {
                        Target = binding.worldItem,
                        Position = point.transform.position,
                        Rotation = point.transform.rotation,
                        OriginalPosition = binding.worldItem.position,
                        OriginalRotation = binding.worldItem.rotation
                    });
                }
            }
            catch (Exception exception)
            {
                error = exception.Message;
                return false;
            }
            return true;
        }

        public bool TryApply(RunConfiguration config, out string error)
        {
            error = null;
            if (!Application.isPlaying)
            {
                error = "Placement is runtime-only; Edit Mode previews never move scene items.";
                return false;
            }
            List<Placement> plan;
            if (!TryBuildPlan(config, out plan, out error)) return false;
            try
            {
                foreach (var placement in plan)
                    placement.Target.SetPositionAndRotation(placement.Position, placement.Rotation);
                return true;
            }
            catch (Exception exception)
            {
                foreach (var placement in plan)
                    if (placement.Target != null)
                        placement.Target.SetPositionAndRotation(placement.OriginalPosition, placement.OriginalRotation);
                error = "Placement failed and was rolled back: " + exception.Message;
                return false;
            }
        }

        private static bool Finite(Vector3 v)
        {
            return !float.IsNaN(v.x) && !float.IsInfinity(v.x) &&
                !float.IsNaN(v.y) && !float.IsInfinity(v.y) &&
                !float.IsNaN(v.z) && !float.IsInfinity(v.z);
        }

        private static bool Finite(Quaternion q)
        {
            return !float.IsNaN(q.x) && !float.IsInfinity(q.x) &&
                !float.IsNaN(q.y) && !float.IsInfinity(q.y) &&
                !float.IsNaN(q.z) && !float.IsInfinity(q.z) &&
                !float.IsNaN(q.w) && !float.IsInfinity(q.w) &&
                q.x * q.x + q.y * q.y + q.z * q.z + q.w * q.w > 0.0001f;
        }
    }
}
