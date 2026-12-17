#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.Events;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HomeFullPageBuilder : EditorWindow
{
    [MenuItem("Warisan Rasa/3. Bangun Halaman Home Lengkap (Revisi Figma)")]
    public static void BuildHomeFullPage()
    {
        GameObject canvasObj = GameObject.Find("Canvas_WarisanRasa");
        if (canvasObj == null)
        {
            Debug.LogError("Canvas_WarisanRasa tidak ditemukan di scene!");
            return;
        }

        Transform oldHome = canvasObj.transform.Find("Panel_Home");
        if (oldHome != null) DestroyImmediate(oldHome.gameObject);

        WarisanRasaUIController controller = canvasObj.GetComponent<WarisanRasaUIController>();

        // Palet Warna Persis Figma (Hangat Keemasan)
        Color colCoklatGelap = new Color(0.27f, 0.19f, 0.14f, 1.00f); // #453024
        Color colKremSheet   = new Color(0.99f, 0.96f, 0.92f, 1.00f); // #FCF5EB
        Color colOranyeScan  = new Color(0.84f, 0.43f, 0.24f, 1.00f); // #D66E3D
        Color colShadow      = new Color(0.18f, 0.11f, 0.08f, 0.25f);
        Color colCardFill    = new Color(0.45f, 0.34f, 0.24f, 0.58f); // Coklat hangat transparan
        Color colCardBorder  = new Color(0.92f, 0.83f, 0.72f, 0.90f); // Krem emas #EAD4B7
        Color colBarBg       = new Color(0.73f, 0.56f, 0.29f, 0.92f); // Emas tua #BA8F4A
        Color colBarFill     = new Color(0.98f, 0.76f, 0.29f, 1.00f); // Kuning emas cerah #FBC34A
        Color colTeksKrem    = new Color(0.96f, 0.93f, 0.88f, 1.00f); // Putih krem hangat

        // Muat Aset Sprite
        Sprite spBatik       = CariSprite("batik",        "Assets/UI_Dhiva/Sprites");
        Sprite spLogoWarisan = CariSprite("Warisan Rasa", "Assets/UI_Dhiva/Sprites/Font");
        Sprite spIconScan    = CariSprite("scan",         "Assets/UI_Dhiva/Sprites/Ikon");

        // Sprite Rounded
        Sprite spRoundedCard = BuatRoundedSprite(512, 512, 48);
        Sprite spBorderCard  = BuatRoundedBorderSprite(512, 512, 48, 4);
        Sprite spRoundedBtn  = BuatRoundedSprite(512, 512, 60);
        Sprite spRoundedBar  = BuatRoundedSprite(68, 34, 17);
        Sprite spRoundedTop  = BuatRoundedTopSprite(512, 512, 72);

        // Root Panel_Home
        GameObject panelHome = new GameObject("Panel_Home");
        panelHome.transform.SetParent(canvasObj.transform, false);
        RectTransform rtHome = panelHome.AddComponent<RectTransform>();
        rtHome.anchorMin = Vector2.zero;
        rtHome.anchorMax = Vector2.one;
        rtHome.offsetMin = Vector2.zero;
        rtHome.offsetMax = Vector2.zero;
        Image bgHome = panelHome.AddComponent<Image>();
        bgHome.color = colCoklatGelap;

        // Pattern Batik Header
        if (spBatik != null)
        {
            GameObject batikObj = new GameObject("Header_Batik_Pattern");
            batikObj.transform.SetParent(panelHome.transform, false);
            RectTransform rtBatik = batikObj.AddComponent<RectTransform>();
            rtBatik.anchorMin = new Vector2(0f, 1f);
            rtBatik.anchorMax = new Vector2(1f, 1f);
            rtBatik.pivot = new Vector2(0.5f, 1f);
            rtBatik.anchoredPosition = Vector2.zero;
            rtBatik.sizeDelta = new Vector2(0f, 960f);
            Image imgBatik = batikObj.AddComponent<Image>();
            imgBatik.sprite = spBatik;
            imgBatik.color = new Color(1f, 1f, 1f, 0.25f);
            imgBatik.preserveAspect = false;
            imgBatik.raycastTarget = false;
        }

        // 1. Logo Warisan Rasa (TETAP di posisi -270f)
        if (spLogoWarisan != null)
        {
            GameObject logoObj = new GameObject("Logo_WarisanRasa");
            logoObj.transform.SetParent(panelHome.transform, false);
            RectTransform rtLogo = logoObj.AddComponent<RectTransform>();
            SetTopAnchor(rtLogo, new Vector2(0f, -270f), new Vector2(880f, 180f));
            Image imgLogo = logoObj.AddComponent<Image>();
            imgLogo.sprite = spLogoWarisan;
            imgLogo.preserveAspect = true;
            imgLogo.raycastTarget = false;
        }

        // 2. Card Progres Pasport Kuliner (Default KOSONG: 0 dari 5)
        GameObject cardProgres = BuatKotakRounded(panelHome.transform, "Card_ProgresPaspor", colCardFill, spRoundedCard, new Vector2(0f, -580f), new Vector2(990f, 206f));
        SetTopAnchor(cardProgres.GetComponent<RectTransform>(), new Vector2(0f, -580f), new Vector2(990f, 206f));

        GameObject borderProgres = BuatKotakRounded(cardProgres.transform, "Border", colCardBorder, spBorderCard, Vector2.zero, new Vector2(990f, 206f));
        borderProgres.GetComponent<Image>().raycastTarget = false;

        BuatTeksTMP(cardProgres.transform, "Label_Pasport", "Pasport Kuliner Kamu", 34, FontStyles.Bold, colTeksKrem, new Vector2(-210f, 46f), new Vector2(480f, 46f), TextAlignmentOptions.MidlineLeft);

        GameObject barBg = BuatKotakRounded(cardProgres.transform, "Progress_Bg", colBarBg, spRoundedBar, new Vector2(0f, -10f), new Vector2(900f, 34f));
        GameObject barFill = BuatKotakRounded(barBg.transform, "Progress_Fill", colBarFill, spRoundedBar, new Vector2(-450f, 0f), new Vector2(0f, 34f));
        barFill.GetComponent<Image>().raycastTarget = false;

        TextMeshProUGUI txtCount = BuatTeksTMP(cardProgres.transform, "Label_Count", "0 dari 5", 28, FontStyles.Normal, colTeksKrem, new Vector2(370f, -58f), new Vector2(160f, 36f), TextAlignmentOptions.MidlineRight);

        // 3. Body Krem Sheet
        GameObject bodySheet = new GameObject("Body_Krem_Sheet");
        bodySheet.transform.SetParent(panelHome.transform, false);
        RectTransform rtSheet = bodySheet.AddComponent<RectTransform>();
        rtSheet.anchorMin = new Vector2(0f, 0f);
        rtSheet.anchorMax = new Vector2(1f, 1f);
        rtSheet.offsetMin = new Vector2(0f, 0f);
        rtSheet.offsetMax = new Vector2(0f, -790f);
        Image imgSheet = bodySheet.AddComponent<Image>();
        imgSheet.sprite = spRoundedTop;
        imgSheet.type = Image.Type.Sliced;
        imgSheet.color = colKremSheet;

        // Shadow & Tombol "Scan Kartu Sekarang"
        GameObject btnShadow = BuatKotakRounded(bodySheet.transform, "Btn_Scan_Shadow", colShadow, spRoundedBtn, new Vector2(0f, -148f), new Vector2(960f, 150f));
        SetTopAnchor(btnShadow.GetComponent<RectTransform>(), new Vector2(0f, -148f), new Vector2(960f, 150f));

        GameObject btnScanObj = BuatKotakRounded(bodySheet.transform, "Btn_ScanKartuSekarang", colOranyeScan, spRoundedBtn, new Vector2(0f, -140f), new Vector2(960f, 150f));
        SetTopAnchor(btnScanObj.GetComponent<RectTransform>(), new Vector2(0f, -140f), new Vector2(960f, 150f));
        Button btnScan = btnScanObj.AddComponent<Button>();
        if (controller != null)
            UnityEventTools.AddPersistentListener(btnScan.onClick, controller.BukaKameraAR);

        if (spIconScan != null)
        {
            GameObject iconScanObj = new GameObject("Icon_Scan");
            iconScanObj.transform.SetParent(btnScanObj.transform, false);
            RectTransform rtIcon = iconScanObj.AddComponent<RectTransform>();
            rtIcon.anchoredPosition = Vector2.zero;
            rtIcon.sizeDelta = new Vector2(820f, 110f);
            Image imgIcon = iconScanObj.AddComponent<Image>();
            imgIcon.sprite = spIconScan;
            imgIcon.preserveAspect = true;
            imgIcon.raycastTarget = false;
        }
        else
        {
            BuatTeksTMP(btnScanObj.transform, "Label_Scan", "Scan Kartu Sekarang", 38, FontStyles.Bold, Color.white, Vector2.zero, new Vector2(800f, 60f), TextAlignmentOptions.Center);
        }

        // Hubungkan referensi ke WarisanRasaUIController
        if (controller != null)
        {
            SerializedObject so = new SerializedObject(controller);
            SerializedProperty propHome = so.FindProperty("panelHome");
            if (propHome != null) propHome.objectReferenceValue = panelHome;

            SerializedProperty propFill = so.FindProperty("progressFillPaspor");
            if (propFill != null) propFill.objectReferenceValue = barFill.GetComponent<RectTransform>();

            SerializedProperty propCount = so.FindProperty("txtCountPaspor");
            if (propCount != null) propCount.objectReferenceValue = txtCount;

            so.ApplyModifiedProperties();
        }

        // Otomatis pasang section Riwayat Scan & 5 Kartu
        RiwayatScanSectionFixer.BuildExactRiwayatScanSection();

        Transform navTr = canvasObj.transform.Find("Bottom_NavBar");
        if (navTr != null) navTr.SetAsLastSibling();

        EditorUtility.SetDirty(panelHome);
        Debug.Log("HomeFullPageBuilder selesai! Progress Bar diset default 0 dari 5 (kosong).");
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

    private static GameObject BuatKotakRounded(Transform parent, string name, Color color, Sprite roundedSprite, Vector2 pos, Vector2 size)
    {
        GameObject box = new GameObject(name);
        box.transform.SetParent(parent, false);
        RectTransform rt = box.AddComponent<RectTransform>();
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
        Image img = box.AddComponent<Image>();
        img.color = color;
        img.sprite = roundedSprite;
        img.type = Image.Type.Sliced;
        return box;
    }

    private static TextMeshProUGUI BuatTeksTMP(Transform parent, string name, string content, float fontSize, FontStyles style, Color color, Vector2 pos, Vector2 size, TextAlignmentOptions align = TextAlignmentOptions.Center)
    {
        GameObject txtObj = new GameObject(name);
        txtObj.transform.SetParent(parent, false);
        RectTransform rt = txtObj.AddComponent<RectTransform>();
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
        TextMeshProUGUI txt = txtObj.AddComponent<TextMeshProUGUI>();
        txt.text = content;
        txt.fontSize = fontSize;
        txt.fontStyle = style;
        txt.color = color;
        txt.alignment = align;
        txt.raycastTarget = false;
        return txt;
    }

    private static Sprite BuatRoundedSprite(int w, int h, int r)
    {
        Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.filterMode = FilterMode.Bilinear;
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

    private static Sprite BuatRoundedTopSprite(int w, int h, int r)
    {
        Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.filterMode = FilterMode.Bilinear;
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                float dx = Mathf.Max(0, Mathf.Max(r - x, x - (w - 1 - r)));
                float dy = Mathf.Max(0, y - (h - 1 - r));
                float dist = Mathf.Sqrt(dx * dx + dy * dy);
                tex.SetPixel(x, y, new Color(1, 1, 1, Mathf.Clamp01(r - dist + 0.5f)));
            }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, new Vector4(r, 0, r, r));
    }

    private static Sprite BuatRoundedBorderSprite(int w, int h, int r, int thickness)
    {
        Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.filterMode = FilterMode.Bilinear;
        int innerR = Mathf.Max(1, r - thickness);

        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                float dxOut = Mathf.Max(0, Mathf.Max(r - x, x - (w - 1 - r)));
                float dyOut = Mathf.Max(0, Mathf.Max(r - y, y - (h - 1 - r)));
                float outerAlpha = Mathf.Clamp01(r - Mathf.Sqrt(dxOut * dxOut + dyOut * dyOut) + 0.5f);

                float dxIn = Mathf.Max(0, Mathf.Max(r - x, x - (w - 1 - r)));
                float dyIn = Mathf.Max(0, Mathf.Max(r - y, y - (h - 1 - r)));
                float innerAlpha = Mathf.Clamp01(innerR - Mathf.Sqrt(dxIn * dxIn + dyIn * dyIn) + 0.5f);

                tex.SetPixel(x, y, new Color(1, 1, 1, Mathf.Clamp01(outerAlpha - innerAlpha)));
            }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, new Vector4(r, r, r, r));
    }
}
#endif