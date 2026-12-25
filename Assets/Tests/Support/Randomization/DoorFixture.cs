// Builds authenticated door fixtures with inherited private bindings before native initialization.
using System;
using System.Linq;
using UnityEngine;

namespace EscapeTheOffice.Randomization.Tests
{
    public sealed class DoorFixture
    {
        public readonly StartupFixture Startup;
        public readonly Component Inventory, Feedback, Label, Door;
        public readonly GameObject DoorObject;
        public readonly Renderer Renderer;
        public readonly BoxCollider Collider;

        public DoorFixture(string type = "LockedDoorInteractable", int seed = 0, bool activate = true)
        {
            Startup = new StartupFixture(seed);
            Inventory = Child("Inventory").AddComponent(StartupFixture.GameplayType("Inventory"));
            var feedback = Child("Feedback",true);
            Label = feedback.AddComponent(Type.GetType("TMPro.TextMeshProUGUI, Unity.TextMeshPro",true));
            Feedback = feedback.AddComponent(StartupFixture.GameplayType("InteractionFeedbackUI"));
            StartupFixture.Set(Feedback,"messageText",Label);
            DoorObject = GameObject.CreatePrimitive(PrimitiveType.Cube);
            DoorObject.name="Isolated door";DoorObject.transform.SetParent(Startup.Root.transform,false);
            Renderer=DoorObject.GetComponent<Renderer>();Collider=DoorObject.GetComponent<BoxCollider>();
            Door=DoorObject.AddComponent(StartupFixture.GameplayType(type));
            StartupFixture.Set(Door,"doorRenderer",Renderer);StartupFixture.Set(Door,"blockingCollider",Collider);
            if(type=="LockedDoorInteractable")
            {
                StartupFixture.Set(Door,"playerInventory",Inventory);
                StartupFixture.Set(Door,"requiredItem",Startup.Canonical);
                StartupFixture.Set(Door,"feedbackUI",Feedback);
            }
            else StartupFixture.Set(Door,"gameSession",Startup.Session);
            if(activate)Startup.Root.SetActive(true);
        }
        public GameObject Child(string name,bool rect=false)
        {
            var go=rect?new GameObject(name,typeof(RectTransform)):new GameObject(name);
            go.transform.SetParent(Startup.Root.transform,false);return go;
        }
        public bool Unlocked=>StartupFixture.Get<bool>(Door,"IsUnlocked");
        public bool Reset()=>(bool)Door.GetType().GetMethod("ResetForRun").Invoke(Door,null);
        public void Add(UnityEngine.Object item)=>Inventory.GetType().GetMethod("TryAddItem").Invoke(Inventory,new object[]{item});
        public void Interact()=>Door.GetType().GetMethod("Interact").Invoke(Door,null);
        public string Message=>StartupFixture.Get<string>(Label,"text");
        public AsyncOperation Cleanup()=>Startup.Cleanup();
    }
}
