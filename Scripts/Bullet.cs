using System.Collections;  // ← TAMBAHKAN INI
using UnityEngine;

public class Bullet : MonoBehaviour
{
    private void Start()
    {
        StartCoroutine(Lifetime());
    }

    IEnumerator Lifetime()
    {
        yield return new WaitForSeconds(2);
        Destroy(gameObject);
    }

    private void OnCollisionEnter(Collision objectyangkena)
    {
        if (objectyangkena.transform.CompareTag("Enemy"))
        {
            Light enemyLight = objectyangkena.gameObject.GetComponent<Light>();
            if (enemyLight != null)
            {
                enemyLight.enabled = false;
            }
            else
            {
                Debug.LogWarning("Enemy tidak memiliki komponen Light!");
            }
        }
    }
}