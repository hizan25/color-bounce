using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using DG.Tweening;
public class Myswipe : MonoBehaviour
{
    public Vector2 swipeLastPos;
    public Vector2 swipeCurrentPos;
    public Vector2 currentSwipePos;

    public Vector3 travellingDirection;
    public Vector3 startPos;

    public Transform target;

    public float delay = 2f;

    private int minSwipeRecog=500;

    public int n;
    public float speed;
    public bool isDragging;
    public bool isDown;
    public bool isHit;

    public RaycastHit _rayHit;

    public Rigidbody rb;

    public static Myswipe instance;

    void Awake()
    {
        if (!instance)
            instance = this;
    }
   
    public void Update()
    {
        if (Input.GetMouseButtonDown(1))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        //===================================Right Player Creation================================================
            if (Physics.Raycast(transform.position, transform.right, out _rayHit,1f))
        {
            Debug.DrawRay(transform.position, transform.right, Color.red);
            if (travellingDirection == Vector3.right && _rayHit.collider.tag == "Wall")
            {
                isHit = false;
            }
        }
        //================================Left Player Creation========================================
        if (Physics.Raycast(transform.position, -transform.right, out _rayHit, 1f))
        {
            Debug.DrawRay(transform.position, -transform.right, Color.red);
            if (travellingDirection == Vector3.left && _rayHit.collider.tag == "Wall")
            {
                isHit = false;
            }
        }
        //=======================================Forward Player Creation==============================================
        if (Physics.Raycast(transform.position, transform.forward, out _rayHit, 1f))
        {
            Debug.DrawRay(transform.position, transform.forward, Color.red);
            if (travellingDirection == Vector3.forward&& _rayHit.collider.tag == "Wall")
            {
                isHit = false;
                Debug.Log("forward true");
            }
        }
        if (Physics.Raycast(transform.position, -transform.forward, out _rayHit, 1f))
        {
            Debug.DrawRay(transform.position, -transform.forward, Color.red);
            if (travellingDirection == Vector3.back && _rayHit.collider.tag == "Wall")
            {
                isHit = false;
            }
        }
    }
    void FixedUpdate()
    {
        if (isDragging)
        {
            transform.Translate(travellingDirection * speed*Time.fixedDeltaTime);   
        }
        if (Input.GetMouseButtonDown(0)&&!isHit)
        {
            isDown = false;
            isHit = false;
        }

        if (Input.GetMouseButton(0) && !isDown)
          {
               swipeCurrentPos = Input.mousePosition;
                if (swipeLastPos != Vector2.zero)
                {
                    currentSwipePos = swipeCurrentPos - swipeLastPos;
                    if (currentSwipePos.sqrMagnitude < minSwipeRecog)//too short swipe
                    {
                        return;
                    }
                    currentSwipePos.Normalize();
                    if (currentSwipePos.x > -0.5f && currentSwipePos.x < 0.5f)
                    {
                        SetDirection(currentSwipePos.y > 0 ? Vector3.forward : Vector3.back);
                        isDown = true;
                    }
                    if (currentSwipePos.y > -0.5f && currentSwipePos.y < 0.5f)
                    {
                        SetDirection(currentSwipePos.x > 0 ? Vector3.right : Vector3.left);
                        isDown = true;
                    }
                }
                swipeLastPos = swipeCurrentPos+new Vector2(0f,0f);
                isHit = true;
        }
        if (Input.GetMouseButtonUp(0))
        {
            swipeLastPos = Vector2.zero;
            currentSwipePos = Vector2.zero;
        }
    }    
    public void SetDirection(Vector3 dir)
    {
        travellingDirection = dir;
        isDragging = true;
    }
}

