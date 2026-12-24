// Clones authored drawer geometry into an isolated fixture and rebinds every external gameplay reference.
using System;
using System.Collections;
using System.Linq;
using System.Reflection;
using UnityEngine;
using UnityEngine.SceneManagement;
#if UNITY_EDITOR
using UnityEditor.SceneManagement;
#endif

namespace EscapeTheOffice.Randomization.Tests
{
    public sealed class DrawerFixture
    {
        public readonly InspectionFixture Inspection;
        public readonly GameObject Drawer;
        public readonly Component Controller;
        public readonly Transform Moving;
        public readonly GameObject Note;
        public readonly Component Pickup;
        public readonly Component Message;
        public readonly ScriptableObject Key;
        public static readonly Vector3 Offset = new Vector3(1000, 0, 1000);

        public DrawerFixture()
        {
            var scene = SceneManager.GetSceneByPath("Assets/Scenes/OfficeScene.unity");
            bool closeSource = false;
#if UNITY_EDITOR
            // Test Runner replaces the active scene; read the saved scene in a disposable preview instead.
            if (!scene.isLoaded && !Application.isPlaying)
            {
                scene = EditorSceneManager.OpenPreviewScene("Assets/Scenes/OfficeScene.unity");
                closeSource = true;
            }
#endif
            if (!scene.isLoaded) throw new InvalidOperationException("Load OfficeScene before creating the authored drawer fixture.");
            try
            {
            var source = scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<Transform>(true))
                .Single(t => t.name == "LockedDrawer");
            Inspection = new InspectionFixture();
            Drawer = UnityEngine.Object.Instantiate(source.gameObject, Inspection.Startup.Root.transform);
            Drawer.name = "Isolated authored drawer";
            Drawer.transform.position = source.position + Offset;
            Controller = Drawer.GetComponentsInChildren(StartupFixture.GameplayType("LockedDrawerInteractable"), true).Single();
            Moving = Field<Transform>(Controller, "movingDrawer");
            Note = Field<GameObject>(Controller, "drawerNote");
            if (!Moving.IsChildOf(Drawer.transform) || !Note.transform.IsChildOf(Moving))
                throw new InvalidOperationException("Cloned drawer references were not remapped internally.");
            Pickup = Note.GetComponent(StartupFixture.GameplayType("ItemPickup"));
            Key = InspectionFixture.Asset("DrawerKey");
            var messageObject = Inspection.Child("Feedback", true);
            Message = messageObject.AddComponent(Type.GetType("TMPro.TextMeshProUGUI, Unity.TextMeshPro", true));
            var feedback = messageObject.AddComponent(StartupFixture.GameplayType("InteractionFeedbackUI"));
            StartupFixture.Set(feedback, "messageText", Message);
            StartupFixture.Set(Controller, "playerInventory", Inspection.Inventory);
            StartupFixture.Set(Controller, "requiredKey", Key);
            StartupFixture.Set(Controller, "feedbackUI", feedback);
            StartupFixture.Set(Pickup, "playerInventory", Inspection.Inventory);
            }
            finally
            {
#if UNITY_EDITOR
                if (closeSource) EditorSceneManager.ClosePreviewScene(scene);
#endif
            }
        }

        public bool Unlocked => StartupFixture.Get<bool>(Controller, "IsUnlocked");
        public string Feedback => StartupFixture.Get<string>(Message, "text");
        public IList Items => (IList)Inspection.Inventory.GetType().GetField("items", BindingFlags.Instance | BindingFlags.NonPublic)
            .GetValue(Inspection.Inventory);
        public void Add(ScriptableObject item) => Inspection.Inventory.GetType().GetMethod("TryAddItem").Invoke(Inspection.Inventory, new object[] { item });
        public void Interact() => Controller.GetType().GetMethod("Interact").Invoke(Controller, null);
        public void CollectNote() => Pickup.GetType().GetMethod("Interact").Invoke(Pickup, null);
        public AsyncOperation Cleanup() => Inspection.Cleanup();
        private static T Field<T>(object target, string field) => (T)target.GetType()
            .GetField(field, BindingFlags.Instance | BindingFlags.NonPublic).GetValue(target);
    }
}
