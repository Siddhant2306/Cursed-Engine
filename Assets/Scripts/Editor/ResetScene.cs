using UnityEngine;
using UnityEditor;  

// Tells Unity this is an editor script for the SceneResetter component
[CustomEditor(typeof(SceneResetter))]
public class SceneResetterEditor : Editor
{
    public override void OnInspectorGUI()
    {
        // Draw the default inspector
        DrawDefaultInspector();

        // Get the actual SceneResetter object
        SceneResetter myScript = (SceneResetter)target;

        // Create the button
        if (GUILayout.Button("Reset Scene"))
        {
            myScript.ResetScene();
        }
    }
}
