using UnityEngine;

public enum FallingItemType
{
    GoldCoin,
    BonusGem,
    ExtraLife,
    Bomb
}

public class Coin : MonoBehaviour
{
    public FallingItemType itemType = FallingItemType.GoldCoin;
    public float destroyY   = -5.5f;
    public int   scoreValue = 10;

    void Update()
    {
        // Missed — fell off screen (movement handled by Rigidbody2D free-fall gravity)
        if (transform.position.y <= destroyY)
        {
            if (GameManager.Instance != null)
            {
                // Missing a Bomb is good (no life lost); missing a GoldCoin loses a life
                if (itemType == FallingItemType.GoldCoin)
                {
                    GameManager.Instance.ResetCombo();
                    GameManager.Instance.LoseLife();
                    GameManager.Instance.SpawnPopup("MISSED!", new Vector3(transform.position.x, -4.5f, 0f), Color.red);
                }
            }
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        Catcher catcher = other.GetComponent<Catcher>();
        if (catcher == null) return;

        if (GameManager.Instance != null)
        {
            switch (itemType)
            {
                case FallingItemType.GoldCoin:
                    int gained = GameManager.Instance.AddScoreWithCombo(scoreValue);
                    GameManager.Instance.SpawnPopup("+" + gained, transform.position, Color.yellow);
                    catcher.FlashColor(new Color(1f, 0.92f, 0.4f));
                    break;

                case FallingItemType.BonusGem:
                    int gemGained = GameManager.Instance.AddScoreWithCombo(scoreValue);
                    GameManager.Instance.SpawnPopup("BONUS +" + gemGained + "!", transform.position, Color.cyan);
                    catcher.FlashColor(Color.cyan);
                    break;

                case FallingItemType.ExtraLife:
                    GameManager.Instance.GainLife();
                    GameManager.Instance.SpawnPopup("+1 LIFE!", transform.position, Color.green);
                    catcher.FlashColor(Color.green);
                    break;

                case FallingItemType.Bomb:
                    GameManager.Instance.ResetCombo();
                    GameManager.Instance.LoseLife();
                    GameManager.Instance.SpawnPopup("BOOM!", transform.position, Color.red);
                    catcher.FlashColor(Color.red);
                    break;
            }
        }

        Destroy(gameObject);
    }
}
