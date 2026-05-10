using System;
using System.Collections.Generic;
using CMP.Scripts;
using UnityEditor;
using UnityEngine;

namespace CMP.Editor
{
    [CustomEditor(typeof(GridData))]
    public class GridDataEditor : UnityEditor.Editor
    {
        private GridData _gridData;
        private CellType _selectedBrush = CellType.Wall;
        private CellType _replaceFrom = CellType.Empty;
        private CellType _replaceTo = CellType.Empty;
        private const float CellSize = 50f;

        private void OnEnable()
        {
            _gridData = (GridData)target;
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            DrawGridSettings();
            EditorGUILayout.Space(10);
            DrawReplace();
            EditorGUILayout.Space(10);
            DrawPalette();
            EditorGUILayout.Space(10);
            DrawGrid();

            serializedObject.ApplyModifiedProperties();
        }

        private void DrawGridSettings()
        {
            EditorGUILayout.LabelField("Grid Settings", EditorStyles.boldLabel);

            var oldWidth = _gridData.Width;
            var oldHeight = _gridData.Height;

            EditorGUI.BeginChangeCheck();
            EditorGUILayout.PropertyField(serializedObject.FindProperty("Width"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("Height"));

            if (EditorGUI.EndChangeCheck())
            {
                if (EditorUtility.DisplayDialog("Resize Grid",
                        "Resizing the grid might result in data loss. Are you sure?",
                        "Resize", "Cancel"))
                {
                    serializedObject.ApplyModifiedProperties();
                    ResizeGrid(oldWidth, oldHeight);
                }
                else
                {
                    serializedObject.Update();
                }
            }

            EditorGUILayout.PropertyField(serializedObject.FindProperty("BrushContainer"));
        }

        private void ResizeGrid(int oldWidth, int oldHeight)
        {
            var newSize = _gridData.Width * _gridData.Height;
            if (newSize <= 0)
            {
                _gridData.Grid = Array.Empty<CellType>();
                return;
            }

            var oldGrid = _gridData.Grid;
            _gridData.Grid = new CellType[newSize];

            if (oldGrid != null && oldWidth > 0)
            {
                for (var y = 0; y < _gridData.Height; y++)
                    for (var x = 0; x < _gridData.Width; x++)
                        if (x < oldWidth && y < oldHeight)
                            _gridData.Grid[y * _gridData.Width + x] = oldGrid[y * oldWidth + x];
            }

            EditorUtility.SetDirty(_gridData);
        }

        private void DrawReplace()
        {
            EditorGUILayout.LabelField("Replace", EditorStyles.boldLabel);
            EditorGUILayout.BeginHorizontal();
            _replaceFrom = (CellType)EditorGUILayout.EnumPopup("From", _replaceFrom);
            _replaceTo   = (CellType)EditorGUILayout.EnumPopup("To",   _replaceTo);
            EditorGUILayout.EndHorizontal();

            if (GUILayout.Button("Replace All"))
            {
                Undo.RecordObject(_gridData, "Replace CellType");
                _gridData.Replace(_replaceFrom, _replaceTo);
                EditorUtility.SetDirty(_gridData);
            }
        }

        private void DrawPalette()
        {
            EditorGUILayout.LabelField("Brush", EditorStyles.boldLabel);

            var brushes = GetActiveBrushes();

            EditorGUILayout.BeginHorizontal();

            foreach (var brush in brushes)
            {
                GUI.backgroundColor = _selectedBrush == brush ? Color.green : GetColorForType(brush);
                if (GUILayout.Button(brush.ToString(), GUILayout.Height(30)))
                    _selectedBrush = brush;
            }

            EditorGUILayout.EndHorizontal();
            GUI.backgroundColor = Color.white;
        }

        private void DrawGrid()
        {
            if (_gridData.Grid == null || _gridData.Grid.Length == 0)
            {
                EditorGUILayout.HelpBox("Grid is empty. Set Width & Height to initialize.", MessageType.Info);
                return;
            }

            EditorGUILayout.LabelField("Grid Editor", EditorStyles.boldLabel);

            for (var y = _gridData.Height - 1; y >= 0; y--)
            {
                EditorGUILayout.BeginHorizontal();
                for (var x = 0; x < _gridData.Width; x++)
                {
                    var index = y * _gridData.Width + x;
                    var current = _gridData.Grid[index];
                    GUI.backgroundColor = GetColorForType(current);

                    if (GUILayout.Button(current.ToString(), GUILayout.Width(CellSize), GUILayout.Height(CellSize)))
                    {
                        Undo.RecordObject(_gridData, "Paint Grid Cell");
                        _gridData.Grid[index] = _selectedBrush;
                        EditorUtility.SetDirty(_gridData);
                    }
                }
                EditorGUILayout.EndHorizontal();
            }

            GUI.backgroundColor = Color.white;
        }

        private List<CellType> GetActiveBrushes()
        {
            if (_gridData.BrushContainer != null && _gridData.BrushContainer.Brushes is { Count: > 0 })
                return _gridData.BrushContainer.Brushes;

            var all = new List<CellType>();
            foreach (CellType type in Enum.GetValues(typeof(CellType)))
                all.Add(type);
            return all;
        }

        private static Color GetColorForType(CellType type) => type switch
        {
            CellType.Empty        => new Color(0.2f, 0.2f, 0.2f),
            CellType.Wall         => new Color(0.1f, 0.1f, 0.8f),
            CellType.AiSpawnZone  => new Color(0.8f, 0.1f, 0.1f),
            CellType.AiGate       => new Color(0.1f, 0.8f, 0.8f),
            CellType.Pacman       => new Color(0.2f, 0.8f, 0.5f),
            CellType.JoinGameCell => new Color(0.5f, 0.5f, 0.2f),
            CellType.Bait         => new Color(1f, 1f, 0.3f),
            CellType.PowerBait    => new Color(1f, 0.5f, 0f),
            _                     => Color.white,
        };
    }
}
