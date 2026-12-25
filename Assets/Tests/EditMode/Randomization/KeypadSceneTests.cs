// Reads the authored scene in a disposable preview to enforce migration, mounting and UI contracts.
using System;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

namespace EscapeTheOffice.Randomization.Tests
{
    public sealed class KeypadSceneTests
    {
        private Scene scene;private Transform[] all;
        [SetUp] public void Setup(){scene=EditorSceneManager.OpenPreviewScene("Assets/Scenes/OfficeScene.unity");all=scene.GetRootGameObjects().SelectMany(r=>r.GetComponentsInChildren<Transform>(true)).ToArray();}
        [TearDown] public void Cleanup(){EditorSceneManager.ClosePreviewScene(scene);}

        [Test]
        public void MainExitRetainsOriginalScriptAndFiveAssignedTargets()
        {
            var exit=all.Single(t=>t.name=="ExitDoor");var component=exit.GetComponent(StartupFixture.GameplayType("LockedDoorInteractable"));
            Assert.That(exit.GetComponents<Component>().Length,Is.EqualTo(5));
            Assert.That(AssetDatabase.AssetPathToGUID("Assets/Scripts/LockedDoorInteractable.cs"),Is.EqualTo("725c25f92c283304dad3f9103fe2e472"));
            var so=new SerializedObject(component);
            foreach(var field in new[]{"playerInventory","requiredItem","doorRenderer","blockingCollider","feedbackUI"})Assert.That(so.FindProperty(field).objectReferenceValue,Is.Not.Null,field);
            Assert.That(so.FindProperty("requiredItem").objectReferenceValue,Is.SameAs(InspectionFixture.Asset("AccessCard")));
            Assert.That(so.FindProperty("doorRenderer").objectReferenceValue,Is.SameAs(exit.GetComponent<Renderer>()));
            Assert.That(so.FindProperty("blockingCollider").objectReferenceValue,Is.SameAs(exit.GetComponent<Collider>()));
        }
        [Test]
        public void ManagerDoorColliderFillsOpeningWithoutMovingMesh()
        {
            var door=all.Single(t=>t.name=="TEMP_ManagerDoorPlaceholder");
            Assert.That(door.position,Is.EqualTo(new Vector3(9.2f,1.09f,7.3f)));
            Assert.That(door.localScale,Is.EqualTo(new Vector3(1.18f,2.18f,.08f)));
            var collider=door.GetComponent<BoxCollider>();
            Assert.That(Vector3.Distance(collider.bounds.center,new Vector3(9.2f,1.1f,7.3f)),Is.LessThan(.0001f));
            Assert.That(Vector3.Distance(collider.bounds.size,new Vector3(1.2f,2.2f,.08f)),Is.LessThan(.0001f));
            Assert.That(collider.enabled&&!collider.isTrigger,Is.True);
            var so=new SerializedObject(door.GetComponent(StartupFixture.GameplayType("KeypadDoorController")));
            Assert.That(so.FindProperty("gameSession").objectReferenceValue,Is.Not.Null);
        }
        [Test]
        public void KeypadInteractionAndHitColliderShareMountedRoot()
        {
            var pad=all.Single(t=>t.name=="ManagersOfficeKeypad");
            Assert.That(pad.position,Is.EqualTo(new Vector3(8.25f,1.4f,7.16f)));
            Assert.That(pad.GetComponent<BoxCollider>().size,Is.EqualTo(new Vector3(.24f,.36f,.08f)));
            var so=new SerializedObject(pad.GetComponent(StartupFixture.GameplayType("KeypadInteractable")));
            Assert.That(so.FindProperty("controller").objectReferenceValue,Is.Not.Null);
            Assert.That(so.FindProperty("door").objectReferenceValue,Is.SameAs(all.Single(t=>t.name=="TEMP_ManagerDoorPlaceholder").GetComponent(StartupFixture.GameplayType("KeypadDoorController"))));
        }
        [Test]
        public void NestedModalIsSavedClosedWithTwelveButtonsAndNoExpectedPassword()
        {
            var ui=all.Single(t=>t.name=="KeypadCanvas");var so=new SerializedObject(ui.GetComponent(StartupFixture.GameplayType("KeypadUIController")));
            Assert.That(ui.parent.name,Is.EqualTo("InventoryCanvas"));
            Assert.That(((GameObject)so.FindProperty("panel").objectReferenceValue).activeSelf,Is.False);
            var digits=so.FindProperty("digitButtons");Assert.That(digits.arraySize,Is.EqualTo(10));
            for(int i=0;i<10;i++)Assert.That(digits.GetArrayElementAtIndex(i).objectReferenceValue.name,Is.EqualTo(i.ToString()));
            var texts=ui.GetComponentsInChildren(Type.GetType("TMPro.TMP_Text, Unity.TextMeshPro",true),true);
            Assert.That(texts.Any(t=>StartupFixture.Get<string>(t,"text")=="2051"),Is.False);
            Assert.That(ui.GetComponentsInChildren(Type.GetType("TMPro.TMP_InputField, Unity.TextMeshPro",true),true).Length,Is.Zero);
            Assert.That(StartupFixture.Get<string>(so.FindProperty("inputDisplay").objectReferenceValue,"text"),Is.EqualTo("____"));
        }
    }
}
