// Prepared runtime integration: native startup plus production interaction methods; manual keyboard QA stays separate.
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
#if UNITY_EDITOR
using UnityEditor.SceneManagement;
#endif

namespace EscapeTheOffice.Randomization.Tests
{
    public sealed class KeyAndDrawerRuntimeTests
    {
        private StartupFixture placement;
        private DrawerFixture drawer;
        private bool ownsSource;
        private Scene source;

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            if (drawer != null) { var cleanup = drawer.Cleanup(); drawer = null; if (cleanup != null) yield return cleanup; }
            if (placement != null) { var cleanup = placement.Cleanup(); placement = null; if (cleanup != null) yield return cleanup; }
            if (ownsSource && source.isLoaded) yield return SceneManager.UnloadSceneAsync(source);
            ownsSource = false;
        }

        [TestCase(0, RoomIds.Reception)]
        [TestCase(1, RoomIds.Reception)]
        [TestCase(5, RoomIds.OpenOffice)]
        public void RealStartupPlacesBothOriginalItems(int seed, string expectedKeyRoom)
        {
            Assert.That(Application.isPlaying, Is.True);
            placement = new StartupFixture(seed);
            var key = placement.AddDrawerKeyCandidates();
            var expected = placement.Generate(seed);
            placement.Root.SetActive(true);
            Assert.That(placement.Ready, Is.True, placement.Error);
            var current = StartupFixture.Get<RunConfiguration>(placement.Session, "CurrentConfiguration");
            Assert.That(current.Placements.Single(p => p.ItemId == ItemIds.DrawerKey).RoomId, Is.EqualTo(expectedKeyRoom));
            var points = placement.Root.GetComponentsInChildren(StartupFixture.GameplayType("EscapeTheOffice.Randomization.Unity.ItemSpawnPoint"));
            var point = points.Single(p => StartupFixture.Get<string>(p, "SpawnPointId") == expected.Placements[1].SpawnPointId);
            Assert.That(key.position, Is.EqualTo(point.transform.position));
            Assert.That(placement.Root.GetComponentsInChildren(StartupFixture.GameplayType("ItemPickup")).Length, Is.EqualTo(2));
        }

        [UnityTest]
        public IEnumerator KeyToNoteToInspectionUsesCurrentSessionClue()
        {
            yield return LoadSource();
            drawer = new DrawerFixture();
            drawer.Add(drawer.Key); drawer.Interact();
            Assert.That(drawer.Unlocked, Is.True);
            Assert.That(drawer.Note.activeInHierarchy, Is.True);
            drawer.CollectNote(); drawer.CollectNote(); drawer.Interact();
            Assert.That(drawer.Items.Count, Is.EqualTo(2));
            Assert.That(drawer.Items[0], Is.SameAs(drawer.Key));
            Assert.That(drawer.Note.activeSelf, Is.False);
            drawer.Inspection.Inventory.GetType().GetMethod("CycleSelection").Invoke(drawer.Inspection.Inventory, new object[] { 1 });
            drawer.Inspection.Bind(InspectionFixture.Asset("DrawerNote"), true);
            var session = source.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren(StartupFixture.GameplayType("EscapeTheOffice.Randomization.Unity.GameSessionManager"))).Single();
            var configuration = StartupFixture.Get<RunConfiguration>(session, "CurrentConfiguration");
            drawer.Inspection.Configure(configuration);
            Assert.That(drawer.Inspection.Inspect(), Is.True);
            var text = drawer.Inspection.Pivot.GetComponentsInChildren(System.Type.GetType("TMPro.TextMeshPro, Unity.TextMeshPro", true)).Single();
            Assert.That(StartupFixture.Get<string>(text, "text"), Does.EndWith("Last two digits: " + configuration.LastTwoDigits));
            drawer.Inspection.CloseAndRestore();
            Assert.That(drawer.Inspection.Inspect(), Is.True);
            drawer.Inspection.CloseAndRestore();
            Assert.That(drawer.Inspection.Startup.HotbarInput, Is.True);
            Assert.That(drawer.Inspection.Startup.Input.Take(3).All(c => c.enabled), Is.True);
        }

        [UnityTest]
        public IEnumerator FullInventoryDoesNotRemoveUnlockedNote()
        {
            yield return LoadSource();
            drawer = new DrawerFixture();
            for (int i = 0; i < 6; i++) drawer.Add(drawer.Key);
            drawer.Interact(); drawer.CollectNote();
            Assert.That(drawer.Unlocked, Is.True);
            Assert.That(drawer.Note.activeInHierarchy, Is.True);
            Assert.That(drawer.Items.Count, Is.EqualTo(6));
        }

        [UnityTest]
        public IEnumerator MissingKeyCannotRevealOrCollectNote()
        {
            yield return LoadSource();
            drawer = new DrawerFixture(); drawer.Interact(); drawer.CollectNote();
            Assert.That(drawer.Unlocked, Is.False);
            Assert.That(drawer.Note.activeInHierarchy, Is.False);
            Assert.That(drawer.Items.Count, Is.Zero);
        }

        private IEnumerator LoadSource()
        {
            source = SceneManager.GetSceneByPath("Assets/Scenes/OfficeScene.unity");
            if (source.isLoaded) yield break;
#if UNITY_EDITOR
            ownsSource = true;
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/OfficeScene.unity", new LoadSceneParameters(LoadSceneMode.Additive));
            source = SceneManager.GetSceneByPath("Assets/Scenes/OfficeScene.unity");
#else
            Assert.Ignore("Run these project-asset integration cases in the Editor Play Mode test runner.");
#endif
        }
    }
}
