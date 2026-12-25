using UnityEngine;

public class CoinSpin : MonoBehaviour
{
    [SerializeField] private float rotationSpeed = 120f;
    [SerializeField] private float magnetRange = 13f;
    [SerializeField] private float magnetPullSpeed = 28f;

    private Vector3 initialLocalPos;
    private Quaternion initialLocalRot;
    private bool initialized;

    private void Awake()
    {
        initialLocalPos = transform.localPosition;
        initialLocalRot = transform.localRotation;
        initialized = true;
    }

    public void ResetCoin()
    {
        if (initialized)
        {
            transform.localPosition = initialLocalPos;
            transform.localRotation = initialLocalRot;
        }
        gameObject.SetActive(true);
    }

    private void Update()
    {
        transform.Rotate(0f, rotationSpeed * Time.deltaTime, 0f, Space.World);

        if (GameManager.Instance != null && GameManager.Instance.IsPlaying && GameManager.Instance.IsMagnetActive)
        {
            Transform player = GameManager.Instance.PlayerTransform;
            if (player != null)
            {
                Vector3 targetPos = player.position + Vector3.up * 1.0f;
                float dist = Vector3.Distance(transform.position, targetPos);
                if (dist <= magnetRange)
                {
                    transform.position = Vector3.MoveTowards(transform.position, targetPos, magnetPullSpeed * Time.deltaTime);
                }
            }
        }
    }
}
