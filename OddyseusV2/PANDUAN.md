# Oddyseus V2: Panduan Pasang di Unity

Semua code ada di `Assets/_Game/Scripts`. UI-nya **kamu susun sendiri** di Unity. Tiap script punya slot di Inspector, dan kamu tinggal drag object ke slot itu. Tidak ada UI yang dibuat dari code, kecuali item yang diulang-ulang (pulau di map, baris shop, kartu hero). Item-item itu dibuat dari **prefab yang kamu desain sendiri**.

> **Catatan:** code ini **belum pernah dites di Unity** (Claude tidak bisa menjalankan Unity). Logika game (Core dan Data) sudah dites dengan 1000 run simulasi tanpa error. Bagian UI baru dicek sampai bisa compile.

---

## 0. Isi folder

| Folder | Isi | Pakai UnityEngine? |
|---|---|---|
| `Scripts/Core` | Aturan game: battle, map, run, shop, event | Tidak |
| `Scripts/Data` | Semua angka dan isi: hero, musuh, pack, item, event, ending. **Ubah balance di `Balance.cs`** | Tidak |
| `Scripts/Game` | GameManager, save, audio, settings, GameConfig | Ya |
| `Scripts/UI` | Script untuk UI di 3 scene | Ya |

Tidak ada script yang perlu ditaruh di scene selain yang disebut di bawah. `GameManager` dan `AudioManager` **dibuat otomatis**.

---

## 0b. Setup otomatis untuk Dungeon

Menu **Oddyseus > Build Dungeon Scenes (Map + Battle)** membuat scene Map dan Battle beserta semua prefab di `_Game/Prefabs`, menghubungkan semua slot script, dan mengisi Scene List. **Title dan Lobby tidak disentuh**: dua layar itu kamu desain sendiri (lihat bagian 5b). Tampilan Map/Battle masih kotak polos; ganti sprite, warna, font, ukuran dan posisi sesukamu, tapi **jangan rename object** yang dipakai script. Menjalankan menu ini lagi akan menimpa Map, Battle dan prefab.

Menu **Oddyseus > Extra > Build Example Title + Lobby** hanya contoh untuk dilihat cara script disambungkan, dan **menimpa** Title dan Lobby kamu.

## 1. Buat project baru

1. **Unity Hub** → **New project** → template **Universal 2D** → nama `OddyseusV2` → **Create**.
2. Setelah Unity terbuka, copy folder `_Game` (dari zip atau branch) ke dalam folder `Assets` project. Bisa lewat file manager, atau drag ke jendela **Project**.
3. Tunggu sampai Unity selesai compile. **Console** harus bersih, tanpa error merah.
4. Menu **Window → TextMeshPro → Import TMP Essential Resources** → **Import**.

## 2. GameConfig (tempat semua art dan audio)

1. Di jendela Project, buat folder `Assets/_Game/Resources`.
2. Klik kanan di folder itu → **Create → Oddyseus → Game Config**. Namanya harus persis `GameConfig`.
3. Klik `GameConfig`, lalu isi di Inspector:
   - **Default Portrait / Default Icon / Default Background**: gambar sementara apa saja.
   - **Portraits**: klik **+**, isi `id`, lalu drag sprite-nya. Daftar id:
     - Hero: `odysseus` `eurylochus` `diomedes` `epeius` `polites` `perimedes` `elpenor` `eurybates`
     - Musuh: `sea_raider` `sea_serpent` `storm_harpy` `cicone_warrior` `cicone_archer` `cicone_shaman` `cave_brute` `giant_rat` `rock_thrower` `shade` `bone_warrior` `lost_soul` `wild_boar` `enchanted_wolf` `lotus_eater`
     - Boss: `boss_1` sampai `boss_20` (nomor = nomor Pack di `PackCatalog.cs`)
   - **Node Icons**: `Battle` `Elite` `Event` `Resource` `RestStop` `Boss` `GodRealm` `Unknown`
   - **Backgrounds**: `OpenSea` `CoastalRaid` `Cave` `Underworld` `OpenWilds` `GodRealm`
   - **Pack Art**: `1` sampai `20`
   - **Item Icons**: `food`, id blessing (`apollo` `athena` `ares` `hephaestus` `artemis` `demeter` `hermes` `zeus`), dan id equipment (lihat `ItemCatalog.cs`)
   - **Music** dan **Sound effects**: drag file audio.

Id yang belum punya gambar otomatis memakai gambar Default, jadi tidak perlu diisi semua sekaligus.

> **Penting untuk build Web:** jangan taruh gambar lain di folder `Resources`. Cukup `GameConfig` saja. Hanya gambar yang di-drag ke GameConfig yang ikut masuk build, jadi ukuran build tetap kecil.

## 3. Tiga scene

1. Buat folder `Assets/_Game/Scenes`, lalu klik kanan → **Create → Scene** tiga kali dengan nama **`Title`**, **`Map`**, dan **`Battle`**. Namanya harus persis begitu.
2. **File → Build Profiles → Scene List**: tambahkan ketiganya. **Title harus paling atas.**

### Pengaturan Canvas (lakukan di semua scene)
- Klik kanan di Hierarchy → **UI → Canvas**. EventSystem akan ikut dibuat otomatis.
- Pilih Canvas → komponen **Canvas Scaler** → **UI Scale Mode: Scale With Screen Size**, **Reference Resolution 1920 x 1080**, **Match 0.5**.
- Semua panel (MessagePanel, SettingsPanel, dan lain-lain) harus jadi **anak langsung dari Canvas**. Ini supaya pop-up bisa tampil paling atas.

---

## 4. Prefab yang perlu dibuat

Buat folder `Assets/_Game/Prefabs`. Untuk tiap prefab: buat object di Canvas dulu, tambahkan script-nya (**Add Component** → ketik nama script), isi slot-slotnya, lalu drag object itu ke folder Prefabs, dan hapus object aslinya dari scene.

Slot yang ditulis *(opsional)* boleh dikosongkan.

| Prefab | Script | Isi slot |
|---|---|---|
| **HeroCard** | `HeroCard` | Button, Portrait (Image), Name Text, Role Text, Hp Text, Hp Fill (Image dengan **Image Type = Filled**, **Fill Method = Horizontal**), Stamina Text, Selected Mark (misalnya border emas), Disabled Mark (misalnya overlay gelap) |
| **MapNode** | `MapNodeButton` | Button, Icon (Image), Label *(opsional)*, Current Mark (misalnya cincin), Reachable Mark (misalnya glow). Ukuran sekitar 90x90 |
| **MapLine** | *(tanpa script)* | Cukup **UI → Image** putih polos ukuran 10x6. Matikan **Raycast Target** |
| **ShopItemRow** | `ShopItemRow` | Icon, Name Text, Description Text, Price Text, Buy Button, Sold Mark |
| **SkillRow** | `SkillRow` | Button, Name Text, Description Text, Equipped Mark (misalnya centang) |
| **BlessingButton** | `BlessingButton` | Button, Icon, Name Text, Description Text |

Tips Hp Fill: opsi **Image Type** baru muncul kalau **Source Image** sudah diisi. Isi saja dengan sprite bawaan `UISprite` atau gambar putih polos.

Tips: object yang menampung list (`listParent`, `heroListParent`, dan sejenisnya) beri komponen **Vertical Layout Group** atau **Grid Layout Group**, supaya isinya tersusun rapi otomatis.

---

## 5. Scene **Title**

Susun di Canvas:
- Tombol **Continue**, **New Run**, **Settings**, **Quit**
- Text untuk statistik *(opsional)*
- **SettingsPanel**: panel berisi 2 **Slider** (Music, SFX, Min 0, Max 1) dan tombol Close. Tambahkan script `SettingsPanel`.
- **MessagePanel**: panel berisi Title Text, Body Text, dan **3 tombol**. Tambahkan script `MessagePanel`, lalu isi **Buttons** dengan 3 tombol itu (size 3).

Lalu **Create Empty** → beri nama `TitleScreen` → Add Component **`TitleScreen`** → drag tombol-tombol dan panel ke slotnya.

## 5b. Alur scene: Title -> Lobby -> DungeonHub -> Map / Battle (atau Story)

Scene List (urutan): **Title, Lobby, DungeonHub, Map, Battle** (nanti **Story** dari Steven dan Ben).
Menu **Oddyseus > Build Dungeon Scenes** mengisi Scene List sendiri dari scene yang ada.
Pindah layar memakai transisi kelopak bunga dan daun laurel. Transisi ini dibuat otomatis oleh code, jadi tidak perlu dipasang di scene.
Sprite kelopak dari Niksen dimasukkan ke **GameConfig > Transition Petals**.

**Lobby** (`LobbyScreen`): satu ruangan lebar (misalnya 3840x1080) yang bisa digeser ke kiri dan kanan, tanpa karakter.
- **Viewport** (full screen, ada `Rect Mask 2D` + `LobbyPan`) berisi **Room** (lebar) yang memuat semua art dan objek.
- Geser ruangan: arahkan mouse ke strip tipis di tepi layar, drag, tombol panah, atau keyboard A/D dan panah kiri/kanan.
- Objek yang bisa diklik (`HubObject`) memakai Destination **Exit** (pintu), **Story** (alat tenun Penelope), **Dungeon** (meja peta), **Almanac** (rak tembikar).
  - Slot **Show On Hover** = outline/glow + label. Beri Canvas Group supaya muncul dengan fade.
  - Slot **Press Sound** = suara saat diklik.
  - **Precise Click Area** = hanya pixel yang terlihat yang bisa diklik. Butuh Read/Write di Import Settings sprite.
- **Settings** = tombol biasa.
- Keepsake tersembunyi (`TrinketObject`, chapter 1–4) **tidak** menyala saat di-hover. Saat diklik, satu baris teks muncul di caption box.
- Rahasia: tekan 4 keepsake sesuai urutan cerita (1, 2, 3, 4) untuk membuka hero **Nobody**.
- **Waktu**: `TimeOfDayArt` pada Image mengganti sprite pagi (05–12), siang (12–18) dan malam (18–05) mengikuti jam komputer pemain. Slot "only Night" dan sejenisnya bisa menyalakan lampu, bulan, dan lainnya hanya pada waktu tertentu. Untuk tes: **Oddyseus > Extra > Time of Day**.

**DungeonHub** (`DungeonHubScreen`, gaya Mirror Dungeon Limbus):
- Kiri: tombol **Achievements**, **Armory**, **Maps**.
- Tengah: art perjalanan.
- Kanan: title pemain, status, rekor, tombol **Set Sail / Continue**, dan **Abandon**.
- Kiri atas: **Back** ke meja peta di Lobby.
- Layar Armory dan Maps menampilkan yang belum ditemukan sebagai siluet hitam dengan nama "???".

Contoh jadi (kotak polos, semua slot sudah terisi) bisa dibuat dengan menu **Oddyseus > Extra > Build Example Lobby** atau **Build Example Dungeon Hub**. Menu ini MENIMPA scene tersebut.

Menu untuk tes:
- **Oddyseus > Extra > Test: Clear Story Chapters 1-4** memunculkan 4 trinket.
- **Oddyseus > Extra > Reset Progress** menghapus achievement, penemuan dan unlock.

Untuk tim Story: panggil `Oddyseus.Game.SaveSystem.CompleteChapter(n);` saat chapter n selesai.

## 6. Scene **Map**

Susun di Canvas:
1. **TopBar**: object dengan script `TopBar` dan 6 Text: Floor, Pack, Men, Food, Gold, Blessings.
2. **MapArea**: object kosong (RectTransform) yang menutupi area map, misalnya stretch dengan jarak 150 px dari atas. Tambahkan script `MapView`:
   - Content = MapArea itu sendiri
   - Node Prefab = **MapNode**
   - Line Prefab = **MapLine**
3. Tombol **Crew**, **Settings**, **Menu**.
4. Panel-panel berikut (tiap panel = anak Canvas, beri background gelap supaya menutupi map):
   - **PackSelectPanel** (`PackSelectPanel`): Header Text + **3 PackCard**. PackCard = object dengan script `PackCard`, isinya Button, Art, Name Text, Boss Text, Description Text.
   - **EventPanel** (`EventPanel`): Title Text, Body Text, **3 Choice Buttons**.
   - **ShopPanel** (`ShopPanel`): Gold Text, Info Text, List Parent (dengan Vertical Layout Group), Row Prefab = **ShopItemRow**, Leave Button.
   - **CrewPanel** (`CrewPanel`): Hero List Parent + Hero Card Prefab = **HeroCard**, Hero Name Text, Hero Info Text, Loadout Text, Skill List Parent + Skill Row Prefab = **SkillRow**, Equipment Text, Blessing Text, Close Button.
   - **RunEndPanel** (`RunEndPanel`): Title Text, Body Text, Stats Text, Epilogue Text (nasib tiap hero), New Ending Mark *(opsional, misalnya badge "NEW!")*, Endings Found Text *(opsional)*, Menu Button.
   - **SettingsPanel** dan **MessagePanel**: sama seperti di scene Title. Bisa copy-paste dari scene Title.
5. **Create Empty** → `MapScreen` → Add Component **`MapScreen`** → isi semua slot.

Urutan anak di Canvas: TopBar, MapArea, dan tombol-tombol di atas, lalu panel-panel di bawahnya. Semua panel boleh aktif atau tidak aktif di editor, karena script akan menyembunyikannya sendiri.

## 7. Scene **Battle**

Susun di Canvas:
1. **Background** (Image full screen) dan **Title Text**.
2. **4 HeroSlot** di kiri dan **5 EnemySlot** di kanan. Tiap slot pakai script `UnitSlot`, isinya Button, Portrait, Name Text, Hp Text, Hp Fill (Filled), Status Text, Popup Text (text besar di atas portrait), Turn Mark (misalnya panah), Target Mark (misalnya kotak merah), Standoff Mark *(opsional, untuk slot musuh: tanda sailor terjebak)*, dan Canvas Group *(opsional)*. Buat satu slot dulu, jadikan prefab, lalu duplikat.
3. **4 SkillButton** di bawah (script `SkillButton`: Button, Name Text, Description Text, Selected Mark) dan 1 tombol **Blessing**.
4. Text **Turn**, **Turn Order**, dan **Log** (log: rata kiri, sekitar 6 baris).
5. **BlessingPanel**: panel dengan List Parent (Vertical Layout Group) dan tombol Cancel.
6. **PrepPanel**: panel penuh berisi List Parent (Grid Layout Group untuk HeroCard), Info Text, dan tombol **Fight**.
7. **MessagePanel** (sama seperti sebelumnya).
8. **Create Empty** → `BattleScreen` → Add Component **`BattleScreen`** → isi slot. Prep Panel dan Blessing Panel diisi object panelnya, Hero Card Prefab = **HeroCard**, Blessing Button Prefab = **BlessingButton**.

---

## 8. Cara main (alur yang sudah ada di code)

Title → New Run → pilih 1 dari 3 Pack → map 9 pulau (Battle, ?, Event, Resource, Rest Stop, Elite, God Realm, Boss) → kalahkan Boss → Floor berikutnya → setelah 4 Floor kamu sampai di Ithaca dan dapat ending (Good, True, atau Normal).

- **Battle**: pilih sampai 4 hero. Yang ikut bertarung -1 Stamina, yang tinggal di kapal +1 Stamina. Tiap battle makan 1 Food. Urutan giliran berdasarkan roll Speed. Klik skill, lalu klik target.
- **Blessing**: dipakai sebagai aksi di battle. Sekali pakai, dan Stamina hero yang terkena jadi 0.
- **Ending**: ditentukan oleh siapa yang masih hidup saat sampai di Ithaca. Good = semua 8 hero hidup dan minimal 15 Men, True = hanya Odysseus yang hidup, Normal = di antaranya. Pemain tidak diberi tahu ending mana yang akan didapat. Ending yang sudah ditemukan tersimpan dan ditampilkan di Title.
- **Crew (Men)**: mulai 20 Men dan tidak bisa bertambah. Setiap akhir round kru beraksi sendiri: menyerang musuh acak, mem-buff hero acak, atau blunder. Blunder = seorang sailor terjebak **standoff** dengan satu musuh (slot musuh menampilkan Standoff Mark); bunuh musuh itu sebelum round berikutnya selesai, kalau tidak sailor itu mati. Kru lapar (Food 0) lebih sering blunder. Good Ending butuh semua hero hidup dan minimal 15 Men.
- **Informasi sengaja samar** (gaya Darkest Dungeon): HP musuh hanya berupa kata (Healthy, Wounded, Bloodied, Near death), deskripsi skill dan item tanpa angka, hasil event tanpa angka, urutan giliran tidak ditampilkan, dan map hanya terlihat 2 kolom ke depan (`Balance.ScoutRange`). Angka sebenarnya ada di folder `Data`.
- **Kalah**: kalah di battle biasa tidak langsung game over, tapi hero yang gugur hilang permanen. Run berakhir kalau Men = 0, Odysseus gugur, atau semua hero gugur.
- **Save otomatis** setiap pindah pulau dan setelah battle. **Continue** di Title melanjutkan run.

## 9. Checklist tes

- [ ] Console bersih setelah copy folder `_Game`
- [ ] Play di **Title**: New Run membuka scene Map
- [ ] Pack select muncul dengan 3 pilihan, klik salah satu lalu map muncul
- [ ] Pulau kolom pertama berdenyut dan bisa diklik, pulau lain tidak bisa
- [ ] Battle: prep panel muncul, Fight jalan, giliran musuh berjalan sendiri, angka damage muncul
- [ ] Skill single target: target berkotak merah, klik target lalu aksi terjadi
- [ ] Menang lalu Continue kembali ke Map, garis ke pulau tadi berwarna emas
- [ ] Event / Resource: pilihan muncul, hasilnya mengubah Food, Gold, atau Men di TopBar
- [ ] Rest Stop: Rest memulihkan HP, Shop bisa beli dan Leave menutupnya
- [ ] Crew: bisa ganti skill (maksimal 4)
- [ ] Menu ke Title lalu Continue: posisi di map sama
- [ ] Kalahkan Boss: Floor 2 lalu muncul Pack select baru
- [ ] Settings: slider mengubah volume

Kalau ada error, kirim screenshot **Console** (klik error-nya supaya detail lengkapnya muncul).

## 10. Mengubah isi game

| Mau ubah | File |
|---|---|
| Angka balance (Food awal, harga, damage scaling, dan lain-lain) | `Data/Balance.cs` |
| Hero dan skill | `Data/HeroCatalog.cs` |
| Musuh, boss, encounter | `Data/EnemyCatalog.cs` |
| 20 Pack | `Data/PackCatalog.cs` |
| Equipment dan Blessing | `Data/ItemCatalog.cs` |
| Event dan Resource | `Data/EventCatalog.cs` |
| Ending | `Data/EndingCatalog.cs` |

Setelah mengubah angka, kamu bisa cek balance tanpa Unity dengan simulator:
```
mcs -out:sim.exe Tools/Simulator/Simulator.cs $(find Assets/_Game/Scripts/Core Assets/_Game/Scripts/Data -name "*.cs")
mono sim.exe 500
```
(Di Linux Mint perlu install dulu: `sudo apt install mono-mcs`.)
