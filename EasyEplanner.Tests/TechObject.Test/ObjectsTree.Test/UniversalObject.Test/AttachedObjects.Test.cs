using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TechObject;
using NUnit.Framework;
using Moq;
using TechObject.AttachedObjectStrategy;

namespace TechObjectTests
{
    public class AttachedObjectsTest
    {

        [Test]
        public void UpdateOnGenerictechObject()
        {
            var techObjectManagerMock = new Mock<ITechObjectManager>();

            var baseTechObject = new BaseTechObject()
            {
                S88Level = 2,
                EplanName = "base_tech_object"
            };

            var techObject_1 = new TechObject.TechObject("Танк", GetN => 1, 1, 2, "OBJ1", -1, "OBJ11", "", baseTechObject);
            var techObject_2 = new TechObject.TechObject("Танк", GetN => 2, 2, 2, "OBJ2", -1, "OBJ21", "", baseTechObject);
            var techObject_3 = new TechObject.TechObject("Танк", GetN => 3, 3, 3, "OBJ3", -1, "OBJ31", "", baseTechObject);


            techObjectManagerMock.Setup(m => m.GetTObject(1)).Returns(techObject_1);
            techObjectManagerMock.Setup(m => m.GetTObject(2)).Returns(techObject_2);
            techObjectManagerMock.Setup(m => m.GetTObject(3)).Returns(techObject_3);

            techObjectManagerMock.Setup(m => m.GetTechObjectN(It.IsAny<string>(), "OBJ1", 1)).Returns(1);
            techObjectManagerMock.Setup(m => m.GetTechObjectN(It.IsAny<string>(), "OBJ2", 2)).Returns(2);
            techObjectManagerMock.Setup(m => m.GetTechObjectN(It.IsAny<string>(), "OBJ3", 3)).Returns(3);

            techObjectManagerMock.Setup(m => m.TypeAdjacentTObjectIdByTNum(1, 2)).Returns(2);
            techObjectManagerMock.Setup(m => m.TypeAdjacentTObjectIdByTNum(3, 2)).Returns(3);

            var techObject = new TechObject.TechObject("Танк", GetN => 1, 2, 2, "TANK", -1, "TANK", "", baseTechObject);
            var genericTechObject = new GenericTechObject(techObject);

            var managerInstance = typeof(TechObject.TechObject).GetProperty("TechObjectManagerInstance",
                System.Reflection.BindingFlags.Instance |
                System.Reflection.BindingFlags.Public);
            managerInstance.SetValue(techObject, techObjectManagerMock.Object);

            var attachedObjects = techObject.AttachedObjects;
            var genericAttachedObjects = genericTechObject.AttachedObjects;

            var attachedObjectsManagerField = typeof(AttachedObjects).GetField("techObjectManager",
                System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic);

            var TOManagerField = typeof(BaseStrategy).GetField("techObjectManager",
                System.Reflection.BindingFlags.NonPublic |
                System.Reflection.BindingFlags.Instance);

            attachedObjectsManagerField.SetValue(null, techObjectManagerMock.Object);
            TOManagerField.SetValue(attachedObjects.WorkStrategy, techObjectManagerMock.Object);

            genericAttachedObjects.SetValue("1 3");

            Assert.Multiple(() =>
            {
                attachedObjects.UpdateOnGenericTechObject(genericAttachedObjects);
                Assert.AreEqual("2 3", attachedObjects.Value);
            });
        }

        [TestCase("1 3", "\"Танк 1\", \"Танк 3\"")]
        [TestCase("2 1", "\"Танк 2\", \"Танк 1\"")]
        [TestCase("1 2 3", "\"Танк 1\", \"Танк 2\", \"Танк 3\"")]
        public void GenerateAttachedObjectsString(string objects, string expectedResultString)
        {
            var baseTechObject = new BaseTechObject()
            {
                S88Level = 2,
                EplanName = "base_tech_object"
            };
            var techObject = new TechObject.TechObject("Танк", GetN => 1, 1, 2, "TANK", -1, "TANK", "", baseTechObject);
            var attachedObjects = techObject.AttachedObjects;

            var method = typeof(AttachedObjects).GetMethod("GenerateAttachedObjectsString",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);

            var techObjectManagerMock = new Mock<ITechObjectManager>();
            var techObject_1 = new TechObject.TechObject("Танк", GetN => 1, 1, 2, "OBJ1", -1, "OBJ11", "", baseTechObject);
            var techObject_2 = new TechObject.TechObject("Танк", GetN => 2, 2, 2, "OBJ2", -1, "OBJ21", "", baseTechObject);
            var techObject_3 = new TechObject.TechObject("Танк", GetN => 3, 3, 2, "OBJ3", -1, "OBJ31", "", baseTechObject);

            techObjectManagerMock.Setup(m => m.GetTObject(1)).Returns(techObject_1);
            techObjectManagerMock.Setup(m => m.GetTObject(2)).Returns(techObject_2);
            techObjectManagerMock.Setup(m => m.GetTObject(3)).Returns(techObject_3);

            var attachedObjectsManagerField = typeof(AttachedObjects).GetField("techObjectManager",
                 System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic);

            attachedObjectsManagerField.SetValue(null, techObjectManagerMock.Object);

            var res = method.Invoke(attachedObjects, new object[] { objects });

            Assert.AreEqual(expectedResultString, res);
        }

        [Test]
        public void InsertCopy()
        {
            var techObjectManagerMock = new Mock<ITechObjectManager>();

            var baseTechObject_tank = new BaseTechObject()
            {
                S88Level = 1,
                EplanName = "TANK",
                Name = "tank",
            };

            var baseTechObject_aggregate = new BaseTechObject()
            {
                S88Level = 2,
                EplanName = "TANK",
                Name = "aggregate_1",
            };

            var baseTechObject_aggregate2 = new BaseTechObject()
            {
                S88Level = 2,
                EplanName = "TANK",
                Name = "aggregate_2",
            };

            var techObject_1 = new TechObject.TechObject("Танк", GetN => 1, 1, 2, "", -1, "", "", baseTechObject_tank);
            var techObject_2 = new TechObject.TechObject("Агрегат", GetN => 2, 2, 2, "", -1, "", "", baseTechObject_tank);
            var techObject_3 = new TechObject.TechObject("Агрегат", GetN => 3, 3, 3, "", -1, "", "", baseTechObject_aggregate);
            var techObject_4 = new TechObject.TechObject("Агрегат", GetN => 4, 4, 3, "", -1, "", "", baseTechObject_aggregate);
            var techObject_5 = new TechObject.TechObject("Агрегат2", GetN => 5, 5, 3, "", -1, "", "", baseTechObject_aggregate2);

            techObjectManagerMock.Setup(m => m.GetTObject(1)).Returns(techObject_1);
            techObjectManagerMock.Setup(m => m.GetTObject(2)).Returns(techObject_2);
            techObjectManagerMock.Setup(m => m.GetTObject(3)).Returns(techObject_3);
            techObjectManagerMock.Setup(m => m.GetTObject(4)).Returns(techObject_4);
            techObjectManagerMock.Setup(m => m.GetTObject(5)).Returns(techObject_5);

            techObjectManagerMock.Setup(m => m.GetTechObjectN(techObject_1)).Returns(1);
            techObjectManagerMock.Setup(m => m.GetTechObjectN(techObject_2)).Returns(2);
            techObjectManagerMock.Setup(m => m.GetTechObjectN(techObject_3)).Returns(3);
            techObjectManagerMock.Setup(m => m.GetTechObjectN(techObject_4)).Returns(4);
            techObjectManagerMock.Setup(m => m.GetTechObjectN(techObject_5)).Returns(5);

            var managerInstance = typeof(TechObject.TechObject).GetProperty("TechObjectManagerInstance",
                System.Reflection.BindingFlags.Instance |
                System.Reflection.BindingFlags.Public);
            managerInstance.SetValue(techObject_1, techObjectManagerMock.Object);
            managerInstance.SetValue(techObject_2, techObjectManagerMock.Object);
            managerInstance.SetValue(techObject_3, techObjectManagerMock.Object);
            managerInstance.SetValue(techObject_4, techObjectManagerMock.Object);
            managerInstance.SetValue(techObject_5, techObjectManagerMock.Object);

            var baseStrategyTechObjectManager = typeof(BaseStrategy).GetField("techObjectManager",
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);

            baseStrategyTechObjectManager.SetValue(techObject_1.AttachedObjects.WorkStrategy,
                techObjectManagerMock.Object);
            baseStrategyTechObjectManager.SetValue(techObject_2.AttachedObjects.WorkStrategy,
                techObjectManagerMock.Object);

            Assert.Multiple(() =>
            {
                techObject_1.AttachedObjects.SetNewValue("3");
                techObject_2.AttachedObjects.SetNewValue("4 5");

                techObject_1.AttachedObjects.InsertCopy(techObject_2.AttachedObjects);
                Assert.AreEqual("3 5", techObject_1.AttachedObjects.Value);

                techObject_1.AttachedObjects.Replace(null, techObject_2.AttachedObjects);
                Assert.AreEqual("4 5", techObject_1.AttachedObjects.Value);
            });


        }

        [Test]
        public void AttachedObjectsAbilities()
        {
            var attachedObj = new AttachedObjects("", null, new AttachedWithoutInitStrategy("", "", null));
            Assert.Multiple(() =>
            {
                Assert.IsTrue(attachedObj.IsCopyable);
                Assert.IsTrue(attachedObj.IsReplaceable);
                Assert.IsTrue(attachedObj.IsInsertableCopy);
            });
        }

        [Test]
        public void CheckBinding()
        {
            var unit = new TechObject.TechObject("Unit", GetN => 1, 1, 1, "", -1, "", "", new BaseTechObject()
            {
                S88Level = 1
            });

            var boiler = new TechObject.TechObject("Boiler", GetN => 2, 1, 1, "", -1, "", "",
                new BaseTechObject() { Name = "Бойлер", DenyBindingToUnit = true });
            var line = new TechObject.TechObject("Line", GetN => 3, 1, 1, "", -1, "", "",
                new BaseTechObject() { Name = "Линия", DenyBindingToUnit = false });

            var techObjectManager = Mock.Of<ITechObjectManager>(m => 
                m.GetTObject(2) == boiler &&
                m.GetTObject(3) == line);

            var techObjectManagerFiled = typeof(AttachedObjects).GetField("techObjectManager",
                    System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
            techObjectManagerFiled.SetValue(null, techObjectManager);

            Assert.Multiple(() =>
            {
                var attachedObj = new AttachedObjects("", unit, 
                    Mock.Of<IAttachedObjectsStrategy>(s =>
                        s.GetValidTechObjNums(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<bool>()) == new List<int>() { 2, 3 }));
                Assert.AreEqual($"К аппарату [ {unit.Name} №{unit.TechNumber} ] нельзя привязывать базовые объекты типа: {boiler.BaseTechObject.Name}\n",
                    attachedObj.CheckBindingToUnit());
                
                attachedObj = new AttachedObjects("", unit,
                    Mock.Of<IAttachedObjectsStrategy>(s => 
                    s.GetValidTechObjNums(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<bool>()) == new List<int>() { 3 }));
                Assert.AreEqual("", attachedObj.CheckBindingToUnit());

                attachedObj = new AttachedObjects("", boiler, new AttachedWithInitStrategy("", "", new List<BaseTechObjectManager.ObjectType>() { }));
                Assert.AreEqual("", attachedObj.CheckBindingToUnit());
            });
        }

        // Параметры: старое значение, новое, результат.
        // Общих объектов нет. Раньше получалось "5 6 1 2 3"
        [TestCase("5 6", "1 2 3", "1 2 3")]
        // Общий объект 3 остается первым, новые идут за ним
        [TestCase("3 6", "1 2 3", "3 1 2")]
        // Прежний порядок 2, 1 сохраняется
        [TestCase("2 1", "1 2 3", "2 1 3")]
        // Раньше ничего не было привязано
        [TestCase("", "1 2", "1 2")]
        // Объектов стало меньше: берется новое значение как есть
        [TestCase("1 2 3", "3 1", "3 1")]
        public void MoveNewValuesInTheEndOfString_RemovesOldValuesNotInNew(
            string oldValue, string newValue, string expected)
        {
            var techObject = new TechObject.TechObject("", GetN => 1, 1, 1, "",
                -1, "", "", null);

            var result = typeof(AttachedObjects).GetMethod(
                "MoveNewValuesInTheEndOfString",
                System.Reflection.BindingFlags.NonPublic |
                System.Reflection.BindingFlags.Instance)
                .Invoke(techObject.AttachedObjects,
                    new object[] { newValue, oldValue });

            Assert.AreEqual(expected, result);
        }

        [TestCase(false, "")]
        [TestCase(true, "2")]
        public void GetValidTechObjNums_MutualBinding_CheckedOnlyForTechObject(
            bool isGeneric, string expected)
        {
            // К агрегату 2 уже привязан объект 1. Привязать агрегат 2 к
            // обычному объекту 1 нельзя: они ссылались бы друг на друга. У
            // типового объекта 1 своя нумерация, это другой объект, и проверка
            // не нужна.
            const int selectedObject = 1;
            var aggregate = new TechObject.TechObject("", GetN => 2, 1, 1, "",
                -1, "", "", new BaseTechObject() { S88Level = 2 });
            aggregate.AttachedObjects.SetValue($"{selectedObject}");
            var strategy = new AttachedWithInitStrategy("", "",
                new List<BaseTechObjectManager.ObjectType>
                {
                    BaseTechObjectManager.ObjectType.Aggregate
                });
            // Вместо менеджера проекта - заглушка с одним агрегатом
            typeof(BaseStrategy).GetField("techObjectManager",
                System.Reflection.BindingFlags.NonPublic |
                System.Reflection.BindingFlags.Instance)
                .SetValue(strategy, Mock.Of<ITechObjectManager>(m =>
                    m.GetTObject(2) == aggregate));

            var numbers = strategy.GetValidTechObjNums("2", selectedObject,
                isGeneric);

            Assert.AreEqual(expected, string.Join(" ", numbers));
        }
    }
}
