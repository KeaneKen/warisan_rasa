# Data makanan dan paspor

## Isi folder

| File | Isi |
|---|---|
| `FoodData.cs` | Data satu makanan. Asset-nya ada di `Assets/Foods/<Food>/<Food>Data.asset` |
| `FoodStep.cs` | Satu langkah, berisi `clipName` dan `caption` |
| `FoodDatabase.cs` | Daftar semua makanan. Asset-nya `Assets/Resources/FoodDatabase.asset` |
| `PassportStorage.cs` | Status "Sudah makan", disimpan di HP lewat `PlayerPrefs` |
| `FoodStepTracker.cs` | Memberi tahu klip mana yang sedang diputar |

## Assembly

Script di folder ini masuk assembly `WarisanRasa.Data` (`WarisanRasa.Data.asmdef`, dengan `autoReferenced` aktif).

- Script biasa (tanpa `.asmdef`) langsung bisa memakai `FoodData`, `FoodDatabase`, `PassportStorage`, dan `FoodStepTracker`.
- Kalau kamu membuat `.asmdef` sendiri, tambahkan `WarisanRasa.Data` ke daftar referensinya.

## Field `FoodData`

| Field | Isi |
|---|---|
| `id` | ID tetap: `coto`, `konro`, `jalangkote`, `pisang_ijo`, `pisang_epe`. Jangan diubah, karena dipakai sebagai kunci paspor |
| `displayName` | Nama yang tampil di layar |
| `shortDescription` | Deskripsi singkat |
| `thumbnail` | Gambar kecil (Sprite). Masih kosong |
| `ingredients` | Daftar bahan |
| `steps` | Daftar `FoodStep`, urut sesuai Timeline |
| `view3DSceneName` | Nama scene 3D view |

`clipName` harus sama persis dengan nama klip di Timeline. `02_Transisi` memang tidak punya caption.

## Untuk Dhiva (daftar dan detail makanan)

Ambil database, lalu tampilkan tiap makanan.

```csharp
FoodDatabase database = Resources.Load<FoodDatabase>(FoodDatabase.ResourceName);

foreach (FoodData food in database.foods)
{
    bool hasEaten = PassportStorage.HasEaten(food.id);
    Debug.Log($"{food.displayName}: {food.shortDescription} (sudah makan: {hasEaten})");
}
```

Untuk halaman detail, cari satu makanan lalu buka scene 3D-nya.

```csharp
FoodData konro = database.FindById("konro");
SceneManager.LoadScene(konro.view3DSceneName);
```

`FindById` mengembalikan `null` kalau ID tidak ada.

## Untuk Siti (caption per langkah dan daftar bahan)

1. Tambahkan `FoodStepTracker` ke objek yang punya `PlayableDirector` (prefab makanan).
2. Isi referensi `food`, `tracker`, dan teks di Inspector.

```csharp
public FoodData food;
public FoodStepTracker tracker;
public TMP_Text captionText;
public TMP_Text ingredientsText;

void Start()
{
    ingredientsText.text = string.Join("\n", food.ingredients);
}

void Update()
{
    captionText.text = food.GetCaption(tracker.GetCurrentClipName());
}
```

`GetCaption` mengembalikan string kosong kalau klip tidak ditemukan.

## Cara pakai `PassportStorage`

| Fungsi | Kegunaan |
|---|---|
| `PassportStorage.MarkAsEaten("coto")` | Dipanggil tombol "Sudah makan" |
| `PassportStorage.UnmarkAsEaten("coto")` | Membatalkan status dan menghapus tanggalnya |
| `PassportStorage.HasEaten("coto")` | `true` kalau sudah ditandai |
| `PassportStorage.CountEaten(database)` | Jumlah makanan yang sudah dimakan, misalnya "2 dari 5" |
| `PassportStorage.GetEatenFoods(database)` | `List<FoodData>` yang sudah dimakan, urut seperti `database.foods` |
| `PassportStorage.GetEatenDate("coto")` | `DateTime?` hari pertama ditandai. `null` kalau belum dimakan atau tanggal tidak ada |
| `PassportStorage.GetEatenDateText("coto")` | Tanggal untuk layar, misalnya "17 Desember 2026". String kosong kalau belum |
| `PassportStorage.ResetAll()` | Menghapus semua status dan tanggal paspor |

Kunci di `PlayerPrefs`:

- `paspor.<id>` berisi `1` kalau sudah dimakan.
- `paspor.<id>.tanggal` berisi tanggal pertama, format `yyyy-MM-dd`. `MarkAsEaten` tidak menimpa tanggal yang sudah ada.

Jangan menulis kunci ini langsung dari script lain. Pakai fungsi di atas.

### Contoh kartu paspor

```csharp
FoodDatabase database = Resources.Load<FoodDatabase>(FoodDatabase.ResourceName);

foreach (FoodData food in database.foods)
{
    bool hasEaten = PassportStorage.HasEaten(food.id);

    nameText.text = food.displayName;
    descriptionText.text = food.shortDescription;
    statusText.text = hasEaten ? "Sudah dicicipi" : "Belum dicicipi";
    dateText.text = PassportStorage.GetEatenDateText(food.id);
    dateText.gameObject.SetActive(hasEaten);
}
```

Progres "X dari 5" memakai `PassportStorage.CountEaten(database)` dan `database.foods.Count`.

### Contoh toggle badge

```csharp
void OnBadgeClicked(FoodData food)
{
    if (PassportStorage.HasEaten(food.id))
    {
        PassportStorage.UnmarkAsEaten(food.id);
    }
    else
    {
        PassportStorage.MarkAsEaten(food.id);
    }

    RefreshCard(food);
}
```

Kalau dibatalkan lalu ditandai lagi, tanggalnya menjadi tanggal hari itu.
