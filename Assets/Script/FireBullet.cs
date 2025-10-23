using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

public class FireBullet : MonoBehaviour
{
    [SerializeField]
    private GameObject firingPoint;

    [SerializeField]
    private GameObject bullet;

    private float bulletSpeed = 50.0f;

    private float count;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //  スペースをアしている間発射する
        if (Input.GetKey(KeyCode.Space))
        {
            count += Time.deltaTime;

            //  一定間隔で弾を発射する
            if (count >= 0.3f)
            {
                //  弾の発射場所
                Vector3 bulletPos = firingPoint.transform.position;

                //  取得した場所に、bulletを呼び出す。向きはMuzzleと同じ
                GameObject newBullet = Instantiate(bullet, bulletPos, this.gameObject.transform.rotation);

                // 出現させた弾のup(Y軸方向)を取得（MuzzleのローカルY軸方向のこと）
                Vector3 direction = newBullet.transform.up;
                // 弾の発射方向にnewBallのY方向(ローカル座標)を入れ、弾オブジェクトのrigidbodyに衝撃力を加える
                newBullet.GetComponent<Rigidbody>().AddForce(direction * bulletSpeed, ForceMode.Impulse);

                //  発射した弾を2秒で消す
                //Destroy(newBullet, 2.0f);

                count -= 0.3f;
            }
        }
    }
}
