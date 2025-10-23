using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField]
    private GameObject enemy;

    private float count;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        count += Time.deltaTime;

        if(count >= 0.15f)
        {
            float rnd = Random.Range(-9, 10);

            Instantiate(enemy, new Vector3(rnd, 3, 105), Quaternion.identity);
            //Quaternion.identityはプレファブのままの向き

            count -= 0.15f;
        }
    }
}
