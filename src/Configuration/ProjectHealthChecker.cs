using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;

namespace EasyEPlanner
{
    public interface IProjectHealthChecker
    {
        /// <summary>
        /// Протестировать текущий проект на наличие ошибок.
        /// </summary>
        /// <returns>Строка с ошибками</returns>
        string Check();
    }

    /// <summary>
    /// Тестер работоспособности проекта
    /// </summary>
    public class ProjectHealthChecker : IProjectHealthChecker
    {
        public ProjectHealthChecker()
        {
            projectManager = ProjectManager.GetInstance();
        }

        public string Check()
        {
            bool enabled = CheckEnable();
            if (!enabled)
            {
                return string.Empty;
            }

            bool validLUA = CheckLua();
            if (validLUA)
            {
                string errors;
                bool validProject = CheckProject(out errors);
                if (validProject)
                {
                    string message = "Тестирование проекта прошло успешно. ";
                    return message;
                }
                else
                {
                    string message = "Тестирование проекта завершилось с " +
                        "ошибками. Проект не работоспособен. ";
                    return message + StaticHelper.CommonConst.NewLine + errors;
                }
            }
            else
            {
                string message = "В системе не найден LUA, тестирование " +
                    "проекта невозможно. ";
                return message;
            }
        }

        /// <summary>
        /// Проверка включена ли опция тестирования проекта
        /// </summary>
        /// <returns>Включена ли опция тестирования проекта</returns>
        private bool CheckEnable()
        {
            const string keyName = "ProjectTestEnabled";
            const string sectionName = "TestSettings";

            string pathToFile = Path.Combine(projectManager
                .OriginalAssemblyPath, StaticHelper.CommonConst.ConfigFileName);          
            var iniFile = new PInvoke.IniFile(pathToFile);
            string result = iniFile.ReadString(sectionName, keyName,
                null);
            if (string.IsNullOrEmpty(result))
            {
                iniFile.WriteString("TestSettings", "ProjectTestEnabled", 
                    "False");
            }

            bool converted = bool.TryParse(result, out bool enabled);
            if(converted)
            {
                return enabled;
            }
            else
            {
                const bool defaultValue = false;
                return defaultValue;
            }
        }

        /// <summary>
        /// Проверка доступности LUA в системе
        /// </summary>
        /// <returns>Найден LUA или нет</returns>
        private bool CheckLua()
        {
            bool isValid = false;
            const string luaCheckScriptFileName = "TestLuaAvailability.txt";
            string arguments = GetArguments(luaCheckScriptFileName);
            string workingDirectory = GetWorkingDirectory();

            Process cmdProcess = MakeCMDProcess(arguments, workingDirectory);
            cmdProcess.Start();
            cmdProcess.WaitForExit();

            int exitCode = cmdProcess.ExitCode;
            if (exitCode == 0)
            {
                isValid = true;
            }

            return isValid;
        }

        // <summary>
        // Проверка работоспособности проекта
        // </summary>
        // <returns>Рабочий или нет проект</returns>
        private bool CheckProject(out string errors)
        {
            bool isValid = false;
            const string projectCheckScriptFileName = "TestProjectScript.txt";
            string arguments = GetArguments(projectCheckScriptFileName);
            string workingDirectory = GetWorkingDirectory();

            var outputBuilder = new StringBuilder();
            Process cmdProcess = MakeCMDProcess(arguments, workingDirectory);
            cmdProcess.OutputDataReceived += 
                (sender, args) => outputBuilder.AppendLine(args.Data);
            cmdProcess.Start();
            cmdProcess.BeginOutputReadLine();
            const int timeoutMs = 10000;
            bool success = cmdProcess.WaitForExit(timeoutMs);
            if (!success)
            {
                cmdProcess.Kill();
                errors = "Превышено время выполнения тестирования" +
                    " проекта.\n";
                return isValid;
            }

            int exitCode = cmdProcess.ExitCode;
            if (exitCode == 0)
            {
                isValid = true;
                errors = string.Empty;
            }
            else
            {
                string output = $"Лог ошибок:\n" + outputBuilder.ToString();
                errors = output;
            }

            return isValid;
        }

        /// <summary>
        /// Сделать процесс CMD для запуска
        /// </summary>
        /// <param name="arguments">Аргументы командной строки</param>
        /// <param name="workingDirectory">Рабочая директория</param>
        /// <returns>Процесс с CMD для запуска</returns>
        public Process MakeCMDProcess(string arguments, string workingDirectory)
        {
            var cmdProcess = new Process();
            var startInfo = new ProcessStartInfo()
            {
                FileName = cmdFileName,
                Arguments = arguments,
                UseShellExecute = false,
                RedirectStandardOutput = true,
                WorkingDirectory = workingDirectory,
                CreateNoWindow = true,
                StandardOutputEncoding = EncodingDetector.MainFilesEncoding,
            };
            cmdProcess.StartInfo = startInfo;

            return cmdProcess;
        }

        /// <summary>
        /// Получить рабочий каталог с проектом.
        /// </summary>
        /// <returns>Путь к рабочему каталогу с проектом</returns>
        private string GetWorkingDirectory()
        {
            if (projectManager.IsStandalone)
            {
                return ProjectContextHolder.Current?.ProjectFolderPath
                    ?? string.Empty;
            }

            return GetEplanWorkingDirectory();
        }

        /// <summary>
        /// Рабочий каталог проекта в EPLAN (по имени проекта из EPLAN).
        /// </summary>
        /// <remarks>
        /// Отдельный не встраиваемый метод: обращение к EProjectManager
        /// загружает сборки EPLAN API, которых в standalone нет.
        /// </remarks>
        [MethodImpl(MethodImplOptions.NoInlining)]
        private string GetEplanWorkingDirectory()
        {
            string projName = EProjectManager.GetInstance()
                .GetModifyingCurrentProjectName();
            string directory = projectManager.GetPtusaProjectsPath(projName);
            return Path.Combine(directory, projName);
        }
        
        /// <summary>
        /// Получить аргументы командной строки для проверки доступности LUA
        /// </summary>
        /// <returns>Аргументы командной строки одной строкой</returns>
        private string GetArguments(string fileName)
        {
            string pathToFile = 
                Path.Combine(projectManager.OriginalCMDFilesPath, fileName);

            string[] arguments = File.ReadAllLines(pathToFile,
                EncodingDetector.DetectFileEncoding(pathToFile));

            return string.Join(connectCommandsChar, arguments);
        }

        private readonly string connectCommandsChar = "&";
        private readonly string cmdFileName = "cmd.exe";
        private ProjectManager projectManager;
    }
}
