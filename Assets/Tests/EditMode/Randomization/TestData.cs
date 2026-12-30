// Builds synthetic catalogues; these fixtures are not an approved release seed pool.
using System.Collections.Generic;
using System.Linq;

namespace EscapeTheOffice.Randomization.Tests
{
    internal static class TestData
    {
        public static SpawnCatalogue CrossReferenceCatalogue() => new SpawnCatalogue(PuzzleCatalogue().Candidates.Concat(new[]
        {
            new SpawnCandidate("inspection_clue.open_office.filing_cabinet_02",ItemIds.InspectionClue,RoomIds.OpenOffice),
            new SpawnCandidate("inspection_clue.meeting_room.storage_cabinet",ItemIds.InspectionClue,RoomIds.MeetingRoom),
            new SpawnCandidate("inspection_clue.server_room.ups_top",ItemIds.InspectionClue,RoomIds.ServerRoom),
            new SpawnCandidate("inspection_clue.reception.reception_desk_west",ItemIds.InspectionClue,RoomIds.Reception)
        }),new[]{ItemIds.AccessCard,ItemIds.DrawerKey,ItemIds.InspectionClue});

        public static SpawnCatalogue PuzzleCatalogue()
        {
            return new SpawnCatalogue(Catalogue().Candidates.Concat(new[]
            {
                new SpawnCandidate("drawer_key.open_office.desk_02_south", ItemIds.DrawerKey, RoomIds.OpenOffice),
                new SpawnCandidate("drawer_key.meeting_room.table_south_east", ItemIds.DrawerKey, RoomIds.MeetingRoom),
                new SpawnCandidate("drawer_key.server_room.maintenance_desk_west", ItemIds.DrawerKey, RoomIds.ServerRoom),
                new SpawnCandidate("drawer_key.reception.coffee_table_east", ItemIds.DrawerKey, RoomIds.Reception)
            }), new[] { ItemIds.AccessCard, ItemIds.DrawerKey });
        }

        public static SpawnCatalogue Catalogue()
        {
            return new SpawnCatalogue(new[]
            {
                new SpawnCandidate("access_card.open_office.desk_04_south", ItemIds.AccessCard, RoomIds.OpenOffice),
                new SpawnCandidate("access_card.meeting_room.table_south", ItemIds.AccessCard, RoomIds.MeetingRoom),
                new SpawnCandidate("access_card.server_room.maintenance_desk", ItemIds.AccessCard, RoomIds.ServerRoom)
            }, new[] { ItemIds.AccessCard });
        }

        public static RunConfiguration Valid()
        {
            return new RunConfiguration(0, 3, 4, 3, ConfigurationVersions.CurrentScenario,
                "0011", "1111", "00", "11", new[]
                {
                    new ItemPlacement(ItemIds.AccessCard,
                        "access_card.open_office.desk_04_south", RoomIds.OpenOffice)
                }, RunConfigurationGenerator.GenerateDepartmentClue(0, "00"), LogoPuzzleGenerator.Generate(0));
        }

        public static RunConfiguration Copy(RunConfiguration c, int? seed = null,
            int? generator = null, int? rules = null, int? catalogue = null,
            string scenario = null, string manager = null, string container = null,
            string first = null, string last = null, IEnumerable<ItemPlacement> placements = null)
        {
            return new RunConfiguration(seed ?? c.Seed, generator ?? c.GeneratorVersion,
                rules ?? c.RulesVersion, catalogue ?? c.CatalogueVersion, scenario ?? c.ScenarioId,
                manager ?? c.ManagerKeypadPassword, container ?? c.AccessCardContainerPassword,
                first ?? c.FirstTwoDigits, last ?? c.LastTwoDigits, placements ?? c.Placements,
                first != null && RunConfigurationValidator.IsDepartmentCode(first) ?
                    RunConfigurationGenerator.GenerateDepartmentClue(seed ?? c.Seed, first) : c.DepartmentClue, c.LogoPuzzle);
        }
    }
}
