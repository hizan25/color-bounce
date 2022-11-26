using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;

public class InGameUI : MonoBehaviour
{
    // Start is called before the first frame update
    public GameObject levelCompletePanel;
    public GameObject levelCompletedParticle;

    public GameObject levelFailedPanel;
    public GameObject header;
    public GameObject help;
    public TextMeshProUGUI levelNumber;
    public static InGameUI instance;
    private void Awake()
    {
        if (!instance)
            instance = this;
    }

    void Start()
    {
        levelNumber.text = "LEVEL " + SceneManager.GetActiveScene().name;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void OnRetryButtonPress()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
    public void OnNextButtonPress()
    {
        if (PlayerPrefs.GetInt("level", 0) >= SceneManager.sceneCountInBuildSettings - 1)
        {
            SceneManager.LoadScene(Random.Range(0, SceneManager.sceneCountInBuildSettings - 1));
        }
        else
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
            PlayerPrefs.SetInt("level", (PlayerPrefs.GetInt("level", 1) + 1));
        }
        PlayerPrefs.SetInt("continueLevelnumber", PlayerPrefs.GetInt("continueLevelnumber", 1) + 1);
    }
    public void LevelCompleted()
    {
        header.SetActive(false);
        //Invoke("particleComplete", 0.5f);
        Invoke("ActiveLevelCompletePannel", 1.3f);
        if (SoundManager.instance)
            SoundManager.instance.playMySound((SoundManager.instance.levelComplete));
        GameManager.instance.isStop = true;
    }
    void ActiveLevelCompletePannel()
    {
        levelCompletePanel.SetActive(true);
        Debug.Log("Level Success");
    }
    public void LevelFailed()
    {
        header.SetActive(false);
        levelFailedPanel.SetActive(true);
        //if (SoundManager.instance)
        //    SoundManager.instance.playMySound((SoundManager.instance.levelFail));
    }
    public void particleComplete()
    {
        GameObject particleClone = Instantiate(levelCompletedParticle);
        particleClone.transform.position = new Vector3(0.15f, 16f, -1.33f);
        particleClone.GetComponent<ParticleSystem>().Play();
        
    }
}
