using System.Collections.Generic;

namespace EplanDevice
{
    /// <summary>
    /// Технологическое устройство - аналоговый вход.
    /// </summary>
    sealed public class AI : IODevice, ISetupTerminal
    {
        public AI(string name, string eplanName, string description,
            int deviceNumber, string objectName, int objectNumber) : base(name,
                eplanName, description, deviceNumber, objectName, objectNumber)
        {
            dSubType = DeviceSubType.NONE;
            dType = DeviceType.AI;
        }

        public override string PIDUnitFormat => UnitFormat.Percentages;

        public override string SetSubType(string subtype)
        {
            base.SetSubType(subtype);

            string errStr = string.Empty;
            switch (subtype)
            {
                case "AI_VIRT":
                    break;

                case nameof(DeviceSubType.AI_EY):
                    RuntimeParameters.Add(RuntimeParameter.R_EY_NUMBER.Name, null);
                    properties.Add(Property.TERMINAL, null);

                    parameters.Add(Parameter.P_C0, null);
                    parameters.Add(Parameter.P_MIN_V, null);
                    parameters.Add(Parameter.P_MAX_V, null);
                    parameters.Add(Parameter.P_ERR, null);

                    AI.Add(new IOChannel("AI", -1, -1, -1, ""));
                    break;

                case "AI":
                case "":
                    dSubType = DeviceSubType.AI;

                    parameters.Add(Parameter.P_C0, null);
                    parameters.Add(Parameter.P_MIN_V, null);
                    parameters.Add(Parameter.P_MAX_V, null);

                    AI.Add(new IOChannel("AI", -1, -1, -1, ""));
                    break;

                default:
                    errStr = string.Format("\"{0}\" - неверный тип" +
                        " (пустая строка, AI, AI_VIRT, AI_EY).\n",
                        Name);
                    break;
            }

            return errStr;
        }

        public override string GetRange()
            => GetRange(Parameter.P_MIN_V, Parameter.P_MAX_V);

        public override string GetDeviceSubTypeStr(DeviceType dt,
            DeviceSubType dst)
        {
            switch (dt)
            {
                case DeviceType.AI:
                    switch (dst)
                    {
                        case DeviceSubType.AI:
                            return "AI";
                        case DeviceSubType.AI_VIRT:
                            return "AI_VIRT";
                        case DeviceSubType.AI_EY:
                            return nameof(DeviceSubType.AI_EY);
                    }
                    break;
            }

            return string.Empty;
        }

        public override Dictionary<ITag, int> GetDeviceProperties(
            DeviceType dt, DeviceSubType dst)
        {
            switch (dt)
            {
                case DeviceType.AI:
                    switch (dst)
                    {
                        case DeviceSubType.AI:
                            return new Dictionary<ITag, int>()
                            {
                                {Tag.M, 1},
                                {Tag.ST, 1},
                                {Parameter.P_MIN_V, 1},
                                {Parameter.P_MAX_V, 1},
                                {Tag.V, 1},
                            };

                        case DeviceSubType.AI_EY:
                            return new Dictionary<ITag, int>()
                            {
                                {Tag.M, 1},
                                {Tag.ST, 1},
                                {Parameter.P_MIN_V, 1},
                                {Parameter.P_MAX_V, 1},
                                {Parameter.P_ERR, 1},
                                {Tag.V, 1},
                            };

                        case DeviceSubType.AI_VIRT:
                            return new Dictionary<ITag, int>()
                            {
                                {Tag.M, 1},
                                {Tag.ST, 1},
                                {Tag.V, 1},
                            };
                    }
                    break;
            }

            return null;
        }

        public void SetupTerminal(string terminal, string action, int clamp)
        {
            if (DeviceSubType is not DeviceSubType.AI_EY)
                return;

            SetProperty(Property.TERMINAL, terminal);
            SetRuntimeParameter(RuntimeParameter.R_EY_NUMBER, clamp);
        }
    }
}
