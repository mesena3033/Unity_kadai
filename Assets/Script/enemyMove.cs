using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class enemyMove : MonoBehaviour
{
    private float enemySpeed = 20.0f;

    //  Rigidbody‚Ì’è‹`
    new Rigidbody rigidbody;
    // Start is called before the first frame update
    void Start()
    {
        rigidbody = this.GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        this.rigidbody.velocity = new Vector3(0.0f, 0.0f, -30.0f);

        Destroy(this.gameObject, 5.0f);
    }
}
