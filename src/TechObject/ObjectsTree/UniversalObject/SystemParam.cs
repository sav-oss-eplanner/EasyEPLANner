using Editor;
using StaticHelper;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;

namespace TechObject
{
    /// <summary>
    /// Отдельный параметр технологического объекта.
    /// </summary>
    public class SystemParam : TreeViewItem
    {
        public SystemParam(GetN getN, string name, double value = 0,
            string meter = "шт", string nameLua = "",
            string luaValueType = null)
        {
            this.name = name;
            this.getN = getN;

            bool editable = false;

            this.value = new ParamProperty("Значение", value);
            this.meter = new ParamProperty("Размерность", meter,
                string.Empty, editable);

            items = [this.value, this.meter];

            LuaName = nameLua ?? string.Empty;
            LuaValueType = luaValueType;
        }

        /// <summary>
        /// Сохранение в виде таблицы Lua.
        /// </summary>
        /// <param name="prefix">Префикс (для выравнивания).</param>
        /// <returns>Описание в виде таблицы Lua.</returns>
        public string SaveAsLuaTable(string prefix)
        {
            string res = prefix + $"{LuaName} =\n";
            res += prefix + "\t{\n";
            res += prefix + "\tvalue = " + SerializeLuaValue(value.Value,
                LuaValueType) + ",\n";
            res += prefix + "\t},\n";
            return res;
        }

        private static string SerializeLuaValue(string value,
            string luaValueType)
        {
            if (luaValueType == "nil")
            {
                return "nil";
            }

            if (luaValueType == "boolean" &&
                (value == "true" || value == "false"))
            {
                return value;
            }

            if (luaValueType == "number" &&
                double.TryParse(value, NumberStyles.Float,
                    CultureInfo.InvariantCulture, out double luaNumber) &&
                !double.IsNaN(luaNumber) && !double.IsInfinity(luaNumber))
            {
                return value;
            }

            if (luaValueType == null &&
                (double.TryParse(value, NumberStyles.Float,
                    CultureInfo.CurrentCulture, out double numericValue) ||
                 double.TryParse(value, NumberStyles.Float,
                    CultureInfo.InvariantCulture, out numericValue)) &&
                !double.IsNaN(numericValue) && !double.IsInfinity(numericValue))
            {
                return numericValue.ToString("R",
                    CultureInfo.InvariantCulture);
            }

            string escapedValue = (value ?? string.Empty)
                .Replace("\\", "\\\\")
                .Replace("\"", "\\\"")
                .Replace("\r", "\\r")
                .Replace("\n", "\\n");
            return "\"" + escapedValue + "\"";
        }

        #region Реализация ITreeViewItem
        override public string[] DisplayText => [
            $"{getN(this)}. {name} - {value.Value} {meter.Value}.",
            LuaName];

        public override bool IsEditable => true;

        public override int[] EditablePart => [0, 1];

        public override string[] EditText => [Name, LuaName];

        override public ITreeViewItem[] Items => [.. items];
        #endregion

        public string Name => name;

        public string LuaName { get; private set; }

        internal string LuaValueType { get; }

        public string Meter => meter.Value;

        public ParamProperty Value => value;

        private GetN getN;

        private string name;
        private List<ITreeViewItem> items;    ///Данные для редактирования.
        private ParamProperty value;          ///Значение.
        private ParamProperty meter;          ///Размерность.
    }
}
