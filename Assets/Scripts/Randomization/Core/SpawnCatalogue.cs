// Describes dedicated candidates without retaining Unity objects or scene-discovery order.
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace EscapeTheOffice.Randomization
{
    public static class ItemIds
    {
        public const string AccessCard = "access_card";
        public const string DrawerKey = "drawer_key";
        public const string InspectionClue = "inspection_clue";
    }

    public static class RoomIds
    {
        public const string OpenOffice = "open_office";
        public const string MeetingRoom = "meeting_room";
        public const string ServerRoom = "server_room";
        public const string Reception = "reception";
    }

    public sealed class SpawnCandidate
    {
        public string SpawnPointId { get; }
        public string ItemId { get; }
        public string RoomId { get; }

        public SpawnCandidate(string spawnPointId, string itemId, string roomId)
        {
            SpawnPointId = spawnPointId;
            ItemId = itemId;
            RoomId = roomId;
        }
    }

    public sealed class SpawnCatalogue
    {
        public int Version { get; }
        public IReadOnlyList<SpawnCandidate> Candidates { get; }
        public IReadOnlyList<string> RequiredItemIds { get; }

        public SpawnCatalogue(IEnumerable<SpawnCandidate> candidates,
            IEnumerable<string> requiredItemIds, int version = ConfigurationVersions.Catalogue)
        {
            Version = version;
            Candidates = candidates == null ? null :
                new ReadOnlyCollection<SpawnCandidate>(new List<SpawnCandidate>(candidates));
            RequiredItemIds = requiredItemIds == null ? null :
                new ReadOnlyCollection<string>(new List<string>(requiredItemIds));
        }
    }
}
