// Binds the computer to existing isolated keypad/inspection/session fixtures without migrating gameplay assemblies.
using System;
using System.Linq;
using System.Reflection;
using UnityEngine;

namespace EscapeTheOffice.Randomization.Tests
{
    public sealed class ComputerFixture
    {
        public readonly KeypadFixture Keypad;
        public readonly Component Controller, UI, Reward, Reference, Target, Feedback;
        public readonly GameObject Panel, Board, RewardPanel, UIObject;
        public readonly Component[] Buttons, Images;
        public readonly Component ResetButton, ExitButton;
        public readonly Texture2D Logo;
        public ComputerFixture(int seed=0)
        {
            Keypad=new KeypadFixture(seed);var root=Keypad.Inspection.Startup.Root;
            Controller=Child("Computer",root.transform,false).AddComponent(StartupFixture.GameplayType("ComputerPuzzleController"));
            UIObject=Child("ComputerUI",root.transform);UIObject.SetActive(false);
            Panel=Child("Panel",UIObject.transform);Board=Child("Board",Panel.transform);RewardPanel=Child("Reward",Panel.transform);
            Reward=RewardPanel.AddComponent(Type.GetType("TMPro.TextMeshProUGUI, Unity.TextMeshPro",true));
            Buttons=Enumerable.Range(0,9).Select(i=>Button("Cell "+i,Board.transform)).ToArray();
            Images=Buttons.Select(b=>Child("Tile",b.transform).AddComponent(Type.GetType("UnityEngine.UI.RawImage, UnityEngine.UI",true))).ToArray();
            ResetButton=Button("Reset",Panel.transform);ExitButton=Button("Exit",Panel.transform);
            Logo=new Texture2D(6,6);Reference=Child("Reference",root.transform).AddComponent(Type.GetType("UnityEngine.UI.RawImage, UnityEngine.UI",true));
            Reference.GetType().GetProperty("texture").SetValue(Reference,Logo);
            var hit=Child("Screen",root.transform,false);hit.AddComponent<BoxCollider>();Target=hit.AddComponent(StartupFixture.GameplayType("ComputerPuzzleInteractable"));
            var feedbackObject=Child("ComputerFeedback",root.transform);var label=feedbackObject.AddComponent(Type.GetType("TMPro.TextMeshProUGUI, Unity.TextMeshPro",true));
            Feedback=feedbackObject.AddComponent(StartupFixture.GameplayType("InteractionFeedbackUI"));StartupFixture.Set(Feedback,"messageText",label);
            StartupFixture.Set(Target,"controller",Controller);StartupFixture.Set(Target,"feedbackUI",Feedback);
            UI=UIObject.AddComponent(StartupFixture.GameplayType("ComputerPuzzleUIController"));
            StartupFixture.Set(UI,"controller",Controller);StartupFixture.Set(UI,"panel",Panel);StartupFixture.Set(UI,"boardPanel",Board);
            StartupFixture.Set(UI,"rewardPanel",RewardPanel);StartupFixture.Set(UI,"rewardText",Reward);
            SetArray(UI,"cellButtons",Buttons);SetArray(UI,"tileImages",Images);
            StartupFixture.Set(UI,"resetButton",ResetButton);StartupFixture.Set(UI,"exitButton",ExitButton);
            for(int i=0;i<4;i++)StartupFixture.Set(UI,new[]{"playerMovement","playerLook","playerInteraction","inspection"}[i],Keypad.Inspection.Startup.Input[i]);
            StartupFixture.Set(UI,"hotbar",Keypad.Inspection.Startup.Hotbar);StartupFixture.Set(UI,"interactionCanvas",Keypad.Inspection.InteractionCanvas);
            StartupFixture.Set(UI,"eventSystem",Keypad.EventSystem);
            StartupFixture.Set(Controller,"gameSession",Keypad.Inspection.Startup.Session);StartupFixture.Set(Controller,"managerDoor",Keypad.Door);
            StartupFixture.Set(Controller,"ui",UI);StartupFixture.Set(Controller,"interactionTarget",Target);StartupFixture.Set(Controller,"logo",Logo);
            StartupFixture.Set(Controller,"receptionReference",Reference);
            Panel.SetActive(false);UIObject.SetActive(true);
            string error; if(!Prepare(Configuration,out error))throw new InvalidOperationException(error);
        }
        private static GameObject Child(string name,Transform parent,bool rect=true)
        {var go=rect?new GameObject(name,typeof(RectTransform)):new GameObject(name);go.transform.SetParent(parent,false);return go;}
        private static Component Button(string name,Transform parent)
        {
            var go=Child(name,parent);var image=go.AddComponent(Type.GetType("UnityEngine.UI.Image, UnityEngine.UI",true));
            var button=go.AddComponent(Type.GetType("UnityEngine.UI.Button, UnityEngine.UI",true));button.GetType().GetProperty("targetGraphic").SetValue(button,image);return button;
        }
        private static void SetArray(object owner,string field,Component[] values)
        {
            var array=Array.CreateInstance(values[0].GetType(),values.Length);for(int i=0;i<values.Length;i++)array.SetValue(values[i],i);StartupFixture.Set(owner,field,array);
        }
        public RunConfiguration Configuration=>StartupFixture.Get<RunConfiguration>(Keypad.Inspection.Startup.Session,"CurrentConfiguration");
        public SlidingPuzzleState State=>StartupFixture.Get<SlidingPuzzleState>(Controller,"State");
        public void UnlockDoor()=>Call(Keypad.Door,"TrySubmitPassword",Configuration.ManagerKeypadPassword);
        public bool Prepare(RunConfiguration c,out string error){var args=new object[]{c,null};bool ok=(bool)Controller.GetType().GetMethod("TryPrepare").Invoke(Controller,args);error=(string)args[1];return ok;}
        public bool Open()=>(bool)Call(UI,"TryOpen");
        public void AdvanceGuard()=>StartupFixture.Set(UI,"openedFrame",Time.frameCount-1);
        public void Close(){if(UI!=null){Call(UI,"Close");UI.GetType().GetMethod("LateUpdate",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(UI,null);}}
        public static object Call(object owner,string method,params object[] args)=>owner.GetType().GetMethod(method).Invoke(owner,args);
        public string Password(){var args=new object[]{null};return (bool)Controller.GetType().GetMethod("TryGetReward").Invoke(Controller,args)?(string)args[0]:null;}
        public void Solve()
        {
            var path=new[]{8}.Concat(Configuration.LogoPuzzle.Witness).ToArray();
            for(int i=Configuration.LogoPuzzle.Witness.Count-1;i>=0&&!State.IsCompleted;i--)
                if(!(bool)Call(Controller,"TryMove",path[i]))throw new InvalidOperationException("Reverse witness rejected.");
        }
        public AsyncOperation Cleanup()
        {
            Close();var operation=Keypad.Cleanup();if(Logo!=null){if(Application.isPlaying)UnityEngine.Object.Destroy(Logo);else UnityEngine.Object.DestroyImmediate(Logo);}return operation;
        }
    }
}
