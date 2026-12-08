using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance;
    public TMPro.TextMeshPro scoreText;
    //public AudioSource hitSFX;
    public AudioSource missSFX;
    static int comboScore;
    // Start is called before the first frame update
    void Start()
    {
        Instance = this;
        comboScore = 0;
        
    }

    // Update is called once per frame
    public static void Hit()
    {

        comboScore++;
        
    }
    public static void Miss()
    {
        comboScore = 0;
        Instance.missSFX.Play();
    }
    void Update()
    {
        //scoreText.text = comboScore.ToString();
    }
}
