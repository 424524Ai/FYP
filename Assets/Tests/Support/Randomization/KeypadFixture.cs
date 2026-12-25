// Binds a keypad modal to the existing isolated inspection/session fixture without migrating assemblies.
using System;
using System.Linq;
using System.Reflection;
using UnityEngine;

namespace EscapeTheOffice.Randomization.Tests
{
    public sealed class KeypadFixture
    {
        public readonly InspectionFixture Inspection;
        public readonly Component Door, UI, Display, Feedback, EventSystem;
        public readonly GameObject Panel, UIObject;
        public readonly Component[] Digits;
        public readonly Component ClearButton, ConfirmButton;
        public readonly Renderer DoorRenderer;
        public readonly BoxCollider DoorCollider;
        private readonly CursorLockMode priorLock;
        private readonly bool priorVisible;

        public KeypadFixture(int seed=0)
        {
            priorLock=Cursor.lockState;priorVisible=Cursor.visible;
            Inspection=new InspectionFixture(seed);
            var root=Inspection.Startup.Root;
            var doorObject=GameObject.CreatePrimitive(PrimitiveType.Cube);doorObject.transform.SetParent(root.transform,false);doorObject.SetActive(false);
            DoorRenderer=doorObject.GetComponent<Renderer>();DoorCollider=doorObject.GetComponent<BoxCollider>();
            Door=doorObject.AddComponent(StartupFixture.GameplayType("KeypadDoorController"));
            StartupFixture.Set(Door,"doorRenderer",DoorRenderer);StartupFixture.Set(Door,"blockingCollider",DoorCollider);
            StartupFixture.Set(Door,"gameSession",Inspection.Startup.Session);doorObject.SetActive(true);
            EventSystem=Inspection.Child("EventSystem").AddComponent(Type.GetType("UnityEngine.EventSystems.EventSystem, UnityEngine.UI",true));
            UIObject=Inspection.Child("Keypad controller",true);UIObject.SetActive(false);
            Panel=Child("Panel",UIObject.transform);
            Display=Child("Input",Panel.transform).AddComponent(Type.GetType("TMPro.TextMeshProUGUI, Unity.TextMeshPro",true));
            Feedback=Child("Feedback",Panel.transform).AddComponent(Type.GetType("TMPro.TextMeshProUGUI, Unity.TextMeshPro",true));
            Digits=Enumerable.Range(0,10).Select(i=>Button("Digit "+i)).ToArray();ClearButton=Button("Clear");ConfirmButton=Button("Confirm");
            UI=UIObject.AddComponent(StartupFixture.GameplayType("KeypadUIController"));
            StartupFixture.Set(UI,"door",Door);StartupFixture.Set(UI,"panel",Panel);StartupFixture.Set(UI,"inputDisplay",Display);StartupFixture.Set(UI,"feedback",Feedback);
            var array=Array.CreateInstance(Type.GetType("UnityEngine.UI.Button, UnityEngine.UI",true),10);
            for(int i=0;i<10;i++)array.SetValue(Digits[i],i);
            StartupFixture.Set(UI,"digitButtons",array);StartupFixture.Set(UI,"clearButton",ClearButton);StartupFixture.Set(UI,"confirmButton",ConfirmButton);
            StartupFixture.Set(UI,"playerMovement",Inspection.Startup.Input[0]);StartupFixture.Set(UI,"playerLook",Inspection.Startup.Input[1]);
            StartupFixture.Set(UI,"playerInteraction",Inspection.Startup.Input[2]);StartupFixture.Set(UI,"inspection",Inspection.Controller);
            StartupFixture.Set(UI,"hotbar",Inspection.Startup.Hotbar);StartupFixture.Set(UI,"interactionCanvas",Inspection.InteractionCanvas);
            StartupFixture.Set(UI,"eventSystem",EventSystem);Panel.SetActive(false);UIObject.SetActive(true);
        }
        private GameObject Child(string name,Transform parent)
        {var go=new GameObject(name,typeof(RectTransform));go.transform.SetParent(parent,false);return go;}
        private Component Button(string name)
        {
            var go=Child(name,Panel.transform);var image=go.AddComponent(Type.GetType("UnityEngine.UI.Image, UnityEngine.UI",true));
            var button=go.AddComponent(Type.GetType("UnityEngine.UI.Button, UnityEngine.UI",true));
            button.GetType().GetProperty("targetGraphic").SetValue(button,image);return button;
        }
        public bool Open()=>(bool)UI.GetType().GetMethod("TryOpen").Invoke(UI,null);
        // Editor tests deliberately advance this guard; native frame timing belongs to approved runtime tests.
        public void AdvanceGuard()=>StartupFixture.Set(UI,"openedFrame",Time.frameCount-1);
        public void Digit(int d)=>UI.GetType().GetMethod("PressDigit").Invoke(UI,new object[]{d});
        public void Submit()=>UI.GetType().GetMethod("Submit").Invoke(UI,null);
        public void Close()=>UI.GetType().GetMethod("Close").Invoke(UI,null);
        public void Late()=>UI.GetType().GetMethod("LateUpdate",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(UI,null);
        public void Tick()=>UI.GetType().GetMethod("Update",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(UI,null);
        public bool IsOpen=>StartupFixture.Get<bool>(UI,"IsOpen");
        public string Input=>StartupFixture.Get<string>(UI,"Input");
        public string Message=>StartupFixture.Get<string>(Feedback,"text");
        public void Enter(string text){foreach(char digit in text)Digit(digit-'0');}
        public AsyncOperation Cleanup()
        {
            Close();Late();var operation=Inspection.Cleanup();Cursor.lockState=priorLock;Cursor.visible=priorVisible;return operation;
        }
    }
}
