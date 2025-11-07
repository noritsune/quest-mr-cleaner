using UnityEngine;
using UnityEngine.Animations;

public class CleanerHead : MonoBehaviour
{
    [SerializeField] TrailRenderer _trailRenderer;
    [SerializeField] ParentConstraint _parentConstraint;

    bool _isOperating;

    void Awake()
    {
        StopOperation();
    }

    void Update()
    {
        // デバッグ用にキーボードでも操作できるようにする
        if (OVRInput.GetDown(OVRInput.Button.Start) || Input.GetKeyDown(KeyCode.Space))
        {
            ToggleOperation();
        }
    }

    void ToggleOperation()
    {
        if (_isOperating)
        {
            StopOperation();
        }
        else
        {
            StartOperation();
        }
    }

    void StartOperation()
    {
        _isOperating = true;
        _trailRenderer.emitting = true;
        _parentConstraint.constraintActive = true;

        // 位置と向きのオフセットを再計算
        var targetTrans = _parentConstraint.GetSource(0).sourceTransform;
        var posOffset = targetTrans.InverseTransformPoint(transform.position);
        var rotOffset = Quaternion.Inverse(targetTrans.rotation) * transform.rotation;
        _parentConstraint.SetTranslationOffset(0, posOffset);
        _parentConstraint.SetRotationOffset(0, rotOffset.eulerAngles);
    }

    void StopOperation()
    {
        _isOperating = false;
        _trailRenderer.emitting = false;
        _parentConstraint.constraintActive = false;
    }
}
