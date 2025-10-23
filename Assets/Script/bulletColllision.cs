using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class bulletColllision : MonoBehaviour
{
    [SerializeField]
    private GameObject bulletPoint;

    [SerializeField]
    private GameObject Bullet;

    [SerializeField]
    private GameObject powerUp;

    private float bulletSpeed = 50.0f;

    //  ìñÇΩÇ¡ÇΩèuä‘ÇÃîªíË
    private void OnCollisionEnter(Collision collision)
    {
        //  ì¡íËÇÃÉ^ÉOÇ…ìñÇΩÇ¡ÇΩéû
        if (collision.gameObject.tag == ("Enemy"))
        {
            //ìGÇ…ìñÇΩÇ¡ÇΩÇÁè¡Ç¶ÇÈ
            Destroy(this.gameObject);
        }
    }

    private int count = 1;
    private int i = 1;

    private void OnTriggerEnter(Collider other)
    {
        //ï«Ç…ìñÇΩÇ¡ÇΩÇÁ
        Vector3 copyPos = bulletPoint.transform.position;
        Vector3 effectPos = copyPos;

        if (other.gameObject.tag == ("plus") || other.gameObject.tag == ("times"))
        {
            if (other.gameObject.tag == ("plus"))
            {
                count += 2;
            }

            if (other.gameObject.tag == ("times"))
            {
                if (count <= 0)
                {
                    count = 3;
                }

                count *= 3;
            }

            GameObject effect = Instantiate(powerUp, effectPos, Quaternion.identity);
        }

        count--;

        while (count >= 1)
        {
            if (i % 2 == 1)
            {
                count--;
                copyPos.x += i * 3;
                i++;

                GameObject copyBullet = Instantiate(Bullet, copyPos, Quaternion.identity);

                Vector3 direction = copyBullet.transform.forward;

                copyBullet.GetComponent<Rigidbody>().AddForce(direction * bulletSpeed, ForceMode.Impulse);
            }

            if (i % 2 == 0)
            {
                count--;
                copyPos.x -= i * 3;
                i++;

                GameObject copyBullet = Instantiate(Bullet, copyPos, Quaternion.identity);

                Vector3 direction = copyBullet.transform.forward;

                copyBullet.GetComponent<Rigidbody>().AddForce(direction * bulletSpeed, ForceMode.Impulse);
            }
        }
        i = 1;
    }
}
