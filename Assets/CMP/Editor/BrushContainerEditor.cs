using CMP.Scripts;
using UnityEditor;

namespace CMP.Editor
{
    [CustomEditor(typeof(BrushContainer))]
    public class BrushContainerEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            EditorGUILayout.PropertyField(serializedObject.FindProperty("Brushes"));
            serializedObject.ApplyModifiedProperties();
        }
    }
}
