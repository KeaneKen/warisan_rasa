using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class WarisanRasaUIController : MonoBehaviour
{
    [Header("Panel Utama")]
    public GameObject panelHome;
    public GameObject panelPaspor;
    public GameObject bottomNavBar;
    public Sprite spriteNavPaspor; // Gambar nav bar saat halaman Pasport dibuka dari scene AR

    [Header("State Riwayat Scan")]
    public GameObject emptyStateRiwayat;
    public GameObject scrollPasportKuliner;

    [Header("Progres Pasport Kuliner")]
    public RectTransform progressFillPaspor;
    public TextMeshProUGUI txtCountPaspor;
    public Text txtCountPasporLegacy; // Untuk Label_Count yang pakai UI.Text biasa

    [Header("Nama Scene Kamera AR (Opsional)")]
    public string namaSceneAR = "ARCameraScene";

    private FoodDatabase database;
    private readonly string[] pasporIds = { "coto", "konro", "jalangkote", "pisang_ijo", "pisang_epe" };

    private void Awake()
    {
        database = Resources.Load<FoodDatabase>(FoodDatabase.ResourceName);
        if (database == null)
        {
            Debug.LogWarning("FoodDatabase tidak ditemukan di Resources!");
        }
    }

   private void Start()
    {
        string targetTab = PlayerPrefs.GetString("TargetTab", "Home");
        if (targetTab == "Paspor")
        {
            BukaHalamanPaspor();

            BottomNavAspectSync navSync = bottomNavBar != null ? bottomNavBar.GetComponent<BottomNavAspectSync>() : null;
            if (navSync != null) navSync.SetMenuSprite(spriteNavPaspor);
        }
        else
        {
            BukaHalamanHome();
        }

        PlayerPrefs.DeleteKey("TargetTab"); // Hapus supaya buka awal tetap ke Beranda
        UpdateRiwayatScanState();
        UpdateProgresPaspor();
    }

    private void OnEnable()
    {
        if (database == null)
            database = Resources.Load<FoodDatabase>(FoodDatabase.ResourceName);
        UpdateRiwayatScanState();
        UpdateProgresPaspor();
    }

    public void BukaHalamanHome()
    {
        if (panelHome != null) panelHome.SetActive(true);
        if (panelPaspor != null) panelPaspor.SetActive(false);
        UpdateRiwayatScanState();
        UpdateProgresPaspor();
    }

    public void BukaHalamanPaspor()
    {
        if (panelHome != null) panelHome.SetActive(false);
        if (panelPaspor != null) panelPaspor.SetActive(true);
    }

    private int HitungJumlahDicentang()
    {
        int count = 0;
        foreach (string id in pasporIds)
        {
            if (PlayerPrefs.GetInt("paspor_" + id, 0) == 1)
                count++;
        }
        return count;
    }

    // Riwayat Scan tetap terpisah (sinkron dengan menu Scan / PassportStorage, bukan centang Pasport)
    public void UpdateRiwayatScanState()
    {
        int jumlahDicicip = (database != null) ? PassportStorage.CountEaten(database) : 0;
        bool adaRiwayat = jumlahDicicip > 0;

        if (emptyStateRiwayat != null)
        {
            emptyStateRiwayat.SetActive(!adaRiwayat);
            if (scrollPasportKuliner != null)
                scrollPasportKuliner.SetActive(adaRiwayat);
        }
        else if (scrollPasportKuliner != null)
        {
            scrollPasportKuliner.SetActive(true);
        }
    }

    // Progres "X dari 5" & Progress Bar sinkron dengan centang/un-centang di halaman Pasport
    public void UpdateProgresPaspor()
    {
        int total = pasporIds.Length;
        int jumlah = Mathf.Clamp(HitungJumlahDicentang(), 0, total);
        string label = $"{jumlah} dari {total}";

        if (txtCountPaspor != null)
            txtCountPaspor.text = label;

        if (txtCountPasporLegacy != null)
            txtCountPasporLegacy.text = label;

        if (progressFillPaspor != null)
        {
            float ratio = Mathf.Clamp01(jumlah / (float)total);
            progressFillPaspor.anchorMin = new Vector2(0f, 0f);
            progressFillPaspor.anchorMax = new Vector2(ratio, 1f);
            progressFillPaspor.offsetMin = Vector2.zero;
            progressFillPaspor.offsetMax = Vector2.zero;
        }
    }

    public void BukaKameraAR()
    {
        Debug.Log("Tombol Scan Kartu Sekarang ditekan!");

        if (!string.IsNullOrEmpty(namaSceneAR) && Application.CanStreamedLevelBeLoaded(namaSceneAR))
        {
            SceneManager.LoadScene(namaSceneAR);
        }
        else
        {
            Debug.LogWarning($"Scene '{namaSceneAR}' belum ada di Build Settings.");
        }
    }

    [ContextMenu("Reset Semua Status Paspor")]
    public void ResetSemuaData()
    {
        PassportStorage.ResetAll();
        foreach (string id in pasporIds)
        {
            PlayerPrefs.DeleteKey("paspor_" + id);
        }
        PlayerPrefs.Save();

        UpdateRiwayatScanState();
        UpdateProgresPaspor();
        Debug.Log("Semua status paspor berhasil di-reset ke 0.");
    }
}