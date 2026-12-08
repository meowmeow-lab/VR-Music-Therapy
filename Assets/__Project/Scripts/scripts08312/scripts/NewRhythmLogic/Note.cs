using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Note : MonoBehaviour
{
    double timeInstantiated;
    public float assignedTime;
    public GameObject disappearVFXPrefab;
    private bool hasPlayedEffect = false; // 防止重复播放

    void Start()
    {
        timeInstantiated = SongManager.GetAudioSourceTime();
        GameEvents.RaiseNoteSpawned(this);
        // Debug.Log($"Note instantiated at {timeInstantiated}");
    }

    // Update is called once per frame
    void Update()
    {
        double timeSinceInstantiated = SongManager.GetAudioSourceTime() - timeInstantiated;
        float t = (float)(timeSinceInstantiated / (SongManager.Instance.noteTime));//这里的Notetime不要乘以2！！！！！！

        
        if (t > 1)
        {
            Destroy(gameObject);
          //  Debug.Log("Note destroyed");
        }
        else
        {
            transform.localPosition = Vector3.Lerp(Vector3.up * SongManager.Instance.noteSpawnY, Vector3.up * SongManager.Instance.noteDespawnY, t);
            if (t > 0.9f&&!hasPlayedEffect)
            {
                PlayDisappearEffect();
                hasPlayedEffect = true;
            }
        }
    }
    public float GetCurrentY()
    {
        return transform.localPosition.y;
    }

    private void PlayDisappearEffect()
    {
        if (disappearVFXPrefab != null)
        {
            // 在音符位置生成特效，旋转方向与音符一致
            GameObject vfx = Instantiate(
                disappearVFXPrefab,
                transform.position,
                transform.rotation
            );

            // 自动销毁特效（根据特效时长调整）
            Destroy(vfx, 2f);
        }
    }
}
