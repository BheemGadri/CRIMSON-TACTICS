using UnityEditor;
using UnityEngine;


[CustomEditor(typeof(Obstacledata))]
public class ObstacleDataEditor : Editor 
{
    public override void OnInspectorGUI()
    {
        Obstacledata data = (Obstacledata)target;

        for (int y =0; y<data.height; y++)
        {
            EditorGUILayout.BeginHorizontal();

            for ( int x =0; x<data.width; x++)
            {
                int index = x+ y*data.width;

                data.blocked[index] = GUILayout.Toggle(data.blocked[index], "");
            }
            EditorGUILayout.EndHorizontal();
        }
        if (GUI.changed)
        {
            EditorUtility.SetDirty(data);
        }
    }

}
