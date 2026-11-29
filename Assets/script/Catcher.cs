using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class Catcher : MonoBehaviour
{
    [Header("Movement")]
    public float speed = 10f;
    public float limit = 7.5f;

    private SpriteRenderer sr;
    private Color originalColor = Color.white;
    private Coroutine flashCoroutine;

    void Awake()
    {
        if (GetComponent<BoxCollider2D>() == null)
            gameObject.AddComponent<BoxCollider2D>();

        // Rigidbody2D is required for OnTriggerEnter2D to fire
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb == null)
            rb = gameObject.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.useFullKinematicContacts = true;

        sr = GetComponent<SpriteRenderer>();
        if (sr != null)
            originalColor = sr.color;

        if (GameManager.Instance == null && FindFirstObjectByType<GameManager>() == null)
        {
            GameObject gm = new GameObject("GameManager");
            gm.AddComponent<GameManager>();
        }

        if (FindFirstObjectByType<CoinSpawner>() == null)
        {
            GameObject spawner = new GameObject("CoinSpawner");
            spawner.AddComponent<CoinSpawner>();
        }
    }

    void Update()
    {
        if (GameManager.Instance != null && (GameManager.Instance.isGameOver || GameManager.Instance.isPaused))
            return;

        float input = 0f;
        if (Keyboard.current != null)
        {
            if (Keyboard.current.leftArrowKey.isPressed || Keyboard.current.aKey.isPressed)
                input = -1f;
            else if (Keyboard.current.rightArrowKey.isPressed || Keyboard.current.dKey.isPressed)
                input = 1f;
        }

        transform.Translate(speed * input * Vector3.right * Time.deltaTime);

        Vector3 pos = transform.position;
        pos.x = Mathf.Clamp(pos.x, -limit, limit);
        transform.position = pos;
    }

    public void FlashColor(Color color)
    {
        if (sr == null) return;
        if (flashCoroutine != null) StopCoroutine(flashCoroutine);
        flashCoroutine = StartCoroutine(DoFlash(color));
    }

    IEnumerator DoFlash(Color color)
    {
        sr.color = color;
        yield return new WaitForSeconds(0.12f);
        sr.color = originalColor;
    }
}
