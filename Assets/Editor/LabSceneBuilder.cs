using OopLab.Editor;
using UnityEditor;

/// <summary>Rebuilds the OOP classroom, cleaning old generated objects in one undoable transaction.</summary>
public static class LabSceneBuilder
{
    [MenuItem("Tools/Kurulumu Yap")]
    public static void BuildScene()
    {
        // Shared layout provides a tall multiline editor; QuizPanelUI owns Ctrl+Enter submission.
        LabSceneSetup.BuildActiveScene();
        SceneView.RepaintAll();
    }

    [MenuItem("Tools/Kurulumu Yap", true)]
    private static bool CanBuildScene()
    {
        return !EditorApplication.isPlayingOrWillChangePlaymode && !EditorApplication.isCompiling;
    }
}
