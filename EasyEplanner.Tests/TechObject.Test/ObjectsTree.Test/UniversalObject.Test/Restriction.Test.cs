using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TechObject;
using NUnit.Framework;

namespace TechObjectTests
{
    public class RestrictionTest
    {
        [Test]
        public void ModifyRestrictObj_CopyToAnotherObject_RemovesSelfReferenceFromTotalRestriction()
        {
            var instance = typeof(TechObjectManager).GetField("instance",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
            instance.SetValue(null, null);

            var techObjectManager = TechObjectManager.GetInstance();
            for (int i = 1; i <= 3; i++)
            {
                var techObject = new TechObject.TechObject("TO" + i, getN => i, i, 1,
                    "TO" + i, -1, "TO" + i, string.Empty,
                    new BaseTechObject());
                techObject.ModesManager.AddMode("Mode 1", string.Empty);
                techObject.ModesManager.AddMode("Mode 2", string.Empty);
                techObjectManager.TechObjects.Add(techObject);
            }

            var restriction = new Restriction("Total",
                "{ 1, 1 } { 2, 1 } { 3, 1 } { 3, 2 }",
                "TotalRestriction", new SortedDictionary<int, List<int>>
                {
                    { 1, new List<int> { 1 } },
                    { 2, new List<int> { 1 } },
                    { 3, new List<int> { 1, 2 } },
                });

            restriction.ModifyRestrictObj(2, 3, 1);

            Assert.Multiple(() =>
            {
                Assert.IsTrue(restriction.RestrictDictionary.ContainsKey(1));
                Assert.IsTrue(restriction.RestrictDictionary.ContainsKey(2));
                CollectionAssert.AreEqual(new[] { 2 },
                    restriction.RestrictDictionary[3]);
            });
            techObjectManager.TechObjects.Clear();
        }

        [Test]
        public void ModifyRestrictObj_CopyLocalRestriction_MapsSourceObjectToDestination()
        {
            var instance = typeof(TechObjectManager).GetField("instance",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
            instance.SetValue(null, null);

            var techObjectManager = TechObjectManager.GetInstance();
            for (int i = 1; i <= 3; i++)
            {
                var techObject = new TechObject.TechObject("TO" + i, getN => i, i, 1,
                    "TO" + i, -1, "TO" + i, string.Empty,
                    new BaseTechObject());
                techObject.ModesManager.AddMode("Mode 1", string.Empty);
                techObject.ModesManager.AddMode("Mode 2", string.Empty);
                techObjectManager.TechObjects.Add(techObject);
            }

            var restriction = new LocalRestriction("Local", "{ 2, 2 }",
                "LocalRestriction", new SortedDictionary<int, List<int>>
                {
                    { 2, new List<int> { 2 } },
                });

            restriction.ModifyRestrictObj(2, 3, 1);

            CollectionAssert.AreEqual(new[] { 3 }, restriction.RestrictDictionary.Keys);
            CollectionAssert.AreEqual(new[] { 2 }, restriction.RestrictDictionary[3]);
            techObjectManager.TechObjects.Clear();
        }

        [Test]
        public void ChangeModeNum_Remove()
        {
            var instance = typeof(TechObjectManager).GetField("instance",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
            instance.SetValue(null, null);

            var techObject = TechObjectManager.GetInstance().AddObject(1, 1, "TANK", 2, "TANK", -1, "", "", "", "", -1, false);

            techObject.ModesManager.AddMode("mode 1", "");
            techObject.ModesManager.AddMode("mode 2", "");
            techObject.ModesManager.AddMode("mode 3", "");

            var restriciton = new Restriction("restricion", "{ 1, 1 } { 1, 2 } { 1, 3 }", "restriction", new SortedDictionary<int, List<int>>());

            restriciton.ChangeModeNum(techObject, 1, -1);

            Assert.AreEqual("{ 1, 1 } { 1, 2 }", restriciton.DisplayText[1]);
        }

    }
}
