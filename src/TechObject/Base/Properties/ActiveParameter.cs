using System.Collections.Generic;
using System.Linq;

namespace TechObject
{
    /// <summary>
    /// Активный (отображаемый) параметр
    /// </summary>
    public class ActiveParameter : BaseParameter
    {
        public ActiveParameter(string luaName, string name, 
            string defaultValue = "", List<DisplayObject> displayObjects = null)
            : base(luaName, name, defaultValue, displayObjects) { }

        public override BaseParameter Clone()
        {
            var newProperty = new ActiveParameter(LuaName, Name,
                DefaultValue, DisplayObjects);
            newProperty.NeedDisable = NeedDisable;
            newProperty.OneValueOnly = OneValueOnly;
            newProperty.SetNewValue(Value);
            return newProperty;
        }

        public override bool IsEmpty => Value == DefaultValue && DefaultValue == "";

        /// <summary>
        /// Записывается только одно значение, которое может быть перезаписано.
        /// </summary>
        public bool OneValueOnly { get; set; }

        /// <summary>
        /// В поле может быть только одно значение: новое заменяет старое.
        /// Параметр объекта в доп. свойстве операции всегда один.
        /// </summary>
        public bool IsSingleValue => OneValueOnly ||
            DisplayParameters && Owner is BaseOperation;

        #region реализация ItreeViewItem
        public override bool SetNewValue(string newValue)
        {   
            if (DisplayParameters && Owner is BaseOperation) 
                OneValueOnly = true;

            if (!IsStubValue(newValue))
            {
                if (OneValueOnly)
                {
                    string[] values = newValue.Trim().Split(' ');
                    return base.SetNewValue(values.Last());
                }
                else
                {
                    return base.SetNewValue(newValue);
                }
            }
            else
            {
                string value = StaticHelper.CommonConst.StubForCells;
                return base.SetNewValue(value);
            }
        }

        public override bool IsReplaceable
        {
            get
            {
                return true;
            }
        }

        override public bool IsCopyable
        {
            get
            {
                return true;
            }
        }

        public override bool IsDeletable
        {
            get
            {
                return true;
            }
        }
        #endregion
    }
}