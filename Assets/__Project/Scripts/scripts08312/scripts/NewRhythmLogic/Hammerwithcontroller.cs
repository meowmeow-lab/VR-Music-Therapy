using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Hammerwithcontroller : MonoBehaviour
{
    public Transform rightHandController; // 右手控制器的 Transform

    void Update()
    {
        if (rightHandController != null)
        {
            // 鼓锤跟随右手控制器的位置和旋转
            transform.position = rightHandController.position;
            transform.rotation = rightHandController.rotation;
        }
    }
}
