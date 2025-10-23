using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RigitBody : MonoBehaviour
{
    float speed = 15.0f;

    float limitPos = 8.5f;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //  左移動
        if(Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
        {
            transform.position -= speed * transform.right * Time.deltaTime;
        }

        //  右移動
        if(Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
        {
            transform.position += speed * transform.right * Time.deltaTime;
        }

        //  xの移動範囲の制限
        float x = Mathf.Clamp(transform.position.x, -limitPos, limitPos);

        //  制限確認後、位置更新
        transform.position = new Vector3(x, transform.position.y, transform.position.z);
    }
}
