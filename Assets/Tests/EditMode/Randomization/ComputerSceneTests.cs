// Opens only disposable preview scenes to verify exact asset reuse, authored state and startup bindings.
using System;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

namespace EscapeTheOffice.Randomization.Tests
{
    public sealed class ComputerSceneTests
    {
        private Scene scene;private Transform[] all;
        [SetUp] public void Setup(){scene=EditorSceneManager.OpenPreviewScene("Assets/Scenes/OfficeScene.unity");all=scene.GetRootGameObjects().SelectMany(r=>r.GetComponentsInChildren<Transform>(true)).ToArray();}
        [TearDown] public void Cleanup(){EditorSceneManager.ClosePreviewScene(scene);}
        [Test] public void ScreenIdentityGeometryAndHitComponentArePreserved()
        {
            var screen=all.Single(t=>t.name=="Screen"&&t.GetComponentsInParent<Transform>(true).Any(p=>p.name=="ManagersOffice"));
            Assert.That(GlobalObjectId.GetGlobalObjectIdSlow(screen.gameObject).targetObjectId,Is.EqualTo(2097144723UL));
            Assert.That(screen.position,Is.EqualTo(new Vector3(5.85f,1.015f,14f)));
            Assert.That(Vector3.Distance(screen.GetComponent<BoxCollider>().bounds.size,new Vector3(.6f,.27f,.05f)),Is.LessThan(.0001f));
            Assert.That(screen.GetComponent(StartupFixture.GameplayType("ComputerPuzzleInteractable")),Is.Not.Null);
            Assert.That(AssetDatabase.GetAssetPath(screen.GetComponent<Renderer>().sharedMaterial),Is.EqualTo("Assets/Materials/OpenOffice/ComputerEquipment.mat"));
        }
        [Test] public void ReferenceUsesOriginalMountAndExactCanonicalImage()
        {
            var logo=all.Single(t=>t.name=="CompanyLogoPlaceholder");Assert.That(GlobalObjectId.GetGlobalObjectIdSlow(logo.gameObject).targetObjectId,Is.EqualTo(1130818559UL));
            Assert.That(logo.position,Is.EqualTo(new Vector3(11.4f,2.18f,3.95f)));Assert.That(logo.lossyScale,Is.EqualTo(new Vector3(2.6f,1.5f,.08f)));
            var image=all.Single(t=>t.name=="CompleteLogo").GetComponent(Type.GetType("UnityEngine.UI.RawImage, UnityEngine.UI",true));
            var texture=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Art/Logos/NexoraCompanyLogo.png");
            Assert.That(texture.width,Is.EqualTo(1254));Assert.That(texture.height,Is.EqualTo(1254));
            Assert.That(image.GetType().GetProperty("texture").GetValue(image),Is.SameAs(texture));
            Assert.That((Rect)image.GetType().GetProperty("uvRect").GetValue(image),Is.EqualTo(new Rect(0,0,1,1)));
            var name=all.Single(t=>t.name=="CompanyName");
            Assert.That(StartupFixture.Get<string>(name.GetComponent(Type.GetType("TMPro.TMP_Text, Unity.TextMeshPro",true)),"text"),Is.EqualTo("NEXORA TECHNOLOGIES"));
            var imageBounds=WorldRectBounds((RectTransform)image.transform);var nameBounds=WorldRectBounds((RectTransform)name);
            Assert.That(imageBounds.size.x,Is.EqualTo(1.2f).Within(.0001f));Assert.That(imageBounds.size.y,Is.EqualTo(1.2f).Within(.0001f));
            Assert.That(imageBounds.center.x,Is.EqualTo(logo.position.x).Within(.0001f));
            Assert.That(nameBounds.center.x,Is.EqualTo(logo.position.x).Within(.0001f));
            Assert.That(nameBounds.max.y,Is.LessThan(imageBounds.min.y),"Company name belongs below the complete square logo.");
            var mountBounds=logo.GetComponent<Renderer>().bounds;
            foreach(var bounds in new[]{imageBounds,nameBounds})
            {
                Assert.That(bounds.min.x,Is.GreaterThanOrEqualTo(mountBounds.min.x));Assert.That(bounds.max.x,Is.LessThanOrEqualTo(mountBounds.max.x));
                Assert.That(bounds.min.y,Is.GreaterThanOrEqualTo(mountBounds.min.y));Assert.That(bounds.max.y,Is.LessThanOrEqualTo(mountBounds.max.y));
            }
            Assert.That(mountBounds.max.y,Is.LessThan(3f));Assert.That(mountBounds.max.z,Is.LessThan(4f));
            var importer=(TextureImporter)AssetImporter.GetAtPath(AssetDatabase.GetAssetPath(texture));Assert.That(importer.mipmapEnabled,Is.False);
            Assert.That(importer.textureCompression,Is.EqualTo(TextureImporterCompression.Uncompressed));Assert.That(importer.npotScale,Is.EqualTo(TextureImporterNPOTScale.None));
        }
        [Test] public void UiIsClosedSquareUnnumberedAndContainsNoAuthoredReward()
        {
            var ui=all.Single(t=>t.name=="ComputerPuzzleCanvas");var component=ui.GetComponent(StartupFixture.GameplayType("ComputerPuzzleUIController"));var so=new SerializedObject(component);
            Assert.That(ui.parent.name,Is.EqualTo("InventoryCanvas"));Assert.That(((GameObject)so.FindProperty("panel").objectReferenceValue).activeSelf,Is.False);
            Assert.That(((GameObject)so.FindProperty("rewardPanel").objectReferenceValue).activeSelf,Is.False);
            Assert.That(StartupFixture.Get<string>(so.FindProperty("rewardText").objectReferenceValue,"text"),Is.Empty);
            Assert.That(so.FindProperty("cellButtons").arraySize,Is.EqualTo(9));
            for(int i=0;i<9;i++)
            {var b=(Component)so.FindProperty("cellButtons").GetArrayElementAtIndex(i).objectReferenceValue;Assert.That(b.GetComponentsInChildren(Type.GetType("TMPro.TMP_Text, Unity.TextMeshPro",true),true).Length,Is.Zero);}
            var rect=(RectTransform)all.Single(t=>t.name=="SquareBoardFrame");Assert.That(rect.rect.width,Is.EqualTo(540f));Assert.That(rect.rect.height,Is.EqualTo(540f));
            Assert.That(all.Any(t=>t.name=="Instructions"&&t.IsChildOf(ui)),Is.False);
            var textType=Type.GetType("TMPro.TMP_Text, Unity.TextMeshPro",true);
            var captions=all.Where(t=>t.IsChildOf(ui)).Select(t=>t.GetComponent(textType)).Where(c=>c!=null).Select(c=>StartupFixture.Get<string>(c,"text"));
            CollectionAssert.AreEquivalent(new[]{"NEXORA TECHNOLOGIES","Internal Security Management System","Reset","Exit Terminal","Press ESC to exit",""},captions);
            var terminal=(RectTransform)all.Single(t=>t.name=="TerminalWindow"&&t.IsChildOf(ui));
            Assert.That(terminal.rect.height,Is.EqualTo(800f));
            var exitRect=(RectTransform)((Component)so.FindProperty("exitButton").objectReferenceValue).transform;
            Assert.That(exitRect.anchoredPosition,Is.EqualTo(new Vector2(230,-315)));Assert.That(exitRect.sizeDelta,Is.EqualTo(new Vector2(220,52)));
            Assert.That(((RectTransform)((Component)so.FindProperty("resetButton").objectReferenceValue).transform).anchoredPosition,Is.EqualTo(new Vector2(-230,-315)));
            Assert.That(so.FindProperty("exitX").floatValue,Is.EqualTo(230f));Assert.That(so.FindProperty("rewardExitX"),Is.Null);
            Assert.That(exitRect.anchoredPosition.x+exitRect.rect.xMax,Is.LessThan(terminal.rect.xMax));
            // Inactive screen-space canvases in preview scenes have zero world scale; compare terminal-local geometry.
            var view=(RectTransform)rect.parent;Assert.That(view.parent,Is.EqualTo(terminal));
            float boardBottom=view.anchoredPosition.y+rect.anchoredPosition.y+rect.rect.yMin;
            foreach(var field in new[]{"resetButton","exitButton"})
            {
                var button=(Component)so.FindProperty(field).objectReferenceValue;Assert.That(button,Is.Not.Null);
                var buttonRect=(RectTransform)button.transform;Assert.That(buttonRect.parent,Is.EqualTo(terminal));
                float buttonTop=buttonRect.anchoredPosition.y+buttonRect.rect.yMax;
                Assert.That(buttonTop,Is.LessThan(boardBottom));
                Assert.That(boardBottom-buttonTop,Is.LessThan(40f),"Do not reserve the removed instruction row.");
            }
        }
        private static Bounds WorldRectBounds(RectTransform rect)
        {
            var corners=new Vector3[4];rect.GetWorldCorners(corners);var bounds=new Bounds(corners[0],Vector3.zero);
            for(int i=1;i<4;i++)bounds.Encapsulate(corners[i]);return bounds;
        }
        [Test] public void AuthoredViewRenderingBalancesActualButtonsAndPreservesRewardExit()
        {
            var ui=all.Single(t=>t.name=="ComputerPuzzleCanvas").GetComponent(StartupFixture.GameplayType("ComputerPuzzleUIController"));
            var so=new SerializedObject(ui);var reset=(Component)so.FindProperty("resetButton").objectReferenceValue;
            var exit=(Component)so.FindProperty("exitButton").objectReferenceValue;
            Assert.That(GlobalObjectId.GetGlobalObjectIdSlow(reset.gameObject).targetObjectId,Is.EqualTo(737111929UL));
            Assert.That(GlobalObjectId.GetGlobalObjectIdSlow(exit.gameObject).targetObjectId,Is.EqualTo(615713581UL));
            var resetRect=(RectTransform)reset.transform;var exitRect=(RectTransform)exit.transform;var terminal=resetRect.parent;
            Assert.That(exitRect.parent,Is.EqualTo(terminal));
            foreach(var rect in new[]{resetRect,exitRect})
            {
                Assert.That(rect.anchorMin,Is.EqualTo(new Vector2(.5f,.5f)));Assert.That(rect.anchorMax,Is.EqualTo(rect.anchorMin));
                Assert.That(rect.pivot,Is.EqualTo(new Vector2(.5f,.5f)));
                Assert.That(rect.GetComponentsInParent<Component>(true).Any(c=>c is Animator||c.GetType().Name.EndsWith("LayoutGroup")||c.GetType().Name=="ContentSizeFitter"),Is.False);
            }
            var frame=(RectTransform)all.Single(t=>t.name=="SquareBoardFrame");
            Assert.That(frame.parent.parent,Is.EqualTo(terminal));
            float boardX=frame.anchoredPosition.x+((RectTransform)frame.parent).anchoredPosition.x;
            Assert.That(boardX,Is.Zero);
            var session=all.Select(t=>t.GetComponent(StartupFixture.GameplayType("EscapeTheOffice.Randomization.Unity.GameSessionManager"))).First(c=>c!=null);
            var args=new object[]{null,null,null,null};Assert.That((bool)session.GetType().GetMethod("TryBuildPreview").Invoke(session,args),Is.True,(string)args[3]);
            var configuration=(RunConfiguration)args[0];var controller=(Component)so.FindProperty("controller").objectReferenceValue;
            var preparation=new object[]{configuration,null};Assert.That((bool)controller.GetType().GetMethod("TryPrepare").Invoke(controller,preparation),Is.True,(string)preparation[1]);
            StartupFixture.Set(session,"<CurrentConfiguration>k__BackingField",configuration);StartupFixture.Set(session,"<CurrentValidation>k__BackingField",args[1]);StartupFixture.Set(session,"<IsReady>k__BackingField",true);
            var door=all.Select(t=>t.GetComponent(StartupFixture.GameplayType("KeypadDoorController"))).First(c=>c!=null);
            Assert.That((bool)door.GetType().GetMethod("TrySubmitPassword").Invoke(door,new object[]{configuration.ManagerKeypadPassword}),Is.True);
            var render=ui.GetType().GetMethod("Render",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic);
            var layout=Type.GetType("UnityEngine.UI.LayoutRebuilder, UnityEngine.UI",true).GetMethod("ForceRebuildLayoutImmediate");
            var resetSize=resetRect.sizeDelta;var exitSize=exitRect.sizeDelta;
            // Deliberately stale positions ensure the production view update, not authored values, supplies the layout.
            resetRect.anchoredPosition=new Vector2(-150,-315);exitRect.anchoredPosition=new Vector2(150,-315);
            for(int i=0;i<2;i++)
            {
                render.Invoke(ui,null);layout.Invoke(null,new object[]{(RectTransform)terminal});
                Assert.That(reset.gameObject.activeSelf,Is.True);Assert.That(((GameObject)so.FindProperty("boardPanel").objectReferenceValue).activeSelf,Is.True);
                Assert.That(resetRect.anchoredPosition,Is.EqualTo(new Vector2(-230,-315)));Assert.That(exitRect.anchoredPosition,Is.EqualTo(new Vector2(230,-315)));
                Assert.That((resetRect.localPosition.x+exitRect.localPosition.x)*.5f,Is.EqualTo(boardX));
            }
            var puzzleExitPosition=exitRect.anchoredPosition;
            var state=StartupFixture.Get<SlidingPuzzleState>(controller,"State");var path=new[]{8}.Concat(configuration.LogoPuzzle.Witness).ToArray();
            for(int i=configuration.LogoPuzzle.Witness.Count-1;i>=0&&!state.IsCompleted;i--)Assert.That(state.TryMove(path[i]),Is.True);
            Assert.That(state.IsCompleted,Is.True);
            for(int i=0;i<2;i++)
            {
                render.Invoke(ui,null);layout.Invoke(null,new object[]{(RectTransform)terminal});
                Assert.That(((GameObject)so.FindProperty("rewardPanel").objectReferenceValue).activeSelf,Is.True);Assert.That(reset.gameObject.activeSelf,Is.False);
                Assert.That(exitRect.anchoredPosition,Is.EqualTo(puzzleExitPosition));Assert.That(exitRect.anchoredPosition,Is.EqualTo(new Vector2(230,-315)));
            }
            Assert.That(resetRect.sizeDelta,Is.EqualTo(resetSize));Assert.That(exitRect.sizeDelta,Is.EqualTo(exitSize));
        }
        [Test] public void SessionPreviewPreflightsWithoutReadinessOrItemMovement()
        {
            var session=all.Select(t=>t.GetComponent(StartupFixture.GameplayType("EscapeTheOffice.Randomization.Unity.GameSessionManager"))).First(c=>c!=null);
            var before=all.Where(t=>new[]{"AccessCardObject","DrawerKeyObject","SecurityMemoObject"}.Contains(t.name)).Select(t=>t.position).ToArray();
            var args=new object[]{null,null,null,null};Assert.That((bool)session.GetType().GetMethod("TryBuildPreview").Invoke(session,args),Is.True,(string)args[3]);
            CollectionAssert.AreEqual(before,all.Where(t=>new[]{"AccessCardObject","DrawerKeyObject","SecurityMemoObject"}.Contains(t.name)).Select(t=>t.position));
            Assert.That(StartupFixture.Get<bool>(session,"IsReady"),Is.False);Assert.That(((RunConfiguration)args[0]).LogoPuzzle,Is.Not.Null);
        }
    }
}
