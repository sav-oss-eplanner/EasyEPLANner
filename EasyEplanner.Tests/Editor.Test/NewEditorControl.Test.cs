using Editor;
using Moq;
using NUnit.Framework;
using System.Reflection;
using System.Runtime.Serialization;

namespace EasyEplannerTests
{
    public class NewEditorControlTest
    {
        [Test]
        public void ReplaceItem_NothingCopied_DoesNothing()
        {
            // Без конструктора: форма и её элементы для проверки не нужны
            var editor = (NewEditorControl)FormatterServices
                .GetUninitializedObject(typeof(NewEditorControl));
            // Strict: любое обращение к заменяемому элементу - ошибка
            var item = new Mock<ITreeViewItem>(MockBehavior.Strict);
            var replaceItem = typeof(NewEditorControl).GetMethod("ReplaceItem",
                BindingFlags.Instance | BindingFlags.NonPublic);

            // Раньше здесь возникало исключение: списка скопированного нет
            Assert.DoesNotThrow(() =>
                replaceItem.Invoke(editor, new object[] { item.Object }));
        }
    }
}
