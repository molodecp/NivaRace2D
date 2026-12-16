using UnityEngine;

public class Coin : MonoBehaviour
{
    [SerializeField] private float speed = 3f;

    private Camera gameCamera;
    private bool collected;

    private void Start()
    {
        gameCamera = Camera.main;
    }

    private void Update()
    {
        transform.position += Vector3.left * speed * Time.deltaTime;

        if (gameCamera.WorldToViewportPoint(transform.position).x < -0.1f)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (collected)
        {
            return;
        }

        Player player = other.GetComponentInParent<Player>();

        if (player != null && player.TryCollectCoin())
        {
            collected = true;
            Destroy(gameObject);
        }
    }
}