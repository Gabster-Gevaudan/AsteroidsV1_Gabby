using System.Collections;
using UnityEngine;

public class TrackerBullet : MonoBehaviour
{
    [SerializeField] private float _speed;
    [SerializeField] private Transform _target;
    public GameObject ExplosionRef;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Explode();
    }

    private void Explode()
    {
        Instantiate(ExplosionRef, transform.position, Quaternion.identity);
        Destroy(gameObject);
    }

    private void OnEnable()
    {
        StartCoroutine(DestroyAfterTime());

        GameObject[] possibleTargets = GameObject.FindGameObjectsWithTag("Rock");

        if(possibleTargets.Length == 0)
        {
            _target = transform;
            return;
        }

        _target = possibleTargets[Random.Range(0, possibleTargets.Length)].transform;
    }

    private void Update()
    {
        if(_target == null)
        {
            _target = transform;
        }

        Vector3 dir =  (_target.position - transform.position);
        dir.Normalize();
        transform.position += dir * _speed * (Time.deltaTime * TimeController.mainTimeScale);
    }

    private IEnumerator DestroyAfterTime()
    {
        yield return new WaitForSeconds(5f);
        Destroy(gameObject);
    }
}
