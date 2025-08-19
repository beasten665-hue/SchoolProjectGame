using UnityEngine;
using UnityEditor;

public class MissingScriptFinder
{
    [MenuItem("Tools/Find Missing Scripts in Scene")]
    static void FindMissingScripts()
    {
        GameObject[] gameObjects = GameObject.FindObjectsOfType<GameObject>();
        int goCount = 0, componentsCount = 0, missingCount = 0;

        foreach (GameObject go in gameObjects)
        {
            goCount++;
            Component[] components = go.GetComponents<Component>();

            for (int i = 0; i < components.Length; i++)
            {
                componentsCount++;
                if (components[i] == null)
                {
                    missingCount++;
                    Debug.Log($"❌ Missing script found on GameObject: {go.name}", go);
                }
            }
        }

        Debug.Log($"✅ Scan complete. GameObjects: {goCount}, Components: {componentsCount}, Missing scripts: {missingCount}");
    }
}
