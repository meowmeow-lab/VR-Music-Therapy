using Melanchall.DryWetMidi.Interaction;
using Melanchall.DryWetMidi.MusicTheory;
using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.InputSystem.Utilities;
using UnityEngine.VFX;
using static UnityEditor.ShaderGraph.Internal.KeywordDependentCollection;



public class Lane : MonoBehaviour
{
    public Bell assignedBell;
    [Header("Effect Settings")]
    public VisualEffect HitEffect; // 音波涟漪特效预制体

    [Header("Audio Settings")]
    public AudioClip noteAudio; // 当前 Lane 对应的编钟音
    public AudioClip noteAudio2;//EG有两个高音 E5E6
    private AudioSource audioSource;

    [Header("Note Settings")]
    public Melanchall.DryWetMidi.MusicTheory.NoteName noteRestriction;
    //public GameObject notePrefab;
    public VisualEffect hitVFX;
    private List<Note> notes = new List<Note>();//这个是预制体note
    private List<Melanchall.DryWetMidi.Interaction.Note> midiNotes = new List<Melanchall.DryWetMidi.Interaction.Note>();//这个是midi的note
    public List<double> timeStamps = new List<double>();

    private Queue<HitToken> Hits = new Queue<HitToken>();


    private int spawnIndex = 0;
    private int inputIndex = 0;

    [Header("SFX")]
    public AudioSource missSFX;

    double noteTimeOffset;
    double marginOfError;
    //订阅事件
    private void OnEnable()
    {
        //GameEvents.OnSongEnded += HandleSongEnded;
        GameEvents.OnBellHit += HandleBellHit;
        //GameEvents.OnSongStarted += HandleSongStarted;
    }
    private void OnDisable()
    {
        //GameEvents.OnSongEnded -= HandleSongEnded;
        GameEvents.OnBellHit -= HandleBellHit;
        //GameEvents.OnSongStarted -= HandleSongStarted;
    }


    private void HandleBellHit(HitToken token)
    {
        if (token.bell != assignedBell) return;
        Hits.Enqueue(token);//存一个token
    }
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null) audioSource = gameObject.AddComponent<AudioSource>();
        // 初始化音频
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 1f;
        audioSource.volume = 1f;
        // 降低音频延迟

        noteTimeOffset = SongManager.Instance.noteTime;
        marginOfError = SongManager.Instance.marginOfError;


    }

    public void SetTimeStamps(Melanchall.DryWetMidi.Interaction.Note[] array)
    {
        foreach (var note in array)
        {
            if (note.NoteName == noteRestriction)
            {
                var metricTimeSpan = TimeConverter.ConvertTo<MetricTimeSpan>(note.Time, SongManager.midiFile.GetTempoMap());
                double timestamp = metricTimeSpan.Minutes * 60f + metricTimeSpan.Seconds + metricTimeSpan.Milliseconds / 1000f;
                //Debug.Log($"[Lane-{noteRestriction}] Note: {note.NoteName}{note.Octave}, Pitch: {note.NoteNumber}, Time: {timestamp:F3}s");
                timeStamps.Add(timestamp);
                midiNotes.Add(note);
            }
        }
    }

    void Update()
    {
        double now = SongManager.GetAudioSourceTime();

        // 1. 生成 Note
        if (spawnIndex < timeStamps.Count && now >= timeStamps[spawnIndex] - noteTimeOffset)
        {
            //var note = Instantiate(notePrefab, transform);
            //Note noteScript = note.GetComponent<Note>();
            //noteScript.assignedTime = (float)timeStamps[spawnIndex];
            //notes.Add(noteScript);
            if (hitVFX != null)  // 常驻，不用 SetActive
            {

                var hitVfx = Instantiate(hitVFX); //

                // 如需重置粒子状态：
                hitVfx.Reinit();      // 清理/重置
                hitVfx.SendEvent("OnPlay");   // 或 hitVFX.SendEvent(VisualEffectAsset.PlayEventName);
                Debug.Log("Play VFX");
                Destroy(hitVfx.gameObject, 3f); // 2 秒后销毁
                Debug.Log("Destroy VFX");
                // 如需传参数，可用：
                // hitVFX.SetFloat("SomeParam", value);
                // hitVFX.SetVector3("SpawnPos", transform.position);
            }
            else
            {
                Debug.LogWarning("Lane: hitVFX is null (not assigned or destroyed).");
            }
            spawnIndex++;
        }

        // 2. 清理过期 token,在敲击之前判定为miss
        while (Hits.Count > 0 &&
               Hits.Peek().hitTime < now - marginOfError)
        {
            Hits.Dequeue();
            GameEvents.RaiseNoteMiss();
            Debug.Log($"miss {noteRestriction}");
            missSFX?.Play();
            if (inputIndex < timeStamps.Count) inputIndex++;
        }

        // 3. 正常判定，在一定区间范围内判定为被击中
        if (inputIndex < timeStamps.Count)
        {
            double ts = timeStamps[inputIndex];
            double delta = Math.Abs(now - ts);

            if (delta < marginOfError && Hits.Count > 0)
            {
                var hit = Hits.Dequeue();
                if (hit.hitTime >= ts - marginOfError &&
                    hit.hitTime <= ts + marginOfError)
                {
                    assignedBell?.AudioDisable();

                    float acc = Mathf.Clamp01(1f - (float)(delta / marginOfError));//精确度
                    GameEvents.RaiseNoteHit(acc);
                    int octave = midiNotes[inputIndex].Octave;
                    AudioClip clip = (octave == 4) ? noteAudio : noteAudio2;//根据音高判定
                    AudioPool.Play(clip, assignedBell, assignedBell.transform.position, 1f); // 使用音频池播放音频
                    Invoke("EnableBellAudio", 0.5f);
                    Debug.Log($"Playing clip for {noteRestriction}{octave}, accuracy={acc}");
                    

                    if (HitEffect != null)
                    {
                        // 实例化特效：在 assignedBell 的位置和旋转生成
                        var hitEffectInstance = Instantiate(
                            HitEffect,
                            assignedBell.transform.position,
                            assignedBell.transform.rotation
                        );

                        // 如需重置粒子状态：
                        hitEffectInstance.Reinit();
                        hitEffectInstance.SendEvent("OnPlay");

                        // 特效销毁：3 秒销毁是合理的，但可以根据特效实际持续时间调整
                        Destroy(hitEffectInstance.gameObject, 3f);

                        Debug.Log($"Play Perfect Hit Effect for {noteRestriction}");
                    }
                    else
                    {
                        Debug.LogWarning($"Lane {noteRestriction}: HitEffect is null. Please assign the perfect hit effect prefab.");
                    }

                }
                inputIndex++;
            }
        }

        // 4. 歌曲结束后多余敲击
        while (Hits.Count > 0)
        {
            Hits.Dequeue();
        }
    }
    private void EnableBellAudio()
    {
        // 调用 assignedBell.AudioDisable()
        assignedBell?.AudioEnable();
        Debug.Log("Audio disabled at 1 second.");
    }
}
