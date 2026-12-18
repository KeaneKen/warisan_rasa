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
| `PassportStorage.HasEaten("coto")` | `true` kalau sudah ditandai |
| `PassportStorage.CountEaten(database)` | Jumlah makanan yang sudah dimakan, misalnya "2 dari 5" |
| `PassportStorage.GetEatenFoods(database)` | `List<FoodData>` yang sudah dimakan, urut seperti `database.foods` |
| `PassportStorage.ResetAll()` | Menghapus semua status paspor |
