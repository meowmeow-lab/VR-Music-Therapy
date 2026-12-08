using System;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class HandleNoteHit : MonoBehaviour
{
    private void OnEnable()
    {
        GameEvents.OnNoteHit += HandleNoteHitEvent;
    }
    private void OnDisable()
    {
        GameEvents.OnNoteHit -= HandleNoteHitEvent;
    }

    private void HandleNoteHitEvent(float accuracy)
    {
        if (accuracy >= 0.8)
        {
            Debug.Log("Perfect Hit!");
        }
        else if (accuracy >= 0.5)
        {
            Debug.Log("Great Hit!");
        }
        else if (accuracy >= 0.2)
        {
            Debug.Log("Good Hit!");
        }
        else
        {
            Debug.Log("Missed Note!");
        }
    }



        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {

        }

        // Update is called once per frame
        void Update()
        {

        }

    }
