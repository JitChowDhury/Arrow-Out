using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

public class PolylineLevelEditor : EditorWindow
{
    private List<Vector2> currentPoints = new List<Vector2>();
    private List<ArrowPolyline> createdArrows = new List<ArrowPolyline>();

    private bool placingPoints = false;

    private LevelDatabase targetDatabase;
    private int targetLevelIndex = 0;

    [MenuItem("Tools/Polyline Level Editor")]
    public static void OpenWindow()
    {
        GetWindow<PolylineLevelEditor>("Polyline Editor");
    }

    private void OnGUI()
    {
        EditorGUILayout.LabelField("POLYLINE LEVEL EDITOR", EditorStyles.boldLabel);
        EditorGUILayout.Space(10);

        // LEVEL DATABASE
        targetDatabase = (LevelDatabase)EditorGUILayout.ObjectField("Level Database", targetDatabase, typeof(LevelDatabase), false);

        targetLevelIndex = EditorGUILayout.IntField("Level Index", targetLevelIndex);

        EditorGUILayout.Space(10);

        // INTERACTION BUTTONS
        if (!placingPoints)
        {
            if (GUILayout.Button("Start Placing Points"))
            {
                currentPoints.Clear();
                placingPoints = true;
            }
        }
        else
        {
            if (GUILayout.Button("Stop Placing Points"))
            {
                placingPoints = false;
            }
        }

        if (placingPoints)
        {
            EditorGUILayout.HelpBox("Click in Scene View to place points.\nPress ENTER to finish arrow.", MessageType.Info);
        }

        if (GUILayout.Button("Finish Arrow (ENTER)"))
        {
            FinishArrow();
        }

        if (GUILayout.Button("Clear Current Points"))
        {
            currentPoints.Clear();
        }

        if (GUILayout.Button("Save All Created Arrows to LevelData"))
        {
            SaveToLevelData();
        }

        if (GUILayout.Button("Clear All Created Arrows"))
        {
            createdArrows.Clear();
            currentPoints.Clear();
        }

        EditorGUILayout.Space(20);

        EditorGUILayout.LabelField("Current Points:", EditorStyles.boldLabel);
        foreach (var p in currentPoints)
            EditorGUILayout.LabelField(p.ToString());

        EditorGUILayout.Space(10);

        EditorGUILayout.LabelField("Arrows Created:", EditorStyles.boldLabel);
        EditorGUILayout.LabelField(createdArrows.Count.ToString());
    }

    private void OnEnable()
    {
        SceneView.duringSceneGui += OnSceneGUI;
    }

    private void OnDisable()
    {
        SceneView.duringSceneGui -= OnSceneGUI;
    }

    private void OnSceneGUI(SceneView scene)
    {
        if (!placingPoints) return;

        Event e = Event.current;

        // CLICK = add point
        if (e.type == EventType.MouseDown && e.button == 0)
        {
            Ray ray = HandleUtility.GUIPointToWorldRay(e.mousePosition);
            Vector3 pos = ray.origin;

            currentPoints.Add(new Vector2(pos.x, pos.y));
            SceneView.RepaintAll();
        }

        // ENTER = finish arrow
        if (e.keyCode == KeyCode.Return)
        {
            FinishArrow();
        }

        // DRAW POINTS LIVE
        if (currentPoints.Count > 1)
        {
            Handles.color = Color.yellow;
            for (int i = 0; i < currentPoints.Count - 1; i++)
            {
                Handles.DrawLine(currentPoints[i], currentPoints[i + 1]);
            }
        }
    }

    void FinishArrow()
    {
        if (currentPoints.Count < 2)
        {
            EditorUtility.DisplayDialog("Error", "Need at least 2 points!", "OK");
            return;
        }

        ArrowPolyline newArrow = new ArrowPolyline();
        newArrow.points = currentPoints.ToArray();

        createdArrows.Add(newArrow);
        currentPoints.Clear();

        Debug.Log("Arrow Created! Total: " + createdArrows.Count);
    }

    void SaveToLevelData()
    {
        if (targetDatabase == null)
        {
            EditorUtility.DisplayDialog("Error", "No Level Database assigned!", "OK");
            return;
        }

        if (targetLevelIndex < 0 || targetLevelIndex >= targetDatabase.levels.Length)
        {
            EditorUtility.DisplayDialog("Error", "Invalid level index!", "OK");
            return;
        }

        LevelData level = targetDatabase.levels[targetLevelIndex];

        level.arrows = createdArrows.ToArray();

        EditorUtility.SetDirty(targetDatabase);
        AssetDatabase.SaveAssets();

        EditorUtility.DisplayDialog("Success", "Arrows saved to LevelData!", "OK");
    }
}
