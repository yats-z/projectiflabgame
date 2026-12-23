using System.Collections;
using UnityEngine;

namespace ClassroomVN
{
    public class VNCharacterBlinker : MonoBehaviour
    {
        [Header("Blink References")]
        [SerializeField] private Transform leftEyelid;
        [SerializeField] private Transform rightEyelid;
        [SerializeField] private Transform eyeMesh;

        [Header("Timing")]
        [SerializeField] private float minBlinkInterval = 2.4f;
        [SerializeField] private float maxBlinkInterval = 5.0f;
        [SerializeField] private float closeDuration = 0.065f;
        [SerializeField] private float holdClosedDuration = 0.045f;
        [SerializeField] private float openDuration = 0.085f;
        [SerializeField] private float doubleBlinkChance = 0.22f;

        private Vector3 _leftOpenScale;
        private Vector3 _rightOpenScale;
        private Vector3 _leftClosedPos;
        private Vector3 _rightClosedPos;
        private Vector3 _leftOpenPos;
        private Vector3 _rightOpenPos;
        private Vector3 _eyeRestLocalPos;
        private bool _initialized;

        private void Awake()
        {
            InitializeIfReady();
        }

        private void OnEnable()
        {
            InitializeIfReady();
            SetBlinkAmount(0f);
            StartCoroutine(BlinkLoop());
        }

        private void InitializeIfReady()
        {
            if (_initialized) return;
            if (leftEyelid != null)
            {
                _leftOpenScale = leftEyelid.localScale;
                _leftClosedPos = leftEyelid.localPosition;
                _leftOpenPos = _leftClosedPos + Vector3.up * (_leftOpenScale.y * 0.55f);
            }
            if (rightEyelid != null)
            {
                _rightOpenScale = rightEyelid.localScale;
                _rightClosedPos = rightEyelid.localPosition;
                _rightOpenPos = _rightClosedPos + Vector3.up * (_rightOpenScale.y * 0.55f);
            }
            if (eyeMesh != null)
            {
                _eyeRestLocalPos = eyeMesh.localPosition;
            }
            _initialized = true;
        }

        private IEnumerator BlinkLoop()
        {
            // Stagger initial blink per character so NPCs don't blink in creepy unison
            yield return new WaitForSeconds(Random.Range(0.6f, 2.8f));

            while (true)
            {
                yield return DoSingleBlink();

                if (Random.value < doubleBlinkChance)
                {
                    yield return new WaitForSeconds(0.11f);
                    yield return DoSingleBlink();
                }

                yield return new WaitForSeconds(Random.Range(minBlinkInterval, maxBlinkInterval));
            }
        }

        private IEnumerator DoSingleBlink()
        {
            float t = 0f;
            while (t < closeDuration)
            {
                t += Time.deltaTime;
                SetBlinkAmount(Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t / closeDuration)));
                yield return null;
            }
            SetBlinkAmount(1f);

            yield return new WaitForSeconds(holdClosedDuration);

            t = 0f;
            while (t < openDuration)
            {
                t += Time.deltaTime;
                SetBlinkAmount(Mathf.SmoothStep(1f, 0f, Mathf.Clamp01(t / openDuration)));
                yield return null;
            }
            SetBlinkAmount(0f);
        }

        public void SetBlinkAmount(float amount01)
        {
            if (!_initialized) InitializeIfReady();
            amount01 = Mathf.Clamp01(amount01);
            bool visible = amount01 > 0.02f;

            if (leftEyelid != null)
            {
                leftEyelid.gameObject.SetActive(visible);
                leftEyelid.localScale = new Vector3(_leftOpenScale.x, Mathf.Max(0.0005f, _leftOpenScale.y * amount01), _leftOpenScale.z);
                leftEyelid.localPosition = Vector3.Lerp(_leftOpenPos, _leftClosedPos, amount01);
            }

            if (rightEyelid != null)
            {
                rightEyelid.gameObject.SetActive(visible);
                rightEyelid.localScale = new Vector3(_rightOpenScale.x, Mathf.Max(0.0005f, _rightOpenScale.y * amount01), _rightOpenScale.z);
                rightEyelid.localPosition = Vector3.Lerp(_rightOpenPos, _rightClosedPos, amount01);
            }

            if (eyeMesh != null)
            {
                // Slightly tuck eyeball back 1.5mm when fully closed so iris never clips through eyelid
                eyeMesh.localPosition = _eyeRestLocalPos + new Vector3(0f, 0f, -0.0018f * amount01);
            }
        }

        public void WireReferences(Transform leftLid, Transform rightLid, Transform eyes)
        {
            leftEyelid = leftLid;
            rightEyelid = rightLid;
            eyeMesh = eyes;
        }
    }
}
