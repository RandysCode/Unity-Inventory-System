using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class InventorySlotDragHandler : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IDropHandler
{
    private InventorySlotUI slotUI;
    private Canvas rootCanvas;
    private CanvasGroup canvasGroup;

    private GameObject dragIconObject;
    private RectTransform dragIconRect;
    private Image dragIconImage;

    private bool isDragging;

    private void Awake()
    {
        slotUI = GetComponent<InventorySlotUI>();

        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null)
            canvasGroup = gameObject.AddComponent<CanvasGroup>();

        rootCanvas = GetComponentInParent<Canvas>();

        if (rootCanvas != null)
        {
            rootCanvas = rootCanvas.rootCanvas;
        }
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        isDragging = false;

        if (slotUI == null || slotUI.inventoryUI == null || slotUI.inventoryUI.inventory == null)
            return;

        InventorySlot slot = slotUI.inventoryUI.inventory.items[slotUI.slotIndex];
        if (slot == null || slot.IsEmpty || slot.item == null || slot.item.icon == null)
            return;

        if (rootCanvas == null)
            return;

        CreateDragIcon(slot.item.icon);

        UpdateDragIconPosition(eventData);

        if (dragIconObject != null)
        {
            isDragging = true;
            slotUI.icon.enabled = false;
            canvasGroup.blocksRaycasts = false;
        }
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!isDragging)
            return;

        UpdateDragIconPosition(eventData);
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (dragIconObject != null)
        {
            Destroy(dragIconObject);
        }

        dragIconObject = null;
        dragIconRect = null;
        dragIconImage = null;

        slotUI.inventoryUI.RefreshUI();
        canvasGroup.blocksRaycasts = true;
        isDragging = false;
    }

    public void OnDrop(PointerEventData eventData)
    {
        InventorySlotDragHandler draggedSlot = eventData.pointerDrag?.GetComponent<InventorySlotDragHandler>();

        if (draggedSlot == null || draggedSlot == this)
            return;

        int fromIndex = draggedSlot.slotUI.slotIndex;
        int toIndex = slotUI.slotIndex;

        slotUI.inventoryUI.SwapSlots(fromIndex, toIndex);
    }

    private void CreateDragIcon(Sprite sprite)
    {
        dragIconObject = new GameObject("Dragged Item Icon");
        dragIconObject.transform.SetParent(rootCanvas.transform, false);
        dragIconObject.transform.SetAsLastSibling();

        dragIconRect = dragIconObject.AddComponent<RectTransform>();
        dragIconRect.anchorMin = new Vector2(0.5f, 0.5f);
        dragIconRect.anchorMax = new Vector2(0.5f, 0.5f);
        dragIconRect.pivot = new Vector2(0.5f, 0.5f);

        // Use the displayed icon size if possible
        Vector2 size = slotUI.icon.rectTransform.rect.size;
        if (size.x <= 0 || size.y <= 0)
        {
            size = new Vector2(64f, 64f);
        }
        dragIconRect.sizeDelta = size;

        dragIconImage = dragIconObject.AddComponent<Image>();
        dragIconImage.sprite = sprite;
        dragIconImage.preserveAspect = true;
        dragIconImage.raycastTarget = false;
        dragIconImage.color = new Color(1f, 1f, 1f, 0.85f);

        CanvasGroup dragCanvasGroup = dragIconObject.AddComponent<CanvasGroup>();
        dragCanvasGroup.blocksRaycasts = false;
        dragCanvasGroup.interactable = false;
    }

    private void UpdateDragIconPosition(PointerEventData eventData)
    {
        if (dragIconRect == null || rootCanvas == null)
            return;

        RectTransform canvasRect = rootCanvas.transform as RectTransform;

        Vector2 localPoint;
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvasRect,
            eventData.position,
            rootCanvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : eventData.pressEventCamera,
            out localPoint))
        {
            dragIconRect.localPosition = localPoint;
        }
    }
}