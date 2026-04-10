using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Profiling;

public class Pillar : MonoBehaviour
{
    public AnimationCurve _curve = AnimationCurve.Linear(0, 0, 1, 1);
    [HideInInspector] public GameObject _gameObj;
    protected float _distance;
    [SerializeField] protected float _speed;
    [SerializeField] private float _startOffset;

    [ColorUsageAttribute(false, true)]
    public Color _emissionColor;
    public float _emIntens;
    Material[] _mats;
    public AnimationCurve _colorCurve = AnimationCurve.Linear(0, 0, 8, 1);
    public Color _startColor;
    public Color[] _colors;
    
    public Color colour;

    private float _CurveValue;
    private float _lerp;
    public float _inDelay, _outDelay;

    protected Vector3 _startPos;
    protected Rigidbody _rb;

    private bool started = false;
    private Renderer _renderer;
    
    private void OnEnable()
    {
        if (!started)
        {
            Randomizer randomizer = GetComponent<Randomizer>();
            if (randomizer != null)
            {
               randomizer.Start();
            }
            started = true;

            _renderer = GetComponent<Renderer>();
            Invoke("EnableRenderer", 0.1f);
            _renderer.material.SetFloat("_GrassRand", Random.Range(0, 360));

            _gameObj = Control.controller;
            _startPos = transform.position;
            _rb = gameObject.GetComponent<Rigidbody>();

            _mats = _renderer.materials;
        }
    }

    void Update()
    {
        if (_gameObj == null)
        {
            _gameObj = Control.controller;
            if (_gameObj == null) return;
        }

        _distance = Vector3.Distance(_gameObj.transform.position, transform.position);

        GlowLerping();
        _CurveValue = _colorCurve.Evaluate(_distance);
    }

    void FixedUpdate()
    {
        if (_gameObj == null) return;

        PillarsMoving();
    }

    private void EnableRenderer()
    {
        _renderer.enabled = true;
    }

    protected virtual void PillarsMoving()
    {
        Vector3 pos = transform.position;
        Vector3 force = Vector3.zero;
        if (Control.IsOn && Input.GetMouseButton(0) && (_distance <= 2.5f))
        {
            Vector3 _curvePos = new Vector3(pos.x, _curve.Evaluate(_distance), pos.z);
            force = (_curvePos - pos) * _speed;
        }
        else if (_startPos != pos)
        {
            force = (_startPos - pos) * _speed;
        }

        if (force.sqrMagnitude > 1e-1)
        {
            _rb.AddForce(force * Time.fixedDeltaTime * 50);
        }
    }
    
    public void GlowLerping()
    {
        float delta = 0.01f;

        float preLerp = _lerp;

        if ((Input.GetMouseButton(0)) && (_distance <= 6))
        {
            if (_lerp < _CurveValue)
            {
                _lerp = Mathf.Lerp(_lerp, _CurveValue, delta / _inDelay);
            }
            else if (_lerp > _CurveValue)
            {
                _lerp = Mathf.Lerp(_CurveValue, _lerp, 1 - delta / _outDelay);
            }
        }
        else
        {
            _lerp = Mathf.Lerp(0, _lerp, 1 - delta / _outDelay);
        }

        if (Mathf.Abs(preLerp - _lerp) > 1e-3 && _lerp > 1e-3)
        {
            _mats[0].SetColor("_EmissionColor", Color.Lerp(_startColor, _emissionColor, _lerp));
            _mats[0].SetFloat("_GrassSpread", Mathf.Lerp(0.3f, 0.55f, _lerp));
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.tag == "Destroyer")
        {
            Destroy(gameObject, 2);
            _speed = 0;
            _rb.linearDamping = 0;
            _rb.useGravity = true;
        }
    }

    private void OnDestroy()
    {
        Rigidbody rb = GetComponent<Rigidbody>();
        rb.isKinematic = false;
        rb.linearDamping = 0;
        rb.useGravity = true;
        rb.linearVelocity = Vector3.zero;
        GetComponent<PillarAnchor>().enabled = true;
    }

    public void SetYPosition(float yPos)
    {
        _startPos.y = yPos;
    }
}

