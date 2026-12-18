# LAPORAN PENGUJIAN GAME (TESTING REPORT)
## THE LAST REPORT — *Historical Mystery Visual Novel*

---

## 1. Informasi Proyek & Identitas

| Keterangan | Detail |
|---|---|
| **Judul Game** | **The Last Report** |
| **Genre** | 2D Visual Novel / Historical Mystery Investigation *(Non-2D Side-scrolling)* |
| **Engine & Versi** | Unity WebGL; project lokal `2022.3.62f3` (versi build publik belum diverifikasi independen) |
| **Mata Kuliah** | Pengembangan Aplikasi Permainan |
| **Semester / SKS / Kelas** | Semester 5 / 3 SKS / Kelas A |
| **Dosen Pengampu** | I Wayan Rangga Pinastawa, M.Kom. |
| **Link Game (WebGL)** | https://nadnadmine.itch.io/the-last-report-1 |
| **Link Repository GitHub** | https://github.com/nadnadmine/The-Last-Report |
| **Tanggal Pengujian** | 18 Desember 2026 (WIB) |
| **Penguji (Tester)** | OpenCode — Playwright, pengujian otomatis; belum disahkan QA manusia |
| **Laporan rinci** | [AUTO_TESTING_THE_LAST_REPORT.md](AUTO_TESTING_THE_LAST_REPORT.md) |

### Tim Pengembang

Identitas/peran mengikuti `PLAN.md`.

| No | Nama Anggota | NIM | Peran |
|----|--------------|-----|-------|
| 1 | Amanda Puspitarina | 2410511006 | Lead Writer & Narrative |
| 2 | Marselia Yura Alinski | 2410511008 | Testing & Quality Control |
| 3 | Gina Roselia | 2410511027 | Unity Programmer — Core System |
| 4 | Rakha Aqilatha Farid | 2410511030 | Unity Programmer — Mechanics & UI Integration |
| 5 | Nadia Jasmine Aulia | 2410511045 | Asset & Integration Specialist |
| 6 | Najwa Azahra Putri | 2410511077 | Character Artist |

---

## 2. Deskripsi Singkat Game & Alur Permainan

**The Last Report** adalah game visual novel berlatar Batavia tahun 1808. Pemain membandingkan **Laporan A** dan **Laporan B** dengan Surat Referensi Pengiriman Logistik, Catatan Pengeluaran, Daftar Petugas, dan Verifikasi Segel.

1. **Morning / PAGI:** dialog, pilihan Trust, tiga dokumen, penemuan `CLUE_DATE`.
2. **Midday / SIANG:** enam dokumen dan pelengkapan empat clue.
3. **Afternoon / SORE:** konfrontasi dan pilihan Trust.
4. **Night / MALAM:** pilihan Trust, Final Verdict drag-and-drop, kemudian ending.

Empat playthrough penuh selesai: **B/Trust 4 → Stay**, **B/Trust 0 → The Report**, **B/Trust 2 → The Confidant**, dan **A/Trust 4 → Failed/The Report**. Tidak digunakan cheat atau pengubahan state game.

---

## 3. Matriks Pemenuhan Kriteria Penilaian UAS

**Aturan centang:** Lulus hanya untuk kriteria yang seluruh cakupannya sudah terbukti. Revisi berarti ada temuan atau masih perlu verifikasi, **bukan selalu berarti fitur rusak**. Centang ini bukan nilai/persetujuan dosen.

| No | Kriteria Penilaian | Bobot | Implementasi / Hasil Pengujian | Status |
|----|--------------------|------:|-------------------------------|--------|
| 1 | **Menerapkan Main Menu** | 5 | Menu, panduan, dan mulai game berjalan; BGM/SFX belum diverifikasi. | [ ] Lulus / [x] Revisi — verifikasi audio |
| 2 | **Menerapkan Character Movement** | 10 | Perubahan posisi terlihat; entrance, idle, dan hover Drop Zone belum diverifikasi lengkap. | [ ] Lulus / [x] Revisi — uji lanjutan |
| 3 | **Menerapkan Camera Movement** | 10 | Perubahan framing terlihat; kehalusan dan zoom-pulse belum disahkan. | [ ] Lulus / [x] Revisi — uji lanjutan |
| 4 | **Menerapkan Animation** | 15 | Typewriter/panel/banner tampil; banner transisi menumpuk dengan Clue Found. | [ ] Lulus / [x] Revisi — BUG-WEB-01 |
| 5 | **Menerapkan Game Mechanics & Environment Design** | 25 | Enam dokumen, empat clue, progres empat fase, Trust, verdict, HUD dan latar teruji berjalan. | [x] Lulus / [ ] Revisi |
| 6 | **Menerapkan Sound (BGM & SFX)** | 10 | Pemicu interaksi dijalankan, tetapi suara tidak didengarkan/direkam. | [ ] Lulus / [x] Revisi — belum terverifikasi |
| 7 | **Menerapkan Pause & Resume** | 5 | Pause, blokir input, pembekuan visual, resume/restart/menu berjalan; aspek audio belum diuji. | [ ] Lulus / [x] Revisi — verifikasi audio |
| 8 | **Menerapkan Game Over & Winner** | 5 | Verdict benar/salah dan ketiga ending berhasil dicapai. | [x] Lulus / [ ] Revisi |
| 9 | **Kesesuaian Implementasi dengan GDD** | 15 | Alur inti sesuai deskripsi laporan; PDF GDD asli belum ditelaah menyeluruh. | [ ] Lulus / [x] Revisi — verifikasi GDD |
| **Bonus** | **Genre selain 2D Side-scrolling** | **+50** | Visual Novel / Historical Mystery Investigation; penetapan bonus oleh penilai. | [x] Terpenuhi |

---

## 4. Lingkungan Pengujian (Test Environment)

| Komponen | Spesifikasi |
|---|---|
| **Platform Uji 1** | Unity Editor/Windows tidak diuji pada sesi ini |
| **Platform Uji 2** | Chromium headless `161.0.8219.4`, Playwright `1.66.1`, WebGL itch.io |
| **Resolusi Layar** | `1920×1080`, fullscreen; `document.fullscreenElement` aktif |
| **Perangkat** | macOS `26.6.2`, ARM64; model CPU/RAM tidak dicatat |
| **Rendering** | SwiftShader; bukan benchmark GPU pengguna |
| **Build** | `https://html-classic.itch.zone/html/21584952/Build/WebGL/index.html?v=1797610155` |

**Batas pengujian:** audio belum diverifikasi; detail entrance/idle/hover/zoom-pulse belum disahkan melalui video. Ending pada Trust 1/3 belum diuji. Tidak ada uji browser lain atau GPU nyata.

---

## 5. Rencana & Hasil Pengujian Fungsional (Test Cases)

**Arti centang:** PASS = seluruh aspek skenario terbukti; FAIL = ada penyimpangan; Parsial = sebagian terbukti; Belum = belum ada bukti cukup. Parsial/Belum tidak dihitung sebagai PASS. Skenario tetap mengikuti daftar awal; hasil rinci dan screenshot tersedia pada laporan auto testing.

### A. Main Menu & Navigasi

| ID | Skenario Uji | Langkah Pengujian | Hasil yang Diharapkan | Hasil Aktual | Status |
|---|---|---|---|---|---|
| **MM-01** | Tampilan awal Main Menu | Buka game | Menu, judul, tiga tombol, BGM tampil/aktif | Tampilan lengkap; BGM belum diverifikasi. | [ ] PASS / [ ] FAIL / [x] Parsial |
| **MM-02** | Panel Cara Bermain | Klik Cara Bermain lalu Tutup | Panduan muncul/tertutup, SFX klik | Panel dan Tutup berfungsi; SFX belum diverifikasi. | [ ] PASS / [ ] FAIL / [x] Parsial |
| **MM-03** | Mulai Permainan | Klik Mulai Permainan | Masuk gameplay Morning | PAGI, dialog dan HUD 0/4 tampil; nama scene internal tidak diinspeksi. | [x] PASS / [ ] FAIL |

### B. Character Movement, Camera Movement, & Animation

| ID | Skenario Uji | Langkah Pengujian | Hasil yang Diharapkan | Hasil Aktual | Status |
|---|---|---|---|---|---|
| **CM-01** | Gerak karakter Main Menu | Amati entrance/idle, gerakkan kursor | Slide masuk, breathing, parallax halus | Posisi berubah pada screenshot; entrance/idle/kehalusan belum disahkan. | [ ] PASS / [ ] FAIL / [x] Parsial |
| **CM-02** | Reaksi Drop Zone | Seret kartu ke target lalu keluar | Mendekat, highlight, kembali normal | Drop diterima dan drop di luar memulihkan kartu; hover masuk–keluar belum diverifikasi terpisah. | [ ] PASS / [ ] FAIL / [x] Parsial |
| **CAM-01** | Kamera dan zoom | Gerakkan kursor, temukan clue, lanjut fase | Parallax, zoom-pulse, framing tiap fase | Framing berubah dan sampel tanpa tepi kosong; zoom-pulse/kehalusan belum disahkan. | [ ] PASS / [ ] FAIL / [x] Parsial |
| **ANM-01** | Transisi waktu | Picu pergantian fase | Banner/fade terbaca jelas | Banner SIANG menumpuk dengan Clue Found; BUG-WEB-01. | [ ] PASS / [x] FAIL |
| **ANM-02** | Pop-up dan typewriter | Buka dialog, tambah Trust, temukan clue | Typewriter dan pop-in panel | Teks bertahap dan panel muncul; detail pop-in belum disahkan melalui video. | [ ] PASS / [ ] FAIL / [x] Parsial |

### C. Game Mechanics, Investigasi, Trust, & Environment Design

| ID | Skenario Uji | Langkah Pengujian | Hasil yang Diharapkan | Hasil Aktual | Status |
|---|---|---|---|---|---|
| **INV-01** | Investigasi Morning | Selesaikan dialog Morning | Tiga dokumen, latar pagi, clue 0/4 | Tepat tiga arsip, PAGI dan 0/4 tampil. | [x] PASS / [ ] FAIL |
| **INV-02** | Preview dokumen | Buka keenam dokumen | Teks terbaca, gambar proporsional, Trust tetap, SFX | Enam preview terbuka/tertutup dan Trust tetap 0; SFX belum diverifikasi. | [ ] PASS / [ ] FAIL / [x] Parsial |
| **INV-03** | Perbandingan salah | Bandingkan A + B | Tidak ada clue; panduan tampil | Tetap 0/4 dan diarahkan membandingkan arsip pendukung. | [x] PASS / [ ] FAIL |
| **INV-04** | CLUE_DATE | Bandingkan A + referensi | Clue 1/4, SFX, otomatis Midday | 1/4 dan SIANG/dialog berhasil; overlap visual dan audio belum disahkan. | [ ] PASS / [ ] FAIL / [x] Parsial |
| **INV-05** | Investigasi Midday | Selesaikan dialog Midday | Latar siang dan enam dokumen | Enam arsip tampil pada SIANG. | [x] PASS / [ ] FAIL |
| **INV-06** | Lengkapi empat clue | Bandingkan A + pengeluaran/petugas/segel | 4/4 dan otomatis Afternoon | Ketiga clue diterima, 4/4, masuk SORE/konfrontasi. | [x] PASS / [ ] FAIL |
| **INV-07** | Afternoon → Night | Selesaikan konfrontasi/pilihan | Night, dialog, Final Verdict | MALAM dan kedua kartu verdict tersedia setelah dialog. | [x] PASS / [ ] FAIL |
| **TRS-01** | Trust 0–4 | Pilih empatik/formal pada empat fase | +1/+0, toast dan SFX, maksimum 4 | Jalur Trust 0, 2, 4 dan toast terbukti; SFX belum diverifikasi. | [ ] PASS / [ ] FAIL / [x] Parsial |

### D. Sound (BGM & SFX)

| ID | Skenario Uji | Langkah Pengujian | Hasil yang Diharapkan | Hasil Aktual | Status |
|---|---|---|---|---|---|
| **AUD-01** | BGM fase/ending | Mainkan sampai ending | BGM sesuai konteks, tidak bertumpuk | Pemicu dijalankan; tidak didengarkan/direkam. | [ ] PASS / [ ] FAIL / [x] Belum |
| **AUD-02** | SFX interaksi | Klik, buka arsip, Trust, clue, verdict | Kelima jenis SFX terdengar | Interaksi dijalankan; keluaran/identitas suara belum dinilai. | [ ] PASS / [ ] FAIL / [x] Belum |

### E. Pause & Resume

| ID | Skenario Uji | Langkah Pengujian | Hasil yang Diharapkan | Hasil Aktual | Status |
|---|---|---|---|---|---|
| **PAU-01** | Pause tombol/Esc | Klik Pause dan tekan Esc | Panel tampil, visual/audio berhenti, input terblokir | Kedua cara berfungsi; klik belakang terblokir; dua screenshot jeda identik. Audio belum diuji. | [ ] PASS / [ ] FAIL / [x] Parsial |
| **PAU-02** | Resume | Lanjutkan dan Esc | Panel hilang, permainan/audio berlanjut | Panel tertutup, progres bertahan dan interaksi lanjut; audio belum diuji. | [ ] PASS / [ ] FAIL / [x] Parsial |
| **PAU-03** | Restart/Menu Utama | Klik kedua tombol dari Pause | Reset Morning/kembali ke menu | Reset PAGI, clue/Trust 0; Menu Utama berfungsi. | [x] PASS / [ ] FAIL |

### F. Final Verdict, Winner / Game Over, & Replayability

| ID | Skenario Uji | Langkah Pengujian | Hasil yang Diharapkan | Hasil Aktual | Status |
|---|---|---|---|---|---|
| **END-01** | Failed / A | Seret A ke Daendels | Penolakan, VERDICT INCORRECT, The Report | A pada Trust 4 → Failed/The Report; Stay terkunci. | [x] PASS / [ ] FAIL |
| **END-02** | Winner / B, Trust 0–1 | Seret B pada Trust rendah | Sukses, The Report, BGM terkait | B/Trust 0 → sukses/The Report; Trust 1 dan BGM belum diperiksa. | [ ] PASS / [ ] FAIL / [x] Parsial |
| **END-03** | Winner / B, Trust 2–3 | Seret B pada Trust menengah | Sukses, The Confidant, BGM terkait | B/Trust 2 → sukses/The Confidant; Trust 3 dan BGM belum diperiksa. | [ ] PASS / [ ] FAIL / [x] Parsial |
| **END-04** | Winner / B, Trust 4 | Seret B pada Trust maksimum | Sukses, Stay, BGM terkait | B/Trust 4 → sukses/Stay; BGM belum diperiksa. | [ ] PASS / [ ] FAIL / [x] Parsial |
| **END-05** | Replay | Mulai Permainan Baru, main sampai verdict | Reset Trust/clue/BGM, kedua kartu pulih | Reset dan kartu pulih pada putaran berikut; BGM belum diperiksa. | [ ] PASS / [ ] FAIL / [x] Parsial |
| **END-06** | Kembali ke Menu | Menu Utama pada hasil ending | Menu tampil, BGM ending berhenti | Menu tampil dan bisa mulai lagi; BGM belum diperiksa. | [ ] PASS / [ ] FAIL / [x] Parsial |

### G. Pengujian Akses Link WebGL (Non-Unity)

| ID | Skenario Uji | Langkah Pengujian | Hasil yang Diharapkan | Hasil Aktual | Status |
|---|---|---|---|---|---|
| **WEB-01** | Akses URL/fullscreen | Buka URL, Run game, fullscreen | Memuat tanpa crash, proporsi 16:9, fullscreen bekerja | Empat playthrough selesai, fullscreen 1920×1080, tanpa pageerror/error console; ada warning framebuffer. | [x] PASS / [ ] FAIL |
| **WEB-02** | Audio browser | Interaksi pertama pada menu | BGM/SFX normal setelah klik | Klik dilakukan; audio/autoplay belum didengarkan atau diukur. | [ ] PASS / [ ] FAIL / [x] Belum |

**Rekap 29 skenario:** 9 PASS, 16 Parsial, 1 FAIL, 3 Belum. Dua edge case tambahan pada laporan otomatis lulus: clue duplikat tidak bertambah dan kartu kembali setelah drop di luar target.

---

## 6. Kesesuaian Implementasi dengan Game Design Document (GDD)

| Aspek dalam GDD | Implementasi Aktual | Keterangan / Penyesuaian |
|---|---|---|
| Batavia 1808 dan empat fase | Menu, dialog, HUD dan latar sesuai deskripsi | [x] Teramati; audio tiap fase belum diverifikasi |
| Enam dokumen dan empat clue | Seluruhnya dioperasikan melalui UI | [x] Lulus aspek gameplay |
| Trust 0–4 | Empatik/formal memengaruhi Trust; dokumen tidak menambah Trust | [x] Lulus aspek nilai dan toast; suara belum diverifikasi |
| Tiga ending | The Report, The Confidant, Stay berhasil dicapai | [x] Lulus pencapaian tiga ending; boundary Trust 1/3 belum diuji |
| Audit GDD asli menyeluruh | PDF GDD asli tidak ditelaah pada sesi ini | [ ] Disahkan / [x] Perlu verifikasi lanjutan |

---

## 7. Ringkasan Temuan Bug & Perbaikan Sebelum Pengumpulan

| No | Temuan / Masalah | Tindakan / Hasil | Status |
|----|------------------|-----------------|--------|
| BUG-WEB-01 | Banner SIANG bertumpuk dengan judul/deskripsi Clue Found sesaat setelah A + referensi dibandingkan | Usulan: pisahkan urutan/tata letak clue dan banner; belum ada perubahan kode atau retest perbaikan. [Bukti](QA_Browser/FS-09-date-clue.png) | [x] Open / [ ] Selesai — Minor |
| OBS-AUDIO-01 | 17 pesan “Trying to get length of sound which is not loaded yet.” | Perlu dengarkan/rekam BGM/SFX; pesan bukan bukti audio pasti gagal. | [x] Perlu verifikasi |
| OBS-WEBGL-01 | Warning framebuffer WebGL | Tidak menyebabkan crash/blank pada empat playthrough; perlu reproduksi pada browser GPU nyata. | [x] Perlu verifikasi |

**Catatan riwayat:** lima perbaikan pada template awal (raycast, atlas font, dialog/Trust, kartu B, dan fitur UAS) adalah riwayat implementasi, bukan otomatis hasil regression test. Sesi ini membuktikan investigasi/verdict dapat dioperasikan, teks utama terbaca, progres empat fase berjalan, dan replay memulihkan kartu. Detail teknis/audio lainnya belum disahkan.

---

## 8. Lampiran Screenshot Bukti Pengujian

Semua bukti gameplay berikut fullscreen **1920×1080**. Daftar rinci ada pada [laporan otomatis](AUTO_TESTING_THE_LAST_REPORT.md).

1. **Main Menu & Cara Bermain**
   - [x] [Main Menu](QA_Browser/FS-01-main-menu.png)
   - [x] [Cara Bermain](QA_Browser/FS-02-cara-bermain.png)
2. **Morning / Midday & Clue Found**
   - [x] [Morning](QA_Browser/FS-06-investigation-morning.png)
   - [x] [Enam arsip Midday](QA_Browser/FS-12-midday-six-documents.png)
   - [x] [Clue dan bug transisi](QA_Browser/FS-09-date-clue.png)
3. **Pilihan Trust & Transisi**
   - [x] [Pilihan](QA_Browser/FS-05-morning-choice.png)
   - [x] [Trust maksimum](QA_Browser/FS-18-trust-four-toast.png)
   - [x] [Banner PAGI setelah restart](QA_Browser/FS-44-restart-reset.png)
4. **Pause & Resume**
   - [x] [Pause](QA_Browser/FS-42-pause-blocked-click.png)
   - [x] [Resume](QA_Browser/FS-51-escape-resume.png)
5. **Final Verdict**
   - [x] [Kedua kartu](QA_Browser/FS-19-final-verdict.png)
   - [x] [Kartu pulih setelah replay](QA_Browser/FS-30-replay-verdict-trust0.png)
6. **Layar Ending**
   - [x] [The Report — sukses](QA_Browser/FS-31-report-success-trust0.png)
   - [x] [The Confidant](QA_Browser/FS-33-confidant-result.png)
   - [x] [Stay](QA_Browser/FS-24-stay-result.png)
   - [x] [Verdict salah](QA_Browser/FS-35-failed-result.png)
7. **Akses WebGL**
   - [x] Game dimuat dari URL itch.io yang dicatat pada informasi proyek.
   - [ ] Screenshot dengan address bar URL terlihat — tidak tersedia pada browser headless fullscreen; tidak direkayasa.

---

## 9. Kesimpulan Pengujian

- [ ] **Layak Dikumpulkan (Seluruh kriteria PASS)** — belum dapat disahkan.
- [x] **Perlu Perbaikan Minor** — overlap banner transisi dan Clue Found.
- [x] **Perlu Verifikasi Lanjutan** — audio, detail animasi/hover/zoom-pulse dan audit GDD.

**Catatan Tambahan Penguji:**
> Empat playthrough selesai tanpa blocker alur: ketiga ending dan jalur salah berhasil dicapai. Centang mengikuti bukti pengujian, bukan asumsi dari kode. Status Parsial/Belum bukan PASS. Kelayakan akhir tetap menunggu perbaikan visual dan pemeriksaan aspek yang belum terverifikasi oleh QA manusia.
