// Holds explicitly approved release seeds; generation and tests never populate this asset.
using System;
using UnityEngine;

namespace EscapeTheOffice.Randomization.Unity
{
    [CreateAssetMenu(fileName = "ApprovedSeedPool", menuName = "Escape the Office/Approved Seed Pool")]
    public sealed class ApprovedSeedPool : ScriptableObject
    {
        [SerializeField] private int generatorVersion = ConfigurationVersions.Generator;
        [SerializeField] private int rulesVersion = ConfigurationVersions.Rules;
        [SerializeField] private int catalogueVersion = ConfigurationVersions.Catalogue;
        [SerializeField] private int[] seeds = new int[0];

        public int[] GetCompatibleSeeds()
        {
            if (generatorVersion != ConfigurationVersions.Generator ||
                rulesVersion != ConfigurationVersions.Rules ||
                catalogueVersion != ConfigurationVersions.Catalogue)
                throw new InvalidOperationException("Approved Seed Pool versions require revalidation.");
            return seeds == null ? new int[0] : (int[])seeds.Clone();
        }
    }
}
