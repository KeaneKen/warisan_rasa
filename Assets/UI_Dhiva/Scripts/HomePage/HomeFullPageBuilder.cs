#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.Events;
using UnityEngine;
using UnityEngine.UI;

public class HomeFullPageBuilder : EditorWindow
{
    [MenuItem("Warisan Rasa/3. Bangun Halaman Beranda Lengkap (Pakai Semua Aset)")]
    public static void ExactMatchHome()
    {
        GameObject canvasObj = GameObject.Find("Canvas_WarisanRasa");
        if (canvasObj == null)
        {
            Debug.LogError("Canvas_WarisanRasa tidak ditemukan di scene!");
            return;
        }

        CanvasScaler scaler = canvasObj.GetComponent<CanvasScaler>();
        if (scaler != null)
        {
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080f, 1920f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0f;
        }

        WarisanRasaUIController controller = canvasObj.GetComponent<WarisanRasaUIController>();

        Transform oldHome = canvasObj.transform.Find("Panel_Home");
        if (oldHome != null) DestroyImmediate(oldHome.gameObject);

        Sprite spBatik       = CariSprite("batik",          "Assets/UI_Dhiva/Sprites/Background");
        Sprite spLogoTitle   = CariSprite("Warisan Rasa",   "Assets/UI_Dhiva/Sprites/Font");
        Sprite spPasportText = CariSprite("Pasport Kuliner","Assets/UI_Dhiva/Sprites/Font");
        Sprite spIkonScan    = CariSprite("scan",           "Assets/UI_Dhiva/Sprites/Ikon");
        Sprite spPisangEpe   = CariSprite("pisang epe",     "Assets/UI_Dhiva/Sprites/Makanan");
        Sprite spPisangIjo   = CariSprite("pisang ijo",     "Assets/UI_Dhiva/Sprites/Makanan");
        Sprite spCoto        = CariSprite("coto",           "Assets/UI_Dhiva/Sprites/Makanan");
        Sprite spKonro       = CariSprite("konro",          "Assets/UI_Dhiva/Sprites/Makanan");

        Color colCokelatHeader  = new Color(0.24f, 0.16f, 0.11f, 1f);
        Color colKartuProgres   = new Color(0.42f, 0.31f, 0.23f, 0.62f);
        Color colBorderProgres  = new Color(0.90f, 0.82f, 0.73f, 0.92f);
        Color colTrackEmas      = new Color(0.65f, 0.49f, 0.24f, 1f);
        Color colFillEmas       = new Color(0.96f, 0.75f, 0.34f, 1f);
        Color colKremBody       = new Color(0.98f, 0.96f, 0.92f, 1f);
        Color colOranyeHero     = new Color(0.84f, 0.43f, 0.24f, 1f);
        Color colShadowOranye   = new Color(0.36f, 0.19f, 0.11f, 0.85f);
        Color colPutihKartu     = new Color(1.00f, 0.99f, 0.98f, 1f);
        Color colInnerKartu     = new Color(0.97f, 0.93f, 0.87f, 1f);
        Color colBorderKartu    = new Color(0.82f, 0.62f, 0.50f, 0.90f);
        Color colTeksCokelat    = new Color(0.22f, 0.14f, 0.10f, 1f);
        Color colTeksDesk       = new Color(0.30f, 0.26f, 0.23f, 1f);
        Color colTeksSubHeader  = new Color(0.92f, 0.88f, 0.84f, 1f);

        Sprite spCard32     = BuatRoundedSprite(128, 128, 32);
        Sprite spInner24    = BuatRoundedSprite(128, 128, 24);
        Sprite spPill       = BuatRoundedSprite(64, 64, 30);
        Sprite spSheetTop68 = BuatTopRoundedSprite(256, 256, 68);

        // 1. PANEL HOME & HEADER BATIK
        GameObject pHome = new GameObject("Panel_Home");
        pHome.transform.SetParent(canvasObj.transform, false);
        RectTransform rtHome = pHome.AddComponent<RectTransform>();
        rtHome.anchorMin = Vector2.zero;
        rtHome.anchorMax = Vector2.one;
        rtHome.offsetMin = Vector2.zero;
        rtHome.offsetMax = Vector2.zero;
        pHome.AddComponent<Image>().color = colCokelatHeader;

        if (spBatik != null)
        {
            GameObject batikObj = new GameObject("Header_Batik_Pattern");
            batikObj.transform.SetParent(pHome.transform, false);
            RectTransform rtBatik = batikObj.AddComponent<RectTransform>();
            rtBatik.anchorMin = new Vector2(0f, 0.58f);
            rtBatik.anchorMax = new Vector2(1f, 1.00f);
            rtBatik.offsetMin = Vector2.zero;
            rtBatik.offsetMax = Vector2.zero;
            Image imgBatik = batikObj.AddComponent<Image>();
            imgBatik.sprite = spBatik;
            imgBatik.color = new Color(1f, 1f, 1f, 0.28f);
        }

        // 2. LOGO "WARISAN RASA" & SUBTITLE (Anchor Top)
        if (spLogoTitle != null)
            BuatGambarTop(pHome.transform, "Logo_WarisanRasa", spLogoTitle, new Vector2(0f, -225f), new Vector2(640f, 80f), true);
        else
            BuatTeksTop(pHome.transform, "Title_WarisanRasa", "WARISAN RASA", 64, FontStyle.Bold, Color.white, new Vector2(0f, -225f), new Vector2(900f, 80f));

        BuatTeksTop(pHome.transform, "Subtitle_Header", "Jelajahi cita rasa warisan kuliner Makassar", 33, FontStyle.Normal, colTeksSubHeader, new Vector2(0f, -293f), new Vector2(920f, 44f));

        // 3. KARTU PROGRES "Pasport Kuliner Kamu" (Anchor Top)
        GameObject cardProgres = BuatKotakRoundedTop(pHome.transform, "Card_ProgresPaspor", colKartuProgres, spCard32, new Vector2(0f, -462f), new Vector2(940f, 212f));
        Outline outProgres = cardProgres.AddComponent<Outline>();
        outProgres.effectColor = colBorderProgres;
        outProgres.effectDistance = new Vector2(2.5f, -2.5f);

        BuatTeks(cardProgres.transform, "Label_Progres", "Pasport Kuliner Kamu", 34, FontStyle.Bold, Color.white, new Vector2(-180f, 52f), new Vector2(500f, 48f), TextAnchor.MiddleLeft);

        GameObject trackBar = BuatKotakRounded(cardProgres.transform, "Progress_Track", colTrackEmas, spPill, new Vector2(0f, -4f), new Vector2(860f, 34f));
        GameObject fillBar  = BuatKotakRounded(trackBar.transform, "Progress_Fill", colFillEmas, spPill, Vector2.zero, new Vector2(860f, 34f));
        RectTransform rtFill = fillBar.GetComponent<RectTransform>();
        rtFill.anchorMin = new Vector2(0f, 0f);
        rtFill.anchorMax = new Vector2(0.52f, 1f);
        rtFill.offsetMin = Vector2.zero;
        rtFill.offsetMax = Vector2.zero;

        BuatTeks(cardProgres.transform, "Label_Count", "3 dari 5", 30, FontStyle.Bold, colTeksSubHeader, new Vector2(330f, -60f), new Vector2(200f, 46f), TextAnchor.MiddleRight);

        // 4. LEMBAR KREM MELENGKUNG
        GameObject bodySheet = BuatKotakRounded(pHome.transform, "Body_Krem_Sheet", colKremBody, spSheetTop68, Vector2.zero, Vector2.zero);
        RectTransform rtSheet = bodySheet.GetComponent<RectTransform>();
        rtSheet.anchorMin = new Vector2(0f, 0f);
        rtSheet.anchorMax = new Vector2(1f, 1f);
        rtSheet.offsetMin = new Vector2(0f, 0f);
        rtSheet.offsetMax = new Vector2(0f, -636f);

        // Tombol Oranye "Scan Kartu Sekarang"
        BuatKotakRoundedTop(bodySheet.transform, "Btn_Scan_Shadow", colShadowOranye, spCard32, new Vector2(0f, -127.5f), new Vector2(940f, 160f));
        Button btnScanHero = BuatTombolRoundedTop(bodySheet.transform, "Btn_ScanKartuSekarang", "", colOranyeHero, Color.white, spCard32, new Vector2(0f, -124f), new Vector2(940f, 160f), 34);
        if (controller != null)
            UnityEventTools.AddPersistentListener(btnScanHero.onClick, controller.BukaKameraAR);

        if (spIkonScan != null)
            BuatGambar(btnScanHero.transform, "Asset_ScanKartuSekarang", spIkonScan, new Vector2(-38f, 0f), new Vector2(745f, 104f), true);

        // Section Header "PASPORT KULINER"
        if (spPasportText != null)
            BuatGambarTop(bodySheet.transform, "Section_Title_Sprite", spPasportText, new Vector2(-215f, -292f), new Vector2(510f, 48f), true);
        else
            BuatTeksTop(bodySheet.transform, "Section_Title", "PASPORT KULINER", 42, FontStyle.Bold, colTeksCokelat, new Vector2(-195f, -292f), new Vector2(550f, 60f), TextAnchor.MiddleLeft);

        Button btnLihatSemua = BuatTombolTransparanTop(bodySheet.transform, "Btn_LihatSemua", "Lihat semua", colOranyeHero, new Vector2(355f, -292f), new Vector2(230f, 60f), 30, TextAnchor.MiddleRight);
        if (controller != null)
            UnityEventTools.AddPersistentListener(btnLihatSemua.onClick, controller.BukaHalamanDaftarMakanan);

        // 5. DERETAN KARTU MAKANAN HORIZONTAL
        GameObject scrollObj = new GameObject("Scroll_PasportKuliner");
        scrollObj.transform.SetParent(bodySheet.transform, false);
        RectTransform rtScroll = scrollObj.AddComponent<RectTransform>();
        rtScroll.anchorMin = new Vector2(0.5f, 1f);
        rtScroll.anchorMax = new Vector2(0.5f, 1f);
        rtScroll.pivot = new Vector2(0.5f, 0.5f);
        rtScroll.anchoredPosition = new Vector2(0f, -616f);
        rtScroll.sizeDelta = new Vector2(1080f, 560f);

        ScrollRect sr = scrollObj.AddComponent<ScrollRect>();
        sr.horizontal = true;
        sr.vertical = false;
        sr.movementType = ScrollRect.MovementType.Elastic;

        GameObject viewport = new GameObject("Viewport");
        viewport.transform.SetParent(scrollObj.transform, false);
        RectTransform rtView = viewport.AddComponent<RectTransform>();
        rtView.anchorMin = Vector2.zero;
        rtView.anchorMax = Vector2.one;
        rtView.offsetMin = Vector2.zero;
        rtView.offsetMax = Vector2.zero;
        sr.viewport = rtView;

        GameObject content = new GameObject("Content");
        content.transform.SetParent(viewport.transform, false);
        RectTransform rtContent = content.AddComponent<RectTransform>();
        rtContent.anchorMin = new Vector2(0f, 0.5f);
        rtContent.anchorMax = new Vector2(0f, 0.5f);
        rtContent.pivot = new Vector2(0f, 0.5f);
        rtContent.anchoredPosition = Vector2.zero;
        rtContent.sizeDelta = new Vector2(2360f, 550f);
        sr.content = rtContent;

        string[] judulKartu = { "Pisang Epe", "Es Pisang Ijo", "Coto Makassar", "Sop Konro", "Jalangkote" };
        string[] deskKartu  = {
            "Pisang kepok bakar pipih dengan\nsiraman saus gula merah.",
            "Pisang balut adonan pandan\ndengan bubur sumsum manis.",
            "Soto daging sapi berkuah rempah\ndan kacang tanah sangrai.",
            "Sup iga sapi bakar berkuah\nrempah khas Makassar.",
            "Pastel renyah isi sayur & daging\ndengan sambal cair pedas."
        };
        Sprite[] fotoKartu = { spPisangEpe, spPisangIjo, spCoto, spKonro, spPisangEpe };

        for (int i = 0; i < 5; i++)
        {
            float cardX = 280f + (i * 452f);
            GameObject card = BuatKotakRounded(content.transform, "Card_Kuliner_" + (i + 1), colPutihKartu, spCard32, new Vector2(cardX, 0f), new Vector2(420f, 540f));
            Outline outlineLuar = card.AddComponent<Outline>();
            outlineLuar.effectColor = colBorderKartu;
            outlineLuar.effectDistance = new Vector2(2f, -2f);

            Button cardBtn = card.AddComponent<Button>();
            if (controller != null)
                UnityEventTools.AddIntPersistentListener(cardBtn.onClick, controller.BukaDetailMakanan, i);

            GameObject imgBox = BuatKotakRounded(card.transform, "Img_Bg_Frame", colInnerKartu, spInner24, new Vector2(0f, 86f), new Vector2(360f, 320f));
            Outline outlineDalam = imgBox.AddComponent<Outline>();
            outlineDalam.effectColor = new Color(0.85f, 0.72f, 0.62f, 0.7f);
            outlineDalam.effectDistance = new Vector2(1.5f, -1.5f);

            if (spBatik != null)
            {
                Image imgMotif = imgBox.GetComponent<Image>();
                imgMotif.sprite = spBatik;
                imgMotif.type = Image.Type.Simple;
                imgMotif.color = new Color(0.95f, 0.89f, 0.81f, 0.25f);
            }

            if (fotoKartu[i] != null)
                BuatGambar(imgBox.transform, "Foto_Makanan", fotoKartu[i], Vector2.zero, new Vector2(325f, 285f), true);

            BuatTeks(card.transform, "Nama_Makanan", judulKartu[i], 33, FontStyle.Bold, colTeksCokelat, new Vector2(0f, -118f), new Vector2(356f, 44f), TextAnchor.MiddleLeft);
            BuatTeks(card.transform, "Desk_Makanan", deskKartu[i], 21, FontStyle.Normal, colTeksDesk, new Vector2(0f, -184f), new Vector2(356f, 74f), TextAnchor.UpperLeft);
        }

        Transform navTr = canvasObj.transform.Find("Bottom_NavBar");
        if (navTr != null) navTr.SetAsLastSibling();

        if (controller != null) controller.panelHome = pHome;
        pHome.SetActive(true);
        Selection.activeGameObject = pHome;
        Debug.Log("Halaman Beranda lengkap berhasil dibangun dari struktur folder baru!");
    }

    private static Sprite CariSprite(string nama, string folderPath)
    {
        string[] guids = AssetDatabase.FindAssets(nama + " t:Sprite", new[] { folderPath });
        if (guids.Length == 0)
            guids = AssetDatabase.FindAssets(nama + " t:Sprite", new[] { "Assets/UI_Dhiva/Sprites" });

        if (guids.Length > 0)
            return AssetDatabase.LoadAssetAtPath<Sprite>(AssetDatabase.GUIDToAssetPath(guids[0]));
        return null;
    }

    private static void SetTopAnchor(RectTransform rt, Vector2 pos, Vector2 size)
    {
        rt.anchorMin = new Vector2(0.5f, 1f);
        rt.anchorMax = new Vector2(0.5f, 1f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
    }

    private static GameObject BuatKotak(Transform parent, string name, Color color, Vector2 pos, Vector2 size)
    {
        GameObject box = new GameObject(name);
        box.transform.SetParent(parent, false);
        RectTransform rt = box.AddComponent<RectTransform>();
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
        Image img = box.AddComponent<Image>();
        img.color = color;
        return box;
    }

    private static GameObject BuatKotakRounded(Transform parent, string name, Color color, Sprite roundedSprite, Vector2 pos, Vector2 size)
    {
        GameObject box = BuatKotak(parent, name, color, pos, size);
        Image img = box.GetComponent<Image>();
        img.sprite = roundedSprite;
        img.type = Image.Type.Sliced;
        return box;
    }

    private static GameObject BuatKotakRoundedTop(Transform parent, string name, Color color, Sprite roundedSprite, Vector2 pos, Vector2 size)
    {
        GameObject box = BuatKotakRounded(parent, name, color, roundedSprite, pos, size);
        SetTopAnchor(box.GetComponent<RectTransform>(), pos, size);
        return box;
    }

    private static GameObject BuatGambar(Transform parent, string name, Sprite sprite, Vector2 pos, Vector2 size, bool preserveAspect)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(parent, false);
        RectTransform rt = obj.AddComponent<RectTransform>();
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
        Image img = obj.AddComponent<Image>();
        img.sprite = sprite;
        img.preserveAspect = preserveAspect;
        return obj;
    }

    private static GameObject BuatGambarTop(Transform parent, string name, Sprite sprite, Vector2 pos, Vector2 size, bool preserveAspect)
    {
        GameObject obj = BuatGambar(parent, name, sprite, pos, size, preserveAspect);
        SetTopAnchor(obj.GetComponent<RectTransform>(), pos, size);
        return obj;
    }

    private static Text BuatTeks(Transform parent, string name, string content, int fontSize, FontStyle style, Color color, Vector2 pos, Vector2 size, TextAnchor align = TextAnchor.MiddleCenter)
    {
        GameObject txtObj = new GameObject(name);
        txtObj.transform.SetParent(parent, false);
        RectTransform rt = txtObj.AddComponent<RectTransform>();
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
        Text txt = txtObj.AddComponent<Text>();
        txt.text = content;
        txt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        txt.fontSize = fontSize;
        txt.fontStyle = style;
        txt.color = color;
        txt.alignment = align;
        return txt;
    }

    private static Text BuatTeksTop(Transform parent, string name, string content, int fontSize, FontStyle style, Color color, Vector2 pos, Vector2 size, TextAnchor align = TextAnchor.MiddleCenter)
    {
        Text txt = BuatTeks(parent, name, content, fontSize, style, color, pos, size, align);
        SetTopAnchor(txt.GetComponent<RectTransform>(), pos, size);
        return txt;
    }

    private static Button BuatTombolRoundedTop(Transform parent, string name, string label, Color bgColor, Color textColor, Sprite roundedSprite, Vector2 pos, Vector2 size, int fontSize)
    {
        GameObject btnObj = BuatKotakRoundedTop(parent, name, bgColor, roundedSprite, pos, size);
        Button btn = btnObj.AddComponent<Button>();
        if (!string.IsNullOrEmpty(label))
            BuatTeks(btnObj.transform, "Text", label, fontSize, FontStyle.Bold, textColor, Vector2.zero, size - new Vector2(30, 20));
        return btn;
    }

    private static Button BuatTombolTransparanTop(Transform parent, string name, string label, Color textColor, Vector2 pos, Vector2 size, int fontSize, TextAnchor align = TextAnchor.MiddleCenter)
    {
        GameObject btnObj = BuatKotak(parent, name, new Color(1, 1, 1, 0), pos, size);
        SetTopAnchor(btnObj.GetComponent<RectTransform>(), pos, size);
        Button btn = btnObj.AddComponent<Button>();
        if (!string.IsNullOrEmpty(label))
            BuatTeks(btnObj.transform, "Text", label, fontSize, FontStyle.Bold, textColor, Vector2.zero, size, align);
        return btn;
    }

    private static Sprite BuatRoundedSprite(int w, int h, int r)
    {
        Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                float dx = Mathf.Max(0, Mathf.Max(r - x, x - (w - 1 - r)));
                float dy = Mathf.Max(0, Mathf.Max(r - y, y - (h - 1 - r)));
                float dist = Mathf.Sqrt(dx * dx + dy * dy);
                tex.SetPixel(x, y, new Color(1, 1, 1, Mathf.Clamp01(r - dist + 0.5f)));
            }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, new Vector4(r, r, r, r));
    }

    private static Sprite BuatTopRoundedSprite(int w, int h, int r)
    {
        Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                float alpha = 1f;
                if (y > h - 1 - r)
                {
                    float dx = Mathf.Max(0, Mathf.Max(r - x, x - (w - 1 - r)));
                    float dy = y - (h - 1 - r);
                    float dist = Mathf.Sqrt(dx * dx + dy * dy);
                    alpha = Mathf.Clamp01(r - dist + 0.5f);
                }
                tex.SetPixel(x, y, new Color(1, 1, 1, alpha));
            }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, new Vector4(r, 0, r, r));
    }
}
#endif