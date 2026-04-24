using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bomb : MonoBehaviour
{
    private float _timer = 0f;
    public float MaxLifeTime = 3f;
    private void Update()
    {
        _timer += Time.deltaTime;
        if (_timer >= MaxLifeTime)
        {
            Destroy(gameObject);
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<Blade>())
        {
            FindObjectOfType<GameManager>().Explode(transform.position);
        }
    }
}
