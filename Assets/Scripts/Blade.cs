using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Blade : MonoBehaviour
{
    public Vector3 Direction { get; private set; }
    public float SliceForce;

    private float _minSliceVelocity = 0.01f;
    private Camera _camera;
    private Collider _collider;
    private bool _slicing;
    private TrailRenderer _trailRenderer;
    private bool _paused;

    private void Awake()
    {
        _camera = Camera.main;
        _collider = GetComponent<Collider>();
        _trailRenderer = GetComponentInChildren<TrailRenderer>();
    }

    private void StartSlicing()
    {
        Vector3 inputPosition = _camera.ScreenToWorldPoint(Input.mousePosition);
        inputPosition.z = 0;
        transform.position = inputPosition;
        _slicing = true;
        _collider.enabled = true;
        _trailRenderer.enabled = true;
        _trailRenderer.Clear();
    }

    private void ContinueSlicing()
    {
        Vector3 inputPosition = _camera.ScreenToWorldPoint(Input.mousePosition);
        inputPosition.z = 0;
        Direction = inputPosition - transform.position;
        float velocity = Direction.magnitude / Time.deltaTime;
        _collider.enabled = velocity > _minSliceVelocity;
        transform.position = inputPosition;
    }

    private void StopSlicing()
    {
        _slicing = false;
        _collider.enabled = false;
        _trailRenderer.enabled = false;
    }

    private void OnEnable()
    {
        StopSlicing();
        PauseManager.OnGamePaused += PauseSlicing;
        PauseManager.OnGameResumed += ResumeSlicing;
    }

    private void OnDisable()
    {
        StopSlicing();
        PauseManager.OnGameResumed -= ResumeSlicing;
        PauseManager.OnGamePaused -= PauseSlicing;
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            StartSlicing();
        }
        else if (Input.GetMouseButtonUp(0))
        {
            StopSlicing();
        }
        else if (_slicing)
        {
            ContinueSlicing();
        }
    }

    private void PauseSlicing()
    {

    }

    private void ResumeSlicing()
    {

    }
}
