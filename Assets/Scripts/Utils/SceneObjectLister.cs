using UnityEngine;
using System.IO;
using System.Text;

public class SceneObjectLister : MonoBehaviour
{
    private StringBuilder outputBuilder;
    private string filePath;

    void Start()
    {
        outputBuilder = new StringBuilder();
        filePath = Path.Combine("C:\\Projects", "SceneObjectList.txt");
        ListAllObjects();
        WriteToFile();
    }

    void ListAllObjects()
    {
        GameObject[] rootObjects = UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects();

        outputBuilder.AppendLine("Objects in the scene:");

        string prefab;
        foreach (GameObject obj in rootObjects)
        {
            prefab = "";
            if (obj.scene.name == null)
            {
                prefab = " [prefab]";
            }
            outputBuilder.AppendLine(obj.name + prefab);
            ListChildObjects(obj.transform, 1);
        }
    }

    void ListChildObjects(Transform parent, int depth)
    {
        string prefab;
        foreach (Transform child in parent)
        {
            string indent = new string('-', depth);
            prefab = "";
            if (child.gameObject.scene.name == null)
            {
                prefab = " [prefab]";
            }
            outputBuilder.AppendLine(indent + child.name + prefab);
            ListChildObjects(child, depth + 1);
        }
    }

    void WriteToFile()
    {
        try
        {
            File.WriteAllText(filePath, outputBuilder.ToString());
            Debug.Log($"Scene object list written to: {filePath}");
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Error writing to file: {e.Message}");
        }
    }
}