using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PictureFloat : MonoBehaviour
{

    public GameObject[] PictureGroups;
    public float[] GroupId;
    //float[] GroupId;
    public float Frequency;
    public float Amplitude;
    public float Scale;
    // Start is called before the first frame update
    void Start()
    {
        //GroupId = new float[PictureGroups.Length];
        //for(int i = 0; i < PictureGroups.Length; i++)
        //{
        //    GroupId[i] = Mathf.PerlinNoise(i * 0.2f, Random.value * 100f);
        //    Debug.Log($"µÚ{i}¸ö{GroupId[i]}");
        //}
    }

    // Update is called once per frame
    void Update()
    {
        
        for (int i = 0; i < PictureGroups.Length; i++)
        {
            //float RandomGen = GroupId[i] * Scale;
            float RandomGen = GroupId[i];
            Debug.Log(Mathf.Sin(RandomGen * Frequency * Time.time));
            PictureGroups[i].transform.position += new Vector3(0, Mathf.Sin(RandomGen*Frequency * Time.time) * Amplitude,0);
        }
    }
}
