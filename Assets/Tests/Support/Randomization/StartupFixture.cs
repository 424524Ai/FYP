// Builds isolated test objects; reflection bridges the default gameplay assembly without migrating it.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;
using UnityEngine.SceneManagement;
#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
#endif

namespace EscapeTheOffice.Randomization.Tests
{
    public sealed class StartupFixture
    {
        public readonly GameObject Root;
        public readonly Scene Scene;
        public readonly Component Session;
        public readonly Component Spawner;
        public readonly Transform Card;
        public readonly Behaviour[] Points;
        public readonly Behaviour[] Input;
        public readonly Behaviour Hotbar;
        public readonly ScriptableObject Canonical;
        public readonly Component Directory;
        public readonly ComputerStartupBindings Computer;
        private readonly List<ScriptableObject> ownedData = new List<ScriptableObject>();
        private readonly bool preview;

        public StartupFixture(int seed)
        {
#if UNITY_EDITOR
            preview = !Application.isPlaying;
            Scene = preview ? EditorSceneManager.NewPreviewScene() :
                SceneManager.CreateScene("RandomizationStartupTest_" + Guid.NewGuid().ToString("N"));
#else
            Scene = SceneManager.CreateScene("RandomizationStartupTest_" + Guid.NewGuid().ToString("N"));
#endif
            Root = new GameObject("Randomization startup fixture");
            Root.SetActive(false);
            SceneManager.MoveGameObjectToScene(Root, Scene);
#if UNITY_EDITOR
            Canonical = AssetDatabase.LoadAssetAtPath<ScriptableObject>("Assets/Items/AccessCard.asset");
            if (Canonical == null) throw new InvalidOperationException("Canonical Access Card asset is missing.");
#else
            Canonical = CreateData(ItemIds.AccessCard);
#endif
            var sessionObject = Child("GameSession");
            Session = sessionObject.AddComponent(GameplayType("EscapeTheOffice.Randomization.Unity.GameSessionManager"));
            Spawner = sessionObject.AddComponent(GameplayType("EscapeTheOffice.Randomization.Unity.ItemSpawner"));
            Card = Pickup("Original AccessCardObject", Canonical, new Vector3(3, 0.755f, 1.75f));
            Card.localScale = new Vector3(0.1f, 0.01f, 0.2f);
            Points = new[]
            {
                Point("access_card.open_office.desk_04_south", RoomIds.OpenOffice, Canonical,
                    new Vector3(3, 0.755f, 1.75f)),
                Point("access_card.meeting_room.table_south", RoomIds.MeetingRoom, Canonical,
                    new Vector3(-1.1f, 0.755f, 9.95f)),
                Point("access_card.server_room.maintenance_desk", RoomIds.ServerRoom, Canonical,
                    new Vector3(-10.2f, 0.755f, -2.55f))
            };
            SetBindings(Points, new[] { Binding(Canonical, Card) });
            var player = Child("Player");
            player.AddComponent<CharacterController>();
            Input = new[] { "PlayerMovement", "PlayerLook", "PlayerInteraction", "ItemInspectionController" }
                .Select(name => (Behaviour)player.AddComponent(GameplayType(name))).ToArray();
            Hotbar = (Behaviour)Child("Hotbar").AddComponent(GameplayType("InventoryUI"));
            Set(Session, "startupMode", SeedMode.DevelopmentCandidate);
            Set(Session, "developmentSeed", seed);
            Set(Session, "itemSpawner", Spawner);
            Set(Session, "startupInputComponents", Input);
            Set(Session, "hotbar", Hotbar);
            var directory = Child("DepartmentDirectory");
            var anchor = Child("DirectoryTextAnchor"); anchor.transform.SetParent(directory.transform, false);
            var board = Child("Backplate"); board.transform.SetParent(directory.transform, false);
            board.AddComponent<MeshFilter>(); var renderer = board.AddComponent<MeshRenderer>();
            var presenter = directory.AddComponent(GameplayType("DepartmentDirectoryPresenter"));
            Directory = presenter;
            Set(presenter, "textAnchor", anchor.transform); Set(presenter, "backplate", renderer);
            Set(Session, "departmentDirectory", presenter);
            Computer = new ComputerStartupBindings(this);
        }

        public static Type GameplayType(string name) => Type.GetType(name + ", Assembly-CSharp", true);

        public static void Set(object target, string field, object value)
        {
            FieldInfo member = null;
            for (var type = target.GetType(); type != null && member == null; type = type.BaseType)
                member = type.GetField(field, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly);
            if (member == null) throw new MissingFieldException(target.GetType().Name, field);
            member.SetValue(target, value);
        }

        public static T Get<T>(object target, string property) =>
            (T)target.GetType().GetProperty(property).GetValue(target, null);

        public bool Ready => Get<bool>(Session, "IsReady");
        public bool HotbarInput => Get<bool>(Hotbar, "SelectionInputEnabled");
        public string Error => Get<string>(Session, "StartupError");

        public RunConfiguration Generate(int seed)
        {
            var catalogue = (SpawnCatalogue)Spawner.GetType().GetMethod("CaptureCatalogue").Invoke(Spawner, null);
            return RunConfigurationGenerator.Generate(seed, catalogue);
        }

        public bool Preflight(RunConfiguration config, out string error)
        {
            var args = new object[] { config, null };
            bool result = (bool)Spawner.GetType().GetMethod("TryPreflight").Invoke(Spawner, args);
            error = (string)args[1];
            return result;
        }

        public bool Apply(RunConfiguration config, out string error)
        {
            var args = new object[] { config, null };
            bool result = (bool)Spawner.GetType().GetMethod("TryApply").Invoke(Spawner, args);
            error = (string)args[1];
            return result;
        }

        public void MismatchCardPoint()
        {
            // Same item ID, different object identity: data validation passes, canonical binding must fail.
            Set(Points[1], "dedicatedItem", CreateData(ItemIds.AccessCard));
        }

        public Transform AddLateInvalidKey()
        {
            var data = CreateData(ItemIds.DrawerKey);
            var key = Pickup("Original Drawer Key", data, new Vector3(30, 0.755f, 0));
            var point = Point("drawer_key.test.late", RoomIds.OpenOffice,
                CreateData(ItemIds.DrawerKey), new Vector3(40, 0.755f, 0));
            // access_card sorts first, so its placement plan exists before the second binding fails.
            SetBindings(Points.Concat(new[] { point }), new[] { Binding(Canonical, Card), Binding(data, key) });
            return key;
        }

        public Transform AddDrawerKeyCandidates()
        {
            var data = InspectionFixture.Asset("DrawerKey");
            var key = Pickup("Original DrawerKeyObject", data, new Vector3(3.1f, .76f, -2.65f));
            var points = new[]
            {
                Point("drawer_key.open_office.desk_02_south", RoomIds.OpenOffice, data, new Vector3(3.1f, .76f, -2.65f)),
                Point("drawer_key.meeting_room.table_south_east", RoomIds.MeetingRoom, data, new Vector3(1.1f, .76f, 9.95f)),
                Point("drawer_key.server_room.maintenance_desk_west", RoomIds.ServerRoom, data, new Vector3(-10.35f, .76f, -2.8f)),
                Point("drawer_key.reception.coffee_table_east", RoomIds.Reception, data, new Vector3(11.9f, .46f, -1.6f))
            };
            SetBindings(Points.Concat(points), new[] { Binding(Canonical, Card), Binding(data, key) });
            return key;
        }

        private GameObject Child(string name)
        {
            var child = new GameObject(name);
            child.transform.SetParent(Root.transform, false);
            return child;
        }

        public Transform AddSecurityMemoCandidates()
        {
            var data=InspectionFixture.Asset("SecurityMemo");
            var memo=Pickup("Original SecurityMemoObject",data,new Vector3(-5.65f,1.203f,2.2f));
            var points=new[]
            {
                Point("inspection_clue.open_office.filing_cabinet_02",RoomIds.OpenOffice,data,new Vector3(-5.65f,1.203f,2.2f)),
                Point("inspection_clue.meeting_room.storage_cabinet",RoomIds.MeetingRoom,data,new Vector3(2.8f,1.203f,13.1f)),
                Point("inspection_clue.server_room.ups_top",RoomIds.ServerRoom,data,new Vector3(-14f,1.203f,-2.1f)),
                Point("inspection_clue.reception.reception_desk_west",RoomIds.Reception,data,new Vector3(9.95f,1.103f,1.5f))
            };
            var flags=BindingFlags.Instance|BindingFlags.NonPublic;
            var existingPoints=((Array)Spawner.GetType().GetField("spawnPoints",flags).GetValue(Spawner)).Cast<Behaviour>();
            var existingItems=((Array)Spawner.GetType().GetField("items",flags).GetValue(Spawner)).Cast<object>();
            SetBindings(existingPoints.Concat(points),existingItems.Concat(new[]{Binding(data,memo)}).ToArray());
            return memo;
        }

        private Transform Pickup(string name, ScriptableObject data, Vector3 position)
        {
            var item = Child(name);
            item.transform.position = position;
            item.AddComponent<BoxCollider>();
            var pickup = item.AddComponent(GameplayType("ItemPickup"));
            Set(pickup, "itemData", data);
            return item.transform;
        }

        private Behaviour Point(string id, string room, ScriptableObject data, Vector3 position)
        {
            var item = Child(id);
            item.transform.position = position;
            var point = (Behaviour)item.AddComponent(GameplayType("EscapeTheOffice.Randomization.Unity.ItemSpawnPoint"));
            Set(point, "spawnPointId", id);
            Set(point, "roomId", room);
            Set(point, "dedicatedItem", data);
            return point;
        }

        private ScriptableObject CreateData(string itemId)
        {
            var data = ScriptableObject.CreateInstance(GameplayType("ItemData"));
            Set(data, "itemId", itemId);
            ownedData.Add(data);
            return data;
        }

        private static object Binding(ScriptableObject data, Transform item)
        {
            var binding = Activator.CreateInstance(GameplayType("EscapeTheOffice.Randomization.Unity.SceneItemBinding"));
            Set(binding, "itemData", data);
            Set(binding, "worldItem", item);
            return binding;
        }

        private void SetBindings(IEnumerable<Behaviour> points, object[] bindings)
        {
            var source = points.ToArray();
            var array = Array.CreateInstance(GameplayType("EscapeTheOffice.Randomization.Unity.ItemSpawnPoint"), source.Length);
            for (int i = 0; i < source.Length; i++) array.SetValue(source[i], i);
            var itemArray = Array.CreateInstance(GameplayType("EscapeTheOffice.Randomization.Unity.SceneItemBinding"), bindings.Length);
            for (int i = 0; i < bindings.Length; i++) itemArray.SetValue(bindings[i], i);
            Set(Spawner, "spawnPoints", array);
            Set(Spawner, "items", itemArray);
        }

        public AsyncOperation Cleanup()
        {
            // Deactivate synchronously so incomplete fixture UI/input never reaches Start/Update.
            Root.SetActive(false);
            Computer.Dispose();
            foreach (var data in ownedData)
                if (Application.isPlaying) UnityEngine.Object.Destroy(data);
                else UnityEngine.Object.DestroyImmediate(data);
#if UNITY_EDITOR
            if (preview)
            {
                EditorSceneManager.ClosePreviewScene(Scene);
                return null;
            }
#endif
            return SceneManager.UnloadSceneAsync(Scene);
        }
    }
}
