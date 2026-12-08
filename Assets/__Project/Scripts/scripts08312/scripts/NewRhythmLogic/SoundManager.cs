using UnityEngine;
using System.Collections.Generic;
using System.Collections;

public class SoundManager : MonoBehaviour
{
    // 单例模式便于全局访问
    public static SoundManager Instance { get; private set; }

    [System.Serializable]
    public class NoteSound
    {
        public string noteName; // 例如 "C4", "D#5"
        public AudioClip audioClip;
        [Range(0.1f, 3f)] public float pitch = 1f;
    }

    [Header("音色配置")]
    [SerializeField] private List<NoteSound> noteSounds = new List<NoteSound>();
    [SerializeField] private int audioSourcePoolSize = 16;

    private Dictionary<string, NoteSound> _noteDict = new Dictionary<string, NoteSound>();
    private Queue<AudioSource> _audioSourcePool = new Queue<AudioSource>();

    void Awake()
    {
        // 单例初始化
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        // 构建音符字典
        foreach (var noteSound in noteSounds)
        {
            if (!_noteDict.ContainsKey(noteSound.noteName))
            {
                _noteDict.Add(noteSound.noteName, noteSound);
            }
            else
            {
                Debug.LogWarning($"重复的音符名称: {noteSound.noteName}");
            }
        }

        // 初始化音频源对象池
        for (int i = 0; i < audioSourcePoolSize; i++)
        {
            GameObject audioSourceObj = new GameObject($"AudioSource_{i}");
            audioSourceObj.transform.SetParent(transform);
            AudioSource source = audioSourceObj.AddComponent<AudioSource>();
            source.playOnAwake = false;
            _audioSourcePool.Enqueue(source);
        }
    }

    public void PlayNote(string noteName)
    {
        if (!_noteDict.TryGetValue(noteName, out NoteSound sound))
        {
            Debug.LogWarning($"未找到音符: {noteName}");
            return;
        }

        // 从对象池获取可用音频源
        if (_audioSourcePool.Count == 0)
        {
            Debug.LogWarning("音频源不足，正在创建新的...");
            ExpandAudioPool(2);
        }

        AudioSource audioSource = _audioSourcePool.Dequeue();
        ConfigureAudioSource(audioSource, sound);
        audioSource.Play();
        audioSource.spatialBlend = 1f; // 3D音效

        // 使用协程回收音频源
        StartCoroutine(ReturnToPoolAfterPlay(audioSource));
    }

    private void ConfigureAudioSource(AudioSource source, NoteSound sound)
    {
        source.clip = sound.audioClip;
        source.pitch = sound.pitch;
        source.volume = 1f; // 可根据需要添加音量控制
        source.spatialBlend = 1f; // 0=2D音效，1=3D音效
    }

    private void ExpandAudioPool(int expandSize)
    {
        for (int i = 0; i < expandSize; i++)
        {
            GameObject newSourceObj = new GameObject($"AudioSource_Extra_{i}");
            newSourceObj.transform.SetParent(transform);
            AudioSource newSource = newSourceObj.AddComponent<AudioSource>();
            newSource.playOnAwake = false;
            _audioSourcePool.Enqueue(newSource);
        }
    }

    private IEnumerator ReturnToPoolAfterPlay(AudioSource source)
    {
        yield return new WaitWhile(() => source.isPlaying);
        source.Stop();
        source.clip = null;
        _audioSourcePool.Enqueue(source);
    }

    // 动态添加音符（可选）
    public void AddNoteSound(NoteSound newSound)
    {
        if (!_noteDict.ContainsKey(newSound.noteName))
        {
            noteSounds.Add(newSound);
            _noteDict.Add(newSound.noteName, newSound);
        }
    }
}