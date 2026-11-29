using UnityEngine;

public class CoinSpawner : MonoBehaviour
{
    [Header("Spawn Settings")]
    public float spawnInterval = 1.4f;
    public float spawnRangeX   = 7f;
    public float spawnY        = 6f;

    [Header("Difficulty")]
    public float minInterval    = 0.4f;
    public float difficultyRate = 0.02f;   // seconds removed from interval per second

    private float timer = 0f;
    private Sprite cachedCircleSprite;

    void Update()
    {
        if (GameManager.Instance != null && (GameManager.Instance.isGameOver || GameManager.Instance.isPaused))
            return;

        // Gradually speed up spawning
        spawnInterval = Mathf.Max(minInterval, spawnInterval - difficultyRate * Time.deltaTime);

        timer += Time.deltaTime;
        if (timer >= spawnInterval)
        {
            SpawnItem();
            timer = 0f;
        }
    }

    void SpawnItem()
    {
        float x = Random.Range(-spawnRangeX, spawnRangeX);
        Vector3 pos = new Vector3(x, spawnY, 0f);

        // Pick item type by probability
        float roll = Random.value;
        FallingItemType type = FallingItemType.GoldCoin;
        if (roll < 0.15f)
            type = FallingItemType.Bomb;
        else if (roll < 0.25f)
            type = FallingItemType.BonusGem;
        else if (roll < 0.30f)
            type = FallingItemType.ExtraLife;

        GameObject item = new GameObject(type.ToString());
        item.transform.position = pos;

        SpriteRenderer sr = item.AddComponent<SpriteRenderer>();
        sr.sprite = GetCircleSprite();

        CircleCollider2D col = item.AddComponent<CircleCollider2D>();
        col.isTrigger = true;
        col.radius    = 0.4f;

        Rigidbody2D rb = item.AddComponent<Rigidbody2D>();
        rb.bodyType    = RigidbodyType2D.Dynamic;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;

        Coin coin = item.AddComponent<Coin>();
        coin.itemType = type;

        switch (type)
        {
            case FallingItemType.GoldCoin:
                sr.color        = Color.yellow;
                rb.gravityScale = 0.6f;
                coin.scoreValue = 10;
                break;

            case FallingItemType.BonusGem:
                sr.color              = Color.cyan;
                item.transform.localScale = new Vector3(0.8f, 0.8f, 1f);
                rb.gravityScale       = 0.85f; // faster!
                coin.scoreValue       = 30;
                break;

            case FallingItemType.ExtraLife:
                sr.color              = Color.green;
                item.transform.localScale = new Vector3(0.85f, 0.85f, 1f);
                rb.gravityScale       = 0.55f;
                coin.scoreValue       = 0;
                break;

            case FallingItemType.Bomb:
                sr.color              = new Color(0.95f, 0.15f, 0.15f); // bright red danger
                item.transform.localScale = new Vector3(1.1f, 1.1f, 1f);
                rb.gravityScale       = 0.65f;
                coin.scoreValue       = 0;
                break;
        }
    }

    Sprite GetCircleSprite()
    {
        if (cachedCircleSprite != null) return cachedCircleSprite;

        int size = 64;
        Texture2D tex = new Texture2D(size, size);
        Vector2 center = new Vector2(size / 2f, size / 2f);
        float radius = size / 2f - 2f;

        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float dist = Vector2.Distance(new Vector2(x, y), center);
                tex.SetPixel(x, y, dist <= radius ? Color.white : Color.clear);
            }
        tex.Apply();
        cachedCircleSprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 64f);
        return cachedCircleSprite;
    }
}
