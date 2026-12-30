// Checks local mathematical guarantees, mutable progress and captured legacy outputs without a puzzle solver.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

namespace EscapeTheOffice.Randomization.Tests
{
    public sealed class LogoPuzzleCoreTests
    {
        [TestCase(0)] [TestCase(1)] [TestCase(5)] [TestCase(9)] [TestCase(64)] [TestCase(int.MaxValue)]
        public void SameSeedReproducesValidatedBoardAndEvidence(int seed)
        {
            var a=LogoPuzzleGenerator.Generate(seed);var b=LogoPuzzleGenerator.Generate(seed);
            CollectionAssert.AreEqual(a.InitialCells,b.InitialCells);CollectionAssert.AreEqual(a.Witness,b.Witness);
            Assert.That(LogoPuzzleValidator.Validate(a),Is.Empty);Assert.That(a.Attempts,Is.InRange(1,32));
            VerifyIndependent(a);
        }
        private static void VerifyIndependent(LogoPuzzleConfiguration c)
        {
            CollectionAssert.AreEquivalent(Enumerable.Range(0,9),c.InitialCells);
            var board=Enumerable.Range(1,8).Concat(new[]{0}).ToArray();int empty=8;
            foreach(int next in c.Witness)
            {Assert.That(Math.Abs(next/3-empty/3)+Math.Abs(next%3-empty%3),Is.EqualTo(1));board[empty]=board[next];board[next]=0;empty=next;}
            CollectionAssert.AreEqual(board,c.InitialCells);Assert.That(c.Witness.Count,Is.LessThanOrEqualTo(18));
            int inversions=0;for(int i=0;i<9;i++)for(int j=i+1;j<9;j++)if(board[i]!=0&&board[j]!=0&&board[i]>board[j])inversions++;
            Assert.That(inversions%2,Is.Zero);
            int distance=Enumerable.Range(0,9).Where(i=>board[i]!=0).Sum(i=>Math.Abs(i/3-(board[i]-1)/3)+Math.Abs(i%3-(board[i]-1)%3));
            Assert.That(distance,Is.InRange(8,12));
        }
        [Test]
        public void BroadSeedSampleHasMeaningfulVarietyAndCertifiedBounds()
        {
            var layouts=new HashSet<string>();int fallbacks=0,min=99,max=0,maxAttempts=0;
            for(int seed=0;seed<4096;seed++)
            {
                var c=LogoPuzzleGenerator.Generate(seed);VerifyIndependent(c);Assert.That(LogoPuzzleValidator.Validate(c),Is.Empty);
                layouts.Add(string.Join(",",c.InitialCells));if(c.UsedFallback)fallbacks++;
                int m=LogoPuzzleValidator.Manhattan(c.InitialCells);min=Math.Min(min,m);max=Math.Max(max,m);maxAttempts=Math.Max(maxAttempts,c.Attempts);
            }
            Assert.That(layouts.Count,Is.GreaterThanOrEqualTo(128));
            TestContext.WriteLine("LOGO_SAMPLE seeds=4096 distinct="+layouts.Count+" fallbacks="+fallbacks+" Manhattan="+min+".."+max+" maxAttempts="+maxAttempts);
        }
        [Test]
        public void ForcedFallbackUsesFourDistinctCertifiedLayoutsDeterministically()
        {
            var indices=new HashSet<int>();var boards=new HashSet<string>();
            for(int seed=0;seed<128;seed++)
            {
                var c=LogoPuzzleGenerator.Generate(seed,0);VerifyIndependent(c);Assert.That(c.UsedFallback,Is.True);Assert.That(c.Attempts,Is.Zero);
                Assert.That(LogoPuzzleValidator.Validate(c),Is.Empty);CollectionAssert.AreEqual(c.InitialCells,LogoPuzzleGenerator.Generate(seed,0).InitialCells);
                indices.Add(c.FallbackIndex);boards.Add(string.Join(",",c.InitialCells));
            }
            Assert.That(indices.Count,Is.EqualTo(4));Assert.That(boards.Count,Is.EqualTo(4));
            TestContext.WriteLine("LOGO_FALLBACK seeds=128 occurrences=128 distinct=4 witnessLength=18");
        }
        [Test] public void RejectedNormalAttemptFallsThroughToCertifiedFallback()
        {
            int fallbackCount=0;
            for(int seed=0;seed<256;seed++)
            {
                var c=LogoPuzzleGenerator.Generate(seed,1);Assert.That(c.Attempts,Is.EqualTo(1));VerifyIndependent(c);
                Assert.That(LogoPuzzleValidator.Validate(c),Is.Empty);if(c.UsedFallback)fallbackCount++;
            }
            Assert.That(fallbackCount,Is.GreaterThan(0));Assert.That(fallbackCount,Is.LessThan(256));
            TestContext.WriteLine("LOGO_EXHAUSTION seeds=256 attemptBudget=1 fallbacks="+fallbackCount);
        }
        [TestCase(-1)] [TestCase(33)]
        public void InvalidGenerationBudgetRejected(int count)=>Assert.Throws<ArgumentOutOfRangeException>(()=>LogoPuzzleGenerator.Generate(0,count));
        [Test] public void NegativeSeedRejected()=>Assert.Throws<ArgumentOutOfRangeException>(()=>LogoPuzzleGenerator.Generate(-1));

        private static LogoPuzzleConfiguration CentreBoard()=>Enumerable.Range(0,128).Select(s=>LogoPuzzleGenerator.Generate(s,0)).First(c=>c.FallbackIndex==2);
        [TestCase(1)] [TestCase(3)] [TestCase(5)] [TestCase(7)]
        public void LegalMovesCoverAllDirections(int index)
        {var state=new SlidingPuzzleState(CentreBoard());Assert.That(state.EmptyIndex,Is.EqualTo(4));Assert.That(state.TryMove(index),Is.True);Assert.That(state.EmptyIndex,Is.EqualTo(index));}
        [TestCase(-1)] [TestCase(9)] [TestCase(int.MinValue)] [TestCase(0)] [TestCase(2)] [TestCase(4)] [TestCase(6)] [TestCase(8)]
        public void InvalidDiagonalAndEmptySelectionsDoNotChangeProgress(int index)
        {var state=new SlidingPuzzleState(CentreBoard());var before=state.Cells.ToArray();Assert.That(state.TryMove(index),Is.False);CollectionAssert.AreEqual(before,state.Cells);}
        [Test]
        public void RowWrapIsNotAdjacent()
        {
            var c=Enumerable.Range(0,128).Select(s=>LogoPuzzleGenerator.Generate(s)).First(x=>Array.IndexOf(x.InitialCells.ToArray(),0)==2||Array.IndexOf(x.InitialCells.ToArray(),0)==3);
            var state=new SlidingPuzzleState(c);Assert.That(state.TryMove(state.EmptyIndex==2?3:2),Is.False);
        }
        [Test]
        public void ResetCopiesInitialAndCompletionLatches()
        {
            var c=CentreBoard();var state=new SlidingPuzzleState(c);state.TryMove(1);Assert.That(state.Cells.SequenceEqual(c.InitialCells),Is.False);
            Assert.That(state.Reset(),Is.True);CollectionAssert.AreEqual(c.InitialCells,state.Cells);
            var blanks=new[]{8}.Concat(c.Witness).ToArray();
            for(int i=c.Witness.Count-1;i>=0;i--) {if(state.IsCompleted)break;Assert.That(state.TryMove(blanks[i]),Is.True);}
            Assert.That(state.IsCompleted,Is.True);CollectionAssert.AreEqual(new[]{1,2,3,4,5,6,7,8,0},state.Cells);
            Assert.That(state.TryMove(7),Is.False);Assert.That(state.Reset(),Is.False);
            Assert.That(new SlidingPuzzleState(c).IsCompleted,Is.False);
        }
        [Test]
        public void ConfigurationAndStateRejectExternalMutation()
        {
            var valid=CentreBoard();var cells=valid.InitialCells.ToArray();var path=valid.Witness.ToArray();
            var copy=new LogoPuzzleConfiguration(cells,path,0,valid.FallbackIndex);cells[0]=99;path[0]=99;
            CollectionAssert.AreEqual(valid.InitialCells,copy.InitialCells);CollectionAssert.AreEqual(valid.Witness,copy.Witness);
            Assert.Throws<NotSupportedException>(()=>((IList<int>)copy.InitialCells)[0]=99);
            Assert.Throws<NotSupportedException>(()=>((IList<int>)new SlidingPuzzleState(copy).Cells)[0]=99);
        }
        [TestCase("null")] [TestCase("short")] [TestCase("duplicate")] [TestCase("negative")] [TestCase("range")]
        [TestCase("solved")] [TestCase("parity")] [TestCase("witness")] [TestCase("long witness")] [TestCase("attempts")]
        public void InvalidOrUnsolvableDataIsIndependentlyRejected(string defect)
        {
            var c=CentreBoard();var cells=c.InitialCells.ToArray();var path=c.Witness.ToArray();int attempts=0;
            if(defect=="short")cells=cells.Take(8).ToArray();if(defect=="duplicate")cells[0]=0;if(defect=="negative")cells[0]=-1;if(defect=="range")cells[0]=9;
            if(defect=="solved")cells=new[]{1,2,3,4,5,6,7,8,0};
            if(defect=="parity"){int temp=cells[0];cells[0]=cells[1];cells[1]=temp;}
            if(defect=="witness")path[0]=0;if(defect=="long witness")path=path.Concat(new[]{0}).ToArray();if(defect=="attempts")attempts=33;
            var invalid=defect=="null"?null:new LogoPuzzleConfiguration(cells,path,attempts,c.FallbackIndex);
            Assert.That(LogoPuzzleValidator.Validate(invalid),Is.Not.Empty);Assert.Throws<ArgumentException>(()=>new SlidingPuzzleState(invalid));
        }
        [Test]
        public void ExportRoundTripContainsEvidenceAndNoFullSolvabilityClaim()
        {
            var c=RunConfigurationGenerator.Generate(64,TestData.CrossReferenceCatalogue());
            var json=JsonUtility.ToJson(RunConfigurationExport.Create(c,RunConfigurationValidator.Validate(c,TestData.CrossReferenceCatalogue()),"DevelopmentCandidate"));
            var document=JsonUtility.FromJson<ConfigurationExportDocument>(json);var restored=RunConfigurationExport.FromDto(document.configuration);
            Assert.That(document.validation.fullSolvability,Is.EqualTo("NotEvaluated"));Assert.That(restored.GeneratorVersion,Is.EqualTo(3));Assert.That(restored.RulesVersion,Is.EqualTo(4));
            CollectionAssert.AreEqual(c.LogoPuzzle.InitialCells,restored.LogoPuzzle.InitialCells);CollectionAssert.AreEqual(c.LogoPuzzle.Witness,restored.LogoPuzzle.Witness);
            Assert.That(RunConfigurationValidator.Validate(restored,TestData.CrossReferenceCatalogue()).IsValid,Is.True);
        }
        [Test] public void MissingPuzzleDataRejectsOtherwiseValidRunConfiguration()
        {
            var c=TestData.Valid();var dto=RunConfigurationExport.Create(c,RunConfigurationValidator.Validate(c,TestData.Catalogue()),"DevelopmentCandidate").configuration;
            dto.logoPuzzle=null;var invalid=RunConfigurationExport.FromDto(dto);
            Assert.That(RunConfigurationValidator.Validate(invalid,TestData.Catalogue()).Errors,Does.Contain("Logo puzzle configuration is required."));
        }
        [Test] public void IndependentParityDistanceAndWitnessGuardsReportTheirOwnFailures()
        {
            var c=CentreBoard();var swapped=c.InitialCells.ToArray();int temp=swapped[0];swapped[0]=swapped[1];swapped[1]=temp;
            Assert.That(LogoPuzzleValidator.Validate(new LogoPuzzleConfiguration(swapped,c.Witness,0,c.FallbackIndex)),Does.Contain("Logo puzzle parity is unsolvable."));
            Assert.That(LogoPuzzleValidator.Validate(new LogoPuzzleConfiguration(new[]{1,2,3,4,5,6,7,8,0},c.Witness,0,c.FallbackIndex)),Does.Contain("Logo puzzle Manhattan distance must be 8–12."));
            var path=c.Witness.ToArray();path[0]=0;
            Assert.That(LogoPuzzleValidator.Validate(new LogoPuzzleConfiguration(c.InitialCells,path,0,c.FallbackIndex)),Does.Contain("Logo puzzle witness contains an illegal or reversing move."));
        }
        [Test] public void LogoStreamCannotAdvanceLegacyRandomState()
        {
            Assert.That(DeterministicRandom.LogoStream,Is.EqualTo(57UL));
            foreach(ulong stream in new[]{54UL,55UL,56UL})
            {
                var legacy=DeterministicRandom.ForSeed(64,stream);var control=DeterministicRandom.ForSeed(64,stream);
                var logo=DeterministicRandom.ForSeed(64,DeterministicRandom.LogoStream);for(int i=0;i<1000;i++)logo.NextUInt();
                Assert.That(legacy.NextUInt(),Is.EqualTo(control.NextUInt()));
            }
        }
    }
}
