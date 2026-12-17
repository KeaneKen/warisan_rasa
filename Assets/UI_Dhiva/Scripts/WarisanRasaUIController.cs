using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class WarisanRasaUIController : MonoBehaviour
{
    [Header("Panel Utama")]
    public GameObject panelHome;
    public GameObject panelPaspor;
    public GameObject bottomNavBar;

    [Header("State Riwayat Scan")]
    public GameObject emptyStateRiwayat;
    public GameObject scrollPasportKuliner;

    [Header("Progres Pasport Kuliner")]
    public RectTransform progressFillPaspor;
    public TextMeshProUGUI txtCountPaspor;

    // Key PlayerPrefs
    private const string KEY_SUDAH_SCAN = "SUDAH_SCAN";
    private const string KEY_JUMLAH_DICICIP = "JUMLAH_DICICIP";

    // Konfigurasi Progress Bar
    private const int TOTAL_KULINER = 5;
    private const float MAX_BAR_WIDTH = 900f;

    [Header("Nama Scene Kamera AR (Opsional)")]
    public string namaSceneAR = "ARCameraScene";

    private void Start()
    {
        UpdateRiwayatScanState();
        UpdateProgresPaspor();
    }

    /// <summary>
    /// Navigasi Bottom NavBar: Buka Halaman Beranda (Home).
    /// </summary>
    public void BukaHalamanHome()
    {
        if (panelHome != null) panelHome.SetActive(true);
        if (panelPaspor != null) panelPaspor.SetActive(false);
        UpdateRiwayatScanState();
        UpdateProgresPaspor();
    }

    /// <summary>
    /// Navigasi Bottom NavBar: Buka Halaman Pasport Kuliner.
    /// </summary>
    public void BukaHalamanPaspor()
    {
        if (panelHome != null) panelHome.SetActive(false);
        if (panelPaspor != null) panelPaspor.SetActive(true);
    }

    /// <summary>
    /// Mengatur tampilan Empty State vs Filled State (5 kartu) di bagian Riwayat Scan.
    /// </summary>
    public void UpdateRiwayatScanState()
    {
        bool sudahScan = PlayerPrefs.GetInt(KEY_SUDAH_SCAN, 0) == 1;

        if (emptyStateRiwayat != null)
            emptyStateRiwayat.SetActive(!sudahScan);

        if (scrollPasportKuliner != null)
            scrollPasportKuliner.SetActive(sudahScan);
    }

    /// <summary>
    /// Mengatur panjang Progress Bar kuning dan teks hitungan ("0 dari 5" s/d "5 dari 5").
    /// </summary>
    public void UpdateProgresPaspor()
    {
        int jumlah = Mathf.Clamp(PlayerPrefs.GetInt(KEY_JUMLAH_DICICIP, 0), 0, TOTAL_KULINER);

        if (txtCountPaspor != null)
            txtCountPaspor.text = $"{jumlah} dari {TOTAL_KULINER}";

        if (progressFillPaspor != null)
        {
            float width = (jumlah / (float)TOTAL_KULINER) * MAX_BAR_WIDTH;
            progressFillPaspor.sizeDelta = new Vector2(width, progressFillPaspor.sizeDelta.y);
            progressFillPaspor.anchoredPosition = new Vector2(-(MAX_BAR_WIDTH - width) / 2f, 0f);
        }
    }

    /// <summary>
    /// Dipanggil saat tombol "Scan Kartu Sekarang" ditekan.
    /// </summary>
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

    /// <summary>
    /// Helper: panggil ini saat user berhasil mencentang kartu di halaman Pasport.
    /// </summary>
    public void SetJumlahDicicip(int jumlahBaru)
    {
        int clamped = Mathf.Clamp(jumlahBaru, 0, TOTAL_KULINER);
        PlayerPrefs.SetInt(KEY_JUMLAH_DICICIP, clamped);
        PlayerPrefs.Save();
        UpdateProgresPaspor();
    }

    /// <summary>
    /// Helper: panggil ini saat user berhasil scan kartu pertama kali.
    /// </summary>
    public void TandaiSudahScan()
    {
        PlayerPrefs.SetInt(KEY_SUDAH_SCAN, 1);
        PlayerPrefs.Save();
        UpdateRiwayatScanState();
    }

    /// <summary>
    /// Helper untuk testing: reset semua progres kembali ke 0 dan Empty State.
    /// </summary>
    [ContextMenu("Reset Data Progres & Riwayat Scan")]
    public void ResetSemuaData()
    {
        PlayerPrefs.DeleteKey(KEY_SUDAH_SCAN);
        PlayerPrefs.DeleteKey(KEY_JUMLAH_DICICIP);
        PlayerPrefs.Save();
        UpdateRiwayatScanState();
        UpdateProgresPaspor();
        Debug.Log("Data progres & riwayat scan berhasil di-reset ke awal (0 dari 5).");
    }
}