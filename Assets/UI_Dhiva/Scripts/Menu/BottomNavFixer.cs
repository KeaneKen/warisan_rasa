#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.Events;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class BottomNavFixer : EditorWindow
{
    [MenuItem("Warisan Rasa/1. Ubah Bottom NavBar Persis Figma")]
    public static void FixBottomNavBar()
    {
        GameObject canvasObj = GameObject.Find("Canvas_WarisanRasa");
        if (canvasObj == null)
        {
            Debug.LogError("Canvas_WarisanRasa tidak ditemukan di scene!");
            return;
        }

        WarisanRasaUIController controller = canvasObj.GetComponent<WarisanRasaUIController>();

        Transform oldNav = canvasObj.transform.Find("Bottom_NavBar");
        if (oldNav != null) DestroyImmediate(oldNav.gameObject);

        Sprite spMenuBeranda = CariSpriteMenu("menu beranda");
        Sprite spMenuScan    = CariSpriteMenu("menu scan");
        Sprite spMenuPasport = CariSpriteMenu("menu pasport");

        GameObject navBar = new GameObject("Bottom_NavBar");
        navBar.transform.SetParent(canvasObj.transform, false);
        RectTransform rtNav = navBar.AddComponent<RectTransform>();
        rtNav.anchorMin = new Vector2(0f, 0f);
        rtNav.anchorMax = new Vector2(1f, 0f);
        rtNav.pivot = new Vector2(0.5f, 0f);
        rtNav.anchoredPosition = Vector2.zero;

        float tinggiAwal = HitungTinggiPresisi(spMenuBeranda, 1080f, 290f);
        rtNav.sizeDelta = new Vector2(0f, tinggiAwal);

        Image imgNav = navBar.AddComponent<Image>();
        imgNav.color = Color.white;
        if (spMenuBeranda != null)
        {
            imgNav.sprite = spMenuBeranda;
            imgNav.preserveAspect = true;
        }

        BottomNavAspectSync sync = navBar.AddComponent<BottomNavAspectSync>();
        sync.targetImage = imgNav;
        sync.targetRect = rtNav;
        sync.referenceWidth = 1080f;

        Button btnBeranda = BuatAreaKlik(navBar.transform, "Hitbox_Beranda", new Vector2(0.00f, 0f), new Vector2(0.35f, 0.78f));
        Button btnScan    = BuatAreaKlik(navBar.transform, "Hitbox_Scan",    new Vector2(0.35f, 0f), new Vector2(0.65f, 1.00f));
        Button btnPasport = BuatAreaKlik(navBar.transform, "Hitbox_Pasport", new Vector2(0.65f, 0f), new Vector2(1.00f, 0.78f));

        if (spMenuBeranda != null)
            UnityEventTools.AddObjectPersistentListener(btnBeranda.onClick, new UnityAction<Sprite>(sync.SetMenuSprite), spMenuBeranda);
        if (spMenuScan != null)
            UnityEventTools.AddObjectPersistentListener(btnScan.onClick, new UnityAction<Sprite>(sync.SetMenuSprite), spMenuScan);
        if (spMenuPasport != null)
            UnityEventTools.AddObjectPersistentListener(btnPasport.onClick, new UnityAction<Sprite>(sync.SetMenuSprite), spMenuPasport);

        if (controller != null)
        {
            controller.bottomNavBar = navBar;
            UnityEventTools.AddPersistentListener(btnBeranda.onClick, controller.BukaHalamanHome);
            UnityEventTools.AddPersistentListener(btnScan.onClick, controller.BukaKameraAR);
            UnityEventTools.AddPersistentListener(btnPasport.onClick, controller.BukaHalamanPaspor);
        }

        navBar.SetActive(true);
        Selection.activeGameObject = navBar;
        Debug.Log("Bottom NavBar presisi sesuai rasio asli gambar Figma!");
    }

    private static float HitungTinggiPresisi(Sprite sp, float lebarTarget, float fallback)
    {
        if (sp == null || sp.rect.width <= 0f) return fallback;
        return Mathf.Round(lebarTarget * (sp.rect.height / sp.rect.width));
    }

    private static Sprite CariSpriteMenu(string nama)
    {
        string[] guids = AssetDatabase.FindAssets(nama + " t:Sprite", new[] { "Assets/UI_Dhiva/Sprites/Menu" });
        if (guids.Length == 0)
            guids = AssetDatabase.FindAssets(nama + " t:Sprite", new[] { "Assets/UI_Dhiva/Sprites" });

        if (guids.Length > 0)
            return AssetDatabase.LoadAssetAtPath<Sprite>(AssetDatabase.GUIDToAssetPath(guids[0]));
        return null;
    }

    private static Button BuatAreaKlik(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(parent, false);
        RectTransform rt = obj.AddComponent<RectTransform>();
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;

        Image img = obj.AddComponent<Image>();
        img.color = new Color(1f, 1f, 1f, 0f);
        return obj.AddComponent<Button>();
    }
}
#endif