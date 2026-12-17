#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public class TopHeaderExactFixer : EditorWindow
{
    [MenuItem("Warisan Rasa/4. Presisikan Bagian Atas")]
    public static void ExactMatchTopSection()
    {
        GameObject pHome = GameObject.Find("Canvas_WarisanRasa/Panel_Home");
        if (pHome == null)
        {
            Debug.LogError("Panel_Home tidak ditemukan!");
            return;
        }

        SetTop(pHome.transform, "Logo_WarisanRasa", new Vector2(0f, -205f), new Vector2(650f, 82f));
        SetTop(pHome.transform, "Subtitle_Header", new Vector2(0f, -278f), new Vector2(920f, 44f));

        Transform cardProgTr = pHome.transform.Find("Card_ProgresPaspor");
        if (cardProgTr != null)
        {
            SetTop(pHome.transform, "Card_ProgresPaspor", new Vector2(0f, -476f), new Vector2(940f, 212f));

            Image imgCard = cardProgTr.GetComponent<Image>();
            if (imgCard != null) imgCard.color = new Color(0.42f, 0.31f, 0.23f, 0.62f);

            Outline outCard = cardProgTr.GetComponent<Outline>();
            if (outCard != null)
            {
                outCard.effectColor = new Color(0.90f, 0.82f, 0.73f, 0.92f);
                outCard.effectDistance = new Vector2(2.5f, -2.5f);
            }
        }

        Transform sheetTr = pHome.transform.Find("Body_Krem_Sheet");
        if (sheetTr != null)
        {
            RectTransform rtSheet = sheetTr.GetComponent<RectTransform>();
            rtSheet.anchorMin = new Vector2(0f, 0f);
            rtSheet.anchorMax = new Vector2(1f, 1f);
            rtSheet.pivot = new Vector2(0.5f, 0.5f);
            rtSheet.offsetMin = new Vector2(0f, 0f);
            rtSheet.offsetMax = new Vector2(0f, -658f);

            Image imgSheet = sheetTr.GetComponent<Image>();
            if (imgSheet != null)
            {
                imgSheet.sprite = BuatTopRoundedBersih(256, 256, 68);
                imgSheet.type = Image.Type.Sliced;
            }

            Outline outSheet = sheetTr.GetComponent<Outline>();
            if (outSheet != null) DestroyImmediate(outSheet);

            Transform shadowTr = sheetTr.Find("Btn_Scan_Shadow");
            if (shadowTr != null)
            {
                SetTop(sheetTr, "Btn_Scan_Shadow", new Vector2(0f, -132f), new Vector2(940f, 160f));
                Image imgShadow = shadowTr.GetComponent<Image>();
                if (imgShadow != null) imgShadow.color = new Color(0.36f, 0.19f, 0.11f, 0.85f);
            }

            Transform btnTr = sheetTr.Find("Btn_ScanKartuSekarang");
            if (btnTr != null)
            {
                SetTop(sheetTr, "Btn_ScanKartuSekarang", new Vector2(0f, -128f), new Vector2(940f, 160f));
                Transform assetScan = btnTr.Find("Asset_ScanKartuSekarang");
                if (assetScan != null)
                {
                    RectTransform rtAsset = assetScan.GetComponent<RectTransform>();
                    rtAsset.anchoredPosition = new Vector2(-15f, 0f);
                    rtAsset.sizeDelta = new Vector2(840f, 126f);
                }
            }

            SetTop(sheetTr, "Section_Title_Sprite", new Vector2(-215f, -345f), new Vector2(510f, 46f));
            SetTop(sheetTr, "Section_Title",        new Vector2(-195f, -345f), new Vector2(550f, 56f));
            SetTop(sheetTr, "Btn_LihatSemua",       new Vector2(355f, -345f),  new Vector2(230f, 56f));

            SetTop(sheetTr, "Scroll_PasportKuliner", new Vector2(0f, -750f), new Vector2(1080f, 700f));
        }

        Transform batikTr = pHome.transform.Find("Header_Batik_Pattern");
        if (batikTr != null)
        {
            RectTransform rtBatik = batikTr.GetComponent<RectTransform>();
            rtBatik.anchorMin = new Vector2(0f, 0.50f);
            rtBatik.offsetMin = Vector2.zero;
        }

        EditorUtility.SetDirty(pHome);
        Debug.Log("TopHeaderExactFixer selesai diterapkan (garis tipis 1px dihapus & jarak presisi)!");
    }

    private static void SetTop(Transform parent, string childName, Vector2 pos, Vector2 size)
    {
        Transform tr = parent.Find(childName);
        if (tr != null)
        {
            RectTransform rt = tr.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 1f);
            rt.anchorMax = new Vector2(0.5f, 1f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            EditorUtility.SetDirty(rt);
        }
    }

    private static Sprite BuatTopRoundedBersih(int w, int h, int r)
    {
        Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.filterMode = FilterMode.Bilinear;

        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                float alpha = 1f;
                if (y >= h - 1)
                {
                    alpha = 0f;
                }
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
        return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, new Vector4(r, 0, r, r));
    }
}
#endif