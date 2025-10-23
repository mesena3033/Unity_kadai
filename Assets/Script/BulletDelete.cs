using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletDelete : MonoBehaviour
{
    private float startPos;
    private float endPos;
    private float distance;

    // Start is called before the first frame update
    void Start()
    {
        //  最初の座標を記憶
        startPos = transform.position.z;
    }

    // Update is called once per frame
    void Update()
    {
        //  今の座標を記憶
        endPos = transform.position.z;
        //  移動距離
        distance = endPos - startPos;

        //  一定距離で削除
        if (distance >= 120.0f || distance <= -100.0f)
        {
            Destroy(this.gameObject);
        }
    }
}
