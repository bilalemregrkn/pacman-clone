using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace App.Editor
{
    [CustomEditor(typeof(SFXSettings))]
    public class SFXSettingsEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();

            GUILayout.Space(8);

            if (GUILayout.Button("Generate SFXType"))
                GenerateSFXType((SFXSettings)target);
        }

        private static void GenerateSFXType(SFXSettings settings)
        {
            var sb = new StringBuilder();
            sb.AppendLine("namespace App");
            sb.AppendLine("{");
            sb.AppendLine("    public static class SFXType");
            sb.AppendLine("    {");

            foreach (var entry in settings.Entries)
            {
                if (string.IsNullOrWhiteSpace(entry.Key)) continue;
                var constName = entry.Key.Replace(" ", "_").Replace("-", "_").ToUpper();
                sb.AppendLine($"        public const string {constName} = \"{entry.Key}\";");
            }

            sb.AppendLine("    }");
            sb.AppendLine("}");

            var path = "Assets/!App (Emre)/SFXManager/SFXType.cs";
            File.WriteAllText(path, sb.ToString());
            AssetDatabase.Refresh();
            Debug.Log($"[SFXSettingsEditor] SFXType generated at {path}");
        }
    }
}
