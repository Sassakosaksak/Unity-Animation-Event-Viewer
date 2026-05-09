using UnityEngine;
using UnityEditor;

public class AnimationEventViewer : EditorWindow
{
    private Animator animator;
    private Animator[] animators;
    private string[] animatorPaths;
    private int selectedIndex;

    [MenuItem("Tools/Animation Event Viewer")]
    static void Open()
    {
        GetWindow<AnimationEventViewer>("Animation Events");
    }

    private void OnGUI()
    {
        GUILayout.Label("Animator Event Viewer", EditorStyles.boldLabel);

        if (GUILayout.Button("Refresh Animator List"))
        {
            RefreshAnimatorList();
        }

        if (animators == null || animators.Length == 0)
        {
            EditorGUILayout.HelpBox(
                "Animatorが見つかりません",
                MessageType.Info
            );
            return;
        }

        selectedIndex = EditorGUILayout.Popup(
            "Animator",
            selectedIndex,
            animatorPaths
        );

        animator = animators[selectedIndex];

        if (animator == null)
        {
            EditorGUILayout.HelpBox("Animatorをセットしてください", MessageType.Info);
            return;
        }

        // フルパス表示
        EditorGUILayout.Space();
        EditorGUILayout.LabelField(
            "Object Path",
            GetHierarchyPath(animator.transform)
        );

        RuntimeAnimatorController controller = animator.runtimeAnimatorController;

        if (controller == null)
        {
            EditorGUILayout.HelpBox("Animator Controller がありません", MessageType.Warning);
            return;
        }

        AnimationClip[] clips = controller.animationClips;

        EditorGUILayout.Space();

        foreach (AnimationClip clip in clips)
        {
            EditorGUILayout.BeginVertical("box");

            EditorGUILayout.LabelField(
                $"Clip : {clip.name}",
                EditorStyles.boldLabel
            );

            AnimationEvent[] events = AnimationUtility.GetAnimationEvents(clip);

            if (events.Length == 0)
            {
                EditorGUILayout.LabelField("イベントなし");
            }
            else
            {
foreach (AnimationEvent ev in events)
{
    bool methodExists = false;

    MonoBehaviour[] behaviours =
        animator.GetComponents<MonoBehaviour>();

    foreach (MonoBehaviour behaviour in behaviours)
    {
        if (behaviour == null)
            continue;

        var method = behaviour.GetType().GetMethod(
            ev.functionName,
            System.Reflection.BindingFlags.Instance |
            System.Reflection.BindingFlags.Public |
            System.Reflection.BindingFlags.NonPublic
        );

        if (method != null)
        {
            methodExists = true;
            break;
        }
    }

    GUIStyle style = new GUIStyle(GUI.skin.button);

    if (!methodExists)
    {
        style.normal.textColor = Color.red;
    }

    if (GUILayout.Button(
        $"Time : {ev.time:F2}  Function : {ev.functionName}",
        style
    ))
    {
        Selection.activeObject = clip;
        EditorGUIUtility.PingObject(clip);
    }
}
            }

            EditorGUILayout.EndVertical();
        }
    }

    // Hierarchyのフルパス取得
    private string GetHierarchyPath(Transform current)
    {
        string path = current.name;

        while (current.parent != null)
        {
            current = current.parent;
            path = current.name + "/" + path;
        }

        return path;
    }
    private void RefreshAnimatorList()
    {
        animators = FindObjectsByType<Animator>(
            FindObjectsSortMode.None
        );

        animatorPaths = new string[animators.Length];

        for (int i = 0; i < animators.Length; i++)
        {
            animatorPaths[i] =
                GetHierarchyPath(animators[i].transform);
        }
    }
}