using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;

public class CardView : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private Button button;
    [SerializeField] private TextMeshProUGUI NameText;
    [SerializeField] private TextMeshProUGUI CostText;
    [SerializeField] private Image Bg;
    [SerializeField] private Color normalColor = Color.white;
    [SerializeField] private Color selectedColor = Color.green;
    [SerializeField] private float hoverYOffset = 40f;

    private CardInstance instance;
    private bool selected;
    private bool isHovered;
    private bool isDestroyed = false;

    private RectTransform rect;
    private Vector2 originalPosition;
    private bool positionCaptured = false;

    private void Awake()
    {
        rect = GetComponent<RectTransform>();
        if (button != null)
        {
            button.onClick.AddListener(OnClick);
        }
    }

    private void Start()
    {
        if (rect != null)
        {
            Invoke(nameof(CapturePosition), 0.05f);
        }
    }

    public void Setup(CardInstance inst, int ownerId)
    {
        instance = inst;

        if (NameText != null)
            NameText.text = inst.Data.name;

        if (CostText != null)
            CostText.text = inst.Data.cost.ToString();
    }

    private void CapturePosition()
    {
        if (rect != null && !isDestroyed)
        {
            originalPosition = rect.anchoredPosition;
            positionCaptured = true;
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (isDestroyed) return;
        if (!positionCaptured) return;

        isHovered = true;
        UpdatePosition();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (isDestroyed) return;

        isHovered = false;
        UpdatePosition();
    }

    private void OnClick()
    {
        if (isDestroyed) return;
        if (SelectionManager.Instance == null) return;
        if (instance == null) return;

        if (SelectionManager.Instance.IsCardPlaced(instance))
        {
            Debug.Log($"{instance.Data.name} is already placed!");
            return;
        }

        if (!selected)
        {
            SelectionManager.Instance.Toggle(instance, this);
        }
        else
        {
            SelectionManager.Instance.PlaceCard(instance, this);
        }
    }

    public void SetSelected(bool value)
    {
        if (isDestroyed) return;

        selected = value;
        UpdateColor();
    }

    private void UpdateColor()
    {
        if (isDestroyed) return;
        if (Bg == null) return;

        Bg.color = selected ? selectedColor : normalColor;
    }

    private void UpdatePosition()
    {
        if (isDestroyed) return;
        if (!positionCaptured) return;
        if (rect == null) return;

        if (isHovered && !selected)
        {
            rect.anchoredPosition = new Vector2(originalPosition.x, originalPosition.y + hoverYOffset);
        }
        else if (!selected)
        {
            rect.anchoredPosition = originalPosition;
        }
    }

    public void MarkAsPlaced()
    {
        isDestroyed = true;
        selected = false;
        isHovered = false;

        if (button != null)
            button.interactable = false;
    }

    private void OnDestroy()
    {
        isDestroyed = true;

        if (button != null)
        {
            button.onClick.RemoveListener(OnClick);
        }
    }
}