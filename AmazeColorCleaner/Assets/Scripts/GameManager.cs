using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    // Start is called before the first frame update
    public static GameManager instance;
    public bool isStop;
    private void Awake()
    {
        if (!instance)
            instance = this;
    }
    void Start()
    {
        if(Input.GetMouseButtonDown(0))
        {
            InGameUI.instance.help.gameObject.SetActive(false);
        }
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetMouseButtonDown(0))
        {
            InGameUI.instance.help.gameObject.SetActive(false);
        }
        if(transform.childCount==0&&!isStop)
        {
            Myswipe.instance.speed = 0f;
            InGameUI.instance.Invoke("LevelCompleted", 1.5f);
            InGameUI.instance.Invoke("particleComplete", 0.5f);
            isStop = true;
        }
    }

}
