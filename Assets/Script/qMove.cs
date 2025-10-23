using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class qMove : MonoBehaviour
{
    //  ‰E’[‚Æ¶’[
    [SerializeField] private Transform _LeftEdge;
    [SerializeField] private Transform _RightEdge;

    private float moveSpeed = 30.0f;

    //  Œü‚«‚Ì³Œë
    private int direction = 1;

    // Start is called before the first frame update
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        if (transform.position.x >= _RightEdge.position.x)
            direction = -1;
        if (transform.position.x <= _LeftEdge.position.x)
            direction = 1;

        transform.position = new Vector3(transform.position.x + moveSpeed * Time.deltaTime * direction, 3.0f, 12.0f);
    }
}
