using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    // Start is called before the first frame update
    public AudioSource _AS;
    public static SoundManager instance;
    public AudioClip levelComplete, ballTouch, hitSound;
    void Start()
    {
        if (instance)
        {
            DestroyImmediate(this);
        }
        else
        {
            instance = this;
            DontDestroyOnLoad(this);
        }
    }
    public void playMySound(AudioClip sound)
    {
        _AS.PlayOneShot(sound);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
