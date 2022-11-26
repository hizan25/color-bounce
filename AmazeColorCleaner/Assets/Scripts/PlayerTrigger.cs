using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class PlayerTrigger : MonoBehaviour
{

    public Transform playerBallCollectParent;
    public Transform tempPositions;
    public float upForce;

    public int currentPositon;

    public bool isSameColor;

    public Color mine, otherOne;

    public void OnTriggerEnter(Collider other)
    {
        
        if(other.gameObject.CompareTag("Color"))
        {
            transform.parent.GetComponent<Renderer>().material=other.gameObject.GetComponent<Renderer>().material;
            transform.GetChild(0).GetComponent<Renderer>().material= other.gameObject.GetComponent<Renderer>().material;
        }
        if(other.gameObject.CompareTag("Ball"))
        {
            mine = transform.parent.GetComponent<Renderer>().material.color;
            otherOne=other.gameObject.GetComponent<Renderer>().material.color;
            if (mine == otherOne)
            {
                isSameColor = true;
            }
            else
            {
                isSameColor = false;
            }
        }

        if (other.gameObject.layer == 14&&isSameColor)
        {
            if (currentPositon < tempPositions.childCount)
            {
                other.GetComponent<Collider>().isTrigger = true;
                Destroy(other.GetComponent<Rigidbody>());
                other.transform.parent = playerBallCollectParent;
                other.gameObject.layer = 15;
                Vector3 target = tempPositions.GetChild(currentPositon).transform.localPosition;
                other.transform.DOLocalMove(target, 1f);
                currentPositon++;
            }
            else
            {
                Vector3 target = tempPositions.GetChild(Random.Range(0, tempPositions.childCount)).transform.localPosition;
                other.transform.DOLocalMove(target, 1f);
            }

        }
    }
    public void OnTriggerStay(Collider other)
    {
        if(other.gameObject.CompareTag("Collector"))
        {
            Debug.Log("Collector");
        }
    }
}
