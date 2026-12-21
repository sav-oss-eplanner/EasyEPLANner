using EasyEPlanner;
using IO;
using System.Collections.Generic;
using System.Linq;

namespace EplanDevice
{
    /// <summary>
    /// Технологическое устройство - клапан.
    /// </summary>
    sealed public class V : IODevice, ISetupTerminal
    {
        public V(string name, string eplanName, string description,
            int deviceNumber, string objectName, int objectNumber,
            string articleName) : base(name, eplanName, description,
                deviceNumber, objectName, objectNumber)
        {
            dSubType = DeviceSubType.NONE;
            dType = DeviceType.V;
            ArticleName = articleName;
        }

        /// <summary>
        /// Проверка устройства на корректную инициализацию.
        /// </summary>
        /// <returns>Строка с описанием ошибки.</returns>
        public override string Check()
        {
            string res = base.Check();

            if (dSubType == DeviceSubType.NONE)
            {
                res += string.Format(
                    "\"{0}\" - не задан тип (V_DO1, V_DO2, ...).\n", name);
            }

            bool isVtugValve = IsVtugValve();
            bool standaloneWithoutSavedVtug = isVtugValve &&
                ProjectContextHolder.Current is FileProjectContext &&
                AO.Count > 0 && !HasMappedVtugAt(AO[0]);
            if (isVtugValve && !standaloneWithoutSavedVtug &&
                AO.Count > 0 && AO[0].Node >= 0 && AO[0].Module > 0)
            {
                var ioNode = IOManager.GetInstance()[AO[0].Node];
                var ioModule = ioNode?[AO[0].Module - 1];
                var physicalClamp = AO[0].PhysicalClamp;
                var devicesByClamp = ioModule?.Devices;

                // В standalone-проекте Y (виртуальный пневмоостров) может не
                // попасть в main.io.lua. Проверяем порядок только если остров
                // действительно присутствует в данных для этого выхода.
                if (devicesByClamp != null && physicalClamp >= 0 &&
                    physicalClamp < devicesByClamp.Length)
                {
                    var boundDevices = devicesByClamp[physicalClamp];
                    var vtug = boundDevices?.FirstOrDefault();
                    if (vtug != null &&
                        vtug.DeviceType != DeviceType.Y &&
                        vtug.DeviceType != DeviceType.DEV_VTUG)
                    {
                        res += string.Format("\"{0}\" - первым в списке привязанных устройств должен идти пневмоостров Festo VTUG.\n",
                            name);
                    }
                    else if (vtug != null)
                    {
                        switch (vtug.DeviceSubType)
                        {
                            case DeviceSubType.DEV_VTUG_8:
                                rtParameters[RuntimeParameter.R_VTUG_SIZE] = 1;
                                break;

                            case DeviceSubType.DEV_VTUG_16:
                                rtParameters[RuntimeParameter.R_VTUG_SIZE] = 2;
                                break;

                            case DeviceSubType.DEV_VTUG_24:
                                rtParameters[RuntimeParameter.R_VTUG_SIZE] = 3;
                                break;
                        }
                    }
                }
            }

            bool emptyArticle = ArticleName == string.Empty;
            if (emptyArticle)
            {
                res += $"\"{name}\" - не задано изделие.\n";
            }

            return res;
        }

        private bool IsVtugValve() =>
            dSubType == DeviceSubType.V_IOLINK_VTUG_DO1 ||
            dSubType == DeviceSubType.V_IOLINK_VTUG_DO1_FB_OFF ||
            dSubType == DeviceSubType.V_IOLINK_VTUG_DO1_FB_ON ||
            dSubType == DeviceSubType.V_IOLINK_VTUG_DO1_DI2;

        private static bool HasMappedVtugAt(IOChannel channel)
        {
            return DeviceManager.GetInstance().Devices
                .Where(device => device.DeviceType == DeviceType.Y ||
                    device.DeviceType == DeviceType.DEV_VTUG)
                .SelectMany(device => device.Channels)
                .Where(vtugChannel => vtugChannel.Name == IODevice.IOChannel.AO)
                .Any(vtugChannel => vtugChannel.Node == channel.Node &&
                    vtugChannel.Module == channel.Module &&
                    vtugChannel.PhysicalClamp == channel.PhysicalClamp);
        }

        public override string SetSubType(string subtype)
        {
            base.SetSubType(subtype);

            string errStr = string.Empty;
            switch (subtype)
            {
                case "V_DO1":
                    DO.Add(new IOChannel("DO", -1, -1, -1, ""));
                    break;

                case "V_DO2":
                    DO.Add(new IOChannel("DO", -1, -1, -1, "Закрыть"));
                    DO.Add(new IOChannel("DO", -1, -1, -1, "Открыть"));
                    break;

                case "V_DO1_DI1_FB_OFF":
                    DO.Add(new IOChannel("DO", -1, -1, -1, ""));
                    DI.Add(new IOChannel("DI", -1, -1, -1, ""));

                    parameters.Add(Parameter.P_ON_TIME, null);
                    parameters.Add(Parameter.P_FB, 1);
                    break;

                case "V_DO1_DI1_FB_ON":
                    DO.Add(new IOChannel("DO", -1, -1, -1, ""));
                    DI.Add(new IOChannel("DI", -1, -1, -1, ""));

                    parameters.Add(Parameter.P_ON_TIME, null);
                    parameters.Add(Parameter.P_FB, 1);
                    break;

                case "V_DO1_DI2":
                    DO.Add(new IOChannel("DO", -1, -1, -1, ""));
                    DI.Add(new IOChannel("DI", -1, -1, -1, "Закрыт"));
                    DI.Add(new IOChannel("DI", -1, -1, -1, "Открыт"));

                    parameters.Add(Parameter.P_ON_TIME, null);
                    parameters.Add(Parameter.P_FB, 1);
                    break;

                case "V_DO2_DI2":
                case "V_DO2_DI2_BISTABLE":
                    DO.Add(new IOChannel("DO", -1, -1, -1, "Закрыть"));
                    DO.Add(new IOChannel("DO", -1, -1, -1, "Открыть"));
                    DI.Add(new IOChannel("DI", -1, -1, -1, "Закрыт"));
                    DI.Add(new IOChannel("DI", -1, -1, -1, "Открыт"));

                    parameters.Add(Parameter.P_ON_TIME, null);
                    parameters.Add(Parameter.P_FB, 1);
                    break;

                case "V_MIXPROOF":
                    DO.Add(new IOChannel("DO", -1, -1, -1, "Открыть"));
                    DO.Add(new IOChannel("DO", -1, -1, -1, "Открыть НС"));
                    DO.Add(new IOChannel("DO", -1, -1, -1, "Открыть ВС"));
                    DI.Add(new IOChannel("DI", -1, -1, -1, "Закрыт"));
                    DI.Add(new IOChannel("DI", -1, -1, -1, "Открыт"));

                    parameters.Add(Parameter.P_ON_TIME, null);
                    parameters.Add(Parameter.P_FB, 1);
                    break;

                case "V_IOLINK_MIXPROOF":
                    parameters.Add(Parameter.P_ON_TIME, null);
                    parameters.Add(Parameter.P_FB, 1);

                    AO.Add(new IOChannel("AO", -1, -1, -1, ""));
                    AI.Add(new IOChannel("AI", -1, -1, -1, ""));

                    rtParameters.Add(RuntimeParameter.R_EXTRA_OFFSET, null);

                    SetIOLinkSizes(ArticleName);
                    break;

                case "V_AS_MIXPROOF":
                    AO.Add(new IOChannel("AO", -1, -1, -1, ""));
                    AI.Add(new IOChannel("AI", -1, -1, -1, ""));

                    parameters.Add(Parameter.P_ON_TIME, null);
                    parameters.Add(Parameter.P_FB, 1);

                    rtParameters.Add(RuntimeParameter.R_AS_NUMBER, null);
                    break;

                case "V_BOTTOM_MIXPROOF":
                    DO.Add(new IOChannel("DO", -1, -1, -1, "Открыть"));
                    DO.Add(new IOChannel("DO", -1, -1, -1, "Открыть мини"));
                    DO.Add(new IOChannel("DO", -1, -1, -1, "Открыть НС"));
                    DI.Add(new IOChannel("DI", -1, -1, -1, "Закрыт"));
                    DI.Add(new IOChannel("DI", -1, -1, -1, "Открыт"));

                    parameters.Add(Parameter.P_ON_TIME, null);
                    parameters.Add(Parameter.P_FB, 1);
                    break;

                case "V_AS_DO1_DI2":
                    AO.Add(new IOChannel("AO", -1, -1, -1, ""));
                    AI.Add(new IOChannel("AI", -1, -1, -1, ""));

                    parameters.Add(Parameter.P_ON_TIME, null);
                    parameters.Add(Parameter.P_FB, 1);

                    rtParameters.Add(RuntimeParameter.R_AS_NUMBER, null);
                    break;

                case "V_IOLINK_DO1_DI2":
                    AO.Add(new IOChannel("AO", -1, -1, -1, ""));
                    AI.Add(new IOChannel("AI", -1, -1, -1, ""));

                    parameters.Add(Parameter.P_ON_TIME, null);
                    parameters.Add(Parameter.P_FB, 1);

                    rtParameters.Add(RuntimeParameter.R_EXTRA_OFFSET, null);

                    SetIOLinkSizes(ArticleName);
                    break;

                case "V_IOLINK_VTUG_DO1":
                    rtParameters.Add(RuntimeParameter.R_VTUG_NUMBER, null);
                    rtParameters.Add(RuntimeParameter.R_VTUG_SIZE, 1);

                    AO.Add(new IOChannel("AO", -1, -1, -1, ""));
                    break;

                case "V_IOLINK_VTUG_DO1_FB_OFF":
                    rtParameters.Add(RuntimeParameter.R_VTUG_NUMBER, null);
                    rtParameters.Add(RuntimeParameter.R_VTUG_SIZE, 1);

                    AO.Add(new IOChannel("AO", -1, -1, -1, ""));
                    DI.Add(new IOChannel("DI", -1, -1, -1, ""));

                    parameters.Add(Parameter.P_ON_TIME, null);
                    parameters.Add(Parameter.P_FB, 1);
                    break;

                case "V_IOLINK_VTUG_DO1_FB_ON":
                    rtParameters.Add(RuntimeParameter.R_VTUG_NUMBER, null);
                    rtParameters.Add(RuntimeParameter.R_VTUG_SIZE, 1);

                    AO.Add(new IOChannel("AO", -1, -1, -1, ""));
                    DI.Add(new IOChannel("DI", -1, -1, -1, ""));

                    parameters.Add(Parameter.P_ON_TIME, null);
                    parameters.Add(Parameter.P_FB, 1);
                    break;

                case "V_IOLINK_VTUG_DO1_DI2":
                    rtParameters.Add(RuntimeParameter.R_VTUG_NUMBER, null);
                    rtParameters.Add(RuntimeParameter.R_VTUG_SIZE, 1);

                    AO.Add(new IOChannel("AO", -1, -1, -1, ""));
                    DI.Add(new IOChannel("DI", -1, -1, -1, "Открыт"));
                    DI.Add(new IOChannel("DI", -1, -1, -1, "Закрыт"));

                    parameters.Add(Parameter.P_ON_TIME, null);
                    parameters.Add(Parameter.P_FB, 1);
                    break;

                case "V_MINI_FLUSHING":
                    DO.Add(new IOChannel("DO", -1, -1, -1, "Открыть"));
                    DO.Add(new IOChannel("DO", -1, -1, -1, "Открыть мини"));
                    DI.Add(new IOChannel("DI", -1, -1, -1, "Закрыт"));
                    DI.Add(new IOChannel("DI", -1, -1, -1, "Открыт"));

                    parameters.Add(Parameter.P_ON_TIME, null);
                    parameters.Add(Parameter.P_FB, 1);
                    break;

                case "V_IOL_TERMINAL_MIXPROOF_DO3":
                    rtParameters.Add(RuntimeParameter.R_ID_ON, null);
                    rtParameters.Add(RuntimeParameter.R_ID_UPPER_SEAT, null);
                    rtParameters.Add(RuntimeParameter.R_ID_LOWER_SEAT, null);
                    // Параметры по порядку должны соотвествовать каналам AO

                    AO.Add(new IOChannel("AO", -1, -1, -1, "Открыть"));
                    AO.Add(new IOChannel("AO", -1, -1, -1, "Открыть ВС"));
                    AO.Add(new IOChannel("AO", -1, -1, -1, "Открыть НС"));
                    break;

                case "V_VIRT":
                    break;                

                case "":
                    errStr = string.Format(
                        "\"{0}\" - не задан тип (V_DO1, V_DO2, ...).\n", name);
                    break;

                default:
                    errStr = string.Format(
                        "\"{0}\" - неверный тип (V_DO1, V_DO2, ...).\n", name);
                    break;
            }

            return errStr;
        }

        public override string GetDeviceSubTypeStr(DeviceType dt, 
            DeviceSubType dst)
        {
            switch (dt)
            {
                case DeviceType.V:
                    switch (dst)
                    {
                        case DeviceSubType.V_DO1:
                            return "V_DO1";
                        case DeviceSubType.V_DO2:
                            return "V_DO2";
                        case DeviceSubType.V_DO1_DI1_FB_OFF:
                            return "V_DO1_DI1_FB_OFF";
                        case DeviceSubType.V_DO1_DI1_FB_ON:
                            return "V_DO1_DI1_FB_ON";
                        case DeviceSubType.V_DO1_DI2:
                            return "V_DO1_DI2";
                        case DeviceSubType.V_DO2_DI2:
                            return "V_DO2_DI2";
                        case DeviceSubType.V_MIXPROOF:
                            return "V_MIXPROOF";
                        case DeviceSubType.V_IOLINK_MIXPROOF:
                            return "V_IOLINK_MIXPROOF";
                        case DeviceSubType.V_AS_MIXPROOF:
                            return "V_AS_MIXPROOF";
                        case DeviceSubType.V_BOTTOM_MIXPROOF:
                            return "V_BOTTOM_MIXPROOF";
                        case DeviceSubType.V_AS_DO1_DI2:
                            return "V_AS_DO1_DI2";
                        case DeviceSubType.V_IOLINK_DO1_DI2:
                            return "V_IOLINK_DO1_DI2";
                        case DeviceSubType.V_DO2_DI2_BISTABLE:
                            return "V_DO2_DI2_BISTABLE";
                        case DeviceSubType.V_IOLINK_VTUG_DO1:
                            return "V_IOLINK_VTUG_DO1";
                        case DeviceSubType.V_IOLINK_VTUG_DO1_FB_OFF:
                            return "V_IOLINK_VTUG_DO1_FB_OFF";
                        case DeviceSubType.V_IOLINK_VTUG_DO1_FB_ON:
                            return "V_IOLINK_VTUG_DO1_FB_ON";
                        case DeviceSubType.V_IOLINK_VTUG_DO1_DI2:
                            return "V_IOLINK_VTUG_DO1_DI2";
                        case DeviceSubType.V_VIRT:
                            return "V_VIRT";
                        case DeviceSubType.V_MINI_FLUSHING:
                            return "V_MINI_FLUSHING";
                        case DeviceSubType.V_IOL_TERMINAL_MIXPROOF_DO3:
                            return "V_IOL_TERMINAL_MIXPROOF_DO3";
                    }
                    break;
            }

            return string.Empty;
        }

        public override Dictionary<ITag, int> GetDeviceProperties(
            DeviceType dt, DeviceSubType dst)
        {
            switch(dt)
            {
                case DeviceType.V:
                    switch (dst)
                    {
                        case DeviceSubType.V_DO1:
                        case DeviceSubType.V_DO2:
                        case DeviceSubType.V_IOLINK_VTUG_DO1:
                        case DeviceSubType.V_IOL_TERMINAL_MIXPROOF_DO3:
                            return new Dictionary<ITag, int>()
                            {
                                {Tag.ST, 1},
                                {Tag.M, 1},
                            };

                        case DeviceSubType.V_DO1_DI1_FB_ON:
                        case DeviceSubType.V_IOLINK_VTUG_DO1_FB_ON:
                        case DeviceSubType.V_DO1_DI1_FB_OFF:
                        case DeviceSubType.V_IOLINK_VTUG_DO1_FB_OFF:
                            return new Dictionary<ITag, int>()
                            {
                                {Tag.ST, 1},
                                {Tag.M, 1},
                                {Parameter.P_ON_TIME, 1},
                                {Parameter.P_FB, 1},
                                {Tag.FB_OFF_ST, 1},
                            };

                        case DeviceSubType.V_DO1_DI2:
                        case DeviceSubType.V_DO2_DI2:
                        case DeviceSubType.V_DO2_DI2_BISTABLE:
                        case DeviceSubType.V_MIXPROOF:
                        case DeviceSubType.V_AS_MIXPROOF:
                        case DeviceSubType.V_AS_DO1_DI2:
                        case DeviceSubType.V_BOTTOM_MIXPROOF:
                        case DeviceSubType.V_IOLINK_VTUG_DO1_DI2:
                        case DeviceSubType.V_MINI_FLUSHING:
                            return new Dictionary<ITag, int>()
                            {
                                {Tag.ST, 1},
                                {Tag.M, 1},
                                {Parameter.P_ON_TIME, 1},
                                {Parameter.P_FB, 1},
                                {Tag.FB_OFF_ST, 1},
                                {Tag.FB_ON_ST, 1},
                            };

                        case DeviceSubType.V_IOLINK_MIXPROOF:
                        case DeviceSubType.V_IOLINK_DO1_DI2:
                            return new Dictionary<ITag, int>()
                            {
                                {Tag.ST, 1},
                                {Tag.M, 1},
                                {Parameter.P_ON_TIME, 1},
                                {Parameter.P_FB, 1},
                                {Tag.V, 1},
                                {Tag.BLINK, 1},
                                {Tag.CS, 1},
                                {Tag.ERR, 1},
                            };

                        case DeviceSubType.V_VIRT:
                            return new Dictionary<ITag, int>()
                            {
                                {Tag.ST, 1},
                                {Tag.M, 1},
                                {Tag.V, 1},
                            };
                    }
                    break;
            }

            return null;
        }

        public void SetupTerminal(string terminal, string action, int clamp)
        {
            if (DeviceSubType is DeviceSubType.V_IOL_TERMINAL_MIXPROOF_DO3)
            {
                var rtParName = action switch
                {
                    "Открыть" => RuntimeParameter.R_ID_ON,
                    "Открыть ВС" => RuntimeParameter.R_ID_UPPER_SEAT,
                    "Открыть НС" => RuntimeParameter.R_ID_LOWER_SEAT,
                    _ => ""
                };

                SetRuntimeParameter(rtParName, clamp);
            }
            else
            {
                SetRuntimeParameter(RuntimeParameter.R_VTUG_NUMBER, clamp);
            }
        }
    }
}