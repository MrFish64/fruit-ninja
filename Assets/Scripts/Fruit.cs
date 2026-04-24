using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class Fruit : MonoBehaviour
{
    public GameObject FullFruit;
    public GameObject SlicedFruit;

    private Rigidbody _rigidbody;
    private Collider _collider;
    private ParticleSystem _particleSystem;
    private int _slicedFruits = 1;
    private Vector3 _savedVelocity;
    private Vector3 _savedAngularVelocity;

    private float _timer = 0f;
    public float MaxLifeTime = 3f;

    private void Update()
    {
        if (_rigidbody.isKinematic) return;

        _timer += Time.deltaTime;
        if (_timer >= MaxLifeTime)
        {
            Destroy(gameObject);
        }
    }


    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
        _collider = GetComponent<Collider>();
        _particleSystem = GetComponentInChildren<ParticleSystem>();
        
    }

    private void Slice(Vector3 direction, Vector3 position, float force)
    {
        FindObjectOfType<GameManager>().IncreaseScore(_slicedFruits);
        FullFruit.SetActive(false);
        SlicedFruit.SetActive(true);
        _collider.enabled = false;
        _particleSystem.Play();
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        SlicedFruit.transform.rotation = Quaternion.Euler(0, 0, angle);
        Rigidbody[] slices = SlicedFruit.GetComponentsInChildren<Rigidbody>();
        foreach(var slice in slices)
        {
            slice.velocity = _rigidbody.velocity;
            slice.AddForceAtPosition(direction * force, position, ForceMode.Impulse);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Blade blade = other.GetComponent<Blade>();
            Slice(blade.Direction, blade.transform.position, blade.SliceForce);
        }
    }

    private void OnEnable()
    {
        PauseManager.OnGamePaused += Freeze;
        PauseManager.OnGameResumed += Unfreeze;
    }

    private void Freeze()
    {
        _savedVelocity = _rigidbody.velocity;
        _savedAngularVelocity = _rigidbody.angularVelocity;
        _rigidbody.isKinematic = true;


        if (SlicedFruit == null) return;
        Rigidbody[] slices = SlicedFruit.GetComponentsInChildren<Rigidbody>();
        foreach (var slice in slices)
        {
            _savedVelocity = slice.velocity;
            _savedAngularVelocity = slice.angularVelocity;

            slice.velocity = Vector3.zero;
            slice.angularVelocity = Vector3.zero;
            slice.constraints = RigidbodyConstraints.FreezeAll;            
        }
    }

    private void Unfreeze()
    {
        _rigidbody.isKinematic = false;
        _rigidbody.velocity = _savedVelocity;
        _rigidbody.angularVelocity = _savedAngularVelocity;

        if (SlicedFruit == null) return;
        Rigidbody[] slices = SlicedFruit.GetComponentsInChildren<Rigidbody>();
        foreach (var slice in slices)
        {
            slice.constraints = RigidbodyConstraints.None;
            slice.velocity = _savedVelocity;
            slice.angularVelocity = _savedAngularVelocity;
        }
    }

    private void OnDisable()
    {
        PauseManager.OnGamePaused -= Freeze;
        PauseManager.OnGameResumed -= Unfreeze;
    }
}
