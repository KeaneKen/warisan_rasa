using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Vuforia;

public class ARScanStatusUI : MonoBehaviour
{
    [Header("Pengaturan Panel Krem (Sesuai Figma)")]
    public float tinggiPanel = 450f;          // Tinggi area krem di atas garis pemisah
    public float posisiYDiAtasNav = 335f;     // Jarak dari bawah layar ke garis pemisah (tepi atas Bottom_NavBar)
    public float lebarMarginSamping = 0f;     // 0 = lebar penuh sejajar Bottom_NavBar
    public float radiusSudutAtas = 88f;
    public float jedaTerdeteksi = 1.2f;

    [Header("Warna (Sesuai Figma #FFF8EE)")]
    public Color warnaPanel = new Color(1f, 0.973f, 0.933f, 1f);
    public Color warnaGarisPemisah = new Color(0.91f, 0.84f, 0.78f, 1f);
    public Color warnaJudul = new Color(0.28f, 0.16f, 0.09f, 1f);
    public Color warnaDeskripsi = new Color(0.45f, 0.35f, 0.28f, 1f);
    public Color warnaKuningFrame = new Color(0.95f, 0.74f, 0.26f, 1f);
    public Color warnaTombolKanan = new Color(0.84f, 0.45f, 0.27f, 1f);
    public Color warnaIkonGelap = new Color(0.18f, 0.10f, 0.06f, 1f);

    [Header("Pengaturan Audio")]
    public bool muteSaatAwal = false;

    private TextMeshProUGUI txtJudul;
    private TextMeshProUGUI txtDeskripsi;
    private Coroutine prosesScan;
    private bool isMuted;
    private ObserverBehaviour targetAktif;
    private RectTransform bingkai;
    private Vector2 posisiBingkai, ukuranBingkai;
    private UnityEngine.UI.Image[] sikuBingkai;
    private const float PanjangSiku = 185f;
    private const float TebalSiku = 20f;
    private UnityEngine.UI.Image imgIkonSuara;
    private Sprite spriteSuaraOn;
    private Sprite spriteSuaraOff;

    private void Start()
    {
        isMuted = muteSaatAwal;
        AudioListener.volume = isMuted ? 0f : 1f;
        BangunSemuaUI();
        HubungkanSemuaImageTarget();
        TampilkanMencari();
    }

    private void BangunSemuaUI()
    {
        // Canvas terpisah dengan sortingOrder = 50 (di belakang Bottom_NavBar & Cara Scan)
        GameObject canvasObj = new GameObject("Canvas_StatusAR");
        Canvas hudCanvas = canvasObj.AddComponent<Canvas>();
        hudCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
        hudCanvas.sortingOrder = 50;

        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080, 1920);
        scaler.matchWidthOrHeight = 0f;
        canvasObj.AddComponent<GraphicRaycaster>();

        // 1. Frame 4 Siku Kuning di Tengah Layar
        BangunFrameKuning(canvasObj.transform);

        // 2. Tiga Tombol Bulat di Kanan
        BangunTigaTombolKanan(canvasObj.transform);

        // 3. Panel Krem Bawah (#FFF8EE) dengan sudut atas melengkung
        GameObject panel = new GameObject("Panel_StatusAR");
        panel.transform.SetParent(canvasObj.transform, false);

        RectTransform panelRect = panel.AddComponent<RectTransform>();
        panelRect.anchorMin = new Vector2(0, 0);
        panelRect.anchorMax = new Vector2(1, 0);
        panelRect.pivot = new Vector2(0.5f, 0);
        panelRect.offsetMin = new Vector2(lebarMarginSamping, posisiYDiAtasNav);
        panelRect.offsetMax = new Vector2(-lebarMarginSamping, posisiYDiAtasNav + tinggiPanel);

        UnityEngine.UI.Image panelImg = panel.AddComponent<UnityEngine.UI.Image>();
        panelImg.sprite = BuatSpriteSudutAtasMelengkung(256, 128, Mathf.RoundToInt(radiusSudutAtas));
        panelImg.type = UnityEngine.UI.Image.Type.Sliced;
        panelImg.color = warnaPanel;

        // Tinggi panel mengikuti isi teks, memanjang ke atas.
        VerticalLayoutGroup susunan = panel.AddComponent<VerticalLayoutGroup>();
        susunan.padding = new RectOffset(68, 68, 50, 150);   // kiri, kanan, atas, bawah
        susunan.spacing = 16f;
        susunan.childControlWidth = true;
        susunan.childControlHeight = true;
        susunan.childForceExpandHeight = false;
        panel.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        // Garis pemisah tipis tepat di batas bawah panel (di tepi atas Bottom_NavBar)
        GameObject garis = new GameObject("Garis_Pemisah");
        garis.transform.SetParent(panel.transform, false);
        RectTransform gRect = garis.AddComponent<RectTransform>();
        garis.AddComponent<LayoutElement>().ignoreLayout = true;   // jangan diatur VerticalLayoutGroup, nanti tingginya jadi 0
        gRect.anchorMin = new Vector2(0, 0);
        gRect.anchorMax = new Vector2(1, 0);
        gRect.pivot = new Vector2(0.5f, 0);
        gRect.anchoredPosition = Vector2.zero;
        gRect.sizeDelta = new Vector2(0, 3);
        UnityEngine.UI.Image gImg = garis.AddComponent<UnityEngine.UI.Image>();
        gImg.color = warnaGarisPemisah;

        // Teks Judul
        txtJudul = BuatTeks(
            panel.transform, "Txt_Judul", 40, FontStyles.Bold, warnaJudul,
            new Vector2(68, 180),
            new Vector2(-68, 320)
        );
        txtJudul.alignment = TextAlignmentOptions.BottomLeft;

        // Teks Deskripsi
        txtDeskripsi = BuatTeks(
            panel.transform, "Txt_Deskripsi", 27, FontStyles.Normal, warnaDeskripsi,
            new Vector2(68, 20),
            new Vector2(-68, 165)
        );
        txtDeskripsi.alignment = TextAlignmentOptions.TopLeft;
    }

    private void LateUpdate()
    {
        if (bingkai == null) return;

        Vector2 posisi = posisiBingkai;
        Vector2 ukuran = ukuranBingkai;
        Color warna = warnaKuningFrame;

        ImageTargetBehaviour kartu = targetAktif as ImageTargetBehaviour;
        if (kartu != null && kartu.TargetStatus.Status == Status.TRACKED && VuforiaBehaviour.Instance != null)
        {
            Camera kamera = VuforiaBehaviour.Instance.GetComponent<Camera>();
            RectTransform canvas = (RectTransform)bingkai.parent;
            Vector2 setengah = kartu.GetSize() * 0.5f;
            Vector2 min = Vector2.positiveInfinity;
            Vector2 max = Vector2.negativeInfinity;

            // Proyeksikan keempat sudut kartu ke layar.
            for (int i = 0; i < 4; i++)
            {
                float x = (i % 2 == 0) ? -setengah.x : setengah.x;
                float z = (i < 2) ? -setengah.y : setengah.y;
                Vector3 sudut = kartu.transform.position + kartu.transform.right * x + kartu.transform.forward * z;

                RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    canvas, kamera.WorldToScreenPoint(sudut), null, out Vector2 titik);
                min = Vector2.Min(min, titik);
                max = Vector2.Max(max, titik);
            }

            posisi = (min + max) * 0.5f;
            ukuran = max - min + Vector2.one * 40f;   // jarak dari tepi gambar
            warna = new Color32(214, 115, 72, 255); 
        }

        float halus = 12f * Time.deltaTime;
        bingkai.anchoredPosition = Vector2.Lerp(bingkai.anchoredPosition, posisi, halus);
        bingkai.sizeDelta = Vector2.Lerp(bingkai.sizeDelta, ukuran, halus);

        // Siku ikut memendek saat bingkai kecil (kartu jauh), supaya tidak saling menimpa.
        float panjangH = Mathf.Min(PanjangSiku, bingkai.sizeDelta.x * 0.35f);
        float panjangV = Mathf.Min(PanjangSiku, bingkai.sizeDelta.y * 0.35f);
        foreach (UnityEngine.UI.Image siku in sikuBingkai)
        {
            siku.color = warna;
            siku.rectTransform.sizeDelta = siku.name == "Siku_H"
                ? new Vector2(panjangH, TebalSiku)
                : new Vector2(TebalSiku, panjangV);
        }
    }

    private void BangunFrameKuning(Transform parent)
    {
        float ukuranKotak = 680f;
        float panjangGaris = PanjangSiku;
        float tebal = TebalSiku;
        float offsetY = 170f;

        GameObject frame = new GameObject("Frame_Scan_Kuning");
        frame.transform.SetParent(parent, false);
        RectTransform fRect = frame.AddComponent<RectTransform>();
        fRect.anchorMin = new Vector2(0.5f, 0.5f);
        fRect.anchorMax = new Vector2(0.5f, 0.5f);
        fRect.pivot = new Vector2(0.5f, 0.5f);
        fRect.anchoredPosition = new Vector2(0, offsetY);
        fRect.sizeDelta = new Vector2(ukuranKotak, ukuranKotak + 120f);

        bingkai = fRect;
        posisiBingkai = fRect.anchoredPosition;
        ukuranBingkai = fRect.sizeDelta;

        Sprite spritePill = BuatSpriteKapsul(64);

        BuatSiku(frame.transform, new Vector2(0, 1), new Vector2(0, 1), new Vector2(panjangGaris, tebal), new Vector2(tebal, panjangGaris), spritePill);
        BuatSiku(frame.transform, new Vector2(1, 1), new Vector2(1, 1), new Vector2(-panjangGaris, tebal), new Vector2(-tebal, panjangGaris), spritePill);
        BuatSiku(frame.transform, new Vector2(0, 0), new Vector2(0, 0), new Vector2(panjangGaris, -tebal), new Vector2(tebal, -panjangGaris), spritePill);
        BuatSiku(frame.transform, new Vector2(1, 0), new Vector2(1, 0), new Vector2(-panjangGaris, -tebal), new Vector2(-tebal, -panjangGaris), spritePill);

        sikuBingkai = frame.GetComponentsInChildren<UnityEngine.UI.Image>();
    }

    private void BuatSiku(Transform parent, Vector2 anchor, Vector2 pivot, Vector2 sizeH, Vector2 sizeV, Sprite sprite)
    {
        GameObject h = new GameObject("Siku_H");
        h.transform.SetParent(parent, false);
        RectTransform hRect = h.AddComponent<RectTransform>();
        hRect.anchorMin = anchor;
        hRect.anchorMax = anchor;
        hRect.pivot = pivot;
        hRect.anchoredPosition = Vector2.zero;
        hRect.sizeDelta = new Vector2(Mathf.Abs(sizeH.x), Mathf.Abs(sizeH.y));
        UnityEngine.UI.Image hImg = h.AddComponent<UnityEngine.UI.Image>();
        hImg.sprite = sprite;
        hImg.type = UnityEngine.UI.Image.Type.Sliced;
        hImg.color = warnaKuningFrame;

        GameObject v = new GameObject("Siku_V");
        v.transform.SetParent(parent, false);
        RectTransform vRect = v.AddComponent<RectTransform>();
        vRect.anchorMin = anchor;
        vRect.anchorMax = anchor;
        vRect.pivot = pivot;
        vRect.anchoredPosition = Vector2.zero;
        vRect.sizeDelta = new Vector2(Mathf.Abs(sizeV.x), Mathf.Abs(sizeV.y));
        UnityEngine.UI.Image vImg = v.AddComponent<UnityEngine.UI.Image>();
        vImg.sprite = sprite;
        vImg.type = UnityEngine.UI.Image.Type.Sliced;
        vImg.color = warnaKuningFrame;
    }

    private void BangunTigaTombolKanan(Transform parent)
    {
        Sprite spriteLingkaran = BuatSpriteLingkaranOutline(128, 4);
        spriteSuaraOn = BuatIkonSpeaker(96, false);
        spriteSuaraOff = BuatIkonSpeaker(96, true);
        Sprite spriteRefresh = BuatIkonRefresh(96);

        float posX = -78f;
        float ukuran = 92f;

        // 1. Tombol Suara (Speaker)
        Button btnSuara = BuatTombolBulat(parent, "Btn_Suara", spriteLingkaran, new Vector2(posX, 340f), ukuran, out RectTransform rtSuara);
        GameObject ikonSuaraObj = new GameObject("Ikon_Suara");
        ikonSuaraObj.transform.SetParent(rtSuara, false);
        RectTransform isRect = ikonSuaraObj.AddComponent<RectTransform>();
        isRect.anchorMin = new Vector2(0.5f, 0.5f);
        isRect.anchorMax = new Vector2(0.5f, 0.5f);
        isRect.sizeDelta = new Vector2(54, 54);
        imgIkonSuara = ikonSuaraObj.AddComponent<UnityEngine.UI.Image>();
        imgIkonSuara.sprite = isMuted ? spriteSuaraOff : spriteSuaraOn;
        imgIkonSuara.color = warnaIkonGelap;
        btnSuara.onClick.AddListener(ToggleSuara);

        // 2. Tombol Bantuan (?)
        Button btnBantuan = BuatTombolBulat(parent, "Btn_Bantuan", spriteLingkaran, new Vector2(posX, 195f), ukuran, out RectTransform rtBantuan);
        GameObject txtObj = new GameObject("Ikon_Tanya");
        txtObj.transform.SetParent(rtBantuan, false);
        RectTransform tRect = txtObj.AddComponent<RectTransform>();
        tRect.anchorMin = Vector2.zero;
        tRect.anchorMax = Vector2.one;
        tRect.offsetMin = Vector2.zero;
        tRect.offsetMax = Vector2.zero;
        TextMeshProUGUI txtTanya = txtObj.AddComponent<TextMeshProUGUI>();
        txtTanya.text = "?";
        txtTanya.fontSize = 48;
        txtTanya.fontStyle = FontStyles.Bold;
        txtTanya.color = warnaIkonGelap;
        txtTanya.alignment = TextAlignmentOptions.Center;
        btnBantuan.onClick.AddListener(() =>
        {
            CaraScanUIBuilder caraScan = FindAnyObjectByType<CaraScanUIBuilder>();
            if (caraScan != null) caraScan.BukaAtauTutupCaraScan();
        });

        // 3. Tombol Refresh
        Button btnUlang = BuatTombolBulat(parent, "Btn_Ulang", spriteLingkaran, new Vector2(posX, 50f), ukuran, out RectTransform rtUlang);
        GameObject ikonRefObj = new GameObject("Ikon_Refresh");
        ikonRefObj.transform.SetParent(rtUlang, false);
        RectTransform irRect = ikonRefObj.AddComponent<RectTransform>();
        irRect.anchorMin = new Vector2(0.5f, 0.5f);
        irRect.anchorMax = new Vector2(0.5f, 0.5f);
        irRect.sizeDelta = new Vector2(54, 54);
        UnityEngine.UI.Image imgRef = ikonRefObj.AddComponent<UnityEngine.UI.Image>();
        imgRef.sprite = spriteRefresh;
        imgRef.color = warnaIkonGelap;
        btnUlang.onClick.AddListener(UlangiScan);
    }

    private Button BuatTombolBulat(Transform parent, string nama, Sprite sprite, Vector2 pos, float ukuran, out RectTransform rect)
    {
        GameObject obj = new GameObject(nama);
        obj.transform.SetParent(parent, false);
        rect = obj.AddComponent<RectTransform>();
        rect.anchorMin = new Vector2(1, 0.5f);
        rect.anchorMax = new Vector2(1, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = pos;
        rect.sizeDelta = new Vector2(ukuran, ukuran);

        UnityEngine.UI.Image img = obj.AddComponent<UnityEngine.UI.Image>();
        img.sprite = sprite;
        img.color = Color.white;

        return obj.AddComponent<Button>();
    }

    private void ToggleSuara()
    {
        isMuted = !isMuted;
        // atur volume 
        AudioListener.volume = isMuted ? 0f : 1f;
        if (imgIkonSuara != null) imgIkonSuara.sprite = isMuted ? spriteSuaraOff : spriteSuaraOn;
    }

    private TextMeshProUGUI BuatTeks(Transform parent, string nama, float ukuran, FontStyles style, Color warna, Vector2 offsetMin, Vector2 offsetMax)
    {
        GameObject obj = new GameObject(nama);
        obj.transform.SetParent(parent, false);
        RectTransform rect = obj.AddComponent<RectTransform>();
        rect.anchorMin = new Vector2(0, 0);
        rect.anchorMax = new Vector2(1, 0);
        rect.offsetMin = offsetMin;
        rect.offsetMax = offsetMax;

        TextMeshProUGUI tmp = obj.AddComponent<TextMeshProUGUI>();
        tmp.fontSize = ukuran;
        tmp.fontStyle = style;
        tmp.color = warna;
        tmp.alignment = TextAlignmentOptions.Left;
        tmp.textWrappingMode = TextWrappingModes.Normal;
        return tmp;
    }

    private void HubungkanSemuaImageTarget()
    {
        ObserverBehaviour[] targets = FindObjectsByType<ObserverBehaviour>(FindObjectsInactive.Include);
        foreach (var target in targets)
        {
            target.OnTargetStatusChanged += OnTargetStatusChanged;
        }
    }

    private void OnDestroy()
    {
        AudioListener.volume = 1f;   // mute hanya berlaku di halaman Scan
        ObserverBehaviour[] targets = FindObjectsByType<ObserverBehaviour>(FindObjectsInactive.Include);
        foreach (var target in targets)
        {
            target.OnTargetStatusChanged -= OnTargetStatusChanged;
        }
    }

    private void OnTargetStatusChanged(ObserverBehaviour behaviour, TargetStatus status)
    {
        if (!(behaviour is ImageTargetBehaviour)) return; //hnya tngani image target/kartu

        bool terdeteksi = status.Status == Status.TRACKED || status.Status == Status.EXTENDED_TRACKED;
        if (terdeteksi)
        {
            // Abaikan perubahan tracked <-> extended tracked pada kartu yang sama.
            if (behaviour == targetAktif) return;
            targetAktif = behaviour;
            OnKartuTerdeteksi(behaviour.TargetName);
        }
        else if (behaviour == targetAktif)
        {
            TampilkanMencari();
        }
    }

    public void UlangiScan()
    {
        if (targetAktif == null)
        {
            TampilkanMencari();
            return;
        }

        // Putar ulang animasi dan narasi kartu yang sedang terdeteksi.
        FoodPlayer player = targetAktif.GetComponentInChildren<FoodPlayer>();
        if (player != null)
        {
            player.Replay();
            player.Play();
        }
        OnKartuTerdeteksi(targetAktif.TargetName);
    }

    public void TampilkanMencari()
    {
        targetAktif = null;
        if (prosesScan != null) StopCoroutine(prosesScan);
        SetTeks("ARAHKAN KAMERA KE KARTU!", "Mencari kartu Warisan Rasa...");
    }

    public void OnKartuTerdeteksi(string targetName)
    {
        if (prosesScan != null) StopCoroutine(prosesScan);
        prosesScan = StartCoroutine(ProsesDeteksi(targetName));
    }

    private IEnumerator ProsesDeteksi(string targetName)
    {
        SetTeks("KARTU TERDETEKSI", "Harap tahan hingga sistem selesai scanning");
        yield return new WaitForSeconds(jedaTerdeteksi);

        string nama = targetName.ToLower().Replace(" ", "_");
        string judul = "HIDANGAN DITEMUKAN";
        string deskripsi = "Kuliner khas Warisan Rasa Makassar";

        if (nama.Contains("pisang_ijo") || nama.Contains("pisangijo"))
        {
            judul = "ES PISANG IJO";
            deskripsi = "Es Pisang ijo adalah hidangan penutup khas Makassar berupa pisang kukus berbalut adonan tepung hijau yang disajikan dingin dengan bubur sumsum, sirup merah, dan susu kental manis.";
        }
        else if (nama.Contains("jalangkote"))
        {
            judul = "JALANGKOTE";
            deskripsi = "Camilan goreng khas Makassar. Sekilas mirip pastel tetapi memiliki kulit lebih tipis, renyah, dan disajikan hangat bersama sambal cair pedas-asam-manis berbahan cabai dan cuka.";
        }
        else if (nama.Contains("konro"))
        {
            judul = "KONRO";
            deskripsi = "Dikenal juga dengan pallu konro adalah sup iga sapi khas Makassar, Sulawesi Selatan, berkuah cokelat kehitaman yang gurih dan kaya rempah. Warna gelap kuahnya berasal dari kluwek (pucung).";
        }
        else if (nama.Contains("coto"))
        {
            judul = "COTO MAKASSAR";
            deskripsi = "Sup daging dan jeroan sapi tradisional khas Makassar, Sulawesi Selatan, yang berkuah rempah kental.";
        }
        else if (nama.Contains("pisang_epe") || nama.Contains("pisangepe"))
        {
            judul = "PISANG EPE";
            deskripsi = "Jajanan khas Makassar, Sulawesi Selatan, berupa pisang kepok atau pisang raja yang dipanggang, dipipihkan (epe berarti dipipihkan dalam bahasa Makassar).";
        }

        SetTeks(judul, deskripsi);
    }

    private void SetTeks(string judul, string deskripsi)
    {
        if (txtJudul != null) txtJudul.text = judul;
        if (txtDeskripsi != null) txtDeskripsi.text = deskripsi;
    }

    // === GENERATOR SPRITE & IKON OTOMATIS ===
    private Sprite BuatSpriteSudutAtasMelengkung(int w, int h, int r)
    {
        Texture2D tex = new Texture2D(w, h, TextureFormat.ARGB32, false);
        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                bool inside = true;
                if (y > h - r)
                {
                    if (x < r)
                        inside = Vector2.Distance(new Vector2(x, y), new Vector2(r, h - r)) <= r;
                    else if (x > w - r)
                        inside = Vector2.Distance(new Vector2(x, y), new Vector2(w - r, h - r)) <= r;
                }
                tex.SetPixel(x, y, inside ? Color.white : Color.clear);
            }
        }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, new Vector4(r, 0, r, r));
    }

    private Sprite BuatSpriteKapsul(int size)
    {
        Texture2D tex = new Texture2D(size, size, TextureFormat.ARGB32, false);
        float r = size * 0.5f;
        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
                tex.SetPixel(x, y, Vector2.Distance(new Vector2(x, y), new Vector2(r, r)) <= r - 1f ? Color.white : Color.clear);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, new Vector4(r, r, r, r));
    }

    private Sprite BuatSpriteLingkaranOutline(int size, float borderWidth)
    {
        Texture2D tex = new Texture2D(size, size, TextureFormat.ARGB32, false);
        float c = size * 0.5f;
        float rOuter = c - 1f;
        float rInner = rOuter - borderWidth;
        Color outlineColor = new Color(1f, 0.96f, 0.92f, 0.9f);

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float d = Vector2.Distance(new Vector2(x, y), new Vector2(c, c));
                if (d <= rInner) tex.SetPixel(x, y, warnaTombolKanan);
                else if (d <= rOuter) tex.SetPixel(x, y, outlineColor);
                else tex.SetPixel(x, y, Color.clear);
            }
        }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));
    }

    private Sprite BuatIkonSpeaker(int s, bool muted)
    {
        Texture2D tex = new Texture2D(s, s, TextureFormat.ARGB32, false);
        for (int y = 0; y < s; y++)
            for (int x = 0; x < s; x++)
                tex.SetPixel(x, y, Color.clear);

        for (int y = 34; y <= 62; y++)
            for (int x = 18; x <= 32; x++)
                tex.SetPixel(x, y, Color.white);

        for (int x = 32; x <= 50; x++)
        {
            float t = (x - 32f) / 18f;
            int minY = Mathf.RoundToInt(Mathf.Lerp(34, 18, t));
            int maxY = Mathf.RoundToInt(Mathf.Lerp(62, 78, t));
            for (int y = minY; y <= maxY; y++)
                tex.SetPixel(x, y, Color.white);
        }

        if (!muted)
        {
            float cx = 50f, cy = 48f;
            for (int y = 0; y < s; y++)
            {
                for (int x = 54; x < s; x++)
                {
                    float d = Vector2.Distance(new Vector2(x, y), new Vector2(cx, cy));
                    float ang = Mathf.Abs(Mathf.Atan2(y - cy, x - cx) * Mathf.Rad2Deg);
                    if (ang < 48f && ((d > 10f && d < 16f) || (d > 22f && d < 28f)))
                        tex.SetPixel(x, y, Color.white);
                }
            }
        }
        else
        {
            for (int i = -14; i <= 14; i++)
            {
                for (int t = -2; t <= 2; t++)
                {
                    tex.SetPixel(Mathf.Clamp(68 + i, 0, s - 1), Mathf.Clamp(48 + i + t, 0, s - 1), Color.white);
                    tex.SetPixel(Mathf.Clamp(68 + i, 0, s - 1), Mathf.Clamp(48 - i + t, 0, s - 1), Color.white);
                }
            }
        }

        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, s, s), new Vector2(0.5f, 0.5f));
    }

    private Sprite BuatIkonRefresh(int s)
    {
        Texture2D tex = new Texture2D(s, s, TextureFormat.ARGB32, false);
        for (int y = 0; y < s; y++)
            for (int x = 0; x < s; x++)
                tex.SetPixel(x, y, Color.clear);

        float cx = s * 0.5f, cy = s * 0.5f;
        for (int y = 0; y < s; y++)
        {
            for (int x = 0; x < s; x++)
            {
                float d = Vector2.Distance(new Vector2(x, y), new Vector2(cx, cy));
                float ang = Mathf.Atan2(y - cy, x - cx) * Mathf.Rad2Deg;
                if (d >= 21f && d <= 30f && !(ang > 15f && ang < 75f))
                    tex.SetPixel(x, y, Color.white);
            }
        }

        for (int y = 58; y <= 84; y++)
        {
            int half = Mathf.RoundToInt((84 - y) * 0.6f);
            for (int x = 52 - half; x <= 52 + half; x++)
                if (x >= 0 && x < s && y >= 0 && y < s)
                    tex.SetPixel(x, y, Color.white);
        }

        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, s, s), new Vector2(0.5f, 0.5f));
    }
}