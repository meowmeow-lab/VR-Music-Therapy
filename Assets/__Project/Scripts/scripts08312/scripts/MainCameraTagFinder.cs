using UnityEngine;

public class MainCameraTagFinder : MonoBehaviour
{
    void Start()
    {
        GameObject[] allMainCameras = GameObject.FindGameObjectsWithTag("MainCamera");

        if (allMainCameras.Length == 0)
        {
            Debug.LogWarning("没有找到任何带有 'MainCamera' 标签的物体！");
        }
        else
        {
            Debug.Log($"找到 {allMainCameras.Length} 个带有 'MainCamera' 标签的物体：");

            for (int i = 0; i < allMainCameras.Length; i++)
            {
                GameObject cam = allMainCameras[i];
                Debug.Log($"[{i}] 名称：{cam.name}, 路径：{GetHierarchyPath(cam.transform)}");
            }
        }
    }

    // 递归获取物体的完整层级路径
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
}
