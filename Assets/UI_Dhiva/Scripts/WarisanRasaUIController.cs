using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[System.Serializable]
public class MakananData
{
    public string id;
    public string nama;
    public string asalDaerah;
    public string kategori;
    [TextArea(3, 6)] public string deskripsi;
    public Sprite gambar;
    public bool sudahDiscan;
}

public class WarisanRasaUIController : MonoBehaviour
{
    [Header("Panel halaman")]
    public GameObject panelSplash;
    public GameObject panelHome;
    public GameObject panelDaftarMakanan;
    public GameObject panelDetailMakanan;
    public GameObject panelPaspor;
    public GameObject bottomNavBar;

    [Header("Elemen detail")]
    public Image detailGambar;
    public Text detailNamaText;
    public Text detailAsalText;
    public Text detailDeskripsiText;
    public Text detailStatusText;

    [Header("Data kuliner")]
    public List<MakananData> daftarMakanan = new List<MakananData>();

    private void Start()
    {
        if (daftarMakanan == null || daftarMakanan.Count == 0)
            IsiDataDummyDefault();

        if (panelHome != null)
            BukaHalamanHome();
    }

    private void IsiDataDummyDefault()
    {
        daftarMakanan = new List<MakananData>
        {
            new MakananData { id="pisang_epe", nama="Pisang Epe", asalDaerah="Makassar, Sulawesi Selatan",
                kategori="Jajanan Tradisional", deskripsi="Pisang kepok dibakar, dipipihkan, lalu disiram saus gula merah khas Makassar.", sudahDiscan=true },
            new MakananData { id="pisang_ijo", nama="Es Pisang Ijo", asalDaerah="Makassar, Sulawesi Selatan",
                kategori="Hidangan Penutup", deskripsi="Pisang dibalut adonan tepung beras berwarna hijau pandan, disajikan dengan bubur sumsum.", sudahDiscan=true },
            new MakananData { id="coto_makassar", nama="Coto Makassar", asalDaerah="Makassar, Sulawesi Selatan",
                kategori="Hidangan Utama", deskripsi="Hidangan berkuah rempah dengan potongan daging sapi dan kacang tanah sangrai.", sudahDiscan=true },
            new MakananData { id="jalangkote", nama="Jalangkote", asalDaerah="Makassar, Sulawesi Selatan",
                kategori="Kudapan", deskripsi="Pastel khas Makassar dengan isian sayuran dan daging, dinikmati bersama sambal cair.", sudahDiscan=false },
            new MakananData { id="pallubasa", nama="Pallubasa", asalDaerah="Makassar, Sulawesi Selatan",
                kategori="Hidangan Utama", deskripsi="Olahan daging sapi berkuah rempah dengan taburan kelapa sangrai.", sudahDiscan=false }
        };
    }

    private void SembunyikanSemuaPanel()
    {
        if (panelSplash != null) panelSplash.SetActive(false);
        if (panelHome != null) panelHome.SetActive(false);
        if (panelDaftarMakanan != null) panelDaftarMakanan.SetActive(false);
        if (panelDetailMakanan != null) panelDetailMakanan.SetActive(false);
        if (panelPaspor != null) panelPaspor.SetActive(false);
    }

    public void BukaHalamanSplash()
    {
        SembunyikanSemuaPanel();
        if (panelSplash != null) panelSplash.SetActive(true);
        if (bottomNavBar != null) bottomNavBar.SetActive(false);
    }

    public void BukaHalamanHome()
    {
        SembunyikanSemuaPanel();
        if (panelHome != null) panelHome.SetActive(true);
        if (bottomNavBar != null) bottomNavBar.SetActive(true);
    }

    public void BukaHalamanDaftarMakanan()
    {
        SembunyikanSemuaPanel();
        if (panelDaftarMakanan != null) panelDaftarMakanan.SetActive(true);
        if (bottomNavBar != null) bottomNavBar.SetActive(true);
    }

    public void BukaHalamanPaspor()
    {
        SembunyikanSemuaPanel();
        if (panelPaspor != null) panelPaspor.SetActive(true);
        if (bottomNavBar != null) bottomNavBar.SetActive(true);
    }

    public void BukaDetailMakanan(int index)
    {
        if (daftarMakanan == null || index < 0 || index >= daftarMakanan.Count) return;

        MakananData data = daftarMakanan[index];
        SembunyikanSemuaPanel();
        if (panelDetailMakanan != null) panelDetailMakanan.SetActive(true);
        if (bottomNavBar != null) bottomNavBar.SetActive(false);

        if (detailNamaText != null) detailNamaText.text = data.nama;
        if (detailAsalText != null) detailAsalText.text = data.asalDaerah;
        if (detailDeskripsiText != null) detailDeskripsiText.text = data.deskripsi;
        if (detailGambar != null)
        {
            detailGambar.sprite = data.gambar;
            detailGambar.preserveAspect = true;
            detailGambar.enabled = data.gambar != null;
        }
        if (detailStatusText != null)
            detailStatusText.text = data.sudahDiscan ? "Sudah tercatat di paspor" : "Belum di-scan";
    }

    public void BukaKameraAR()
    {
        Debug.Log("[Warisan Rasa] Tombol Scan ditekan. Hubungkan fungsi ini ke scene AR tim.");
    }

    public int HitungKulinerTerkumpul()
    {
        if (daftarMakanan == null) return 0;
        int total = 0;
        foreach (MakananData item in daftarMakanan)
            if (item != null && item.sudahDiscan) total++;
        return total;
    }
}
