// Binds the existing inspection controller in an isolated scene; tests call behaviour methods, not user input.
using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace EscapeTheOffice.Randomization.Tests
{
    public sealed class InspectionFixture
    {
        public readonly StartupFixture Startup;
        public readonly Component Controller;
        public readonly Component Inventory;
        public readonly Transform Pivot;
        public readonly GameObject Panel;
        public readonly GameObject InteractionCanvas;
        public readonly Camera Camera;
        private readonly List<UnityEngine.Object> owned = new List<UnityEngine.Object>();

        public InspectionFixture(int seed = 0)
        {
            Startup = new StartupFixture(seed);
            Controller = Startup.Input[3];
            Inventory = Child("Inventory").AddComponent(StartupFixture.GameplayType("Inventory"));
            Pivot = Child("ModelPivot").transform;
            Panel = Child("InspectionPanel"); Panel.SetActive(false);
            InteractionCanvas = Child("InteractionCanvas");
            Camera = Child("InspectionCamera").AddComponent<Camera>(); Camera.enabled = false;
            var viewport = Child("Viewport", true).AddComponent(Type.GetType("UnityEngine.UI.RawImage, UnityEngine.UI", true));
            var label = Child("ItemName", true).AddComponent(Type.GetType("TMPro.TextMeshProUGUI, Unity.TextMeshPro", true));
            StartupFixture.Set(Controller, "inventory", Inventory);
            StartupFixture.Set(Controller, "hotbar", Startup.Hotbar);
            StartupFixture.Set(Controller, "playerMovement", Startup.Input[0]);
            StartupFixture.Set(Controller, "playerLook", Startup.Input[1]);
            StartupFixture.Set(Controller, "playerInteraction", Startup.Input[2]);
            StartupFixture.Set(Controller, "interactionCanvas", InteractionCanvas);
            StartupFixture.Set(Controller, "inspectionPanel", Panel);
            StartupFixture.Set(Controller, "modelViewport", viewport);
            StartupFixture.Set(Controller, "dragViewport", viewport.transform);
            StartupFixture.Set(Controller, "itemName", label);
            StartupFixture.Set(Controller, "inspectionCamera", Camera);
            StartupFixture.Set(Controller, "modelPivot", Pivot);
            StartupFixture.Set(Controller, "gameSession", Startup.Session);
            Startup.Root.SetActive(true);
            Configure(Startup.Generate(seed));
        }

        public GameObject Child(string name, bool rect = false)
        {
            var child = rect ? new GameObject(name, typeof(RectTransform)) : new GameObject(name);
            child.transform.SetParent(Startup.Root.transform, false);
            return child;
        }

        public static ScriptableObject Asset(string name)
        {
#if UNITY_EDITOR
            return AssetDatabase.LoadAssetAtPath<ScriptableObject>("Assets/Items/" + name + ".asset");
#else
            throw new InvalidOperationException("These project-asset fixtures run in the Editor test runner.");
#endif
        }

        public void Configure(RunConfiguration config, bool ready = true)
        {
            StartupFixture.Set(Startup.Session, "<CurrentConfiguration>k__BackingField", config);
            StartupFixture.Set(Startup.Session, "<CurrentValidation>k__BackingField",
                new ConfigurationValidationResult(new string[0]));
            StartupFixture.Set(Startup.Session, "<IsReady>k__BackingField", ready);
        }

        public void Select(ScriptableObject item, bool dynamic)
        {
            Inventory.GetType().GetMethod("TryAddItem").Invoke(Inventory, new object[] { item });
            Bind(item, dynamic);
        }

        public void Bind(ScriptableObject item, bool dynamic, InspectionClueSource source = InspectionClueSource.LastTwoDigits)
        {
            var type = StartupFixture.GameplayType("InspectionClueBinding");
            var array = Array.CreateInstance(type, dynamic ? 1 : 0);
            if (dynamic)
            {
                var binding = Activator.CreateInstance(type);
                StartupFixture.Set(binding, "item", item);
                StartupFixture.Set(binding, "source", source);
                array.SetValue(binding, 0);
            }
            StartupFixture.Set(Controller, "clueBindings", array);
        }

        public bool Inspect() => (bool)Controller.GetType().GetMethod("TryInspectSelected").Invoke(Controller, null);

        public void CloseAndRestore()
        {
            Controller.GetType().GetMethod("CloseInspection").Invoke(Controller, null);
            Controller.GetType().GetMethod("LateUpdate", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(Controller, null);
        }

        public ScriptableObject ModifiedNote(Action<GameObject> change)
        {
            var data = UnityEngine.Object.Instantiate(Asset("DrawerNote")); owned.Add(data);
            var source = (GameObject)data.GetType().GetField("inspectionPrefab").GetValue(data);
            var model = UnityEngine.Object.Instantiate(source, Startup.Root.transform); owned.Add(model);
            change(model);
            StartupFixture.Set(data, "inspectionPrefab", model);
            return data;
        }

        public UnityEngine.AsyncOperation Cleanup()
        {
            CloseAndRestore();
            var cleanup = Startup.Cleanup();
            foreach (var value in owned)
                if (value != null)
                    if (Application.isPlaying) UnityEngine.Object.Destroy(value);
                    else UnityEngine.Object.DestroyImmediate(value);
            return cleanup;
        }
    }
}
