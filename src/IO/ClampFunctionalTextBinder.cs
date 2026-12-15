using EasyEPlanner;
using IO.ViewModel;
using StaticHelper;
using System.Runtime.CompilerServices;

namespace IO
{
    /// <summary>
    /// Применение функционального текста клеммы из редактора структуры ПЛК.
    /// </summary>
    public static class ClampFunctionalTextBinder
    {
        /// <summary>
        /// Обновляет FUNC_TEXT клеммы и пересчитывает привязку по тексту.
        /// </summary>
        /// <returns>Текст изменился и привязка обновлена.</returns>
        public static bool TryApply(IClamp clamp, string newText)
        {
            // В standalone нет ни функций EPLAN, ни загружаемых сборок EPLAN
            // API, поэтому править функциональный текст нечего.
            if (ProjectManager.GetInstance().IsStandalone)
                return false;

            return TryApplyToEplanClamp(clamp, newText);
        }

        /// <summary>
        /// Применение текста клемме ФСА.
        /// </summary>
        /// <remarks>
        /// Отдельный не встраиваемый метод: обращение к EPLAN-обёртке
        /// (EplanFunction) загружает сборки EPLAN API, которых в standalone
        /// нет, поэтому код не должен попадать в JIT-компиляцию TryApply.
        /// </remarks>
        /// <returns>Текст изменился и привязка обновлена.</returns>
        [MethodImpl(MethodImplOptions.NoInlining)]
        private static bool TryApplyToEplanClamp(IClamp clamp, string newText)
        {
            if (clamp.ClampFunction is not EplanFunction eplanClamp ||
                eplanClamp.Function is null ||
                clamp.Module.Info is not IOModuleInfo moduleInfo)
            {
                return false;
            }

            string currentText = eplanClamp.FunctionalText ?? string.Empty;
            if (EplanMultilineText.IsSameFunctionalText(currentText, newText))
            {
                return false;
            }

            ClampBindingUpdater.ApplyFunctionalText(
                eplanClamp,
                moduleInfo,
                currentText,
                newText,
                clamp.Reset);

            return true;
        }
    }
}
