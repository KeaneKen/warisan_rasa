#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PassportPageBuilder : EditorWindow
{
    private const string GenFolder = "Assets/UI_Dhiva/Sprites/UI_Generated";

    [MenuItem("Warisan Rasa/7. Bangun Halaman Pasport Kuliner (Revisi Figma)")]
    public static void BuildPassportPage()
    {
        GameObject canvasObj = GameObject.Find("Canvas_WarisanRasa");
        if (canvasObj == null)
        {
            Debug.LogError("Canvas_WarisanRasa tidak ditemukan di scene!");
            return;
        }

        if (!AssetDatabase.IsValidFolder(GenFolder))
            AssetDatabase.CreateFolder("Assets/UI_Dhiva/Sprites", "UI_Generated");

        Transform oldPaspor = canvasObj.transform.Find("Panel_Paspor");
        if (oldPaspor != null) DestroyImmediate(oldPaspor.gameObject);

        WarisanRasaUIController controller = canvasObj.GetComponent<WarisanRasaUIController>();

        Color colCoklatGelap  = new Color(0.27f, 0.19f, 0.14f, 1.00f);
        Color colKremSheet    = new Color(0.99f, 0.96f, 0.92f, 1.00f);
        Color colOranyeCheck  = new Color(0.84f, 0.43f, 0.24f, 1.00f);
        Color colCardBgBelum  = new Color(0.97f, 0.97f, 0.97f, 1.00f);
        Color colPhotoBgBelum = new Color(0.90f, 0.89f, 0.86f, 1.00f);
        Color colBorderBelum  = new Color(0.66f, 0.65f, 0.63f, 1.00f);
        Color colTeksJudul    = new Color(0.18f, 0.14f, 0.11f, 1.00f);
        Color colTeksStatus   = new Color(0.42f, 0.40f, 0.39f, 1.00f);

        Sprite spBatik       = CariSprite("batik",           "Assets/UI_Dhiva/Sprites");
        Sprite spHeaderTitle = CariSprite("Pasport Kuliner", "Assets/UI_Dhiva/Sprites/Font");

        Sprite spCoto        = CariSprite("coto",       "Assets/UI_Dhiva/Sprites/Makanan");
        Sprite spKonro       = CariSprite("konro",      "Assets/UI_Dhiva/Sprites/Makanan");
        Sprite spJalangkote  = CariSprite("Jalangkote", "Assets/UI_Dhiva/Sprites/Makanan");
        Sprite spPisangIjo   = CariSprite("pisang ijo", "Assets/UI_Dhiva/Sprites/Makanan");
        Sprite spPisangEpe   = CariSprite("pisang epe", "Assets/UI_Dhiva/Sprites/Makanan");

        // Sprite Rounded (PhotoMask & PhotoBorder v11 resolusi 512x512 agar lengkungan halus & ketebalan identik dengan Card_Outline)
        Sprite spRoundedTop   = LoadOrCreateTopRoundedBersihPng("Paspor_SheetTop_v11.png", 512, 512, 40);
        Sprite spCardFill     = LoadOrCreateRoundedPng("Paspor_CardFill_v8.png", 256, 256, 30, false, false, 0);
        Sprite spCardBorder   = LoadOrCreateRoundedPng("Paspor_CardBorder_v8.png", 256, 256, 30, false, true, 3);
        Sprite spPhotoMask    = LoadOrCreateRoundedPng("Paspor_PhotoMask_v11.png", 512, 512, 40, false, false, 0);
        Sprite spPhotoBorder  = LoadOrCreateRoundedPng("Paspor_PhotoBorder_v11.png", 512, 512, 44, false, true, 6);
        Sprite spCircle       = LoadOrCreateRoundedPng("Paspor_Circle_v8.png", 128, 128, 63, false, false, 0);
        Sprite spCircleRing   = LoadOrCreateRoundedPng("Paspor_CircleRing_v8.png", 128, 128, 63, false, true, 6);
        Sprite spCheckIcon    = LoadOrCreateCheckmarkPng("Paspor_CheckIcon_v1.png", 128, 128);

        GameObject panelPaspor = new GameObject("Panel_Paspor");
        panelPaspor.transform.SetParent(canvasObj.transform, false);
        RectTransform rtPanel = panelPaspor.AddComponent<RectTransform>();
        rtPanel.anchorMin = Vector2.zero;
        rtPanel.anchorMax = Vector2.one;
        rtPanel.offsetMin = Vector2.zero;
        rtPanel.offsetMax = Vector2.zero;

        Image imgPanelPaspor = panelPaspor.AddComponent<Image>();
        Transform homePanelTr = canvasObj.transform.Find("Panel_Home");
        Image homePanelImg = homePanelTr != null ? homePanelTr.GetComponent<Image>() : null;
        imgPanelPaspor.color = homePanelImg != null ? homePanelImg.color : colCoklatGelap;

        PassportPageController pasporCtrl = panelPaspor.AddComponent<PassportPageController>();

        Transform homeBatikTr = canvasObj.transform.Find("Panel_Home/Header_Batik_Pattern");
        if (spBatik != null || homeBatikTr != null)
        {
            GameObject batikObj = new GameObject("Header_Batik_Pattern");
            batikObj.transform.SetParent(panelPaspor.transform, false);
            RectTransform rtBatik = batikObj.AddComponent<RectTransform>();
            Image imgBatik = batikObj.AddComponent<Image>();

            if (homeBatikTr != null)
            {
                RectTransform rtHomeBatik = homeBatikTr.GetComponent<RectTransform>();
                rtBatik.anchorMin = rtHomeBatik.anchorMin;
                rtBatik.anchorMax = rtHomeBatik.anchorMax;
                rtBatik.pivot = rtHomeBatik.pivot;
                rtBatik.offsetMin = rtHomeBatik.offsetMin;
                rtBatik.offsetMax = rtHomeBatik.offsetMax;
                rtBatik.localScale = rtHomeBatik.localScale;

                Image homeBatikImg = homeBatikTr.GetComponent<Image>();
                if (homeBatikImg != null)
                {
                    imgBatik.sprite = homeBatikImg.sprite;
                    imgBatik.color = homeBatikImg.color;
                    imgBatik.material = homeBatikImg.material;
                    imgBatik.type = homeBatikImg.type;
                    imgBatik.pixelsPerUnitMultiplier = homeBatikImg.pixelsPerUnitMultiplier;
                    imgBatik.preserveAspect = homeBatikImg.preserveAspect;
                }
            }
            else
            {
                rtBatik.anchorMin = new Vector2(0f, 0.50f);
                rtBatik.anchorMax = new Vector2(1f, 1f);
                rtBatik.pivot = new Vector2(0.5f, 1f);
                rtBatik.offsetMin = Vector2.zero;
                rtBatik.offsetMax = Vector2.zero;

                imgBatik.sprite = spBatik;
                imgBatik.color = new Color(1f, 1f, 1f, 0.25f);
                imgBatik.preserveAspect = false;
            }

            imgBatik.raycastTarget = false;
        }

        if (spHeaderTitle != null)
        {
            GameObject titleObj = new GameObject("Header_PasportKuliner");
            titleObj.transform.SetParent(panelPaspor.transform, false);
            RectTransform rtTitle = titleObj.AddComponent<RectTransform>();

            Transform homeTitleTr = null;
            if (homePanelTr != null)
            {
                string[] candidateNames = { "Header_WarisanRasa", "Header_Title", "Title_WarisanRasa", "Logo_WarisanRasa" };
                foreach (string cName in candidateNames)
                {
                    homeTitleTr = homePanelTr.Find(cName);
                    if (homeTitleTr != null) break;
                }
            }

            if (homeTitleTr != null)
            {
                RectTransform rtHomeTitle = homeTitleTr.GetComponent<RectTransform>();
                rtTitle.anchorMin = rtHomeTitle.anchorMin;
                rtTitle.anchorMax = rtHomeTitle.anchorMax;
                rtTitle.pivot = rtHomeTitle.pivot;
                rtTitle.anchoredPosition = rtHomeTitle.anchoredPosition;
                rtTitle.sizeDelta = rtHomeTitle.sizeDelta;
            }
            else
            {
                SetTopAnchor(rtTitle, new Vector2(0f, -505f), new Vector2(920f, 480f));
            }

            rtTitle.localScale = new Vector3(1.18f, 1.18f, 1f);

            Image imgTitle = titleObj.AddComponent<Image>();
            imgTitle.sprite = spHeaderTitle;
            imgTitle.preserveAspect = true;
            imgTitle.raycastTarget = false;
        }
        else
        {
            BuatTeksTMP(panelPaspor.transform, "Header_Title_Fallback", "PASPORT KULINER", 58, FontStyles.Bold, Color.white, new Vector2(0f, -210f), new Vector2(880f, 82f), TextAlignmentOptions.Center, true);
            BuatTeksTMP(panelPaspor.transform, "Header_Sub_Fallback", "Cicip kuliner khas Makassar dan\nlengkapi koleksi pasport kuliner mu!", 30, FontStyles.Normal, new Color(0.96f, 0.93f, 0.88f, 1f), new Vector2(0f, -295f), new Vector2(880f, 76f), TextAlignmentOptions.Center, true);
        }

        GameObject bodySheet = new GameObject("Body_Krem_Sheet");
        bodySheet.transform.SetParent(panelPaspor.transform, false);
        RectTransform rtSheet = bodySheet.AddComponent<RectTransform>();
        rtSheet.anchorMin = new Vector2(0f, 0f);
        rtSheet.anchorMax = new Vector2(1f, 1f);
        rtSheet.offsetMin = new Vector2(0f, 0f);
        rtSheet.offsetMax = new Vector2(0f, -555f);

        Transform homeSheetTr = canvasObj.transform.Find("Panel_Home/Body_Krem_Sheet");
        Image imgSheet = bodySheet.AddComponent<Image>();
        Image homeSheetImg = homeSheetTr != null ? homeSheetTr.GetComponent<Image>() : null;
        imgSheet.sprite = (homeSheetImg != null && homeSheetImg.sprite != null) ? homeSheetImg.sprite : spRoundedTop;
        imgSheet.type = Image.Type.Sliced;
        imgSheet.color = homeSheetImg != null ? homeSheetImg.color : colKremSheet;
        imgSheet.pixelsPerUnitMultiplier = homeSheetImg != null ? homeSheetImg.pixelsPerUnitMultiplier : 1f;

        GameObject scrollObj = new GameObject("Scroll_GridPasport");
        scrollObj.transform.SetParent(bodySheet.transform, false);
        RectTransform rtScroll = scrollObj.AddComponent<RectTransform>();
        rtScroll.anchorMin = Vector2.zero;
        rtScroll.anchorMax = Vector2.one;
        rtScroll.offsetMin = new Vector2(0f, 150f);
        rtScroll.offsetMax = new Vector2(0f, -20f);

        ScrollRect sr = scrollObj.AddComponent<ScrollRect>();
        sr.horizontal = false;
        sr.vertical = true;
        sr.movementType = ScrollRect.MovementType.Elastic;

        GameObject viewport = new GameObject("Viewport");
        viewport.transform.SetParent(scrollObj.transform, false);
        RectTransform rtView = viewport.AddComponent<RectTransform>();
        rtView.anchorMin = Vector2.zero;
        rtView.anchorMax = Vector2.one;
        rtView.offsetMin = Vector2.zero;
        rtView.offsetMax = Vector2.zero;
        viewport.AddComponent<Image>().color = new Color(1, 1, 1, 0);
        viewport.AddComponent<RectMask2D>();
        sr.viewport = rtView;

        GameObject content = new GameObject("Content");
        content.transform.SetParent(viewport.transform, false);
        RectTransform rtContent = content.AddComponent<RectTransform>();
        rtContent.anchorMin = new Vector2(0.5f, 1f);
        rtContent.anchorMax = new Vector2(0.5f, 1f);
        rtContent.pivot = new Vector2(0.5f, 1f);
        rtContent.anchoredPosition = Vector2.zero;
        rtContent.sizeDelta = new Vector2(960f, 0f);

        GridLayoutGroup glg = content.AddComponent<GridLayoutGroup>();
        glg.cellSize = new Vector2(440f, 540f);
        glg.spacing = new Vector2(36f, 36f);
        glg.padding = new RectOffset(22, 22, 32, 260);
        glg.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        glg.constraintCount = 2;
        glg.childAlignment = TextAnchor.UpperLeft;

        ContentSizeFitter csf = content.AddComponent<ContentSizeFitter>();
        csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        sr.content = rtContent;

        string[] ids    = { "coto", "konro", "jalangkote", "pisang_ijo", "pisang_epe" };
        string[] names  = { "Coto Makassar", "Konro", "Jalangkote", "Pisang Ijo", "Pisang Epe" };
        Sprite[] photos = { spCoto, spKonro, spJalangkote, spPisangIjo, spPisangEpe };

        for (int i = 0; i < ids.Length; i++)
        {
            GameObject card = new GameObject("Card_Paspor_" + ids[i]);
            card.transform.SetParent(content.transform, false);
            Image imgCard = card.AddComponent<Image>();
            imgCard.sprite = spCardFill;
            imgCard.type = Image.Type.Sliced;
            imgCard.color = colCardBgBelum;

            // Photo_Frame 376x340 (masuk 2px di tiap sisi dari Photo_Outline agar tidak ada celah maupun bocor)
            GameObject photoFrame = new GameObject("Photo_Frame");
            photoFrame.transform.SetParent(card.transform, false);
            RectTransform rtFrame = photoFrame.AddComponent<RectTransform>();
            SetTopAnchor(rtFrame, new Vector2(0f, -208f), new Vector2(376f, 340f));
            Image imgFrame = photoFrame.AddComponent<Image>();
            imgFrame.sprite = spPhotoMask;
            imgFrame.type = Image.Type.Sliced;
            imgFrame.color = colPhotoBgBelum;
            Mask mask = photoFrame.AddComponent<Mask>();
            mask.showMaskGraphic = false;

            Sprite graySprite = photos[i] != null ? CreateGrayscaleSprite(photos[i], $"Gray_{ids[i]}.png") : null;
            Image imgFoto = null;
            if (photos[i] != null)
            {
                GameObject fotoObj = new GameObject("Foto_Makanan");
                fotoObj.transform.SetParent(photoFrame.transform, false);
                RectTransform rtFoto = fotoObj.AddComponent<RectTransform>();
                rtFoto.anchorMin = Vector2.zero;
                rtFoto.anchorMax = Vector2.one;
                rtFoto.offsetMin = Vector2.zero;
                rtFoto.offsetMax = Vector2.zero;
                imgFoto = fotoObj.AddComponent<Image>();
                imgFoto.sprite = graySprite != null ? graySprite : photos[i];
                imgFoto.preserveAspect = false;
                imgFoto.color = Color.white;
            }

            // Photo_Outline 380x344 (v11 resolusi 512x512, ketebalan identik dengan Card_Outline)
            GameObject photoOutObj = new GameObject("Photo_Outline");
            photoOutObj.transform.SetParent(card.transform, false);
            RectTransform rtPhotoOut = photoOutObj.AddComponent<RectTransform>();
            SetTopAnchor(rtPhotoOut, new Vector2(0f, -208f), new Vector2(380f, 344f));
            Image imgPhotoOut = photoOutObj.AddComponent<Image>();
            imgPhotoOut.sprite = spPhotoBorder;
            imgPhotoOut.type = Image.Type.Sliced;
            imgPhotoOut.color = colBorderBelum;
            imgPhotoOut.raycastTarget = false;

            GameObject badgeObj = new GameObject("Badge_Circle");
            badgeObj.transform.SetParent(card.transform, false);
            RectTransform rtBadge = badgeObj.AddComponent<RectTransform>();
            SetTopAnchor(rtBadge, new Vector2(134f, -80f), new Vector2(68f, 68f));
            Image imgBadge = badgeObj.AddComponent<Image>();
            imgBadge.sprite = spCircle;
            imgBadge.color = new Color(0.97f, 0.97f, 0.97f, 1.00f);

            Button btnBadge = badgeObj.AddComponent<Button>();
            btnBadge.targetGraphic = imgBadge;

            GameObject badgeRing = new GameObject("Badge_Ring");
            badgeRing.transform.SetParent(badgeObj.transform, false);
            RectTransform rtRing = badgeRing.AddComponent<RectTransform>();
            rtRing.anchorMin = Vector2.zero; rtRing.anchorMax = Vector2.one;
            rtRing.offsetMin = Vector2.zero; rtRing.offsetMax = Vector2.zero;
            Image imgRing = badgeRing.AddComponent<Image>();
            imgRing.sprite = spCircleRing;
            imgRing.color = colBorderBelum;
            imgRing.raycastTarget = false;

            GameObject checkObj = new GameObject("Check_Icon");
            checkObj.transform.SetParent(badgeObj.transform, false);
            RectTransform rtCheck = checkObj.AddComponent<RectTransform>();
            rtCheck.anchorMin = Vector2.zero;
            rtCheck.anchorMax = Vector2.one;
            rtCheck.offsetMin = new Vector2(10f, 10f);
            rtCheck.offsetMax = new Vector2(-10f, -10f);
            Image imgCheck = checkObj.AddComponent<Image>();
            imgCheck.sprite = spCheckIcon;
            imgCheck.color = colOranyeCheck;
            imgCheck.preserveAspect = true;
            imgCheck.raycastTarget = false;
            checkObj.SetActive(false);

            BuatTeksTMP(card.transform, "Nama_Makanan", names[i], 32, FontStyles.Bold, colTeksJudul, new Vector2(0f, -424f), new Vector2(390f, 40f), TextAlignmentOptions.MidlineLeft, true);
            TextMeshProUGUI txtStatus = BuatTeksTMP(card.transform, "Status_Makanan", "Belum dicicipi", 24, FontStyles.Normal, colTeksStatus, new Vector2(0f, -464f), new Vector2(390f, 30f), TextAlignmentOptions.MidlineLeft, true);
            TextMeshProUGUI txtDate = BuatTeksTMP(card.transform, "Tanggal_Cicip", "17 Desember 2026", 20, FontStyles.Normal, colTeksStatus, new Vector2(0f, -496f), new Vector2(390f, 26f), TextAlignmentOptions.MidlineLeft, true);
            txtDate.gameObject.SetActive(false);

            GameObject outlineObj = new GameObject("Card_Outline");
            outlineObj.transform.SetParent(card.transform, false);
            RectTransform rtOut = outlineObj.AddComponent<RectTransform>();
            rtOut.anchorMin = Vector2.zero; rtOut.anchorMax = Vector2.one;
            rtOut.offsetMin = Vector2.zero; rtOut.offsetMax = Vector2.zero;
            Image imgOut = outlineObj.AddComponent<Image>();
            imgOut.sprite = spCardBorder;
            imgOut.type = Image.Type.Sliced;
            imgOut.color = colBorderBelum;
            imgOut.raycastTarget = false;

            pasporCtrl.cards.Add(new PassportPageController.PassportCardUI
            {
                foodId       = ids[i],
                cardBg       = imgCard,
                cardOutline  = imgOut,
                photoOutline = imgPhotoOut,
                photoFrameBg = imgFrame,
                photoImage   = imgFoto,
                colorSprite  = photos[i],
                graySprite   = graySprite,
                badgeCircle  = imgBadge,
                badgeRing    = imgRing,
                checkIcon    = checkObj,
                txtStatus    = txtStatus,
                txtDate      = txtDate,
                badgeButton  = btnBadge
            });
        }

        if (controller != null)
        {
            SerializedObject so = new SerializedObject(controller);
            SerializedProperty propPaspor = so.FindProperty("panelPaspor");
            if (propPaspor != null) propPaspor.objectReferenceValue = panelPaspor;
            so.ApplyModifiedProperties();
        }

        Transform navTr = canvasObj.transform.Find("Bottom_NavBar");
        if (navTr != null) navTr.SetAsLastSibling();

        panelPaspor.SetActive(false);
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        EditorSceneManager.SaveOpenScenes();
        Debug.Log("Halaman Pasport Kuliner selesai dibangun (Final v11: Sudut Foto 512px Halus & Padding Simetris)!");
    }

    private static Sprite LoadOrCreateCheckmarkPng(string fileName, int w, int h)
    {
        string path = $"{GenFolder}/{fileName}";
        if (!File.Exists(path))
        {
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.filterMode = FilterMode.Bilinear;

            Vector2 p1 = new Vector2(w * 0.22f, h * 0.50f);
            Vector2 p2 = new Vector2(w * 0.42f, h * 0.28f);
            Vector2 p3 = new Vector2(w * 0.80f, h * 0.72f);
            float thickness = w * 0.11f;

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    Vector2 p = new Vector2(x, y);
                    float d1 = DistToSegment(p, p1, p2);
                    float d2 = DistToSegment(p, p2, p3);
                    float d = Mathf.Min(d1, d2);
                    float alpha = Mathf.Clamp01(thickness - d + 1.0f);
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
                }
            }
            tex.Apply();
            File.WriteAllBytes(path, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
            AssetDatabase.ImportAsset(path);

            TextureImporter imp = AssetImporter.GetAtPath(path) as TextureImporter;
            if (imp != null)
            {
                imp.textureType = TextureImporterType.Sprite;
                imp.textureCompression = TextureImporterCompression.Uncompressed;
                imp.mipmapEnabled = false;
                imp.SaveAndReimport();
            }
        }
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    private static float DistToSegment(Vector2 p, Vector2 a, Vector2 b)
    {
        Vector2 ab = b - a;
        float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude);
        return Vector2.Distance(p, a + ab * t);
    }

    private static Sprite LoadOrCreateTopRoundedBersihPng(string fileName, int w, int h, int r)
    {
        string path = $"{GenFolder}/{fileName}";
        if (!File.Exists(path))
        {
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.filterMode = FilterMode.Bilinear;
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float alpha = 1f;
                    if (y >= h - 1) alpha = 0f;
                    else if (y > h - 2 - r)
                    {
                        float dx = Mathf.Max(0, Mathf.Max(r - x, x - (w - 1 - r)));
                        float dy = y - (h - 2 - r);
                        float dist = Mathf.Sqrt(dx * dx + dy * dy);
                        alpha = Mathf.Clamp01(r - dist + 0.5f);
                    }
                    tex.SetPixel(x, y, new Color(1, 1, 1, alpha));
                }
            }
            tex.Apply();
            File.WriteAllBytes(path, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
            AssetDatabase.ImportAsset(path);

            TextureImporter imp = AssetImporter.GetAtPath(path) as TextureImporter;
            if (imp != null)
            {
                imp.textureType = TextureImporterType.Sprite;
                imp.spriteBorder = new Vector4(r, 0, r, r);
                imp.textureCompression = TextureImporterCompression.Uncompressed;
                imp.mipmapEnabled = false;
                imp.SaveAndReimport();
            }
        }
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    private static Sprite CreateGrayscaleSprite(Sprite source, string fileName)
    {
        if (source == null || source.texture == null) return source;
        string path = $"{GenFolder}/{fileName}";
        if (!File.Exists(path))
        {
            Texture2D srcTex = source.texture;
            int w = srcTex.width;
            int h = srcTex.height;

            RenderTexture rt = RenderTexture.GetTemporary(w, h, 0, RenderTextureFormat.ARGB32);
            Graphics.Blit(srcTex, rt);
            RenderTexture prev = RenderTexture.active;
            RenderTexture.active = rt;

            Texture2D copy = new Texture2D(w, h, TextureFormat.RGBA32, false);
            copy.ReadPixels(new Rect(0, 0, w, h), 0, 0);

            Color[] pixels = copy.GetPixels();
            for (int i = 0; i < pixels.Length; i++)
            {
                Color c = pixels[i];
                float g = c.r * 0.299f + c.g * 0.587f + c.b * 0.114f;
                g = Mathf.Lerp(g, 0.92f, 0.18f);
                pixels[i] = new Color(g, g, g, c.a);
            }
            copy.SetPixels(pixels);
            copy.Apply();

            RenderTexture.active = prev;
            RenderTexture.ReleaseTemporary(rt);

            File.WriteAllBytes(path, copy.EncodeToPNG());
            Object.DestroyImmediate(copy);
            AssetDatabase.ImportAsset(path);

            TextureImporter imp = AssetImporter.GetAtPath(path) as TextureImporter;
            if (imp != null)
            {
                imp.textureType = TextureImporterType.Sprite;
                imp.maxTextureSize = 512;
                imp.SaveAndReimport();
            }
        }
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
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

    private static TextMeshProUGUI BuatTeksTMP(Transform parent, string name, string content, float fontSize, FontStyles style, Color color, Vector2 pos, Vector2 size, TextAlignmentOptions align, bool topAnchor)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(parent, false);
        RectTransform rt = obj.AddComponent<RectTransform>();
        if (topAnchor) SetTopAnchor(rt, pos, size);
        else { rt.anchoredPosition = pos; rt.sizeDelta = size; }
        TextMeshProUGUI txt = obj.AddComponent<TextMeshProUGUI>();
        txt.text = content;
        txt.fontSize = fontSize;
        txt.fontStyle = style;
        txt.color = color;
        txt.alignment = align;
        txt.raycastTarget = false;
        return txt;
    }

    private static Sprite LoadOrCreateRoundedPng(string fileName, int w, int h, int r, bool topOnly, bool borderOnly, int thickness)
    {
        string path = $"{GenFolder}/{fileName}";
        if (!File.Exists(path))
        {
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            int innerR = Mathf.Max(1, r - thickness);
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float dx = Mathf.Max(0, Mathf.Max(r - x, x - (w - 1 - r)));
                    float dy = topOnly ? Mathf.Max(0, y - (h - 1 - r)) : Mathf.Max(0, Mathf.Max(r - y, y - (h - 1 - r)));
                    float dist = Mathf.Sqrt(dx * dx + dy * dy);
                    float outer = Mathf.Clamp01(r - dist + 0.5f);

                    if (borderOnly)
                    {
                        float inner = Mathf.Clamp01(innerR - dist + 0.5f);
                        tex.SetPixel(x, y, new Color(1, 1, 1, Mathf.Clamp01(outer - inner)));
                    }
                    else
                    {
                        tex.SetPixel(x, y, new Color(1, 1, 1, outer));
                    }
                }
            }
            tex.Apply();
            File.WriteAllBytes(path, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
            AssetDatabase.ImportAsset(path);

            TextureImporter imp = AssetImporter.GetAtPath(path) as TextureImporter;
            if (imp != null)
            {
                imp.textureType = TextureImporterType.Sprite;
                imp.spriteBorder = topOnly ? new Vector4(r, 0, r, r) : new Vector4(r, r, r, r);
                imp.SaveAndReimport();
            }
        }
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }
}
#endif