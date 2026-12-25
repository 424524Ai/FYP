// Prepared runtime cases use native Awake/OnDisable and real frames; physical keyboard/mouse QA remains separate.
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
    public sealed class KeypadRuntimeTests
    {
        private DoorFixture door;
        private Scene source;
        private bool ownsSource;
        private Component ui, managerDoor;
        private CursorLockMode priorLock;
        private bool priorVisible;

        [SetUp] public void CaptureCursor() { priorLock=Cursor.lockState; priorVisible=Cursor.visible; }
        [UnityTearDown]
        public IEnumerator Cleanup()
        {
            if(ui!=null) Call(ui,"Close");
            if(door!=null) { var op=door.Cleanup();door=null;if(op!=null)yield return op; }
            if(ui!=null) yield return null;
            if(managerDoor!=null) Call(managerDoor,"ResetForRun");
            if(ownsSource&&source.isLoaded) yield return SceneManager.UnloadSceneAsync(source);
            ui=null;managerDoor=null;ownsSource=false;
            Cursor.lockState=priorLock;Cursor.visible=priorVisible;
        }

        [Test]
        public void NativeCardDoorInitializationRetentionAndReenableRemainCompatible()
        {
            Assert.That(Application.isPlaying,Is.True);
            door=new DoorFixture(); Assert.That(door.Unlocked,Is.False);
            door.Interact();Assert.That(door.Unlocked,Is.False);Assert.That(door.Message,Is.EqualTo("Requires an access card"));
            door.Add(door.Startup.Canonical);door.Interact();Assert.That(door.Unlocked,Is.True);
            Assert.That(StartupFixture.Get<System.Collections.IList>(door.Inventory,"Items").Count,Is.EqualTo(1));
            door.DoorObject.SetActive(false);door.DoorObject.SetActive(true);
            Assert.That(door.Unlocked,Is.True);Assert.That(door.Renderer.enabled||door.Collider.enabled,Is.False);
            Assert.That(door.Reset(),Is.True);Assert.That(door.Renderer.enabled&&door.Collider.enabled,Is.True);
        }

        [TestCase(0,"2051")] [TestCase(64,"0578")]
        public void NativeKeypadDoorAcceptsOnlyAuthoritativePassword(int seed,string password)
        {
            door=new DoorFixture("KeypadDoorController",seed);
            Assert.That(door.Startup.Ready,Is.True,door.Startup.Error);
            Assert.That((bool)Call(door.Door,"TrySubmitPassword","123"),Is.False);
            Assert.That((bool)Call(door.Door,"TrySubmitPassword","0000"),Is.False);
            Assert.That(door.Collider.enabled,Is.True);
            Assert.That((bool)Call(door.Door,"TrySubmitPassword",password),Is.True);
            Assert.That((bool)Call(door.Door,"TrySubmitPassword",password),Is.False);
            Assert.That(door.Renderer.enabled||door.Collider.enabled,Is.False);
            Assert.That(door.Reset(),Is.True);Assert.That(door.Unlocked,Is.False);
        }

        [TestCase("session")] [TestCase("binding")]
        public void InvalidNativeDependenciesRemainClosed(string defect)
        {
            door=new DoorFixture("KeypadDoorController",0,false);
            if(defect=="session") StartupFixture.Set(door.Door,"gameSession",null);
            else { StartupFixture.Set(door.Door,"doorRenderer",null);LogAssert.Expect(LogType.Warning,"Lockable door bindings are missing or invalid."); }
            door.Startup.Root.SetActive(true);
            Assert.That((bool)Call(door.Door,"TrySubmitPassword","2051"),Is.False);
            Assert.That(door.Unlocked,Is.False);Assert.That(door.Collider.enabled,Is.True);
        }

        [UnityTest]
        public IEnumerator AuthoredModalUsesNativeFramesButtonsAndUnscaledSuccessClosure()
        {
            yield return LoadSource();
            var controls=Controls();var states=controls.Select(x=>x.enabled).ToArray();
            var hotbar=Field(ui,"hotbar");var hud=(GameObject)Field(ui,"interactionCanvas");
            var wheel=StartupFixture.Get<bool>(hotbar,"SelectionInputEnabled");var hudState=hud.activeSelf;
            var scale=Time.timeScale;
            Assert.That((bool)Call(ui,"TryOpen"),Is.True);
            Call(ui,"PressDigit",9);Assert.That(StartupFixture.Get<string>(ui,"Input"),Is.Empty);
            Assert.That(controls.All(x=>!x.enabled),Is.True);Assert.That(StartupFixture.Get<bool>(hotbar,"SelectionInputEnabled"),Is.False);
            Assert.That(Cursor.lockState,Is.EqualTo(CursorLockMode.None));Assert.That(Cursor.visible,Is.True);
            Assert.That((bool)Call(controls[3],"TryInspectSelected"),Is.False);
            yield return null;
            Click(((Array)Field(ui,"digitButtons")).GetValue(2));Call(ui,"Submit");
            Assert.That(StartupFixture.Get<string>(Field(ui,"feedback"),"text"),Is.EqualTo("Enter 4 digits"));
            Assert.That(StartupFixture.Get<string>(ui,"Input"),Is.EqualTo("2"));
            Click(Field(ui,"clearButton"));
            foreach(var digit in "0000")Call(ui,"PressDigit",digit-'0');Call(ui,"Submit");
            Assert.That(StartupFixture.Get<string>(Field(ui,"feedback"),"text"),Is.EqualTo("Access Denied"));
            Assert.That(StartupFixture.Get<string>(ui,"Input"),Is.Empty);
            var session=Field(managerDoor,"gameSession");var configuration=StartupFixture.Get<RunConfiguration>(session,"CurrentConfiguration");
            foreach(var digit in configuration.ManagerKeypadPassword)Call(ui,"PressDigit",digit-'0');Click(Field(ui,"confirmButton"));
            Assert.That(StartupFixture.Get<bool>(managerDoor,"IsUnlocked"),Is.True);
            Assert.That(StartupFixture.Get<string>(Field(ui,"feedback"),"text"),Is.EqualTo("Access Granted"));
            Assert.That(((Array)Field(ui,"digitButtons")).Cast<object>().All(b=>!StartupFixture.Get<bool>(b,"interactable")),Is.True);
            Assert.That(StartupFixture.Get<bool>(ui,"IsOpen"),Is.True);
            yield return new WaitForSecondsRealtime(.8f);yield return null;
            Assert.That(StartupFixture.Get<bool>(ui,"IsOpen"),Is.False);
            CollectionAssert.AreEqual(states,controls.Select(x=>x.enabled));
            Assert.That(StartupFixture.Get<bool>(hotbar,"SelectionInputEnabled"),Is.EqualTo(wheel));Assert.That(hud.activeSelf,Is.EqualTo(hudState));
            Assert.That(Time.timeScale,Is.EqualTo(scale));Assert.That((bool)Call(ui,"TryOpen"),Is.False);
        }

        [UnityTest]
        public IEnumerator NativeLateUpdateAndDisableRestoreCapturedOwnershipWithoutUnlocking()
        {
            yield return LoadSource();var controls=Controls();var movement=controls[0].enabled;
            controls[0].enabled=false;
            Assert.That((bool)Call(ui,"TryOpen"),Is.True);yield return null;
            Call(ui,"PressDigit",0);Call(ui,"Close");
            Assert.That(controls.All(x=>!x.enabled),Is.True);
            yield return null;
            Assert.That(controls[0].enabled,Is.False);Assert.That(controls.Skip(1).All(x=>x.enabled),Is.True);
            Assert.That(StartupFixture.Get<bool>(managerDoor,"IsUnlocked"),Is.False);
            Assert.That((bool)Call(ui,"TryOpen"),Is.True);yield return null;
            ((Behaviour)ui).enabled=false;
            Assert.That(controls[0].enabled,Is.False);Assert.That(controls.Skip(1).All(x=>x.enabled),Is.True);
            Assert.That(((GameObject)Field(ui,"panel")).activeSelf,Is.False);
            ((Behaviour)ui).enabled=true;controls[0].enabled=movement;
        }

        private Behaviour[] Controls()=>new[]{"playerMovement","playerLook","playerInteraction","inspection"}.Select(n=>(Behaviour)Field(ui,n)).ToArray();
        private static object Call(object target,string method,params object[] args)=>target.GetType().GetMethod(method).Invoke(target,args);
        private static object Field(object target,string name)
        {
            for(var type=target.GetType();type!=null;type=type.BaseType)
            {var field=type.GetField(name,BindingFlags.Instance|BindingFlags.NonPublic|BindingFlags.Public|BindingFlags.DeclaredOnly);if(field!=null)return field.GetValue(target);}
            throw new MissingFieldException(target.GetType().Name,name);
        }
        private static void Click(object button){var click=button.GetType().GetProperty("onClick").GetValue(button);click.GetType().GetMethod("Invoke").Invoke(click,null);}
        private IEnumerator LoadSource()
        {
            source=SceneManager.GetSceneByPath("Assets/Scenes/OfficeScene.unity");
            if(!source.isLoaded)
            {
#if UNITY_EDITOR
                ownsSource=true;yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/OfficeScene.unity",new LoadSceneParameters(LoadSceneMode.Additive));
                source=SceneManager.GetSceneByPath("Assets/Scenes/OfficeScene.unity");
#else
                Assert.Ignore("Run authored scene integration in the Editor Play Mode test runner.");
#endif
            }
            yield return null;
            var all=source.GetRootGameObjects().SelectMany(r=>r.GetComponentsInChildren<Transform>(true)).ToArray();
            ui=all.Single(t=>t.name=="KeypadCanvas").GetComponent(StartupFixture.GameplayType("KeypadUIController"));
            managerDoor=all.Single(t=>t.name=="TEMP_ManagerDoorPlaceholder").GetComponent(StartupFixture.GameplayType("KeypadDoorController"));
            Call(ui,"Close");yield return null;Assert.That((bool)Call(managerDoor,"ResetForRun"),Is.True);
            var session=Field(managerDoor,"gameSession");Assert.That(StartupFixture.Get<bool>(session,"IsReady"),Is.True);
        }
    }
}
