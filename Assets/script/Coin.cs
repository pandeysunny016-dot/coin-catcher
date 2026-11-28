using UnityEngine;

public class Coin : MonoBehaviour
{
    public float destroyY   = -6f;
    public int   scoreValue = 10;

    void Update()
    {
        
        if (transform.position.y <= destroyY)
        {
            if (GameManager.Instance != null)
                GameManager.Instance.LoseLife();
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<Catcher>() != null)
        {
            if (GameManager.Instance != null)
                GameManager.Instance.AddScore(scoreValue);
            Destroy(gameObject);
        }
    }
}
