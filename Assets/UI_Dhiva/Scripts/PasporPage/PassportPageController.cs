using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PassportPageController : MonoBehaviour
{
    [System.Serializable]
    public class PassportCardUI
    {
        public string foodId;
        public Image cardBg;
        public Image cardOutline;
        public Image photoOutline;
        public Image photoFrameBg;
        public Image photoImage;
        public Sprite colorSprite;
        public Sprite graySprite;
        public Image badgeCircle;
        public Image badgeRing;
        public GameObject checkIcon;
        public TextMeshProUGUI txtStatus;
        public TextMeshProUGUI txtDate;
        public Button badgeButton;
        [HideInInspector] public bool isUnlocked;
    }

    public List<PassportCardUI> cards = new List<PassportCardUI>();

    [Header("Sinkronisasi Home Page (Opsional - otomatis dicari jika kosong)")]
    public TextMeshProUGUI homeProgressText;
    public Image homeProgressFill;

    private readonly Color colCardBgUnlocked   = new Color(1.00f, 0.99f, 0.97f, 1.00f);
    private readonly Color colBorderUnlocked   = new Color(0.84f, 0.43f, 0.24f, 1.00f);
    private readonly Color colBadgeBgUnlocked  = new Color(1.00f, 0.95f, 0.92f, 1.00f);

    private readonly Color colCardBgLocked     = new Color(0.97f, 0.97f, 0.97f, 1.00f);
    private readonly Color colBorderLocked     = new Color(0.66f, 0.65f, 0.63f, 1.00f);
    private readonly Color colBadgeBgLocked    = new Color(0.97f, 0.97f, 0.97f, 1.00f);

    private void Start()
    {
        AutoFindHomeProgressUI();

        foreach (var card in cards)
        {
            card.isUnlocked = PlayerPrefs.GetInt("paspor_" + card.foodId, 0) == 1;
            ApplyCardVisual(card);

            if (card.badgeButton != null)
            {
                PassportCardUI capturedCard = card;
                card.badgeButton.onClick.RemoveAllListeners();
                card.badgeButton.onClick.AddListener(() => ToggleCard(capturedCard));
            }
        }

        UpdateHomeProgress();
    }

    private void OnEnable()
    {
        AutoFindHomeProgressUI();
        UpdateHomeProgress();
    }

    public void ToggleCard(PassportCardUI card)
    {
        card.isUnlocked = !card.isUnlocked;
        PlayerPrefs.SetInt("paspor_" + card.foodId, card.isUnlocked ? 1 : 0);
        PlayerPrefs.Save();

        ApplyCardVisual(card);
        UpdateHomeProgress();
    }

    public void UpdateHomeProgress()
    {
        int total = cards.Count > 0 ? cards.Count : 5;
        int unlockedCount = 0;

        foreach (var card in cards)
        {
            if (PlayerPrefs.GetInt("paspor_" + card.foodId, 0) == 1)
                unlockedCount++;
        }

        AutoFindHomeProgressUI();

        if (homeProgressText != null)
        {
            homeProgressText.text = $"{unlockedCount} dari {total}";
        }

        if (homeProgressFill != null)
        {
            float ratio = total > 0 ? (float)unlockedCount / total : 0f;
            if (homeProgressFill.type == Image.Type.Filled)
                homeProgressFill.fillAmount = ratio;
        }
    }

    private void AutoFindHomeProgressUI()
    {
        if (homeProgressText != null) return;

        GameObject homePanel = GameObject.Find("Panel_Home");
        if (homePanel == null) return;

        // Cari otomatis teks di Panel_Home yang mengandung kata "dari" (contoh: "0 dari 5")
        TextMeshProUGUI[] allTexts = homePanel.GetComponentsInChildren<TextMeshProUGUI>(true);
        foreach (var txt in allTexts)
        {
            if (txt.text != null && txt.text.ToLower().Contains("dari"))
            {
                homeProgressText = txt;
                break;
            }
        }

        // Jika ada progress bar bertipe Filled di Panel_Home, ikut dihubungkan otomatis
        if (homeProgressFill == null)
        {
            Image[] allImages = homePanel.GetComponentsInChildren<Image>(true);
            foreach (var img in allImages)
            {
                if (img.type == Image.Type.Filled && img.name.ToLower().Contains("progress"))
                {
                    homeProgressFill = img;
                    break;
                }
            }
        }
    }

    private void ApplyCardVisual(PassportCardUI card)
    {
        if (card.isUnlocked)
        {
            if (card.photoImage != null && card.colorSprite != null)
                card.photoImage.sprite = card.colorSprite;
            if (card.cardBg != null) card.cardBg.color = colCardBgUnlocked;
            if (card.cardOutline != null) card.cardOutline.color = colBorderUnlocked;
            if (card.photoOutline != null) card.photoOutline.color = colBorderUnlocked;
            if (card.badgeCircle != null) card.badgeCircle.color = colBadgeBgUnlocked;
            if (card.badgeRing != null) card.badgeRing.color = colBorderUnlocked;
            if (card.checkIcon != null) card.checkIcon.SetActive(true);
            if (card.txtStatus != null) card.txtStatus.text = "Sudah dicicipi";
            if (card.txtDate != null)
            {
                card.txtDate.gameObject.SetActive(true);
                card.txtDate.text = System.DateTime.Now.ToString("dd MMMM yyyy");
            }
        }
        else
        {
            if (card.photoImage != null && card.graySprite != null)
                card.photoImage.sprite = card.graySprite;
            if (card.cardBg != null) card.cardBg.color = colCardBgLocked;
            if (card.cardOutline != null) card.cardOutline.color = colBorderLocked;
            if (card.photoOutline != null) card.photoOutline.color = colBorderLocked;
            if (card.badgeCircle != null) card.badgeCircle.color = colBadgeBgLocked;
            if (card.badgeRing != null) card.badgeRing.color = colBorderLocked;
            if (card.checkIcon != null) card.checkIcon.SetActive(false);
            if (card.txtStatus != null) card.txtStatus.text = "Belum dicicipi";
            if (card.txtDate != null) card.txtDate.gameObject.SetActive(false);
        }
    }
}