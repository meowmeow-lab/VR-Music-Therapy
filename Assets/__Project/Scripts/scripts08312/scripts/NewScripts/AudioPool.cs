using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioPool : MonoBehaviour
{
    public static AudioPool Instance;
    private static Dictionary<int, Queue<AudioSource>> idleAudioSources = new Dictionary<int, Queue<AudioSource>>();
    private static Dictionary<int, AudioSource> currentPlayingSource = new Dictionary<int, AudioSource>();
    private static Transform audioRoot;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            GameObject go = new GameObject("AudioRoot");
            DontDestroyOnLoad(go);
            audioRoot = go.transform;

            // 从场景中动态获取所有 Bell 实例
            Bell[] bells = FindObjectsByType<Bell>(FindObjectsSortMode.None);
            foreach (Bell bell in bells)
            {
                int bellId = bell.GetInstanceID();
                idleAudioSources[bellId] = new Queue<AudioSource>(2);
                currentPlayingSource[bellId] = null;

                for (int i = 0; i < 2; i++)
                {
                    GameObject audioObj = new GameObject("AudioSource_" + bell.name + "_" + i);
                    audioObj.transform.parent = audioRoot;
                    AudioSource source = audioObj.AddComponent<AudioSource>();
                    source.playOnAwake = false;
                    source.spatialBlend = 1f;
                    source.loop = false;
                    idleAudioSources[bellId].Enqueue(source);
                    source.gameObject.SetActive(false);
                }
            }
        }
        else
        {
            Destroy(gameObject); // 确保只有一个实例
        }
    }

    public static void Play(AudioClip clip, Bell bell, Vector3 position, float volume = 1f)
    {
        if (bell == null)
        {
            Debug.LogError("Bell instance is null.");
            return;
        }

        int bellId = bell.GetInstanceID();
        if (!currentPlayingSource.ContainsKey(bellId))
        {
            Debug.LogError($"Bell {bell.name} is not initialized in the audio pool.");
            return;
        }

        if (currentPlayingSource[bellId] != null)
        {
            currentPlayingSource[bellId].Stop(); // 停止当前播放的音频
            currentPlayingSource[bellId].gameObject.SetActive(false);
            idleAudioSources[bellId].Enqueue(currentPlayingSource[bellId]); // 将当前播放的音频源回收到池中
        }

        AudioSource source = GetAudioSource(bellId); // 从池中获取一个音频源
        source.transform.position = position;
        source.clip = clip;
        source.volume = volume;
        source.Play();

        currentPlayingSource[bellId] = source; // 更新当前播放的音频源
        Instance.StartCoroutine(ExeRecycle(source, bellId)); // 启动协程，音频播放完成后回收音频源
    }

    private static AudioSource GetAudioSource(int bellId)
    {
        AudioSource source;
        if (idleAudioSources[bellId].Count > 0)
        {
            source = idleAudioSources[bellId].Dequeue();
            source.gameObject.SetActive(true);
        }
        else
        {
            GameObject gameObject = new GameObject("Public Audio Source");
            gameObject.transform.parent = audioRoot;
            source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 1f;
            source.loop = false;
        }
        return source;
    }

    private static IEnumerator ExeRecycle(AudioSource source, int bellId)
    {
        float time = source.clip.length / source.pitch; // 万一升调了
        yield return new WaitForSeconds(time);
        source.Stop();
        source.gameObject.SetActive(false);
        idleAudioSources[bellId].Enqueue(source);

        if (currentPlayingSource[bellId] == source)
        {
            currentPlayingSource[bellId] = null;
        }
    }
}