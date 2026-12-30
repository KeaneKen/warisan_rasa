using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using TMPro;

using Vuforia;
using Image = UnityEngine.UI.Image;

public class CaraScanUIBuilder : MonoBehaviour
{
    [Header("Pengaturan Pindah Scene")]
    public string namaSceneBeranda = "Beranda"; // Sesuaikan dengan nama persis file scene Beranda
    public string namaScenePasport = "Pasport"; // Sesuaikan dengan nama persis file scene Pasport

    private GameObject panelCaraScan;
    private Sprite circleSprite;
    private Sprite circleOutlineSprite;
    private Sprite iconCloseSprite;
    private Sprite iconHomeSprite;
    private Sprite iconPassportSprite;
    private Sprite iconScanSprite;

    // Warna akurat sesuai desain Figma
    private Color warnaGelapOverlay = new Color(0.14f, 0.10f, 0.09f, 0.88f);
    private Color warnaOranyeBata  = new Color(0.83f, 0.48f, 0.30f, 1f);
    private Color warnaOranyeMuda  = new Color(0.90f, 0.65f, 0.48f, 1f);
    private Color warnaKremTerang  = new Color(0.99f, 0.96f, 0.93f, 1f);
    private Color warnaEmas        = new Color(0.89f, 0.68f, 0.25f, 1f);
    private Color warnaCokelatTua  = new Color(0.14f, 0.10f, 0.09f, 1f);

    // static: tetap diingat saat pindah scene, hilang saat aplikasi ditutup penuh.
    //fungsi utk menahan scanning saat tutorial tampil
    private static bool sudahTampil;
    private ImageTargetBehaviour[] imageTargets;

    void Awake()
    {
        imageTargets = FindObjectsByType<ImageTargetBehaviour>(FindObjectsInactive.Include, FindObjectsSortMode.None);

        // Scanning ditahan selama tutorial akan tampil.
        AturScanning(sudahTampil);
    }

    void AturScanning(bool aktif)
    {
        foreach (ImageTargetBehaviour target in imageTargets)
        {
            if (!aktif)
            {
                foreach (FoodPlayer player in target.GetComponentsInChildren<FoodPlayer>(true))
                    if (player.isActiveAndEnabled) player.Pause();
            }
            target.gameObject.SetActive(aktif);
        }

        if (!aktif)
        {
            ARScanStatusUI status = FindFirstObjectByType<ARScanStatusUI>();
            if (status != null) status.TampilkanMencari();
        }
    }

    void Start()
    {
        circleSprite        = BuatSpriteLingkaran(128, false, 0);
        circleOutlineSprite = BuatSpriteLingkaran(128, true, 6);
        iconCloseSprite     = BuatIkonSilang(128);
        iconHomeSprite      = BuatIkonRumah(128);
        iconPassportSprite  = BuatIkonPasport(128);
        iconScanSprite      = BuatIkonScan(128);

        BangunUICaraScan();

        // jika sdah pernah tmpil sekali slama aplikasi berjalan, maka tidak perlu tmpil lgi
        panelCaraScan.SetActive(!sudahTampil);
        sudahTampil = true;
    }

    void BangunUICaraScan()
    {
        // 1. Canvas Overlay
        GameObject canvasObj = new GameObject("UI_Overlay_CaraScan");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;

        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080, 2340);
        scaler.matchWidthOrHeight = 0.5f;

        canvasObj.AddComponent<GraphicRaycaster>();

        // 2. Panel Gelap Semi-Transparan
        panelCaraScan = new GameObject("Panel_CaraScan");
        panelCaraScan.transform.SetParent(canvasObj.transform, false);
        RectTransform panelRect = panelCaraScan.AddComponent<RectTransform>();
        panelRect.anchorMin = Vector2.zero;
        panelRect.anchorMax = Vector2.one;
        panelRect.offsetMin = Vector2.zero;
        panelRect.offsetMax = Vector2.zero;

        Image panelImg = panelCaraScan.AddComponent<Image>();
        panelImg.color = warnaGelapOverlay;

        // 3. Tombol Tutup "X" Bulat dengan Border Krem
        GameObject btnBorderObj = new GameObject("Button_Tutup_Border");
        btnBorderObj.transform.SetParent(panelCaraScan.transform, false);
        RectTransform borderRect = btnBorderObj.AddComponent<RectTransform>();
        borderRect.anchorMin = new Vector2(1, 1);
        borderRect.anchorMax = new Vector2(1, 1);
        borderRect.pivot = new Vector2(1, 1);
        borderRect.anchoredPosition = new Vector2(-75, -190);
        borderRect.sizeDelta = new Vector2(108, 108);

        Image borderImg = btnBorderObj.AddComponent<Image>();
        borderImg.sprite = circleSprite;
        borderImg.color = warnaKremTerang;

        GameObject btnObj = new GameObject("Button_Tutup");
        btnObj.transform.SetParent(btnBorderObj.transform, false);
        RectTransform btnRect = btnObj.AddComponent<RectTransform>();
        btnRect.anchorMin = new Vector2(0.5f, 0.5f);
        btnRect.anchorMax = new Vector2(0.5f, 0.5f);
        btnRect.sizeDelta = new Vector2(96, 96);

        Image btnImg = btnObj.AddComponent<Image>();
        btnImg.sprite = circleSprite;
        btnImg.color = warnaOranyeBata;

        Button btnTutup = btnObj.AddComponent<Button>();
        btnTutup.onClick.AddListener(TutupPanel);

        // Ikon X tebal
        GameObject xIconObj = new GameObject("Icon_X");
        xIconObj.transform.SetParent(btnObj.transform, false);
        RectTransform xRect = xIconObj.AddComponent<RectTransform>();
        xRect.anchorMin = new Vector2(0.5f, 0.5f);
        xRect.anchorMax = new Vector2(0.5f, 0.5f);
        xRect.sizeDelta = new Vector2(46, 46);
        Image xImg = xIconObj.AddComponent<Image>();
        xImg.sprite = iconCloseSprite;
        xImg.color = warnaCokelatTua;

        // 4. Judul "CARA SCAN" gaya Small-Caps
        string judulSmallCaps = "C<size=75%>ARA</size> S<size=75%>CAN</size>";
        BuatTeks(panelCaraScan.transform, "Text_Judul", judulSmallCaps, 92, FontStyles.Bold, warnaKremTerang, TextAlignmentOptions.Center, new Vector2(0, 500), new Vector2(900, 140));

        // 5. 3 Baris Langkah dengan Lingkaran Angka Emas
        string[] langkah = {
            "Pilih salah satu kartu warisan rasa",
            "Arahkan kamera ke bagian depan kartu",
            "Lihat hidangan 3D, kelilingi modelnya dan dengarkan informasi hidangan"
        };

        float[] posY = { 270f, 60f, -195f };

        for (int i = 0; i < langkah.Length; i++)
        {
            GameObject row = new GameObject($"Baris_Langkah_{i + 1}");
            row.transform.SetParent(panelCaraScan.transform, false);
            RectTransform rowRect = row.AddComponent<RectTransform>();
            rowRect.anchorMin = new Vector2(0.5f, 0.5f);
            rowRect.anchorMax = new Vector2(0.5f, 0.5f);
            rowRect.anchoredPosition = new Vector2(0, posY[i]);
            rowRect.sizeDelta = new Vector2(840, 190);

            // Lingkaran Angka Emas
            GameObject numCircle = new GameObject($"Angka_{i + 1}");
            numCircle.transform.SetParent(row.transform, false);
            RectTransform numRect = numCircle.AddComponent<RectTransform>();
            numRect.anchorMin = new Vector2(0, 0.5f);
            numRect.anchorMax = new Vector2(0, 0.5f);
            numRect.pivot = new Vector2(0, 0.5f);
            numRect.anchoredPosition = new Vector2(15, i == 2 ? 20 : 0);
            numRect.sizeDelta = new Vector2(100, 100);

            Image numImg = numCircle.AddComponent<Image>();
            numImg.sprite = circleOutlineSprite;
            numImg.color = warnaEmas;

            BuatTeks(numCircle.transform, "NumText", (i + 1).ToString(), 52, FontStyles.Bold, warnaKremTerang, TextAlignmentOptions.Center, Vector2.zero, new Vector2(100, 100));

            // Teks Deskripsi
            GameObject descObj = new GameObject($"Teks_{i + 1}");
            descObj.transform.SetParent(row.transform, false);
            RectTransform descRect = descObj.AddComponent<RectTransform>();
            descRect.anchorMin = new Vector2(0, 0.5f);
            descRect.anchorMax = new Vector2(1, 0.5f);
            descRect.pivot = new Vector2(0, 0.5f);
            descRect.offsetMin = new Vector2(150, -95);
            descRect.offsetMax = new Vector2(-10, 95);

            TextMeshProUGUI descText = descObj.AddComponent<TextMeshProUGUI>();
            descText.text = langkah[i];
            descText.fontSize = 44;
            descText.lineSpacing = 12f;
            descText.fontStyle = FontStyles.Bold;
            descText.alignment = TextAlignmentOptions.MidlineLeft;
            descText.color = warnaKremTerang;
            descText.textWrappingMode = TextWrappingModes.Normal;
        }

        // 6. Bottom Navigation Bar
        //BangunBottomNav(canvasObj.transform);
    }

    void BangunBottomNav(Transform parentCanvas)
    {
        GameObject navBar = new GameObject("Bottom_Nav");
        navBar.transform.SetParent(parentCanvas, false);
        RectTransform navRect = navBar.AddComponent<RectTransform>();
        navRect.anchorMin = new Vector2(0, 0);
        navRect.anchorMax = new Vector2(1, 0);
        navRect.pivot = new Vector2(0.5f, 0);
        navRect.anchoredPosition = Vector2.zero;
        navRect.sizeDelta = new Vector2(0, 200);

        Image navImg = navBar.AddComponent<Image>();
        navImg.color = warnaKremTerang;

        // Tombol Beranda -> Kembali ke Scene Beranda
        BuatTombolNav(navBar.transform, "Btn_Beranda", "Beranda", iconHomeSprite, new Vector2(-340, 0), warnaOranyeMuda, KeBeranda);

        // Tombol Pasport -> Pindah ke Scene Pasport
        BuatTombolNav(navBar.transform, "Btn_Pasport", "Pasport", iconPassportSprite, new Vector2(340, 0), warnaOranyeMuda, KePasport);

        // Tombol Scan Bulat Menonjol (Tengah)
        GameObject scanBtnObj = new GameObject("Btn_Scan_Bulat");
        scanBtnObj.transform.SetParent(navBar.transform, false);
        RectTransform scanRect = scanBtnObj.AddComponent<RectTransform>();
        scanRect.anchorMin = new Vector2(0.5f, 0.5f);
        scanRect.anchorMax = new Vector2(0.5f, 0.5f);
        scanRect.anchoredPosition = new Vector2(0, 48);
        scanRect.sizeDelta = new Vector2(216, 216);

        Image scanImg = scanBtnObj.AddComponent<Image>();
        scanImg.sprite = circleSprite;
        scanImg.color = warnaOranyeBata;

        Button scanBtn = scanBtnObj.AddComponent<Button>();
        scanBtn.onClick.AddListener(BukaAtauTutupCaraScan);

        // Ikon Scanner di dalam lingkaran Scan
        GameObject scanIconObj = new GameObject("Icon_Scan");
        scanIconObj.transform.SetParent(scanBtnObj.transform, false);
        RectTransform sIconRect = scanIconObj.AddComponent<RectTransform>();
        sIconRect.anchorMin = new Vector2(0.5f, 0.5f);
        sIconRect.anchorMax = new Vector2(0.5f, 0.5f);
        sIconRect.anchoredPosition = new Vector2(0, 22);
        sIconRect.sizeDelta = new Vector2(92, 92);
        Image sIconImg = scanIconObj.AddComponent<Image>();
        sIconImg.sprite = iconScanSprite;
        sIconImg.color = warnaKremTerang;

        BuatTeks(scanBtnObj.transform, "Text_Scan", "Scan", 32, FontStyles.Bold, warnaKremTerang, TextAlignmentOptions.Center, new Vector2(0, -52), new Vector2(180, 45));
    }

    void BuatTombolNav(Transform parent, string name, string label, Sprite iconSprite, Vector2 pos, Color color, UnityAction action)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(parent, false);
        RectTransform rect = obj.AddComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = pos;
        rect.sizeDelta = new Vector2(200, 150);

        Image hit = obj.AddComponent<Image>();
        hit.color = new Color(0, 0, 0, 0);

        Button btn = obj.AddComponent<Button>();
        btn.onClick.AddListener(action);

        // Ikon
        GameObject iconObj = new GameObject("Icon_" + label);
        iconObj.transform.SetParent(obj.transform, false);
        RectTransform iRect = iconObj.AddComponent<RectTransform>();
        iRect.anchorMin = new Vector2(0.5f, 0.5f);
        iRect.anchorMax = new Vector2(0.5f, 0.5f);
        iRect.anchoredPosition = new Vector2(0, 26);
        iRect.sizeDelta = new Vector2(64, 64);
        Image iImg = iconObj.AddComponent<Image>();
        iImg.sprite = iconSprite;
        iImg.color = color;

        BuatTeks(obj.transform, "Text_" + label, label, 30, FontStyles.Bold, color, TextAlignmentOptions.Center, new Vector2(0, -32), new Vector2(200, 50));
    }

    TextMeshProUGUI BuatTeks(Transform parent, string name, string content, float size, FontStyles style, Color color, TextAlignmentOptions align, Vector2 pos, Vector2 sizeDelta)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(parent, false);
        RectTransform rect = obj.AddComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = pos;
        rect.sizeDelta = sizeDelta;

        TextMeshProUGUI tmp = obj.AddComponent<TextMeshProUGUI>();
        tmp.text = content;
        tmp.fontSize = size;
        tmp.fontStyle = style;
        tmp.color = color;
        tmp.alignment = align;
        return tmp;
    }

    // --- FUNGSI AKSI TOMBOL ---

    public void TutupPanel()
    {
        if (panelCaraScan != null)
            panelCaraScan.SetActive(false);

        //scanning kmbli aktif stelah tutorial ditutup
        AturScanning(true);
    }

    public void BukaAtauTutupCaraScan()
    {
    
        if (panelCaraScan == null) return;

        //tombol ? menghentikan scanning jika tutorial mncul
        bool buka = !panelCaraScan.activeSelf;
        panelCaraScan.SetActive(buka);
        AturScanning(!buka);
    }

    public void KeBeranda()
{
    PlayerPrefs.SetString("TargetTab", "Home");
    PlayerPrefs.Save();
    SceneManager.LoadScene("MainAppUI");
}

public void KePasport()
{
    PlayerPrefs.SetString("TargetTab", "Paspor");
    PlayerPrefs.Save();
    SceneManager.LoadScene("MainAppUI");
}

    // --- GENERATOR IKON PROSEDURAL ---

    Sprite BuatSpriteLingkaran(int res, bool isOutline, int thickness)
    {
        Texture2D tex = new Texture2D(res, res, TextureFormat.RGBA32, false);
        float c = res / 2f;
        float r = res / 2f - 2f;
        for (int y = 0; y < res; y++)
            for (int x = 0; x < res; x++)
            {
                float d = Vector2.Distance(new Vector2(x, y), new Vector2(c, c));
                bool draw = isOutline ? (d <= r && d >= r - thickness) : (d <= r);
                tex.SetPixel(x, y, draw ? Color.white : Color.clear);
            }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, res, res), new Vector2(0.5f, 0.5f));
    }

    Sprite BuatIkonSilang(int res)
    {
        Texture2D tex = new Texture2D(res, res, TextureFormat.RGBA32, false);
        float t = res * 0.11f;
        for (int y = 0; y < res; y++)
            for (int x = 0; x < res; x++)
            {
                float nx = (float)x / res;
                float ny = (float)y / res;
                bool pad = nx > 0.12f && nx < 0.88f && ny > 0.12f && ny < 0.88f;
                bool d1 = Mathf.Abs(x - y) < t;
                bool d2 = Mathf.Abs(x - (res - y)) < t;
                tex.SetPixel(x, y, (pad && (d1 || d2)) ? Color.white : Color.clear);
            }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, res, res), new Vector2(0.5f, 0.5f));
    }

    Sprite BuatIkonRumah(int res)
    {
        Texture2D tex = new Texture2D(res, res, TextureFormat.RGBA32, false);
        for (int y = 0; y < res; y++)
            for (int x = 0; x < res; x++)
            {
                float nx = (float)x / res;
                float ny = (float)y / res;
                bool roof = ny >= 0.48f && ny <= 0.88f && Mathf.Abs(nx - 0.5f) <= (0.90f - ny) * 1.05f;
                bool body = nx >= 0.22f && nx <= 0.78f && ny >= 0.12f && ny <= 0.52f;
                bool door = nx >= 0.41f && nx <= 0.59f && ny >= 0.12f && ny <= 0.36f;
                bool draw = (roof || body) && !door;
                tex.SetPixel(x, y, draw ? Color.white : Color.clear);
            }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, res, res), new Vector2(0.5f, 0.5f));
    }

    Sprite BuatIkonPasport(int res)
    {
        Texture2D tex = new Texture2D(res, res, TextureFormat.RGBA32, false);
        for (int y = 0; y < res; y++)
            for (int x = 0; x < res; x++)
            {
                float nx = (float)x / res;
                float ny = (float)y / res;
                bool cover = nx >= 0.20f && nx <= 0.74f && ny >= 0.14f && ny <= 0.86f;
                bool pageBack = nx >= 0.74f && nx <= 0.84f && ny >= 0.20f && ny <= 0.80f;
                bool stripe = nx >= 0.28f && nx <= 0.66f && ny >= 0.60f && ny <= 0.68f;
                bool draw = (cover || pageBack) && !stripe;
                tex.SetPixel(x, y, draw ? Color.white : Color.clear);
            }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, res, res), new Vector2(0.5f, 0.5f));
    }

    Sprite BuatIkonScan(int res)
    {
        Texture2D tex = new Texture2D(res, res, TextureFormat.RGBA32, false);
        for (int y = 0; y < res; y++)
            for (int x = 0; x < res; x++)
            {
                float nx = (float)x / res;
                float ny = (float)y / res;
                float t = 0.08f;
                bool tl = (nx >= 0.12f && nx <= 0.34f && ny >= 0.88f - t && ny <= 0.88f) || (nx >= 0.12f && nx <= 0.12f + t && ny >= 0.66f && ny <= 0.88f);
                bool tr = (nx >= 0.66f && nx <= 0.88f && ny >= 0.88f - t && ny <= 0.88f) || (nx >= 0.88f - t && nx <= 0.88f && ny >= 0.66f && ny <= 0.88f);
                bool bl = (nx >= 0.12f && nx <= 0.34f && ny >= 0.12f && ny <= 0.12f + t) || (nx >= 0.12f && nx <= 0.12f + t && ny >= 0.12f && ny <= 0.34f);
                bool br = (nx >= 0.66f && nx <= 0.88f && ny >= 0.12f && ny <= 0.12f + t) || (nx >= 0.88f - t && nx <= 0.88f && ny >= 0.12f && ny <= 0.34f);
                bool mid = nx >= 0.18f && nx <= 0.82f && ny >= 0.46f && ny <= 0.54f;
                bool inner = (nx >= 0.28f && nx <= 0.72f && ny >= 0.32f && ny <= 0.68f) && !(nx >= 0.35f && nx <= 0.65f && ny >= 0.39f && ny <= 0.61f);
                tex.SetPixel(x, y, (tl || tr || bl || br || mid || inner) ? Color.white : Color.clear);
            }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, res, res), new Vector2(0.5f, 0.5f));
    }
}