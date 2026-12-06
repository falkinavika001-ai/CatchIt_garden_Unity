using UnityEngine;
using UnityEngine.InputSystem;

public class CatchItPlayer : MonoBehaviour
{
    [Header("Настройки игрока")]
    public int playerNumber = 1;
    public float moveSpeed = 7f;
    public float minX = -3.8f;
    public float maxX = 0f;

    private CatchItGameManager manager;
    private bool canPlay = true;
    private Vector3 startPosition;

    private void Awake()
    {
        startPosition = transform.position;
    }

    private void Start()
    {
        manager = FindAnyObjectByType<CatchItGameManager>();
    }

    private void Update()
    {
        if (!canPlay || Keyboard.current == null)
            return;

        float direction = 0f;

        if (playerNumber == 1)
        {
            if (Keyboard.current.aKey.isPressed)
                direction -= 1f;

            if (Keyboard.current.dKey.isPressed)
                direction += 1f;
        }
        else
        {
            if (Keyboard.current.leftArrowKey.isPressed)
                direction -= 1f;

            if (Keyboard.current.rightArrowKey.isPressed)
                direction += 1f;
        }

        Vector3 position = transform.position;

        position.x = Mathf.Clamp(
            position.x + direction * moveSpeed * Time.deltaTime,
            minX,
            maxX
        );

        transform.position = position;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!canPlay)
            return;

        CatchItFallingItem item =
            other.GetComponent<CatchItFallingItem>();

        if (item == null)
            return;

        if (manager == null)
            manager = FindAnyObjectByType<CatchItGameManager>();

        if (manager != null)
            manager.CatchItem(
                playerNumber,
                item.Points,
                item.IsBad
            );

        Destroy(item.gameObject);
    }

    public void ResetPlayer()
    {
        transform.position = startPosition;
        canPlay = true;
    }

    public void SetCanPlay(bool value)
    {
        canPlay = value;
    }
}