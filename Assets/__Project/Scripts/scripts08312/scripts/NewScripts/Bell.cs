using UnityEngine;
using System;
using UnityEngine.XR;

public class Bell : Instrument
{
    public Bells bellID;

    [Header("Audio Settings")]
    private AudioSource audioSource;
    public AudioClip audioClip;

    private Rigidbody rb;
    private Collider colliderComponent;
    public float hitForce = 5f;

    GameObject hammer_R;
    GameObject hammer_L;

    private void Awake()
    {
        // 添加组件
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.clip = audioClip;
            audioSource.playOnAwake = false;
        }
        if (rb == null)
        {
            rb = gameObject.AddComponent<Rigidbody>();
        }

        if (colliderComponent == null)
        {
            colliderComponent = gameObject.AddComponent<CapsuleCollider>();
        }

        // 查找手柄/锤子
        hammer_R = GameObject.Find("Hammer_R");
        hammer_L = GameObject.Find("Hammer_L");
        transform.rotation = Quaternion.identity;
    }

    private void OnCollisionEnter(Collision collision)
    {
        // *** 关键修复：确保 hitByRight 对应 hammer_R，hitByLeft 对应 hammer_L ***
        bool hitByRight = collision.gameObject == hammer_R;
        bool hitByLeft = collision.gameObject == hammer_L;

        if (hitByRight || hitByLeft)
        {
            double now = SongManager.GetAudioSourceTime();
            GameEvents.RaiseBellHit(new HitToken { hitTime = now, bell = this });
            OnHit();

            // 震动对应的手柄
            // 如果是右手锤子碰撞 (hitByRight)，震动右手手柄 (XRNode.RightHand)
            if (hitByRight) TriggerHapticFeedback(XRNode.RightHand, hitForce);
            // 如果是左手锤子碰撞 (hitByLeft)，震动左手手柄 (XRNode.LeftHand)
            if (hitByLeft) TriggerHapticFeedback(XRNode.LeftHand, hitForce);
        }
    }

    public void AudioDisable() => audioSource.enabled = false;
    public void AudioEnable() => audioSource.enabled = true;

    public override void OnHit()
    {
        audioSource.PlayOneShot(audioClip);
    }

    private void TriggerHapticFeedback(XRNode hand, float force)
    {
        float maxForce = 10f;
        float amplitude = Mathf.Clamp01(force / maxForce);
        float duration = 0.3f;

        InputDevice device = InputDevices.GetDeviceAtXRNode(hand);
        if (device.isValid)
        {
            device.SendHapticImpulse(0, amplitude, duration);
        }
    }
}