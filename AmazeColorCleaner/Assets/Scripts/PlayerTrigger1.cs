using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class PlayerTrigger1 : MonoBehaviour
{

    public Transform playerBallCollectParent;
    public Transform tempPositions;
    public float upForce;

    public int currentPositon,n;

    public bool isSameColor;

    public Color mine, otherOne;

    public void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Ball"))
        {
            mine = transform.parent.GetComponent<Renderer>().material.color;
            otherOne = other.gameObject.GetComponent<Renderer>().material.color;
            if (mine == otherOne)
            {
                isSameColor = true;
                if (SoundManager.instance)
                    SoundManager.instance.playMySound((SoundManager.instance.ballTouch));
            }
            else
            {
                isSameColor = false;
            }
        }

        if (other.gameObject.layer == 14 && isSameColor)
        {
            if (currentPositon < tempPositions.childCount)
            {
                other.GetComponent<Collider>().isTrigger = true;
                Destroy(other.GetComponent<Rigidbody>());
                other.transform.parent = playerBallCollectParent;
                other.gameObject.layer = 15;
                Vector3 target = tempPositions.GetChild(currentPositon).transform.localPosition;
                other.transform.DOLocalMove(target, .5f);
                currentPositon++;
            }
            else
            {
                other.GetComponent<Collider>().isTrigger = true;
                other.transform.parent = playerBallCollectParent;
                Vector3 target = tempPositions.GetChild(tempPositions.childCount - 1).transform.localPosition;
                other.transform.DOLocalMove(target, 1f);
                Destroy(other.GetComponent<Rigidbody>());
            }

        }
        if (other.gameObject.CompareTag("Color"))
        {
            if (SoundManager.instance)
                SoundManager.instance.playMySound((SoundManager.instance.hitSound));
        }
    }
    public void OnTriggerStay(Collider other)
    {
        if (other.gameObject.CompareTag("Color"))
        {
            transform.parent.GetComponent<Renderer>().material = other.gameObject.GetComponent<Renderer>().material;
            transform.GetChild(0).GetComponent<Renderer>().material = other.gameObject.GetComponent<Renderer>().material;
        }

        if (other.gameObject.CompareTag("Collector"))
        {
            int childCountOfCollector = other.transform.GetChild(0).transform.childCount;
            int minChild = childCountOfCollector / 2;
            if (childCountOfCollector <12)
            {
                Debug.Log("less child");
                for (int i = 0; i < childCountOfCollector; i++)
                {
                    Destroy(other.transform.GetChild(0).GetChild(i).gameObject);
                    Debug.Log("destroy child");
                }
            }
            if(other.transform.GetChild(0).transform.childCount==0)
            {
                Destroy(other.gameObject, 1f);
                Debug.Log("zero child");
            }
        }
    }
    public void OnTriggerExit(Collider other)
    {
        if(other.gameObject.CompareTag("Ball"))
        {
            isSameColor = false;
        }
    }
}
