// Supplies complete serialized computer dependencies before early session Awake in isolated startup fixtures.
using System;
using System.Linq;
using UnityEngine;

namespace EscapeTheOffice.Randomization.Tests
{
    public sealed class ComputerStartupBindings
    {
        public readonly Component Controller, UI, Reference, Target, Door, EventSystem;
        public readonly Texture2D Logo;
        public ComputerStartupBindings(StartupFixture f)
        {
            var root=f.Root.transform;
            Controller=Child("Computer session fixture",root,false).AddComponent(StartupFixture.GameplayType("ComputerPuzzleController"));
            var door=GameObject.CreatePrimitive(PrimitiveType.Cube);door.transform.SetParent(root,false);
            Door=door.AddComponent(StartupFixture.GameplayType("KeypadDoorController"));
            StartupFixture.Set(Door,"doorRenderer",door.GetComponent<Renderer>());StartupFixture.Set(Door,"blockingCollider",door.GetComponent<Collider>());StartupFixture.Set(Door,"gameSession",f.Session);
            var uiObject=Child("Computer startup UI",root);var panel=Child("Panel",uiObject.transform);var board=Child("Board",panel.transform);var reward=Child("Reward",panel.transform);
            var text=reward.AddComponent(Type.GetType("TMPro.TextMeshProUGUI, Unity.TextMeshPro",true));
            var buttons=Enumerable.Range(0,9).Select(i=>Button("Cell "+i,board.transform)).ToArray();
            var images=buttons.Select(b=>Child("Tile",b.transform).AddComponent(Type.GetType("UnityEngine.UI.RawImage, UnityEngine.UI",true))).ToArray();
            var reset=Button("Reset",panel.transform);var exit=Button("Exit",panel.transform);
            var eventType=Type.GetType("UnityEngine.EventSystems.EventSystem, UnityEngine.UI",true);
            // A loaded authored scene already owns the runtime EventSystem; do not create a competing one.
            EventSystem=Application.isPlaying?Resources.FindObjectsOfTypeAll(eventType).Cast<Component>()
                .FirstOrDefault(c=>c.gameObject.scene.IsValid()&&c.gameObject.activeInHierarchy&&((Behaviour)c).enabled):null;
            if(EventSystem==null)EventSystem=Child("Computer EventSystem",root).AddComponent(eventType);
            Logo=new Texture2D(6,6);Reference=Child("Logo reference",root).AddComponent(Type.GetType("UnityEngine.UI.RawImage, UnityEngine.UI",true));
            Reference.GetType().GetProperty("texture").SetValue(Reference,Logo);
            var target=Child("Computer hit target",root,false);target.AddComponent<BoxCollider>();Target=target.AddComponent(StartupFixture.GameplayType("ComputerPuzzleInteractable"));
            var feedbackObject=Child("Computer startup feedback",root);var feedbackText=feedbackObject.AddComponent(Type.GetType("TMPro.TextMeshProUGUI, Unity.TextMeshPro",true));
            var feedback=feedbackObject.AddComponent(StartupFixture.GameplayType("InteractionFeedbackUI"));StartupFixture.Set(feedback,"messageText",feedbackText);
            StartupFixture.Set(Target,"controller",Controller);StartupFixture.Set(Target,"feedbackUI",feedback);
            UI=uiObject.AddComponent(StartupFixture.GameplayType("ComputerPuzzleUIController"));
            StartupFixture.Set(UI,"controller",Controller);StartupFixture.Set(UI,"panel",panel);StartupFixture.Set(UI,"boardPanel",board);StartupFixture.Set(UI,"rewardPanel",reward);StartupFixture.Set(UI,"rewardText",text);
            SetArray(UI,"cellButtons",buttons);SetArray(UI,"tileImages",images);StartupFixture.Set(UI,"resetButton",reset);StartupFixture.Set(UI,"exitButton",exit);
            for(int i=0;i<4;i++)StartupFixture.Set(UI,new[]{"playerMovement","playerLook","playerInteraction","inspection"}[i],f.Input[i]);
            StartupFixture.Set(UI,"hotbar",f.Hotbar);StartupFixture.Set(UI,"interactionCanvas",Child("Computer HUD",root));StartupFixture.Set(UI,"eventSystem",EventSystem);
            StartupFixture.Set(Controller,"gameSession",f.Session);StartupFixture.Set(Controller,"managerDoor",Door);StartupFixture.Set(Controller,"ui",UI);
            StartupFixture.Set(Controller,"interactionTarget",Target);StartupFixture.Set(Controller,"logo",Logo);StartupFixture.Set(Controller,"receptionReference",Reference);
            StartupFixture.Set(f.Session,"computerPuzzle",Controller);panel.SetActive(false);
        }
        private static GameObject Child(string name,Transform parent,bool rect=true)
        {var go=rect?new GameObject(name,typeof(RectTransform)):new GameObject(name);go.transform.SetParent(parent,false);return go;}
        private static Component Button(string name,Transform parent)
        {var go=Child(name,parent);var image=go.AddComponent(Type.GetType("UnityEngine.UI.Image, UnityEngine.UI",true));var b=go.AddComponent(Type.GetType("UnityEngine.UI.Button, UnityEngine.UI",true));b.GetType().GetProperty("targetGraphic").SetValue(b,image);return b;}
        private static void SetArray(object owner,string field,Component[] values)
        {var a=Array.CreateInstance(values[0].GetType(),values.Length);for(int i=0;i<values.Length;i++)a.SetValue(values[i],i);StartupFixture.Set(owner,field,a);}
        public void Dispose(){if(Logo!=null){if(Application.isPlaying)UnityEngine.Object.Destroy(Logo);else UnityEngine.Object.DestroyImmediate(Logo);}}
    }
}
