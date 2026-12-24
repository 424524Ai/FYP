// Proves method-level branch independence on isolated authored drawer geometry, not physical player input.
using System;
using System.Linq;
using NUnit.Framework;

namespace EscapeTheOffice.Randomization.Tests
{
    public sealed class DepartmentBranchOrderTests
    {
        [TestCase(true)]
        [TestCase(false)]
        public void BothFragmentsCanBeResolvedInEitherOrder(bool memoFirst)
        {
            var drawer=new DrawerFixture();
            try
            {
                var memo=InspectionFixture.Asset("SecurityMemo");var note=InspectionFixture.Asset("DrawerNote");
                var c=drawer.Inspection.Startup.Generate(0);drawer.Inspection.Configure(c);
                if(memoFirst)
                {
                    drawer.Add(memo);Inspect(drawer,memo,InspectionClueSource.DepartmentHint,Departments.NameFor(c.DepartmentClue.TargetDepartmentId));
                    Assert.That(drawer.Unlocked,Is.False);Assert.That(drawer.Note.activeSelf,Is.False);
                    drawer.Add(drawer.Key);Select(drawer,1);
                }
                else drawer.Add(drawer.Key);
                drawer.Interact();drawer.CollectNote();Assert.That(drawer.Unlocked,Is.True);
                Select(drawer,memoFirst?2:1);Inspect(drawer,note,InspectionClueSource.LastTwoDigits,c.LastTwoDigits);
                if(!memoFirst)
                {
                    drawer.Add(memo);Select(drawer,2);
                    Inspect(drawer,memo,InspectionClueSource.DepartmentHint,Departments.NameFor(c.DepartmentClue.TargetDepartmentId));
                }
                Assert.That(drawer.Items.Cast<object>().Count(x=>ReferenceEquals(x,drawer.Key)),Is.EqualTo(1));
            }
            finally { drawer.Cleanup(); }
        }

        private static void Select(DrawerFixture d,int index)
        {
            int current=StartupFixture.Get<int>(d.Inspection.Inventory,"SelectedIndex");
            d.Inspection.Inventory.GetType().GetMethod("CycleSelection").Invoke(d.Inspection.Inventory,new object[]{index-current});
        }

        private static void Inspect(DrawerFixture d,UnityEngine.ScriptableObject item,InspectionClueSource source,string expected)
        {
            d.Inspection.Bind(item,true,source);Assert.That(d.Inspection.Inspect(),Is.True);
            var text=d.Inspection.Pivot.GetComponentsInChildren(Type.GetType("TMPro.TextMeshPro, Unity.TextMeshPro",true)).Single();
            Assert.That(StartupFixture.Get<string>(text,"text"),Does.Contain(expected));
            d.Inspection.CloseAndRestore();Assert.That(d.Inspection.Pivot.childCount,Is.Zero);
        }
    }
}
