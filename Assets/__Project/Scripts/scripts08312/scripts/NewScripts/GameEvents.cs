using System;
using UnityEngine;

public static class GameEvents
{
    //歌曲播放状态
    public static event Action OnSongStarted;
    public static event Action OnSongEnded;
    public static event Action OnSongPaused;

    //音符事件
    public static event Action<Note> OnNoteSpawned;//播放特效消失
    public static event Action<Note> OnNoteDespawned;//这个事件似乎用不上
    public static event Action<Note> OnNoteArrived; //当音符到达判定线时触发判定，当时改成特效播放此事件也用不上
    public static event Action<float> OnNoteHit;//当音符正确被敲击时更新分数，播放特效，改变材质等等
    public static event Action OnNoteMiss;
    //编钟事件
    // public static event Action<BellHitChanged bell, float force> OnBellHit; // 错误写法

    public delegate void BellHitEventHandler(HitToken token);//处理编钟被击打事件，不一定是正确击中。播放特效，播放音频，触发震动，改变材质等等
    public static event BellHitEventHandler OnBellHit;

    //判定事件用不上
    public delegate void JudgementEventHandler(Bell bell, float accuracy);//处理判定事件，
    public static event JudgementEventHandler OnJudgement;

    //分数连击事件
    public static event Action<int,int> OnScoreComboChanged;

    //事件触发方法
    public static void RaiseSongStarted() => OnSongStarted?.Invoke();
    public static void RaiseSongEnded() => OnSongEnded?.Invoke();
    public static void RaiseSongPaused() => OnSongPaused?.Invoke();
    public static void RaiseNoteSpawned(Note note) => OnNoteSpawned?.Invoke(note);
    public static void RaiseNoteDespawned(Note note) => OnNoteDespawned?.Invoke(note);
    public static void RaiseNoteArrived(Note note) => OnNoteArrived?.Invoke(note);
    public static void RaiseNoteHit(float accuracy)=>OnNoteHit?.Invoke(accuracy);
    public static void RaiseNoteMiss() => OnNoteMiss?.Invoke();
    public static void RaiseBellHit(HitToken token) => OnBellHit?.Invoke(token);
    public static void RaiseJudgement(Bell bell,  float accuracy) => OnJudgement?.Invoke(bell,accuracy);
    public static void RaiseScoreComboChanged(int score, int combo) => OnScoreComboChanged?.Invoke(score, combo);

}