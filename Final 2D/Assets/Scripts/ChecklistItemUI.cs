using UnityEngine;
using UnityEngine.UI;

public class ChecklistItemUI : MonoBehaviour
{
    [SerializeField] private Image _itemImage;
    [SerializeField] private Image _checkImage;
    [SerializeField] private Sprite _filledCheckSprite;

    public GameObject _requiredItem;

    // ------------------------------------------------------------------------
    public void SetItem (GameObject itemObject)
    {
        _requiredItem = itemObject;
        SpriteRenderer spriteRenderer = itemObject.GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            _itemImage.sprite = spriteRenderer.sprite;
        }
        // Store the required itemObject in _requiredItem.

        // Change our item sprite to the itemObject's SpriteRenderer's sprite.

    }

    // ------------------------------------------------------------------------
    public void FoundItem ()
    {
        _checkImage.sprite = _filledCheckSprite;
        _checkImage.color = Color.white;
        // Change our checkbox sprite to the filled checkbox version.
    }

}