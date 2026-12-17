#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.Events;
using UnityEngine;
using UnityEngine.UI;

public class PasportSectionExactFixer : EditorWindow
{
    [MenuItem("Warisan Rasa/5. Presisikan Pasport Kuliner & Kartu")]
    public static void BuildExactPasportSection()
    {
        GameObject canvasObj = GameObject.Find("Canvas_WarisanRasa");
        if (canvasObj == null)
        {
            Debug.LogError("Canvas_WarisanRasa tidak ditemukan di scene!");
            return;
        }

        Transform bodySheet = canvasObj.transform.Find("Panel_Home/Body_Krem_Sheet");
        if (bodySheet == null)
        {
            Debug.LogError("Body_Krem_Sheet tidak ditemukan! Jalankan menu 3 terlebih dahulu.");
            return;
        }

        WarisanRasaUIController controller = canvasObj.GetComponent<WarisanRasaUIController>();

        HapusChildJikaAda(bodySheet, "Section_Title");
        HapusChildJikaAda(bodySheet, "Section_Title_Sprite");
        HapusChildJikaAda(bodySheet, "Btn_LihatSemua");
        HapusChildJikaAda(bodySheet, "Scroll_PasportKuliner");

        Sprite spPasportText = CariSprite("Pasport Kuliner", "Assets/UI_Dhiva/Sprites/Font");
        Sprite spKonro       = CariSprite("konro",           "Assets/UI_Dhiva/Sprites/Makanan");
        Sprite spPisangEpe   = CariSprite("pisang epe",      "Assets/UI_Dhiva/Sprites/Makanan");
        Sprite spPisangIjo   = CariSprite("pisang ijo",      "Assets/UI_Dhiva/Sprites/Makanan");
        Sprite spCoto        = CariSprite("coto",            "Assets/UI_Dhiva/Sprites/Makanan");
        Sprite spJalangkote  = CariSprite("Jalangkote",      "Assets/UI_Dhiva/Sprites/Makanan");

        Color colPutihKartu  = new Color(1.00f, 1.00f, 1.00f, 1f); // #FFFFFF
        Color colBorder      = new Color(0.91f, 0.62f, 0.44f, 1f); // #E89F71
        Color colTeksJudul   = new Color(0.14f, 0.10f, 0.08f, 1f); // #241A14
        Color colTeksDesk    = new Color(0.24f, 0.20f, 0.17f, 1f); // #3D332B
        Color colOranyeTeks  = new Color(0.84f, 0.43f, 0.24f, 1f); // #D66E3D

        Sprite spCardFill = BuatRoundedSprite(512, 512, 46);
        Sprite spRingCard = BuatRoundedBorderSprite(512, 512, 46, 6); // Ketebalan outline
        Sprite spPhoto    = BuatRoundedSprite(512, 512, 38);
        Sprite spRingFoto = BuatRoundedBorderSprite(512, 512, 38, 6);

        // 1. Header Section: "PASPORT KULINER" & "Lihat semua"
        if (spPasportText != null)
        {
            GameObject titleObj = new GameObject("Section_Title_Sprite");
            titleObj.transform.SetParent(bodySheet, false);
            RectTransform rtTitle = titleObj.AddComponent<RectTransform>();
            SetTopAnchor(rtTitle, new Vector2(-215f, -345f), new Vector2(510f, 46f));
            Image imgTitle = titleObj.AddComponent<Image>();
            imgTitle.sprite = spPasportText;
            imgTitle.preserveAspect = true;
            imgTitle.raycastTarget = false;
        }
        else
        {
            BuatTeksTop(bodySheet, "Section_Title", "PASPORT KULINER", 42, FontStyle.Bold, colTeksJudul, new Vector2(-195f, -345f), new Vector2(550f, 56f), TextAnchor.MiddleLeft);
        }

        GameObject btnLihatObj = new GameObject("Btn_LihatSemua");
        btnLihatObj.transform.SetParent(bodySheet, false);
        RectTransform rtLihat = btnLihatObj.AddComponent<RectTransform>();
        SetTopAnchor(rtLihat, new Vector2(355f, -345f), new Vector2(230f, 56f));
        Image imgLihat = btnLihatObj.AddComponent<Image>();
        imgLihat.color = new Color(1f, 1f, 1f, 0f);
        Button btnLihat = btnLihatObj.AddComponent<Button>();
        BuatTeks(btnLihatObj.transform, "Text", "Lihat semua", 30, FontStyle.Bold, colOranyeTeks, Vector2.zero, new Vector2(230f, 56f), TextAnchor.MiddleRight);
        if (controller != null)
            UnityEventTools.AddPersistentListener(btnLihat.onClick, controller.BukaHalamanDaftarMakanan);

        // 2. Horizontal ScrollView Kartu Makanan
        GameObject scrollObj = new GameObject("Scroll_PasportKuliner");
        scrollObj.transform.SetParent(bodySheet, false);
        RectTransform rtScroll = scrollObj.AddComponent<RectTransform>();
        SetTopAnchor(rtScroll, new Vector2(0f, -750f), new Vector2(1080f, 700f));

        ScrollRect sr = scrollObj.AddComponent<ScrollRect>();
        sr.horizontal = true;
        sr.vertical = false;
        sr.movementType = ScrollRect.MovementType.Elastic;
        sr.elasticity = 0.1f;
        sr.inertia = true;
        sr.decelerationRate = 0.135f;
        sr.scrollSensitivity = 35f;

        GameObject viewport = new GameObject("Viewport");
        viewport.transform.SetParent(scrollObj.transform, false);
        RectTransform rtView = viewport.AddComponent<RectTransform>();
        rtView.anchorMin = Vector2.zero;
        rtView.anchorMax = Vector2.one;
        rtView.offsetMin = Vector2.zero;
        rtView.offsetMax = Vector2.zero;
        Image vpRay = viewport.AddComponent<Image>();
        vpRay.color = new Color(1f, 1f, 1f, 0f);
        vpRay.raycastTarget = true;
        sr.viewport = rtView;

        GameObject content = new GameObject("Content");
        content.transform.SetParent(viewport.transform, false);
        RectTransform rtContent = content.AddComponent<RectTransform>();
        rtContent.anchorMin = new Vector2(0f, 0.5f);
        rtContent.anchorMax = new Vector2(0f, 0.5f);
        rtContent.pivot = new Vector2(0f, 0.5f);
        rtContent.anchoredPosition = Vector2.zero;

        HorizontalLayoutGroup hlg = content.AddComponent<HorizontalLayoutGroup>();
        hlg.padding = new RectOffset(70, 70, 10, 10);
        hlg.spacing = 32f;
        hlg.childAlignment = TextAnchor.MiddleLeft;
        hlg.childControlWidth = false;
        hlg.childControlHeight = false;
        hlg.childForceExpandWidth = false;
        hlg.childForceExpandHeight = false;

        ContentSizeFitter csf = content.AddComponent<ContentSizeFitter>();
        csf.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
        csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        sr.content = rtContent;

        // Data 5 Makanan Lengkap
        string[] judulKartu = {
            "Konro",
            "Pisang Epe",
            "Pisang Ijo",
            "Coto Makassar",
            "Jalangkote"
        };
        string[] deskKartu = {
            "Sup iga sapi bakar berkuah\nrempah khas Makassar.",
            "Pisang kepok bakar pipih dengan\nsiraman saus gula merah.",
            "Pisang balut adonan pandan\ndengan bubur sumsum manis.",
            "Soto daging sapi berkuah rempah\ndan kacang tanah sangrai.",
            "Pastel renyah isi sayur & daging\ndengan sambal cair pedas."
        };
        Sprite[] fotoKartu = { spKonro, spPisangEpe, spPisangIjo, spCoto, spJalangkote };

        for (int i = 0; i < judulKartu.Length; i++)
        {
            // Ukuran kartu diperbesar menjadi 456 x 670 agar ruang bawah terisi proporsional
            GameObject card = BuatKotakRounded(content.transform, "Card_Kuliner_" + (i + 1), colPutihKartu, spCardFill, Vector2.zero, new Vector2(456f, 670f));

            Button cardBtn = card.AddComponent<Button>();
            cardBtn.transition = Selectable.Transition.None;
            if (controller != null)
                UnityEventTools.AddIntPersistentListener(cardBtn.onClick, controller.BukaDetailMakanan, i);

            GameObject photoMask = BuatKotakRounded(card.transform, "Photo_Rounded_Frame", Color.white, spPhoto, new Vector2(0f, 88f), new Vector2(400f, 430f));
            photoMask.GetComponent<Image>().raycastTarget = false;
            Mask m = photoMask.AddComponent<Mask>();
            m.showMaskGraphic = false;

            if (fotoKartu[i] != null)
            {
                GameObject fotoObj = new GameObject("Foto_Makanan");
                fotoObj.transform.SetParent(photoMask.transform, false);
                RectTransform rtFoto = fotoObj.AddComponent<RectTransform>();
                rtFoto.anchorMin = Vector2.zero;
                rtFoto.anchorMax = Vector2.one;
                rtFoto.offsetMin = new Vector2(-10f, -10f);
                rtFoto.offsetMax = new Vector2(10f, 10f);

                Image imgFoto = fotoObj.AddComponent<Image>();
                imgFoto.sprite = fotoKartu[i];
                imgFoto.preserveAspect = false;
                imgFoto.raycastTarget = false;
            }

            GameObject photoRing = BuatKotakRounded(card.transform, "Photo_Outline_Overlay", colBorder, spRingFoto, new Vector2(0f, 88f), new Vector2(404f, 434f));
            photoRing.GetComponent<Image>().raycastTarget = false;

            Text txtJudul = BuatTeks(card.transform, "Nama_Makanan", judulKartu[i], 38, FontStyle.Bold, colTeksJudul, new Vector2(0f, -172f), new Vector2(404f, 50f), TextAnchor.MiddleLeft);
            txtJudul.raycastTarget = false;

            Text txtDesk = BuatTeks(card.transform, "Desk_Makanan", deskKartu[i], 25, FontStyle.Normal, colTeksDesk, new Vector2(0f, -242f), new Vector2(404f, 82f), TextAnchor.UpperLeft);
            txtDesk.lineSpacing = 1.15f;
            txtDesk.raycastTarget = false;

            GameObject cardRing = BuatKotakRounded(card.transform, "Card_Outline_Overlay", colBorder, spRingCard, Vector2.zero, new Vector2(456f, 670f));
            cardRing.GetComponent<Image>().raycastTarget = false;
        }

        LayoutRebuilder.ForceRebuildLayoutImmediate(rtContent);
        Canvas.ForceUpdateCanvases();
        rtContent.anchoredPosition = Vector2.zero;
        sr.horizontalNormalizedPosition = 0f;

        Transform navTr = canvasObj.transform.Find("Bottom_NavBar");
        if (navTr != null) navTr.SetAsLastSibling();

        EditorUtility.SetDirty(bodySheet.gameObject);
        Selection.activeGameObject = scrollObj;
        Debug.Log("5 card Pasport Kuliner berhasil diperbesar & outline kartu/foto disamakan persis (#E89F71)!");
    }

    private static void HapusChildJikaAda(Transform parent, string name)
    {
        Transform tr = parent.Find(name);
        if (tr != null) DestroyImmediate(tr.gameObject);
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