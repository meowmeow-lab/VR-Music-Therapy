//using System.Collections;
//using System.Collections.Generic;
//using UnityEngine;
//using Melanchall.DryWetMidi.Core;
//using Melanchall.DryWetMidi.Interaction;
//using System.IO;
//using UnityEngine.Networking;
//using System;

//public class SongManager : MonoBehaviour
//{
//    public static SongManager Instance;
//    //public float marginOfErrorDistance = 1f;
//    public AudioSource audioSource;
//    public Lane[] lanes;
//    public float songDelayInSeconds;
//    public double marginOfError; // in seconds

//    public int inputDelayInMilliseconds;


//    public string fileLocation;
//    public double noteTime;
//    public float noteSpawnY;
//    public float noteTapY;
//    public float noteDespawnY
//    {
//        get
//        {
//            return noteTapY - (noteSpawnY - noteTapY);
//        }
//    }

//    public static MidiFile midiFile;
//    void Awake() => Instance = this;
//    // Start is called before the first frame update
//    void Start()
//    { 
//       ReadFromFile();


//    }



//    private void ReadFromFile()
//    {
//        midiFile = MidiFile.Read(Application.streamingAssetsPath + "/" + fileLocation);
//        GetDataFromMidi();
//    }
//    public void GetDataFromMidi()
//    {
//        var notes = midiFile.GetNotes();
//        var array = new Melanchall.DryWetMidi.Interaction.Note[notes.Count];
//        notes.CopyTo(array, 0);

//        foreach (var lane in lanes) lane.SetTimeStamps(array);

//        Invoke(nameof(StartSong), songDelayInSeconds);
//    }
//    public void StartSong()
//    {
//        audioSource.Play();
//        GameEvents.RaiseSongStarted();//广播
//        StartCoroutine(CheckSongEnd());
//    }
//    private IEnumerator CheckSongEnd()
//    {
//        while (audioSource.isPlaying)
//        {
//            yield return null;
//        }
//        GameEvents.RaiseSongEnded(); // 广播歌曲结束事件
//    }

//    public static double GetAudioSourceTime()
//    {
//        return (double)Instance.audioSource.timeSamples / Instance.audioSource.clip.frequency;
//    }


//}
//===========================================交互一下再播放音乐版本===========================================
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Melanchall.DryWetMidi.Core;
using Melanchall.DryWetMidi.Interaction;
using System.IO;
using UnityEngine.Networking;
using System;

public class SongManager : MonoBehaviour
{
    public static SongManager Instance;

    public AudioSource audioSource;
    public Lane[] lanes;
    public float songDelayInSeconds;
    public double marginOfError; // in seconds

    public int inputDelayInMilliseconds;

    public string fileLocation;
    public double noteTime;
    public float noteSpawnY;
    public float noteTapY;
    public float noteDespawnY
    {
        get
        {
            return noteTapY - (noteSpawnY - noteTapY);
        }
    }

    public static MidiFile midiFile;

    // *** 新增变量：用于跟踪歌曲是否已开始 ***
    private bool songStarted = false;

    void Awake()
    {
        Instance = this;
        // 订阅敲击事件，用于启动歌曲
        GameEvents.OnBellHit += HandleFirstHit;
    }

    // 确保在销毁时取消订阅
    private void OnDestroy()
    {
        GameEvents.OnBellHit -= HandleFirstHit;
    }

    void Start()
    {
        ReadFromFile();
        // 注意：原 Invoke(nameof(StartSong), songDelayInSeconds) 已被移除，改为由敲击事件触发
    }

    // *** 新增方法：处理第一次敲击事件 ***
    private void HandleFirstHit(HitToken token)
    {
        // 只能触发一次
        if (!songStarted)
        {
            // 立即取消订阅，确保不再监听敲击事件来启动歌曲
            GameEvents.OnBellHit -= HandleFirstHit;

            // 调用 StartSong 播放音乐，但需要考虑 songDelayInSeconds
            // 这里我们用 Invoke 来保留延迟功能，但如果需要即时播放，可以移除延迟
            Invoke(nameof(StartSong), songDelayInSeconds);
        }
    }


    private void ReadFromFile()
    {
        midiFile = MidiFile.Read(Application.streamingAssetsPath + "/" + fileLocation);
        GetDataFromMidi();
    }

    public void GetDataFromMidi()
    {
        var notes = midiFile.GetNotes();
        var array = new Melanchall.DryWetMidi.Interaction.Note[notes.Count];
        notes.CopyTo(array, 0);

        foreach (var lane in lanes) lane.SetTimeStamps(array);

        // ** 移除原有的自动启动代码，现在由 HandleFirstHit 触发 **
        // Invoke(nameof(StartSong), songDelayInSeconds); 
    }

    public void StartSong()
    {
        // 设置标志，防止重复启动
        songStarted = true;

        audioSource.Play();
        GameEvents.RaiseSongStarted();//广播
        StartCoroutine(CheckSongEnd());
    }

    private IEnumerator CheckSongEnd()
    {
        while (audioSource.isPlaying)
        {
            yield return null;
        }
        GameEvents.RaiseSongEnded(); // 广播歌曲结束事件
    }

    public static double GetAudioSourceTime()
    {
        // 在 Unity 6 中推荐使用 timeSamples 结合 frequency 获取准确时间
        if (Instance != null && Instance.audioSource.clip != null)
        {
            return (double)Instance.audioSource.timeSamples / Instance.audioSource.clip.frequency;
        }
        return 0.0;
    }
}