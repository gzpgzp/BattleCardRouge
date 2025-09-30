using System;
using DG.Tweening;
using UnityEngine;

namespace Core.Item
{
    [DisallowMultipleComponent]
    public class RotateItem : MonoBehaviour
    {
        [Header("旋转设置")]
        public Vector3 axis = Vector3.up;   // Vector3.up(Y轴)；Vector3.forward(Z轴)
        [Min(0.01f)] public float rpm = 60; // 每分钟转速（圈/分钟）
        public bool useLocal = false;       // 是否使用本地旋转
        public bool ignoreTimeScale = false;// 是否忽略 Time.timeScale（暂停时仍旋转）

        private Tweener _spinTween;

        void OnEnable()  => StartSpin();
        void OnDisable() => _spinTween?.Kill();

        public void StartSpin()
        {
            _spinTween?.Kill();

            // 1圈的时长（秒）
            float duration = 60f / Mathf.Max(0.01f, rpm);
            // 每轮旋转的“增量”（360度）
            Vector3 delta = axis.normalized * 360f;

            _spinTween = (useLocal
                    ? transform.DOLocalRotate(delta, duration, RotateMode.FastBeyond360)
                    : transform.DORotate     (delta, duration, RotateMode.FastBeyond360))
                .SetEase(Ease.Linear)
                .SetUpdate(ignoreTimeScale)
                // Incremental：每次循环都在上次的基础上再加 360 度，实现无限平滑旋转
                .SetLoops(-1, LoopType.Incremental);
        }

        // 运行时修改转速（会重建补间，确保速度生效）
        public void SetRPM(float newRpm)
        {
            rpm = Mathf.Max(0.01f, newRpm);
            StartSpin();
        }
    }
}