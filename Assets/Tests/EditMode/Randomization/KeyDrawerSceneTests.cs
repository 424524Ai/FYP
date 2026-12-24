// Reads a disposable copy of the saved scene to catch authored binding, leakage and version regressions.
using System;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

namespace EscapeTheOffice.Randomization.Tests
{
    public sealed class KeyDrawerSceneTests
    {
        private Scene scene;
        private Transform[] all;

        [SetUp]
        public void SetUp()
        {
            scene = EditorSceneManager.OpenPreviewScene("Assets/Scenes/OfficeScene.unity");
            all = scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<Transform>(true)).ToArray();
        }

        [TearDown]
        public void TearDown() => EditorSceneManager.ClosePreviewScene(scene);

        [Test]
        public void ExactlyOneFixedNoteIsSavedInactiveAndBlank()
        {
            var note = all.Single(t => t.name == "DrawerNoteObject");
            Assert.That(note.gameObject.activeSelf, Is.False);
            Assert.That(note.GetComponentsInChildren(Type.GetType("TMPro.TMP_Text, Unity.TextMeshPro", true), true).Length, Is.Zero);
            var pickup = note.GetComponent(StartupFixture.GameplayType("ItemPickup"));
            Assert.That(new SerializedObject(pickup).FindProperty("itemData").objectReferenceValue, Is.SameAs(InspectionFixture.Asset("DrawerNote")));
        }

        [Test]
        public void ElevenPointsAndThreeCanonicalBindingsExcludeFixedNote()
        {
            var spawner = all.Select(t => t.GetComponent(StartupFixture.GameplayType("EscapeTheOffice.Randomization.Unity.ItemSpawner"))).Single(c => c != null);
            var so = new SerializedObject(spawner);
            Assert.That(so.FindProperty("spawnPoints").arraySize, Is.EqualTo(11));
            Assert.That(so.FindProperty("items").arraySize, Is.EqualTo(3));
            Assert.That(so.FindProperty("items").GetArrayElementAtIndex(0).FindPropertyRelative("itemData").objectReferenceValue, Is.SameAs(InspectionFixture.Asset("AccessCard")));
            Assert.That(so.FindProperty("items").GetArrayElementAtIndex(1).FindPropertyRelative("itemData").objectReferenceValue, Is.SameAs(InspectionFixture.Asset("DrawerKey")));
        }

        [Test]
        public void NoteBindingUsesCanonicalDataAndCurrentSession()
        {
            var controller = all.Select(t => t.GetComponent(StartupFixture.GameplayType("ItemInspectionController"))).Single(c => c != null);
            var so = new SerializedObject(controller);
            Assert.That(so.FindProperty("gameSession").objectReferenceValue, Is.Not.Null);
            Assert.That(so.FindProperty("clueBindings").arraySize, Is.EqualTo(2));
            var binding = so.FindProperty("clueBindings").GetArrayElementAtIndex(0);
            Assert.That(binding.FindPropertyRelative("item").objectReferenceValue, Is.SameAs(InspectionFixture.Asset("DrawerNote")));
            Assert.That(binding.FindPropertyRelative("source").enumValueIndex, Is.EqualTo((int)InspectionClueSource.LastTwoDigits));
        }

        [Test]
        public void AuthoredPositionsAndDevelopmentSeedRemainSafe()
        {
            var session = all.Select(t => t.GetComponent(StartupFixture.GameplayType("EscapeTheOffice.Randomization.Unity.GameSessionManager"))).Single(c => c != null);
            var so = new SerializedObject(session);
            Assert.That(so.FindProperty("startupMode").enumValueIndex, Is.EqualTo((int)SeedMode.DevelopmentCandidate));
            Assert.That(so.FindProperty("developmentSeed").intValue, Is.Zero);
            Assert.That(all.Single(t => t.name == "AccessCardObject").position, Is.EqualTo(new Vector3(3, .755f, 1.75f)));
            Assert.That(all.Single(t => t.name == "DrawerKeyObject").position, Is.EqualTo(new Vector3(3.1f, .76f, -2.65f)));
            Assert.That(all.Single(t => t.name == "TEMP_ManagerDoorPlaceholder").gameObject.activeSelf, Is.True);
        }

        [Test]
        public void EmptyPoolIsCurrentAndOldMetadataIsRejected()
        {
            var pool = AssetDatabase.LoadAssetAtPath<ScriptableObject>("Assets/Settings/Randomization/ApprovedSeedPool.asset");
            var getter = pool.GetType().GetMethod("GetCompatibleSeeds");
            Assert.That(((int[])getter.Invoke(pool, null)).Length, Is.Zero);
            var old = UnityEngine.Object.Instantiate(pool);
            try
            {
                StartupFixture.Set(old, "rulesVersion", 1);
                var error = Assert.Throws<TargetInvocationException>(() => getter.Invoke(old, null));
                Assert.That(error.InnerException, Is.TypeOf<InvalidOperationException>());
            }
            finally { UnityEngine.Object.DestroyImmediate(old); }
        }

        [Test]
        public void PrintedFaceStartsTowardInspectionCamera()
        {
            var item = InspectionFixture.Asset("DrawerNote");
            var prefab = (GameObject)item.GetType().GetField("inspectionPrefab").GetValue(item);
            var anchor = prefab.transform.Find("InspectionTextAnchor");
            var normal = Quaternion.Euler(65, 0, 0) * anchor.localRotation * Vector3.back;
            var up = Quaternion.Euler(65, 0, 0) * anchor.localRotation * Vector3.up;
            Assert.That(Vector3.Dot(normal, Vector3.back), Is.GreaterThan(.9f));
            Assert.That(Vector3.Dot(up, Vector3.up), Is.GreaterThan(.9f));
        }
    }
}
