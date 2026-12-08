using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;

[RequireComponent(typeof(Collider))] // 确保物体上有碰撞器组件
public class BellHitChanged : MonoBehaviour, Ihitable
{

    [Header("Physics Settings")]
    public float maxTorque = 100f; // 最大扭矩，控制最大摆动幅度
    public float hitForce = 5f; // 敲击力度
    private Rigidbody rb; // 刚体组件
    private int _score = 8;
    public static bool isHit;
    //[Header("Effect Settings")]
    //public GameObject rippleEffect; // 音波涟漪特效预制体
    //public GameObject particleEffect; // 光粒子特效预制体
    //public GameObject runeEffect; // 符文特效预制体

    [Header("Material Settings")]
    public Material PerfectMaterial; // 完美材质
    public Material GoodMaterial;//好材质
    public Material MissMaterial;//miss材质
    private Material originalMaterial; // 原始材质
    private Renderer bellRenderer; // 渲染器组件

    //[Header("VFX Settings")]
    //public VisualEffect visualEffect;
    //public string impactPositionParameter = "ImpactPosition";
    // Start is called before the first frame update
    private Coroutine _resetCoroutine;
    //[Header("Audio Settings")]//在此处添加编钟声音
    //public AudioClip HitClip;

    //private AudioSource audioSource;

    void Start()
    {
        // 获取刚体组件
        rb = GetComponent<Rigidbody>();
        //// 获取渲染器组件并保存原始材质
        bellRenderer = GetComponent<Renderer>();
        originalMaterial = bellRenderer.material;
        //audioSource = GetComponent<AudioSource>();

    }

    // Update is called once per frame
    void OnCollisionEnter(Collision collision)
    {
        // 检测是否被锤子敲击
        if (collision.gameObject.CompareTag("Hammer"))
        {
            if (_resetCoroutine != null)
            {
                StopCoroutine(_resetCoroutine);
            }

            //HitBell(hitForce); // 调用敲击方法
            OnHit();//调用接口方法
                            // GameEvents.RaiseBellHit(this, hitForce);//触发编钟被击打事件
            isHit = true;
            _resetCoroutine = StartCoroutine(ResetIsHitCoroutine());
            //PlaySound(HitClip);

            // 切换材质并启动恢复协程
            if (_score > 7)
            {
                ChangeMaterial(PerfectMaterial);
            }
            else if (_score > 0)
            {
                ChangeMaterial(GoodMaterial);
            }
            else
            {
                ChangeMaterial(MissMaterial);
            }
            StartCoroutine(RevertMaterialAfterDelay(5f));

            // 触发手柄震动，传入敲击力度
            //TriggerHapticFeedback(hitForce);
            //Invoke("ResetIsHit", 0.1f);//0.3秒后重置isHit
        }
    }


    private IEnumerator ResetIsHitCoroutine()
    {
        yield return new WaitForSeconds(0.5f);//!!!!!!可能检测不到碰撞
        isHit = false;
    }

    public void HitBell(float force)
    {
        // 根据力度施加扭矩，使编钟摆动
        float torque = maxTorque * force;
        rb.AddTorque(Vector3.right * torque, ForceMode.Impulse);

    }

    private void ChangeMaterial(Material newMaterial)
    {
        if (bellRenderer != null && newMaterial != null)
        {
            bellRenderer.material = newMaterial;
        }
    }
    private System.Collections.IEnumerator RevertMaterialAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay); // 等待指定时间
        ChangeMaterial(originalMaterial);                                    // ChangeMaterial(originalMaterial); // 恢复原始材质
    }
    private void TriggerHapticFeedback(float force)
    {
        // 将敲击力度映射到震动力度（0 - 1）的范围，这里简单做个线性映射
        float maxForce = 10f; // 假设最大敲击力度为 10
        float amplitude = Mathf.Clamp01(force / maxForce); // 将敲击力度映射到 0 - 1 的范围
        float duration = 0.3f;  // 震动时间（秒）

        // 获取左手柄和右手柄的输入设备
        InputDevice leftHandDevice = InputDevices.GetDeviceAtXRNode(XRNode.LeftHand);
        InputDevice rightHandDevice = InputDevices.GetDeviceAtXRNode(XRNode.RightHand);

        // 触发左手柄震动
        if (leftHandDevice.isValid)
        {
            leftHandDevice.SendHapticImpulse(0, amplitude, duration);
        }

        // 触发右手柄震动
        if (rightHandDevice.isValid)
        {
            rightHandDevice.SendHapticImpulse(0, amplitude, duration);
        }
    }

    public void OnHit()
    {
        //// 根据力度施加扭矩，使编钟摆动
        //float torque = maxTorque * force;
        //rb.AddTorque(Vector3.right * torque, ForceMode.Impulse);
        //TriggerHapticFeedback(force);
    }

    public string GetTargetID() => name;

}
