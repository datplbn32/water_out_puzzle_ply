using DG.Tweening;
using UnityEngine;

namespace _ProjectTemplate.GamePlay
{
    public class LiquidController : MonoBehaviour
    {
        // --- Shader Property IDs ---
        private static readonly int AmplitudeId = Shader.PropertyToID("_Amplitude");
        private static readonly int FreqId = Shader.PropertyToID("_Freq");
        private static readonly int OffsetFrequencyMulId = Shader.PropertyToID("_OffsetFrequencyMul");
        private static readonly int RotateId = Shader.PropertyToID("_AdjustRotate");

        private static readonly int AdjustRotateMulId = Shader.PropertyToID("_AdjustRotateMul");

        // MỚI: Thêm ID cho WobbleX
        private static readonly int WobbleXId = Shader.PropertyToID("_WobbleX");

        [Header("Current Values")] [SerializeField]
        private float Amplitude;

        [SerializeField] private float Frequency;
        [SerializeField] private float OffsetFrequencyDepth;
        [SerializeField] private float AdjustRotate;
        [SerializeField] private MeshRenderer _meshRenderer;

        // --- Wobble Physics Settings (MỚI) ---
        [Header("Wobble Physics (Sloshing)")] [Tooltip("Biên độ sóng tối đa khi di chuyển")] [SerializeField]
        private float MaxWobble = 0.05f;

        [SerializeField] private float WobbleMulForce = 1f;

        [Tooltip("Tốc độ dao động của nước")] [SerializeField]
        private float WobbleSpeed = 10f;

        [Tooltip("Độ nhanh phục hồi về trạng thái tĩnh (càng cao càng nhanh hết sóng)")] [SerializeField]
        private float Recovery = 1f;

        // Các biến lưu trạng thái vật lý
        private float _wobbleAmountX;
        private float _wobbleAmountToAddX;
        private float _pulse;
        private Vector3 _lastPos;
        private Vector3 _lastRot;

        [Header("Idle ranges (loop)")] [SerializeField]
        private float _timeAmplitude;

        [SerializeField] private float _amplitudeStart;
        [SerializeField] private float _amplitudeEnd;

        [Space] [SerializeField] private float _timeFrequency;
        [SerializeField] private float _frequencyStart;
        [SerializeField] private float _frequencyEnd;

        [Space] [SerializeField] private float _timeOffsetDepth;
        [SerializeField] private float _offsetStart;
        [SerializeField] private float _offsetEnd;

        [Space] [SerializeField] private float _timeAdjustRotate;
        [SerializeField] private float _rotateStart;
        [SerializeField] private float _rotateEnd;

        [Header("Proud Target Values")] public float ProudAmplitude = 1.2f;
        public float ProudFrequency = 2f;
        public float ProudOffset = 1.5f;
        public float ProudRotate = 0.5f;

        private Sequence idleSequence;
        private MaterialPropertyBlock _propBlock;

        public float _MaxWobble
        {
            get => MaxWobble;
            set => MaxWobble = value;
        }

        private void Awake()
        {
            _propBlock = new MaterialPropertyBlock();
        }

        private void Start()
        {
            // Khởi tạo vị trí ban đầu để tránh bị giật frame đầu tiên
            _lastPos = transform.position;
            _lastRot = transform.rotation.eulerAngles;
        }

        private void StartIdleLoop()
        {
            idleSequence?.Kill();
            idleSequence = DOTween.Sequence();

            // Tween từ CURRENT → idleStart
            idleSequence.Append(
                DOVirtual.Float(Amplitude, _amplitudeEnd, 0.4f, x => Amplitude = x)
            ).Join(
                DOVirtual.Float(Frequency, _frequencyEnd, 0.4f, x => Frequency = x)
            ).Join(
                DOVirtual.Float(OffsetFrequencyDepth, _offsetEnd, 0.4f, x => OffsetFrequencyDepth = x)
            ).Join(
                DOVirtual.Float(AdjustRotate, _rotateEnd, 0.4f, x => AdjustRotate = x)
            );

            idleSequence.AppendCallback(() =>
            {
                idleSequence?.Kill();
                idleSequence = DOTween.Sequence();
                
                // Loop Yoyo
                idleSequence.Append(
                    DOVirtual.Float(_amplitudeEnd, _amplitudeStart, _timeAmplitude, x => Amplitude = x).SetEase(Ease.Linear)
                ).Join(
                    DOVirtual.Float(_frequencyEnd, _frequencyStart, _timeFrequency, x => Frequency = x).SetEase(Ease.Linear)
                ).Join(
                    DOVirtual.Float(_offsetEnd, _offsetStart, _timeOffsetDepth, x => OffsetFrequencyDepth = x).SetEase(Ease.Linear)
                ).Join(
                    DOVirtual.Float(_rotateEnd, _rotateStart, _timeAdjustRotate, x => AdjustRotate = x).SetEase(Ease.Linear)
                );

                idleSequence.SetLoops(-1, LoopType.Yoyo);
            });

            
        }

        public void Proud(float time)
        {
            idleSequence?.Kill();
            Sequence proudSeq = DOTween.Sequence();

            proudSeq.Append(
                DOVirtual.Float(Amplitude, ProudAmplitude, 0.3f, x => Amplitude = x)
            ).Join(
                DOVirtual.Float(Frequency, ProudFrequency, 0.3f, x => Frequency = x)
            ).Join(
                DOVirtual.Float(OffsetFrequencyDepth, ProudOffset, 0.3f, x => OffsetFrequencyDepth = x)
            ).Join(
                DOVirtual.Float(AdjustRotate, ProudRotate, 0.3f, x => AdjustRotate = x)
            );

            proudSeq.AppendInterval(time);
            proudSeq.AppendCallback(StartIdleLoop);
        }

        public void FillFull()
        {
            idleSequence?.Kill();
            Sequence proudSeq = DOTween.Sequence();

            proudSeq.Append(
                DOVirtual.Float(Amplitude, _amplitudeStart, 0.01f, x => Amplitude = x)
            ).Join(
                DOVirtual.Float(Frequency, _frequencyStart, 0.01f, x => Frequency = x)
            ).Join(
                DOVirtual.Float(OffsetFrequencyDepth, _offsetStart, 0.01f, x => OffsetFrequencyDepth = x)
            ).Join(
                DOVirtual.Float(AdjustRotate, _rotateStart, 0.01f, x => AdjustRotate = x)
            );
        }

        private void Update()
        {
            // Tính toán logic vật lý Wobble ở Update (để bắt kịp chuyển động frame)
            CalculateWobble();
        }

        private void CalculateWobble()
        {
            float deltaTime = Time.deltaTime;
            if (deltaTime <= 0) return; // Tránh chia cho 0 nếu game pause

            // 1. Tính vận tốc di chuyển (Chỉ xét trục X cho WobbleX)
            // Nếu vật di chuyển sang phải (velocity dương) -> nước bị rớt lại (nghiêng trái - âm)
            // Công thức: (Last - Current) / Time
            float moveVelocity = (transform.position.x - _lastPos.x) / deltaTime;

            // 3. Cộng dồn lực vào Wobble (Clamp để nước không bị văng quá mức)
            float totalForce = moveVelocity;

            _wobbleAmountToAddX += totalForce * WobbleMulForce;

            // 4. Lưu lại vị trí cũ
            _lastPos = transform.position;
            _lastRot = transform.rotation.eulerAngles;

            // 5. Giảm dần lực theo thời gian (Recovery) - Mô phỏng lực đàn hồi/ma sát
            _wobbleAmountToAddX = Mathf.Lerp(_wobbleAmountToAddX, 0, deltaTime * Recovery);
            _wobbleAmountToAddX = Mathf.Clamp(_wobbleAmountToAddX, -MaxWobble, MaxWobble);

            // 6. Tạo dao động hình Sin
            _pulse += deltaTime * WobbleSpeed;
            if (_pulse >= Mathf.PI * 2)
            {
                _pulse -= Mathf.PI * 2;
            }

            _wobbleAmountX = _wobbleAmountToAddX * Mathf.Sin(_pulse);
        }

        private void LateUpdate()
        {
            if (_meshRenderer == null) return;

            _meshRenderer.GetPropertyBlock(_propBlock);

            _propBlock.SetFloat(AmplitudeId, Amplitude);
            _propBlock.SetFloat(FreqId, Frequency);
            _propBlock.SetFloat(OffsetFrequencyMulId, OffsetFrequencyDepth);
            _propBlock.SetFloat(RotateId, transform.position.z);
            _propBlock.SetFloat(AdjustRotateMulId, AdjustRotate);

            // Set giá trị WobbleX đã tính toán
            _propBlock.SetFloat(WobbleXId, _wobbleAmountX);

            _meshRenderer.SetPropertyBlock(_propBlock);
        }
    }
}