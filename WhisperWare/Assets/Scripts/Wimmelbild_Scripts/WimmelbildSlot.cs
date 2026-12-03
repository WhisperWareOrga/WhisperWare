using TMPro;
using UnityEngine;

namespace WhisperWare.Wimmelbild
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(BoxCollider2D))]
    public sealed class WimmelbildSlot : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer background;
        [SerializeField] private SpriteRenderer previewImage;
        [SerializeField] private TMP_Text label;

        [SerializeField]
        [Min(0.1f)]
        private float itemSize = 0.9f;

        public int Index { get; private set; }

        public float ItemSize => itemSize;

        public Collider2D HitArea => GetComponent<Collider2D>();

        public WimmelbildItem CurrentItem { get; private set; }

        public void Configure(int index, WimmelbildItem item, bool showName)
        {
            Index = index;

            name = "Ziel " + (index + 1);

            if (previewImage != null)
                previewImage.sprite = item.Renderer.sprite;

            if (label != null)
                label.text = showName ? item.DisplayName : "";

            SetState(false, false);
        }

        public void SetItem(WimmelbildItem item)
        {
            CurrentItem = item;
        }

        public void ClearItem()
        {
            CurrentItem = null;
        }

        public bool HasItem()
        {
            return CurrentItem != null;
        }

        public void SetState(bool occupied, bool next)
        {
            if (background == null)
                return;

            background.color =
                occupied
                    ? new Color(0.16f, 0.46f, 0.38f)
                    : next
                        ? new Color(0.32f, 0.41f, 0.53f)
                        : new Color(0.15f, 0.22f, 0.31f);
        }
    }
}