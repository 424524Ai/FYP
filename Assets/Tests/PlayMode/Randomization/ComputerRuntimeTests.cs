// Prepared native startup/modal tests. Execute only after separate Play Mode authorization.
using System;
using System.Collections;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
#if UNITY_EDITOR
using UnityEditor.SceneManagement;
#endif

namespace EscapeTheOffice.Randomization.Tests
{
    public sealed class ComputerRuntimeTests
    {
        private StartupFixture startup;
        private Scene source;private bool ownsSource;
        private Component controller,ui,door;
        private CursorLockMode priorLock;private bool priorVisible;
        [SetUp] public void Capture(){priorLock=Cursor.lockState;priorVisible=Cursor.visible;}
        [UnityTearDown] public IEnumerator Cleanup()
        {
            if(ui!=null){Call(ui,"Close");yield return null;}
            if(startup!=null){var op=startup.Cleanup();startup=null;if(op!=null)yield return op;}
            if(door!=null)Call(door,"ResetForRun");
            if(ownsSource&&source.isLoaded)yield return SceneManager.UnloadSceneAsync(source);
            controller=null;ui=null;door=null;ownsSource=false;Cursor.lockState=priorLock;Cursor.visible=priorVisible;
        }
        [TestCase(0)] [TestCase(64)]
        public void ComputerIsPreparedInNativeEarlyAwakeBeforeInputRelease(int seed)
        {
            startup=new StartupFixture(seed);startup.AddDrawerKeyCandidates();startup.AddSecurityMemoCandidates();
            bool observed=false;var probe=startup.Root.AddComponent<AfterSessionProbe>();
            probe.Capture=()=>{observed=true;Assert.That(startup.Ready,Is.True,startup.Error);Assert.That(StartupFixture.Get<SlidingPuzzleState>(startup.Computer.Controller,"State"),Is.Not.Null);Assert.That(startup.Input.All(c=>c.enabled),Is.True);};
            startup.Root.SetActive(true);Assert.That(observed,Is.True);Assert.That(startup.Ready,Is.True);
            Assert.That((bool)Call(startup.Computer.Controller,"TryOpen"),Is.False,"Office door starts locked.");
        }
        [TestCase("missing")] [TestCase("logo")] [TestCase("ui")] [TestCase("target")] [TestCase("disabled")]
        public void NativeComputerFailureBlocksAllInputAndPreservesThreeItems(string defect)
        {
            startup=new StartupFixture(0);var key=startup.AddDrawerKeyCandidates();var memo=startup.AddSecurityMemoCandidates();
            var before=new[]{startup.Card.position,key.position,memo.position};
            if(defect=="missing")StartupFixture.Set(startup.Session,"computerPuzzle",null);
            if(defect=="logo")StartupFixture.Set(startup.Computer.Controller,"logo",null);
            if(defect=="ui")StartupFixture.Set(startup.Computer.UI,"rewardText",null);
            if(defect=="target")StartupFixture.Set(startup.Computer.Controller,"interactionTarget",null);
            if(defect=="disabled")((Behaviour)startup.Computer.Controller).enabled=false;
            LogAssert.Expect(LogType.Error,"Randomization startup rejected: "+(defect=="missing"?"Computer puzzle reference is missing.":"Computer puzzle bindings or configuration are invalid."));
            startup.Root.SetActive(true);Assert.That(startup.Ready,Is.False);Assert.That(startup.Input.All(c=>!c.enabled),Is.True);Assert.That(startup.HotbarInput,Is.False);
            CollectionAssert.AreEqual(before,new[]{startup.Card.position,key.position,memo.position});
            Assert.That(StartupFixture.Get<SlidingPuzzleState>(startup.Computer.Controller,"State"),Is.Null);
        }
        [UnityTest] public IEnumerator AuthoredComputerMovementResetResumeAndRewardArePersistent()
        {
            yield return LoadSource();var config=Configuration();var controls=Controls();var states=controls.Select(c=>c.enabled).ToArray();
            var mainExit=source.GetRootGameObjects().SelectMany(r=>r.GetComponentsInChildren<Transform>(true)).Single(t=>t.name=="ExitDoor").GetComponent(StartupFixture.GameplayType("LockedDoorInteractable"));
            var target=Field(controller,"interactionTarget");Call(target,"Interact");Assert.That(StartupFixture.Get<bool>(ui,"IsOpen"),Is.False);
            Assert.That((bool)Call(door,"TrySubmitPassword",config.ManagerKeypadPassword),Is.True);Call(target,"Interact");
            Assert.That(StartupFixture.Get<bool>(ui,"IsOpen"),Is.True);Assert.That(controls.All(c=>!c.enabled),Is.True);
            Assert.That((bool)Call(controls[3],"TryInspectSelected"),Is.False);Assert.That(StartupFixture.Get<bool>(Field(ui,"hotbar"),"SelectionInputEnabled"),Is.False);
            Assert.That(Cursor.lockState,Is.EqualTo(CursorLockMode.None));Assert.That(Cursor.visible,Is.True);
            yield return null;
            var state=StartupFixture.Get<SlidingPuzzleState>(controller,"State");int empty=state.EmptyIndex;
            int next=Enumerable.Range(0,9).First(i=>Math.Abs(i/3-empty/3)+Math.Abs(i%3-empty%3)==1);
            Click(((Array)Field(ui,"cellButtons")).GetValue(next));var progress=state.Cells.ToArray();Call(ui,"Close");yield return null;
            Assert.That((bool)Call(ui,"TryOpen"),Is.True);CollectionAssert.AreEqual(progress,state.Cells);yield return null;
            Click(Field(ui,"resetButton"));CollectionAssert.AreEqual(config.LogoPuzzle.InitialCells,state.Cells);
            var path=new[]{8}.Concat(config.LogoPuzzle.Witness).ToArray();
            for(int i=config.LogoPuzzle.Witness.Count-1;i>=0&&!state.IsCompleted;i--)Call(ui,"MoveTile",path[i]);
            Assert.That(state.IsCompleted,Is.True);Assert.That(((GameObject)Field(ui,"rewardPanel")).activeSelf,Is.True);
            string text=StartupFixture.Get<string>(Field(ui,"rewardText"),"text");Assert.That(text,Does.EndWith(config.AccessCardContainerPassword));
            foreach(var forbidden in new[]{"meeting_room","Meeting Room","spawn","Seed","table_south"})Assert.That(text,Does.Not.Contain(forbidden));
            Assert.That((bool)Call(controller,"TryReset"),Is.False);Assert.That(StartupFixture.Get<bool>(mainExit,"IsUnlocked"),Is.False);
            Click(Field(ui,"exitButton"));yield return null;CollectionAssert.AreEqual(states,controls.Select(c=>c.enabled));
            Assert.That((bool)Call(ui,"TryOpen"),Is.True);Assert.That(((GameObject)Field(ui,"rewardPanel")).activeSelf,Is.True);
        }
        [UnityTest] public IEnumerator DestroyOpenComponentRestoresOwnership(){yield return DestroyOpen(false);}
        [UnityTest] public IEnumerator DestroyOpenUiHierarchyRestoresOwnership(){yield return DestroyOpen(true);}
        private IEnumerator DestroyOpen(bool hierarchy)
        {
            yield return LoadSource();Call(door,"TrySubmitPassword",Configuration().ManagerKeypadPassword);
            var controls=Controls();var states=controls.Select(c=>c.enabled).ToArray();var hotbar=Field(ui,"hotbar");var hud=(GameObject)Field(ui,"interactionCanvas");
            var wheel=StartupFixture.Get<bool>(hotbar,"SelectionInputEnabled");var hudState=hud.activeSelf;var cursor=Cursor.lockState;var visible=Cursor.visible;
            Assert.That((bool)Call(ui,"TryOpen"),Is.True);yield return null;
            UnityEngine.Object.Destroy(hierarchy?(UnityEngine.Object)ui.gameObject:ui);yield return null;yield return null;
            CollectionAssert.AreEqual(states,controls.Select(c=>c.enabled));Assert.That(StartupFixture.Get<bool>(hotbar,"SelectionInputEnabled"),Is.EqualTo(wheel));
            Assert.That(hud.activeSelf,Is.EqualTo(hudState));Assert.That(Cursor.lockState,Is.EqualTo(cursor));Assert.That(Cursor.visible,Is.EqualTo(visible));
        }
        [UnityTest] public IEnumerator DisableAndInspectionHandoffPreserveCapturedControlStates()
        {
            yield return LoadSource();Call(door,"TrySubmitPassword",Configuration().ManagerKeypadPassword);var controls=Controls();
            controls[0].enabled=false;Assert.That((bool)Call(ui,"TryOpen"),Is.True);yield return null;
            ((Behaviour)ui).enabled=false;Assert.That(controls[0].enabled,Is.False);Assert.That(controls.Skip(1).All(c=>c.enabled),Is.True);
            ((Behaviour)ui).enabled=true;controls[0].enabled=true;
            // Actual selection and inspection production APIs; physical F/mouse input remains user QA.
            var inventory=Field(controls[3],"inventory");Call(inventory,"TryAddItem",InspectionFixture.Asset("AccessCard"));
            Assert.That((bool)Call(controls[3],"TryInspectSelected"),Is.True);Assert.That((bool)Call(ui,"TryOpen"),Is.False);
            Call(controls[3],"CloseInspection");yield return null;
            Assert.That((bool)Call(ui,"TryOpen"),Is.True);yield return null;Assert.That(Cursor.lockState,Is.EqualTo(CursorLockMode.None));
        }
        private RunConfiguration Configuration()=>StartupFixture.Get<RunConfiguration>(Field(controller,"gameSession"),"CurrentConfiguration");
        private Behaviour[] Controls()=>new[]{"playerMovement","playerLook","playerInteraction","inspection"}.Select(n=>(Behaviour)Field(ui,n)).ToArray();
        private static object Call(object owner,string name,params object[] args)=>owner.GetType().GetMethod(name).Invoke(owner,args);
        private static object Field(object owner,string name)
        {for(var type=owner.GetType();type!=null;type=type.BaseType){var f=type.GetField(name,BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.DeclaredOnly);if(f!=null)return f.GetValue(owner);}throw new MissingFieldException(name);}
        private static void Click(object button){var action=button.GetType().GetProperty("onClick").GetValue(button);action.GetType().GetMethod("Invoke").Invoke(action,null);}
        private IEnumerator LoadSource()
        {
            source=SceneManager.GetSceneByPath("Assets/Scenes/OfficeScene.unity");
            if(!source.isLoaded)
            {
#if UNITY_EDITOR
                ownsSource=true;yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/OfficeScene.unity",new LoadSceneParameters(LoadSceneMode.Additive));source=SceneManager.GetSceneByPath("Assets/Scenes/OfficeScene.unity");
#else
                Assert.Ignore("Run authored scene cases in the Editor Play Mode test runner.");
#endif
            }
            yield return null;var all=source.GetRootGameObjects().SelectMany(r=>r.GetComponentsInChildren<Transform>(true)).ToArray();
            controller=all.Select(t=>t.GetComponent(StartupFixture.GameplayType("ComputerPuzzleController"))).First(c=>c!=null);
            ui=all.Select(t=>t.GetComponent(StartupFixture.GameplayType("ComputerPuzzleUIController"))).First(c=>c!=null);
            door=all.Single(t=>t.name=="TEMP_ManagerDoorPlaceholder").GetComponent(StartupFixture.GameplayType("KeypadDoorController"));
            Assert.That(StartupFixture.Get<bool>(Field(controller,"gameSession"),"IsReady"),Is.True);
        }
    }
}
