using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine.SceneManagement;

public class PlayerDepthController : MonoBehaviour
{
    public float moveSpeed = 5f;
    public GameObject book;
    void Start()
    {
        if (book != null)
        {
            book.SetActive(false);
        }
    }
    float f(float x)
    {
        return 0.7382073390877656f * x;
    }
    void Update()
    {
        // 讀取 WASD / 方向鍵輸入
        if (Input.GetKey(KeyCode.D))
        {
            transform.Translate(moveSpeed * Time.deltaTime, 0, 0);
        }
        else if (Input.GetKey(KeyCode.A))
        {
            transform.Translate(-moveSpeed * Time.deltaTime, 0, 0);
        }
        else if (Input.GetKey(KeyCode.W))
        {
            transform.Translate(f(moveSpeed * Time.deltaTime), moveSpeed * Time.deltaTime, 0);
        }
        else if (Input.GetKey(KeyCode.S))
        {
            transform.Translate(f(-moveSpeed * Time.deltaTime), -moveSpeed * Time.deltaTime, 0);
        }   
        if(transform.position.y <-3f && transform.position.y > -5f && transform.position.x < -2f && transform.position.x > -3f)
        {
            if(Input.GetKey(KeyCode.F))
            {
                if (book != null)
            {
                book.SetActive(true);
            }
            }
        }
        if (Input.GetKey(KeyCode.Escape))
        {
            if (book != null)
            {
                book.SetActive(false);
            }
        }
    }

    // void FixedUpdate()
    // {
    //     // 移動
    //     rb.MovePosition(rb.position + movement.normalized * moveSpeed * Time.deltaTime);

    //     // 根據 Y 座標縮放
    //     float t = Mathf.InverseLerp(maxY, minY, transform.position.y);
    //     float scale = Mathf.Lerp(minScale, maxScale, t);
    //     transform.localScale = new Vector3(scale, scale, 1f);
    // }
}
