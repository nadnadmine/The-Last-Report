# LAPORAN PENGUJIAN GAME (TESTING REPORT)
## THE LAST REPORT — *Historical Mystery Visual Novel*

---

## 1. Informasi Proyek & Identitas

| Keterangan | Detail |
|---|---|
| **Judul Game** | **The Last Report** |
| **Genre** | 2D Visual Novel / Historical Mystery Investigation *(Non-2D Side-scrolling)* |
| **Engine & Versi** | Unity `2022.3.62f3` (Universal 2D / URP) |
| **Mata Kuliah** | Pengembangan Aplikasi Permainan |
| **Semester / SKS / Kelas** | Semester 5 / 3 SKS / Kelas A |
| **Dosen Pengampu** | I Wayan Rangga Pinastawa, M.Kom. |
| **Link Game (WebGL)** | `[Isi URL game yang sudah di-deploy, mis. https://username.itch.io/the-last-report]` |
| **Link Repository GitHub** | `https://github.com/nadnadmine/The-Last-Report` *(opsional)* |
| **Tanggal Pengujian** | `[Isi tanggal testing, mis. 18 Desember 2026]` |
| **Penguji (Tester)** | `[Isi nama penguji]` |

### Tim Pengembang
| No | Nama Anggota | NIM | Peran |
|----|--------------|-----|-------|
| 1 | Amanda Puspitarina | `[Isi NIM]` | `[Isi peran]` |
| 2 | Marselia Yura Alinski | `[Isi NIM]` | `[Isi peran]` |
| 3 | Gina Roselia | `[Isi NIM]` | `[Isi peran]` |
| 4 | Rakha Aqilatha Farid | `[Isi NIM]` | `[Isi peran]` |
| 5 | Nadia Jasmine Aulia | `[Isi NIM]` | `[Isi peran]` |
| 6 | Najwa Azahra Putri | `[Isi NIM]` | `[Isi peran]` |

---

## 2. Deskripsi Singkat Game & Alur Permainan

**The Last Report** adalah game 2D Visual Novel berlatar Batavia tahun 1808 pada masa pemerintahan Gubernur Jenderal Herman Willem Daendels. Pemain berperan sebagai asisten administrasi yang harus menyelidiki ketidaksesuaian pada dua laporan pembangunan jalan pos Semarang (**Laporan A / `LP-A/1808`** dan **Laporan B / `LP-B/1808`**) dengan membandingkannya terhadap empat dokumen arsip pendukung (**Surat Referensi Pengiriman Logistik**, **Catatan Pengeluaran Proyek Jalan Pos**, **Daftar Petugas Proyek Jalan Pos**, dan **Catatan Verifikasi Segel Administrasi**).

Alur permainan berjalan dalam 4 fase waktu otomatis:
1. **Morning (`PAGI`)** — Dialog pengantar + pilihan Trust #1 (`+0`/`+1`), investigasi awal (3 dokumen tersedia) hingga menemukan `CLUE_DATE`.
2. **Midday (`SIANG`)** — Dialog siang + pilihan Trust #2 (`+0`/`+1`), seluruh 6 dokumen terbuka hingga menemukan seluruh 4 clue (`CLUE_DATE`, `CLUE_EXPENSE`, `CLUE_WORKERS`, `CLUE_SEAL`).
3. **Afternoon (`SORE`)** — Konfrontasi politik bersama Daendels + pilihan Trust #3 (`+0`/`+1`).
4. **Night (`MALAM`)** — Dialog malam + pilihan Trust #4 (`+0`/`+1`), dilanjutkan **Final Verdict** (drag-and-drop `Laporan A` atau `Laporan B` ke Daendels) yang menentukan **Winner / Failed** serta salah satu dari tiga ending: **The Report**, **The Confidant**, atau **Stay**.

---

## 3. Matriks Pemenuhan Kriteria Penilaian UAS

| No | Kriteria Penilaian | Bobot | Implementasi di Project | Status |
|----|--------------------|------:|-------------------------|--------|
| 1 | **Menerapkan Main Menu** | 5 | Scene `Assets/Scenes/MainMenu/MainMenu.unity` & `MainMenuController.cs` (tombol *Mulai Permainan*, *Cara Bermain*, *Keluar*, BGM & SFX). | `[ ] Lulus / [ ] Revisi` |
| 2 | **Menerapkan Character Movement** | 10 | `CharacterMovementController.cs` pada `DaendelsPortrait` (Main Menu) dan `DaendelsPortraitImage` (Final Verdict): entrance slide, idle breathing/sway, cursor-reactive parallax, dan reaksi mendekat saat kartu diseret ke Drop Zone. | `[ ] Lulus / [ ] Revisi` |
| 3 | **Menerapkan Camera Movement** | 10 | `CameraMovementController.cs` pada `Main Camera`: cursor parallax, ambient drift, dynamic zoom & framing tiap waktu (*Morning–Night*), dan zoom pulse saat clue ditemukan. | `[ ] Lulus / [ ] Revisi` |
| 4 | **Menerapkan Animation** | 15 | Unity `Animator` + `.anim` (`DaendelsAnimator.controller` / `DaendelsIdleBreath.anim`, `PanelPopupAnimator.controller` / `PanelFadePop.anim`), animasi transisi fase (`UiAnimationController.cs`), serta typewriter dialog (`DialogueManager.cs`). | `[ ] Lulus / [ ] Revisi` |
| 5 | **Menerapkan Game Mechanics & Environment Design** | 25 | Investigasi 6 dokumen (`DocumentController.cs`), perbandingan bukti & 4 clue (`EvidenceController.cs`, `ClueTracker.cs`), progresi otomatis (`StoryProgressionController.cs`), Trust 0–4 (`TrustManager.cs`), drag-and-drop Final Verdict (`FinalVerdictController.cs`, `VerdictDraggableCard.cs`, `VerdictDropZone.cs`), HUD status (`GameplayHudController.cs`), dan perubahan background tiap waktu (`SectionBackgroundController.cs`). | `[ ] Lulus / [ ] Revisi` |
| 6 | **Menerapkan Sound (BGM & SFX)** | 10 | `GameplayAudioController.cs`, `MainMenuController.cs`, `EndingPresentationController.cs`, `EvidenceController.cs`: BGM Main Menu, 4 BGM waktu, 3 BGM Ending, serta SFX interaksi (*click, page turn, chime, soft ping, stamp*). | `[ ] Lulus / [ ] Revisi` |
| 7 | **Menerapkan Pause & Resume** | 5 | `PauseMenuController.cs`: tombol `PAUSE` di HUD & tombol keyboard `Esc`, menghentikan `Time.timeScale = 0` dan audio, mengunci input dialog, menyediakan *Lanjutkan*, *Mulai Ulang*, dan *Menu Utama*. | `[ ] Lulus / [ ] Revisi` |
| 8 | **Menerapkan Game Over & Winner** | 5 | `EndingResolver.cs` & `EndingPresentationController.cs`: kondisi **Winner** (`INVESTIGATION COMPLETED` via Laporan B → ending *The Report / The Confidant / Stay*) dan **Failed / Game Over** (`VERDICT INCORRECT` via Laporan A → ending terbaik terkunci). | `[ ] Lulus / [ ] Revisi` |
| 9 | **Kesesuaian Implementasi dengan GDD** | 15 | Kesesuaian narasi Batavia 1808, 6 dokumen (`LP-A/1808` s.d. `VS-1808`), aturan Morning/Midday, Trust 0–4, dan 3 ending sesuai GDD UTS. | `[ ] Lulus / [ ] Revisi` |
| **Bonus** | **Genre selain 2D Side-scrolling** | **+50** | Genre **2D Visual Novel / Historical Mystery Investigation**. | `[ ] Terpenuhi` |

---

## 4. Lingkungan Pengujian (Test Environment)

| Komponen | Spesifikasi |
|---|---|
| **Platform Uji 1** | Unity Editor `2022.3.62f3` (Windows) — Resolusi `1920×1080` (16:9) |
| **Platform Uji 2** | Web Browser (`[Chrome / Edge / Firefox]`) via Link WebGL (`[Isi URL]`) |
| **Resolusi Layar** | `[1920×1080 / Fullscreen]` |
| **Perangkat** | `[Laptop / PC — OS, CPU, RAM]` |

---

## 5. Rencana & Hasil Pengujian Fungsional (Test Cases)

> **Petunjuk Pengisian:** Beri tanda **PASS** jika hasil aktual sesuai dengan hasil yang diharapkan, atau **FAIL** beserta catatan pada kolom *Temuan / Catatan*.

### A. Main Menu & Navigasi
| ID | Skenario Uji | Langkah Pengujian | Hasil yang Diharapkan | Hasil Aktual | Status |
|---|---|---|---|---|---|
| **MM-01** | Tampilan awal Main Menu | Jalankan game / buka link game | Scene `MainMenu` terbuka; background ruang kerja, judul `THE LAST REPORT`, tombol `MULAI PERMAINAN`, `CARA BERMAIN`, `KELUAR`, dan BGM menyala. | `[Isi hasil]` | `[PASS / FAIL]` |
| **MM-02** | Panel Cara Bermain | Klik `CARA BERMAIN` lalu klik `TUTUP` | Panel panduan muncul rapi dengan SFX klik, lalu tertutup saat `TUTUP` ditekan. | `[Isi hasil]` | `[PASS / FAIL]` |
| **MM-03** | Mulai Permainan | Klik `MULAI PERMAINAN` | Berpindah ke scene gameplay `Gina_CoreSystem_Test`, dimulai dari fase **Morning** (`PAGI`). | `[Isi hasil]` | `[PASS / FAIL]` |

### B. Character Movement, Camera Movement, & Animation
| ID | Skenario Uji | Langkah Pengujian | Hasil yang Diharapkan | Hasil Aktual | Status |
|---|---|---|---|---|---|
| **CM-01** | Gerak karakter Daendels (Main Menu) | Amati Daendels saat masuk Main Menu & gerakkan kursor | Daendels meluncur masuk halus dari kanan, bernapas idle (`DaendelsIdleBreath`), dan bergerak paralaks halus mengikuti kursor. | `[Isi hasil]` | `[PASS / FAIL]` |
| **CM-02** | Reaksi karakter di Drop Zone (Night) | Pada fase Final Verdict, seret kartu ke atas kotak Daendels lalu tarik keluar | Potret Daendels bergerak mendekat dan kotak highlight emas menyala saat kartu berada di atasnya; kembali normal saat keluar. | `[Isi hasil]` | `[PASS / FAIL]` |
| **CAM-01** | Gerak & zoom kamera gameplay | Gerakkan kursor pada fase Morning, temukan clue, dan lanjut ke Midday/Afternoon/Night | Kamera bergeser paralaks halus tanpa menampakkan tepi kosong, melakukan zoom-pulse saat clue ditemukan, serta berubah framing tiap pergantian waktu. | `[Isi hasil]` | `[PASS / FAIL]` |
| **ANM-01** | Transisi animasi antar waktu | Mulai game dan picu perpindahan ke Midday, Afternoon, Night | Muncul overlay fade-in/out dengan judul waktu (*PAGI*, *SIANG*, *SORE*, *MALAM*). | `[Isi hasil]` | `[PASS / FAIL]` |
| **ANM-02** | Animasi pop-up UI & typewriter | Buka dialog dan temukan sebuah clue | Teks dialog tampil bertahap (*typewriter*); `ClueFoundPanel` dan `TrustToastPanel` muncul dengan animasi pop-in. | `[Isi hasil]` | `[PASS / FAIL]` |

### C. Game Mechanics, Investigasi, Trust, & Environment Design
| ID | Skenario Uji | Langkah Pengujian | Hasil yang Diharapkan | Hasil Aktual | Status |
|---|---|---|---|---|---|
| **INV-01** | Investigasi Morning (3 dokumen) | Selesaikan dialog Morning dan periksa daftar dokumen | Hanya 3 dokumen awal yang tampil (`Laporan A`, `Laporan B`, `Surat Referensi`); background `Pagi.png` aktif; HUD menunjukkan `0 / 4`. | `[Isi hasil]` | `[PASS / FAIL]` |
| **INV-02** | Preview & baca dokumen | Klik masing-masing dokumen | Isi teks terbaca jelas, gambar dokumen (`Preserve Aspect`) tampil di kiri, SFX buka kertas berbunyi, dan Trust **tidak** berubah. | `[Isi hasil]` | `[PASS / FAIL]` |
| **INV-03** | Perbandingan gagal / panduan | Bandingkan `Laporan A + Laporan B` | Tidak ada clue tercatat; muncul feedback panduan kontekstual. | `[Isi hasil]` | `[PASS / FAIL]` |
| **INV-04** | Clue Morning (`CLUE_DATE`) | Bandingkan `Laporan A + Surat Referensi Logistik` | `ClueFoundPanel` + SFX chime muncul (`1 / 4`), lalu game otomatis berpindah ke **Midday** dan memutar dialog Midday. | `[Isi hasil]` | `[PASS / FAIL]` |
| **INV-05** | Investigasi Midday (6 dokumen) | Selesaikan dialog Midday | Background berganti `Siang.png`; keenam dokumen kini tampil di daftar arsip. | `[Isi hasil]` | `[PASS / FAIL]` |
| **INV-06** | Lengkapi 4 clue | Bandingkan `Laporan A` dengan `Catatan Pengeluaran`, `Daftar Petugas`, dan `Verifikasi Segel` | Total `Petunjuk: 4 / 4`; game otomatis lanjut ke **Afternoon** (`Sore.jpg`) dan memutar konfrontasi. | `[Isi hasil]` | `[PASS / FAIL]` |
| **INV-07** | Konfrontasi Afternoon → Night | Selesaikan dialog & pilihan konfrontasi Afternoon | Otomatis masuk **Night** (`Malam .png`), memutar dialog malam, lalu membuka panel **Final Verdict**. | `[Isi hasil]` | `[PASS / FAIL]` |
| **TRS-01** | Sistem Trust (0–4) | Pilih opsi empatik (+1) vs opsi formal (+0) pada 4 dialog section | Toast `Trust Daendels +1` & SFX ping muncul saat memilih opsi empatik; HUD terupdate hingga maksimal `4 / 4`. | `[Isi hasil]` | `[PASS / FAIL]` |

### D. Sound (BGM & SFX)
| ID | Skenario Uji | Langkah Pengujian | Hasil yang Diharapkan | Hasil Aktual | Status |
|---|---|---|---|---|---|
| **AUD-01** | BGM per fase & transisi Ending | Mainkan dari Main Menu hingga layar Ending | Musik berbeda sesuai konteks (Menu, Pagi, Siang, Sore, Malam); BGM gameplay berhenti saat BGM Ending dimulai. | `[Isi hasil]` | `[PASS / FAIL]` |
| **AUD-02** | SFX interaksi | Klik tombol, buka dokumen, tambah Trust, temukan clue, serahkan verdict | Terdengar `ui-click`, `paper-page-turn`, `soft-ping`, `clue-found-chime`, dan `stamp-sound`. | `[Isi hasil]` | `[PASS / FAIL]` |

### E. Pause & Resume
| ID | Skenario Uji | Langkah Pengujian | Hasil yang Diharapkan | Hasil Aktual | Status |
|---|---|---|---|---|---|
| **PAU-01** | Aktivasi Pause via tombol & `Esc` | Klik tombol `PAUSE` di HUD atau tekan `Esc` | `PausePanel` muncul, animasi & musik berhenti sementara, UI di belakang tidak dapat diklik. | `[Isi hasil]` | `[PASS / FAIL]` |
| **PAU-02** | Resume (`LANJUTKAN`) | Saat dijeda, klik `LANJUTKAN` atau tekan `Esc` lagi | `PausePanel` tertutup, musik & animasi berlanjut dari posisi terakhir. | `[Isi hasil]` | `[PASS / FAIL]` |
| **PAU-03** | Restart & Main Menu dari Pause | Uji tombol `MULAI ULANG` dan `MENU UTAMA` | Permainan ter-reset bersih ke Morning (`MULAI ULANG`) atau kembali ke `MainMenu` (`MENU UTAMA`). | `[Isi hasil]` | `[PASS / FAIL]` |

### F. Final Verdict, Winner / Game Over, & Replayability
| ID | Skenario Uji | Langkah Pengujian | Hasil yang Diharapkan | Hasil Aktual | Status |
|---|---|---|---|---|---|
| **END-01** | Jalur Failed (`Report A`) | Seret **Laporan Proyek A** ke Daendels | Muncul dialog penolakan, status `VERDICT INCORRECT`, berakhir di **The Report** (*Professional One*) dengan background `Professional.png`. | `[Isi hasil]` | `[PASS / FAIL]` |
| **END-02** | Jalur Winner (`Report B` + Trust `0–1`) | Seret **Laporan Proyek B** dengan Trust 0 atau 1 | Status `INVESTIGATION COMPLETED`, berakhir di **The Report** (*Professional One*) dengan BGM `ending-the-report`. | `[Isi hasil]` | `[PASS / FAIL]` |
| **END-03** | Jalur Winner (`Report B` + Trust `2–3`) | Seret **Laporan Proyek B** dengan Trust 2 atau 3 | Status `INVESTIGATION COMPLETED`, berakhir di **The Confidant** (*Companion One*) dengan background `Confidant.png` & BGM `ending-the-confidant`. | `[Isi hasil]` | `[PASS / FAIL]` |
| **END-04** | Jalur Winner (`Report B` + Trust `4`) | Seret **Laporan Proyek B** dengan Trust 4 | Status `INVESTIGATION COMPLETED`, berakhir di **Stay** (*Beloved One*) dengan background `Beloved.png` & BGM `ending-stay`. | `[Isi hasil]` | `[PASS / FAIL]` |
| **END-05** | Replay (`MULAI PERMAINAN BARU`) | Setelah selesai 1 playthrough (memilih Laporan B), klik `MULAI PERMAINAN BARU` lalu main lagi sampai Final Verdict | Clue, Trust, BGM ending, dan kedua kartu (`Laporan A` & `Laporan B`) kembali utuh di posisi semula tanpa hilang. | `[Isi hasil]` | `[PASS / FAIL]` |
| **END-06** | Kembali ke Menu (`MENU UTAMA`) | Pada layar akhir, klik `MENU UTAMA` | BGM ending berhenti dan kembali ke scene `MainMenu`. | `[Isi hasil]` | `[PASS / FAIL]` |

### G. Pengujian Akses Link WebGL (Non-Unity)
| ID | Skenario Uji | Langkah Pengujian | Hasil yang Diharapkan | Hasil Aktual | Status |
|---|---|---|---|---|---|
| **WEB-01** | Akses URL di browser | Buka link game di browser tanpa Unity | Halaman loading WebGL selesai tanpa error, tampil proporsional (16:9), tombol *Fullscreen* berfungsi. | `[Isi hasil]` | `[PASS / FAIL]` |
| **WEB-02** | Audio di browser | Klik tombol pertama di Main Menu | Audio BGM & SFX berputar normal setelah interaksi klik pertama (kebijakan autoplay browser). | `[Isi hasil]` | `[PASS / FAIL]` |

---

## 6. Kesesuaian Implementasi dengan Game Design Document (GDD)

| Aspek dalam GDD | Implementasi Aktual | Keterangan / Penyesuaian |
|---|---|---|
| Latar waktu & tempat (Batavia, 1808) | Sesuai — 4 fase waktu (`Pagi`, `Siang`, `Sore`, `Malam`) dengan aset visual & audio masing-masing. | `[Tambahkan catatan jika ada detail GDD spesifik]` |
| 6 Dokumen & 4 Clue Investigasi | Sesuai — `REPORT_A`, `REPORT_B`, `REFERENCE_LETTER`, `EXPENSE_RECORD`, `WORKER_LIST`, `SEAL_VERIFICATION`. | `[Sesuai]` |
| Sistem Trust (0–4) | Sesuai — 4 titik pilihan dialog (`+0`/`+1`) sepanjang permainan tanpa memberi Trust saat membuka dokumen. | `[Sesuai]` |
| 3 Branching Ending | Sesuai — `The Report` (`Report A` / Trust 0–1), `The Confidant` (Trust 2–3), `Stay` (Trust 4). | `[Sesuai]` |

---

## 7. Ringkasan Temuan Bug & Perbaikan Sebelum Pengumpulan

| No | Temuan / Masalah | Tindakan Perbaikan | Status |
|----|------------------|--------------------|--------|
| 1 | Raycast tombol perbandingan terhalang & panel Final Verdict belum memblokir klik di belakangnya. | Mengaktifkan raycast blocker pada `FinalVerdictPanel` dan menyembunyikan panel investigasi saat masuk Night. | `Selesai` |
| 2 | Atlas font `Cinzel` & `EB Garamond` berukuran terlalu besar sehingga terlihat pecah/ganda dan kehilangan glyph `—` / `·`. | Menambahkan `CrispFontAssetRepair.cs` (rebuild atlas `72pt Dynamic SDFAA`) serta fallback font TMP. | `Selesai` |
| 3 | Sistem dialog & Trust belum terhubung ke alur Morning–Night serta tidak ada konfrontasi Afternoon. | Membuat `SectionDialogueController.cs` dengan 4 pilihan Trust (`+0`/`+1`) dan auto-advance per waktu. | `Selesai` |
| 4 | Kartu Laporan B menghilang saat memulai permainan baru setelah dipilih pada playthrough sebelumnya. | Memperbarui `VerdictDraggableCard.ResetToHome()` & `FinalVerdictController.cs` untuk memulihkan anchor dan ukuran kartu secara penuh. | `Selesai` |
| 5 | Kriteria UAS Pause, Camera Movement, Animation, dan Character Movement belum tersedia. | Mengimplementasikan `PauseMenuController`, `CameraMovementController`, `UiAnimationController`, `CharacterMovementController`, serta asset `Animator` & `.anim`. | `Selesai` |

---

## 8. Lampiran Screenshot Bukti Pengujian

> *Tempelkan screenshot hasil uji di Unity Editor / WebGL Browser pada masing-masing bagian di bawah ini sebelum dikumpulkan.*

1. **Main Menu & Cara Bermain**
   - `[Sisipkan Screenshot Main Menu]`
2. **Gameplay — Morning / Midday (Panel Dokumen, Clue Found, & HUD)**
   - `[Sisipkan Screenshot Investigasi & Clue Found]`
3. **Gameplay — Dialog Pilihan Trust & Animasi Transisi Waktu**
   - `[Sisipkan Screenshot Dialog & Banner Transisi]`
4. **Pause & Resume Menu**
   - `[Sisipkan Screenshot PausePanel]`
5. **Night — Final Verdict (Drag-and-Drop Laporan A & B + Reaksi Daendels)**
   - `[Sisipkan Screenshot Final Verdict]`
6. **Layar Ending (Game Over / Winner — The Report, The Confidant, Stay)**
   - `[Sisipkan Screenshot Ending Screen]`
7. **Link WebGL Berjalan di Browser**
   - `[Sisipkan Screenshot Game Berjalan di Browser dengan URL terlihat]`

---

## 9. Kesimpulan Pengujian

Berdasarkan hasil pengujian terhadap seluruh modul dan 9 kriteria penilaian UAS mata kuliah **Pengembangan Aplikasi Permainan**, game **The Last Report** dinyatakan:

- **[ ] Layak Dikumpulkan (Seluruh kriteria PASS)**
- **[ ] Perlu Perbaikan Minor** *(sebutkan catatan jika ada)*

**Catatan Tambahan Penguji:**
> `[Tulis ringkasan atau kesan akhir pengujian di sini]`
