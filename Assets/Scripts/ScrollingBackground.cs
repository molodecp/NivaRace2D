using UnityEngine;

public class ScrollingBackground : MonoBehaviour
{
    [SerializeField] private SpriteRenderer background1;
    [SerializeField] private SpriteRenderer background2;
    [SerializeField] private float speed = 3f;

    private float tileWidth;
    private float offset;
    private float firstStartX;
    private float secondStartX;

    private void Start()
    {
        Camera gameCamera = Camera.main;
        float halfViewWidth = gameCamera.orthographicSize * gameCamera.aspect;
        float cameraLeft = gameCamera.transform.position.x - halfViewWidth;

        tileWidth = background1.bounds.size.x;

        // Ставим первый спрайт у левого края камеры, второй — сразу за ним.
        firstStartX = background1.transform.position.x
            + cameraLeft - background1.bounds.min.x;

        secondStartX = background2.transform.position.x
            + cameraLeft + tileWidth - background2.bounds.min.x;

        SetX(background1.transform, firstStartX);
        SetX(background2.transform, secondStartX);
    }

    private void Update()
    {
        offset = Mathf.Repeat(offset + speed * Time.deltaTime, tileWidth);

        SetX(background1.transform, firstStartX - offset);
        SetX(background2.transform, secondStartX - offset);
    }

    private void SetX(Transform tile, float x)
    {
        Vector3 position = tile.position;
        position.x = x;
        tile.position = position;
    }
}