using UnityEngine;

public enum PowerUpType
{
    Magnet,
    Shield,
    Multiplier
}

public class PowerUp : MonoBehaviour
{
    [SerializeField] private PowerUpType powerUpType = PowerUpType.Magnet;
    [SerializeField] private float rotationSpeed = 90f;
    [SerializeField] private float bobSpeed = 3f;
    [SerializeField] private float bobHeight = 0.15f;

    private Vector3 baseLocalPos;
    private bool initialized;

    public PowerUpType Type => powerUpType;

    private void Awake()
    {
        baseLocalPos = transform.localPosition;
        initialized = true;
    }

    public void ResetPowerUp()
    {
        if (initialized)
            transform.localPosition = baseLocalPos;
        gameObject.SetActive(true);
    }

    private void Update()
    {
        transform.Rotate(0f, rotationSpeed * Time.deltaTime, 0f, Space.World);
        if (initialized)
        {
            float yOffset = Mathf.Sin(Time.time * bobSpeed) * bobHeight;
            transform.localPosition = baseLocalPos + new Vector3(0f, yOffset, 0f);
        }
    }
}
