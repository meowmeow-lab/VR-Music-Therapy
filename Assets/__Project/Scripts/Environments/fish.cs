using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.Mathematics;
using System.Linq;


using math = Unity.Mathematics.math;
using random = Unity.Mathematics.Random;
using System;
using System.Drawing;
using UnityEditor.Timeline;
using UnityEngine.Rendering.UI;
using UnityEngine.SceneManagement;
using UnityEngine.Experimental.GlobalIllumination;

public class fish : MonoBehaviour
{
    [SerializeField] string targetSceneName = "scene2";
    Transform targetCam;
    public GameObject PlayerCollider;

    float GameTimeHitGround;
    float GameTimeHitPlayer;

    public Texture2D FishNormal;
    public Texture2D FishMove1;
    public Texture2D FishMove2;

    

   
    public bool isHit;
    bool isHitPlayer;
    bool isHitGround;

    public float normalSpeed;
    public float maxSpeed;
    public float turnSpeed;
    float currentTurnSpeed;
    float swimSpeed;

    public bool Accelerate;
    public float SlowTime;
    public float SpeedToNormalTime;

    float AccelTimer;
    float SlowTimer;

    Vector3 HitPlayerNormal;
    Vector3 HitGroundNormal;
    Vector3 GlobalHitNormal;

    float directionChangeRate = 2f;
    public float minRate;
    public float maxRate;
    public float accelMinRate;
    public float accelMaxRate;


    private Vector3 targetDirection;
    private Vector3 hitMoveDirection;
    float TargetSpeed;

    Vector3 lastPos;


    // Start is called before the first frame update
    void Start()
    {
        swimSpeed = normalSpeed;
        // 初始化目标方向
        targetDirection = transform.forward;
        // 周期性随机改变方向
        InvokeRepeating(nameof(ChangeDirection), 0, directionChangeRate);
        InvokeRepeating(nameof(AccelerateFish), 0, directionChangeRate);

        AccelTimer = 0;
        SlowTimer = 0;

        GetComponent<MeshRenderer>().material.SetTexture("_BaseMap", FishNormal);

        currentTurnSpeed = turnSpeed;

        TryResolveCamera();

        GameTimeHitGround = Mathf.Infinity;
        GameTimeHitPlayer = 0f;
        
    }

    void TryResolveCamera()
    {
        var s = SceneManager.GetSceneByName(targetSceneName);
        if (!s.IsValid() || !s.isLoaded) return;

        // 到 scene2 的根物体里找带 MainCamera 标签的 Camera（包含未激活）
        targetCam = s.GetRootGameObjects()
                     .SelectMany(go => go.GetComponentsInChildren<Camera>(true))
                     .FirstOrDefault(c => c.CompareTag("MainCamera"))?.transform;
    }
    void ChangeDirection()
    {
        if (!isHit)
        {
            // 随机在前方半球范围内偏转一个方向
            float randomAngle = UnityEngine.Random.Range(-30f, 30f);
            Quaternion randomRotation = Quaternion.Euler(0, randomAngle, 0);
            targetDirection = randomRotation * transform.forward;
        }
        else
        {
            targetDirection = hitMoveDirection;
            //isHit = false;
        }
        // 随机下一次的方向变化时间
        float nextChange = UnityEngine.Random.Range(minRate, maxRate); // 每minRate~maxRate秒随机一次
        CancelInvoke(nameof(ChangeDirection));    // 取消之前的定时器
        Invoke(nameof(ChangeDirection), nextChange);

    }

    void AccelerateFish()
    {
        if (Time.time < 3f)
        {
            return;
        }
        if (!isHitPlayer&&!isHitGround)
        {
            if (!isHit && !Accelerate)
            {
                TargetSpeed = UnityEngine.Random.Range(normalSpeed, maxSpeed);
                Accelerate = true;
            }
            else
            {
                TargetSpeed = normalSpeed;
                Accelerate = false;
                AccelTimer = 0;
            }
        }
        
        float nextChange = UnityEngine.Random.Range(accelMinRate, accelMaxRate); // 每minRate~maxRate秒随机一次
        CancelInvoke(nameof(AccelerateFish));    // 取消之前的定时器
        Invoke(nameof(AccelerateFish), nextChange);
    }
    // Update is called once per frame
    void Update()
    {
        //Debug.Log("swimspeed:" + swimSpeed);
        if (!targetCam) { TryResolveCamera(); return; }

        PlayerCollider.transform.position = new Vector3(targetCam.transform.position.x, PlayerCollider.transform.position.y, targetCam.transform.position.z);


        //Debug.Log(Accelerate);
        if (Accelerate)
        {
            AccelTimer += Time.deltaTime;
            if (AccelTimer <= 0.2f)
            {
                GetComponent<MeshRenderer>().material.SetTexture("_BaseMap", FishMove1);
            }
            else
            {
                GetComponent<MeshRenderer>().material.SetTexture("_BaseMap", FishMove2);
                swimSpeed = TargetSpeed;
            }
            
            //GetComponent<SphereCollider>().radius = 3.0f;
            if(AccelTimer>=SpeedToNormalTime)
            {
                
                if (SlowTimer<SlowTime)
                {
                    //Debug.Log("减速");
                    SlowTimer += Time.deltaTime;
                    swimSpeed = Mathf.Lerp(TargetSpeed, normalSpeed, SlowTimer/SlowTime);
                    if(SlowTimer >= SlowTime - 1)
                    {
                        GetComponent<MeshRenderer>().material.SetTexture("_BaseMap", FishNormal);
                    }
                }
                else
                {
                    Accelerate = false;
                    swimSpeed = normalSpeed;
                    AccelTimer = 0;
                    SlowTimer = 0;
                    GetComponent<MeshRenderer>().material.SetTexture("_BaseMap", FishNormal);
                }
                
            }
            //Debug.Log(swimSpeed);
            
        }

        random randomGen = new random((uint)(Time.time + 1));
        float randomfloat = randomGen.NextFloat(0.3f, 1f);
        //Debug.Log(randomfloat);


        float lerp = currentTurnSpeed * Time.deltaTime * randomfloat;
        // 平滑转向（插值旋转）
        if (!isHit)
        {
            transform.forward = Vector3.Slerp(transform.forward, targetDirection, lerp);
        }
        else
        {
            transform.forward = Vector3.Slerp(transform.forward, targetDirection, lerp);
            float ang = Vector3.Angle(transform.forward, targetDirection);
            if (isHitPlayer)
            {
                float ang2 = Vector3.Angle(transform.forward, GlobalHitNormal);
                //Debug.Log("ang2:" + ang2);
                if (ang2 <= 90f)
                {
                    Debug.Log("max");
                    AccelTimer += Time.deltaTime;
                    if (AccelTimer <= 0.2f)
                    {
                        GetComponent<MeshRenderer>().material.SetTexture("_BaseMap", FishMove1);
                    }
                    else
                    {
                        GetComponent<MeshRenderer>().material.SetTexture("_BaseMap", FishMove2);
                        swimSpeed = TargetSpeed;
                    }
                    //Accelerate = true;
                    TargetSpeed = maxSpeed;
                    swimSpeed = maxSpeed;

                }
            }
            if (isHitGround)
            {

                float ang3 = Vector3.Angle(transform.forward, GlobalHitNormal);
                //Debug.Log("ang3:"+ang3);
                if (ang3 <= 90f)
                {
                    Debug.Log("normal");
                    //AccelTimer += Time.deltaTime;
                    //if (AccelTimer <= 0.2f)
                    //{
                    //    GetComponent<MeshRenderer>().material.SetTexture("_BaseMap", FishMove1);
                    //}
                    //else
                    //{
                    //    GetComponent<MeshRenderer>().material.SetTexture("_BaseMap", FishMove2);
                    //    swimSpeed = TargetSpeed;
                    //}
                    //Accelerate = true;
                    TargetSpeed = normalSpeed;
                    swimSpeed = normalSpeed;
                }
            }
            if (ang <= 5f)
            {
                swimSpeed = normalSpeed;
                TargetSpeed = normalSpeed;
                isHit = false;
                isHitPlayer = false;
                isHitGround = false;
            }
                
        }
        
        //Debug.Log("target" + targetDirection);

        // 向前移动
        transform.position += transform.forward * swimSpeed * Time.deltaTime * randomfloat;

        
        lastPos = transform.position;

    }


    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.name == "ground"|| collision.gameObject.name == "player")
        {
            //Debug.Log(collision.gameObject.name);
            //Debug.Log($"碰撞到 {collision.gameObject.name} ，位置: {collision.contacts[0].point} ，法线: {collision.contacts[0].normal}");

            isHit = true;

            //碰撞点
            Vector3 HitPoint = collision.contacts[0].point;
            Vector3 HitNormal = collision.contacts[0].normal;

            //入射方向
            Vector3 incident = transform.position - lastPos;
            if (incident.sqrMagnitude < 1e-8f) incident = transform.forward * 0.01f;
            incident = new Vector3(incident.x, 0f, incident.z).normalized;
            Vector3 n = new Vector3(HitNormal.x, 0f, HitNormal.z).normalized;
            HitPlayerNormal = n;
            
            //迎面法线
            if (Vector3.Dot(incident, n) > 0f) n = -n;
            GlobalHitNormal = n;
            
            //反射方向
            hitMoveDirection = Vector3.Reflect(incident, n);
            hitMoveDirection = new Vector3(hitMoveDirection.x, 0, hitMoveDirection.z).normalized;
            if (Vector3.Dot(hitMoveDirection, n) < 0f)
                hitMoveDirection = Vector3.ProjectOnPlane(incident, n).normalized;

            // 可视化调试
            //Debug.DrawRay(HitPoint, n, UnityEngine.Color.red, 100f);
            //Debug.DrawRay(HitPoint, hitMoveDirection, UnityEngine.Color.green, 100f);
            //Debug.DrawRay(HitPoint, transform.forward, UnityEngine.Color.blue, 100f);
            //Debug.DrawRay(HitPoint, HitPlayerNormal, UnityEngine.Color.black, 100f);



        }
        if(collision.gameObject.name == "player")
        {

            //Debug.Log("PlayerTimer" + GameTimeHitPlayer);
            //float ang = Vector3.Angle(transform.forward, HitPlayerNormal);
            if (Vector3.Dot(transform.forward, HitPlayerNormal) < 0f&&Mathf.Abs(GameTimeHitPlayer - GameTimeHitGround)>0.5f)
            {
                Debug.Log($"碰撞到 {collision.gameObject.name} ，位置: {collision.contacts[0].point} ，法线: {collision.contacts[0].normal}");
                Debug.Log("快跑啊");
                currentTurnSpeed = 3 * turnSpeed;
                //swimSpeed = normalSpeed;
                //TargetSpeed = normalSpeed;
                swimSpeed = 1f;
                TargetSpeed = 1f;

                isHitPlayer = true;
                isHitGround = false;
                targetDirection = hitMoveDirection;
                GameTimeHitPlayer = Time.time;
                
                //Accelerate = true;
                Accelerate = false;
                AccelTimer = 0;
                SlowTimer = 0;
            }
            else
            {
                isHit = false;
                isHitPlayer = false;
                isHitGround = false;
            }
            
        }
        if(collision.gameObject.name == "ground")
        {
            //Debug.Log("GroundTime" + GameTimeHitGround);
            isHitGround = true;
            isHitPlayer = false;
            targetDirection = hitMoveDirection;
            GameTimeHitGround = Time.time;
            currentTurnSpeed = turnSpeed;
            //swimSpeed = normalSpeed;
            //TargetSpeed = normalSpeed;
            swimSpeed = 0.5f;
            TargetSpeed = 0.5f;
            Accelerate = false;
            AccelTimer = 0;
            SlowTimer = 0;
            GetComponent<MeshRenderer>().material.SetTexture("_BaseMap", FishNormal);
        }
        
        
        
    }
}
