using System;
using System.Linq;
using UnityEditor;
#if UNITY_2021_2_OR_NEWER
using UnityEditor.Build;
#endif

namespace Localization.EditorTools
{
    [InitializeOnLoad]
    internal static class ZenjectDefineSymbol
    {
        private const string Symbol = "LOCALIZATION_ZENJECT";
        private const string ZenjectType = "Zenject.DiContainer";

        static ZenjectDefineSymbol() => Sync(HasZenject());

        private static bool HasZenject()
        {
            foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                try
                {
                    if (!assembly.IsDynamic && assembly.GetType(ZenjectType, false) != null) return true;
                }
                catch { /* отдельные сборки могут не отдавать типы — пропускаем */ }
            }
            return false;
        }

        private static void Sync(bool enabled)
        {
            var group = EditorUserBuildSettings.selectedBuildTargetGroup;
            if (group == BuildTargetGroup.Unknown) return;

#if UNITY_2021_2_OR_NEWER
            var target = NamedBuildTarget.FromBuildTargetGroup(group);
            var current = PlayerSettings.GetScriptingDefineSymbols(target);
#else
            var current = PlayerSettings.GetScriptingDefineSymbolsForGroup(group);
#endif
            var defines = current.Split(';').Where(s => s.Length > 0).ToList();
            if (defines.Contains(Symbol) == enabled) return;

            if (enabled) defines.Add(Symbol);
            else defines.Remove(Symbol);

            var joined = string.Join(";", defines);
#if UNITY_2021_2_OR_NEWER
            PlayerSettings.SetScriptingDefineSymbols(target, joined);
#else
            PlayerSettings.SetScriptingDefineSymbolsForGroup(group, joined);
#endif
        }
    }
}