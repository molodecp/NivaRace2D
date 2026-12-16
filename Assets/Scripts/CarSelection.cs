using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CarSelection : MonoBehaviour
{
    [System.Serializable]
    private class CarOption
    {
        public string displayName;
        public Sprite sprite;
        public float sizeMultiplier = 1f;
        public float speed = 5f;
        public Vector2 colliderSize;
        public Vector2 colliderOffset;
    }

    [SerializeField] private Player player;
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject carsPanel;
    [SerializeField] private Image carPreview;
    [SerializeField] private TMP_Text carInfo;
    [SerializeField] private CarOption[] cars;

    private const string SelectedCarKey = "SelectedNiva";

    private SpriteRenderer carRenderer;
    private BoxCollider2D carCollider;

    private Vector3 baseScale;
    private float baseSpriteWidth;
    private Vector2 baseColliderSize;
    private Vector2 baseColliderOffset;

    private int selectedIndex;
    private int previewIndex;

    private void Awake()
    {
        carsPanel.SetActive(false);

        carRenderer = player.GetComponent<SpriteRenderer>();
        carCollider = player.GetComponent<BoxCollider2D>();

        // Запоминаем размеры старого Ranger до замены спрайта.
        baseScale = player.transform.localScale;
        baseSpriteWidth = carRenderer.sprite.bounds.size.x;
        baseColliderSize = carCollider.size;
        baseColliderOffset = carCollider.offset;

        selectedIndex = Mathf.Clamp(
            PlayerPrefs.GetInt(SelectedCarKey, 0), 0, cars.Length - 1);

        ApplySelectedCar();
    }

    public void OpenCars()
    {
        previewIndex = selectedIndex;
        UpdatePreview();

        mainMenuPanel.SetActive(false);
        carsPanel.SetActive(true);
    }

    public void PreviousCar()
    {
        previewIndex = (previewIndex - 1 + cars.Length) % cars.Length;
        UpdatePreview();
    }

    public void NextCar()
    {
        previewIndex = (previewIndex + 1) % cars.Length;
        UpdatePreview();
    }

    public void ConfirmCar()
    {
        selectedIndex = previewIndex;
        ApplySelectedCar();

        PlayerPrefs.SetInt(SelectedCarKey, selectedIndex);
        PlayerPrefs.Save();

        BackToMenu();
    }

    public void BackToMenu()
    {
        carsPanel.SetActive(false);
        mainMenuPanel.SetActive(true);
    }

    private void UpdatePreview()
    {
        CarOption car = cars[previewIndex];

        carPreview.sprite = car.sprite;

        int sizePercent = Mathf.RoundToInt(car.sizeMultiplier * 100f);
        carInfo.text = $"{car.displayName}\n" +
                       $"Size: {sizePercent}%\n" +
                       $"Speed: {car.speed:0.#} pps";
    }

    private void ApplySelectedCar()
    {
        CarOption car = cars[selectedIndex];

        float spriteScaleCorrection = baseSpriteWidth / car.sprite.bounds.size.x;
        float scaleFactor = spriteScaleCorrection * car.sizeMultiplier;

        carRenderer.sprite = car.sprite;

        player.transform.localScale = new Vector3(
            baseScale.x * scaleFactor,
            baseScale.y * scaleFactor,
            baseScale.z);

        if (car.colliderSize.x > 0f && car.colliderSize.y > 0f)
        {
            carCollider.size = car.colliderSize;
            carCollider.offset = car.colliderOffset;
        }
        else
        {
            carCollider.size = baseColliderSize / spriteScaleCorrection;
            carCollider.offset = baseColliderOffset / spriteScaleCorrection;
        }

        player.SetHorizontalSpeed(car.speed);
    }
}