// Pins all legacy fields to the captured pre-feature configuration, not to the new generator itself.
using System.Linq;
using NUnit.Framework;

namespace EscapeTheOffice.Randomization.Tests
{
    public sealed class LogoLegacyCompatibilityTests
    {
        [TestCase(0, "2051|5133|20|51|access_card=access_card.meeting_room.table_south@meeting_room;drawer_key=drawer_key.reception.coffee_table_east@reception;inspection_clue=inspection_clue.meeting_room.storage_cabinet@meeting_room|operations|administration=93;finance=80;human_resources=68;operations=20;security=42;technical_support=85")]
        [TestCase(1, "7577|2902|75|77|access_card=access_card.server_room.maintenance_desk@server_room;drawer_key=drawer_key.reception.coffee_table_east@reception;inspection_clue=inspection_clue.open_office.filing_cabinet_02@open_office|technical_support|administration=68;finance=70;human_resources=86;operations=48;security=42;technical_support=75")]
        [TestCase(5, "8073|6039|80|73|access_card=access_card.open_office.desk_04_south@open_office;drawer_key=drawer_key.open_office.desk_02_south@open_office;inspection_clue=inspection_clue.server_room.ups_top@server_room|finance|administration=59;finance=80;human_resources=62;operations=10;security=18;technical_support=17")]
        [TestCase(9, "4915|8575|49|15|access_card=access_card.meeting_room.table_south@meeting_room;drawer_key=drawer_key.meeting_room.table_south_east@meeting_room;inspection_clue=inspection_clue.reception.reception_desk_west@reception|operations|administration=31;finance=92;human_resources=32;operations=49;security=04;technical_support=21")]
        [TestCase(64, "0578|1397|05|78|access_card=access_card.meeting_room.table_south@meeting_room;drawer_key=drawer_key.meeting_room.table_south_east@meeting_room;inspection_clue=inspection_clue.server_room.ups_top@server_room|security|administration=87;finance=47;human_resources=86;operations=92;security=05;technical_support=51")]
        public void CapturedLegacyValuesRemainExact(int seed,string expected)
        {
            var c=RunConfigurationGenerator.Generate(seed,TestData.CrossReferenceCatalogue());
            string actual=string.Join("|",new[]{c.ManagerKeypadPassword,c.AccessCardContainerPassword,c.FirstTwoDigits,c.LastTwoDigits,
                string.Join(";",c.Placements.Select(p=>p.ItemId+"="+p.SpawnPointId+"@"+p.RoomId)),c.DepartmentClue.TargetDepartmentId,
                string.Join(";",c.DepartmentClue.Assignments.Select(a=>a.DepartmentId+"="+a.Code))});
            Assert.That(actual,Is.EqualTo(expected));
        }
    }
}
