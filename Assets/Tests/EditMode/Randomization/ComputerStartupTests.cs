// Rejects damaged computer dependencies before scene placement; real Awake failure ordering is prepared separately.
using System;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

namespace EscapeTheOffice.Randomization.Tests
{
    public sealed class ComputerStartupTests
    {
        private StartupFixture f;
        [TearDown] public void Cleanup(){f?.Cleanup();f=null;}
        [TestCase("missing")] [TestCase("logo")] [TestCase("ui")] [TestCase("target")] [TestCase("disabled")]
        public void InvalidComputerPreflightKeepsOriginalItemsUnchanged(string defect)
        {
            f=new StartupFixture(0);var key=f.AddDrawerKeyCandidates();var memo=f.AddSecurityMemoCandidates();f.Root.SetActive(true);
            var before=new[]{f.Card.position,key.position,memo.position};
            if(defect=="missing")StartupFixture.Set(f.Session,"computerPuzzle",null);
            if(defect=="logo")StartupFixture.Set(f.Computer.Controller,"logo",null);
            if(defect=="ui")StartupFixture.Set(f.Computer.UI,"rewardText",null);
            if(defect=="target")StartupFixture.Set(f.Computer.Controller,"interactionTarget",null);
            if(defect=="disabled")((Behaviour)f.Computer.Controller).enabled=false;
            var args=new object[]{null,null,null,null};Assert.That((bool)f.Session.GetType().GetMethod("TryBuildPreview").Invoke(f.Session,args),Is.False);
            Assert.That((string)args[3],Does.Contain("Computer puzzle"));CollectionAssert.AreEqual(before,new[]{f.Card.position,key.position,memo.position});
        }
    }
}
