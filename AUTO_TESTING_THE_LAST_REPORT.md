# LAPORAN AUTO TESTING GAME
## THE LAST REPORT — Historical Mystery Visual Novel

## 1. Informasi Proyek & Identitas

| Keterangan | Detail |
|---|---|
| Judul | The Last Report |
| Genre | 2D Visual Novel / Historical Mystery Investigation |
| Engine | Unity WebGL; versi project lokal `2022.3.62f3`. Versi engine build publik tidak diverifikasi secara independen. |
| Mata kuliah | Pengembangan Aplikasi Permainan |
| Semester / SKS / Kelas | Semester 5 / 3 SKS / Kelas A |
| Dosen | I Wayan Rangga Pinastawa, M.Kom. |
| Link game | https://nadnadmine.itch.io/the-last-report-1 |
| Repository | https://github.com/nadnadmine/The-Last-Report |
| Tanggal pengujian | 18 Desember 2026 (WIB) |
| Penguji | OpenCode, pengujian browser otomatis menggunakan Playwright; bukan persetujuan QA manusia |
| Build yang diuji | `https://html-classic.itch.zone/html/21584952/Build/WebGL/index.html?v=1797610155` |

### Tim Pengembang

Identitas/peran berikut mengikuti `PLAN.md`, bukan hasil pemeriksaan browser.

| Nama | NIM | Peran |
|---|---|---|
| Amanda Puspitarina | 2410511006 | Lead Writer & Narrative |
| Marselia Yura Alinski | 2410511008 | Testing & Quality Control |
| Gina Roselia | 2410511027 | Unity Programmer — Core System |
| Rakha Aqilatha Farid | 2410511030 | Unity Programmer — Mechanics & UI Integration |
| Nadia Jasmine Aulia | 2410511045 | Asset & Integration Specialist |
| Najwa Azahra Putri | 2410511077 | Character Artist |

## 2. Deskripsi & Cakupan Pengujian

Pemain memeriksa laporan pembangunan jalan pos Semarang di Batavia tahun 1808. Enam dokumen menyediakan empat petunjuk; empat pilihan dialog memengaruhi Trust. Setelah Morning → Midday → Afternoon → Night, pemain menyerahkan Laporan A atau B melalui drag-and-drop.

**Empat playthrough penuh telah diselesaikan melalui interaksi browser, tanpa cheat atau pengubahan state game:**

| Putaran | Pilihan Trust | Verdict | Hasil aktual |
|---|---|---|---|
| 1 | Empatik pada empat section, Trust 4 | B | Success — Stay |
| 2 | Formal pada empat section, Trust 0 | B | Success — The Report |
| 3 | Empatik Morning/Midday, formal Afternoon/Night, Trust 2 | B | Success — The Confidant |
| 4 | Empatik pada empat section, Trust 4 | A | Failed — The Report; Stay terkunci |

Putaran 2–4 dimulai melalui **Mulai Permainan Baru** dari layar ending sebelumnya. Pengujian tambahan mencakup pause/resume, restart, kembali ke menu, enam preview dokumen, perbandingan salah, petunjuk duplikat, serta drop di luar target.

**Batasan:** audio tidak didengarkan atau direkam. Identitas BGM/SFX, volume, autoplay, dan kesinambungan audio saat pause belum disahkan. Rangkaian screenshot menunjukkan perubahan visual, tetapi tidak cukup untuk menyatakan kehalusan animasi, entrance, hover Drop Zone, atau zoom-pulse secara penuh. Trust 1 dan 3 belum diuji sampai ending. Tidak dilakukan uji Unity Editor, Windows, browser lain, atau benchmark performa.

## 3. Matriks Kriteria Penilaian UAS

Matriks ini merupakan hasil pemeriksaan terbatas, **bukan pemberian nilai akhir**.

| Kriteria | Bobot | Hasil |
|---|---:|---|
| Main Menu | 5 | Navigasi dan tampilan berjalan; audio belum diverifikasi |
| Character Movement | 10 | Perubahan posisi terlihat; detail entrance/idle/hover perlu uji lanjutan |
| Camera Movement | 10 | Perubahan framing terlihat; zoom-pulse/kehalusan belum disahkan |
| Animation | 15 | Typewriter, panel, dan banner muncul; ada overlap banner dengan Clue Found |
| Mechanics & Environment | 25 | Investigasi, empat petunjuk, Trust, progres empat section, dan verdict berjalan |
| Sound | 10 | Belum terverifikasi secara auditori |
| Pause & Resume | 5 | Panel, pembekuan visual, blokir input, resume/restart/menu berjalan; audio belum diverifikasi |
| Game Over & Winner | 5 | Status gagal/sukses dan tiga ending berhasil dicapai |
| Kesesuaian GDD | 15 | Alur inti konsisten dengan deskripsi laporan; PDF GDD asli tidak tersedia untuk audit menyeluruh |
| Bonus genre non-side-scrolling | +50 | Genre visual novel terlihat; penerapan bonus tetap keputusan penilai |

## 4. Lingkungan & Bukti Pengujian

| Komponen | Aktual |
|---|---|
| OS | macOS 26.6.2, ARM64 |
| Browser | Chromium headless 161.0.8219.4 |
| Otomasi | Playwright 1.66.1 |
| Rendering | WebGL dengan SwiftShader, bukan GPU nyata pengguna |
| Resolusi | 1920×1080 (16:9), fullscreen melalui tombol Unity |
| Konfirmasi fullscreen | `document.fullscreenElement` aktif; viewport 1920×1080 |
| Perangkat | Model CPU/RAM tidak dicatat |
| Bukti utama | 65 screenshot berawalan `FS-` di `QA_Browser/` |
| Log | [browser-console.json](QA_Browser/browser-console.json) |

Seluruh screenshot yang dilampirkan memakai fullscreen. Screenshot headless tidak menampilkan address bar browser. URL sumber dicatat pada metadata pengujian, bukan ditambahkan secara buatan ke gambar.

## 5. Hasil Test Cases

**PASS:** seluruh aspek skenario yang dinilai telah terverifikasi. **FAIL:** ada penyimpangan. **PARTIAL:** sebagian lulus tetapi masih ada aspek belum terverifikasi; bukan otomatis bug. **NOT VERIFIED:** bukti belum memadai. Aspek audio yang belum diperiksa tidak dianggap PASS.

### A. Main Menu & Navigasi

| ID | Skenario / Hasil yang diharapkan | Hasil aktual dan bukti | Status |
|---|---|---|---|
| MM-01 | Menu menampilkan judul, background, tiga tombol dan BGM | Judul, background, karakter, Mulai Permainan/Cara Bermain/Keluar tampil. BGM belum diverifikasi. [Bukti](QA_Browser/FS-01-main-menu.png) | PARTIAL |
| MM-02 | Cara Bermain terbuka dan Tutup berfungsi, disertai SFX | Panduan tampil lengkap; Tutup mengembalikan menu. SFX belum diverifikasi. [Bukti](QA_Browser/FS-02-cara-bermain.png) | PARTIAL |
| MM-03 | Mulai Permainan masuk Morning | Masuk PAGI dengan dialog, petunjuk 0/4, Trust 0/4. Nama scene internal tidak diinspeksi. [Bukti](QA_Browser/FS-03-morning-dialogue.png) | PASS |

### B. Character Movement, Camera Movement, & Animation

| ID | Skenario / Hasil yang diharapkan | Hasil aktual dan bukti | Status |
|---|---|---|---|
| CM-01 | Entrance, idle breathing, parallax karakter pada menu | Perubahan posisi terlihat pada rangkaian screenshot. Entrance/idle dan kehalusan belum dinilai melalui video. [Kiri](QA_Browser/FS-37-menu-parallax-left.png), [kanan](QA_Browser/FS-38-menu-parallax-right.png) | PARTIAL |
| CM-02 | Karakter mendekat/highlight saat kartu masuk Drop Zone lalu kembali normal saat keluar | Drag ke target diterima; drop di luar target memulihkan kartu. Hover masuk–keluar sambil menahan kartu, highlight, dan gerak mendekat belum diverifikasi secara terpisah. [Reset kartu](QA_Browser/FS-20-drop-outside-reset.png) | PARTIAL |
| CAM-01 | Parallax kamera, zoom-pulse clue, perubahan framing fase tanpa tepi kosong | Framing berubah saat kursor berpindah dan latar berganti sesuai fase; tidak tampak tepi kosong pada sampel. Zoom-pulse/kehalusan belum disahkan. [Kiri](QA_Browser/FS-39-camera-left.png), [kanan](QA_Browser/FS-40-camera-right.png) | PARTIAL |
| ANM-01 | Overlay fade pergantian waktu tampil dengan jelas | Banner tampil, tetapi banner SIANG bertumpuk dengan judul/deskripsi Clue Found ketika CLUE_DATE memicu transisi. BUG-WEB-01. [Bukti](QA_Browser/FS-09-date-clue.png) | FAIL |
| ANM-02 | Typewriter dan animasi pop-in panel Trust/Clue Found | Teks bertahap dan kedua panel terlihat. Detail timing/kehalusan pop-in belum dinilai melalui video. Overlap dicatat pada ANM-01. [Trust](QA_Browser/FS-18-trust-four-toast.png), [clue](QA_Browser/FS-13-expense-clue.png) | PARTIAL |

### C. Mechanics, Investigasi, Trust, & Environment

| ID | Skenario / Hasil yang diharapkan | Hasil aktual dan bukti | Status |
|---|---|---|---|
| INV-01 | Morning hanya menyediakan A, B, Surat Referensi; clue 0/4 | Tepat tiga arsip tampil pada PAGI, petunjuk 0/4. [Bukti](QA_Browser/FS-06-investigation-morning.png) | PASS |
| INV-02 | Enam preview terbaca, gambar proporsional di kiri, Trust tidak berubah, SFX kertas | Keenam preview dibuka/ditutup. Gambar di kiri dan transkripsi di kanan terbaca; Trust tetap 0 saat pemeriksaan tambahan. SFX belum diverifikasi. Bukti lengkap pada lampiran dokumen. | PARTIAL |
| INV-03 | A + B tidak memberi clue dan menampilkan panduan | Petunjuk tetap 0/4; feedback mengarahkan pemain ke arsip pendukung. [Bukti](QA_Browser/FS-08-invalid-comparison.png) | PASS |
| INV-04 | A + referensi memicu CLUE_DATE, 1/4, SFX dan otomatis Midday | CLUE_DATE tercatat, otomatis SIANG dan dialog. Ada overlap BUG-WEB-01; SFX belum diverifikasi. [Clue](QA_Browser/FS-09-date-clue.png), [dialog](QA_Browser/FS-10-midday-dialogue.png) | PARTIAL |
| INV-05 | Midday menyediakan enam arsip dan latar Siang | Keenam arsip tampil pada SIANG. [Bukti](QA_Browser/FS-12-midday-six-documents.png) | PASS |
| INV-06 | A + pengeluaran/petugas/segel melengkapi clue lalu otomatis Afternoon | Ketiga clue diterima; HUD 4/4 dan konfrontasi SORE dimulai. [Bukti](QA_Browser/FS-16-afternoon-choice.png) | PASS |
| INV-07 | Konfrontasi selesai → Night → dialog → Final Verdict | Berhasil masuk MALAM, menyelesaikan pilihan malam, dan membuka kedua kartu verdict. [Malam](QA_Browser/FS-17-night-choice.png), [verdict](QA_Browser/FS-19-final-verdict.png) | PASS |
| TRS-01 | Empatik +1, formal +0 pada empat section; toast/SFX dan maksimum 4 | Semua empatik menghasilkan 4, semua formal 0, dua empatik 2. Toast +1 tampil. Membuka dokumen tidak menambah Trust. SFX belum diverifikasi. [Toast](QA_Browser/FS-18-trust-four-toast.png), [Trust 0](QA_Browser/FS-30-replay-verdict-trust0.png) | PARTIAL |

### D. Sound

| ID | Skenario / Hasil yang diharapkan | Hasil aktual | Status |
|---|---|---|---|
| AUD-01 | BGM berganti sesuai fase/ending, tidak bertumpuk | Seluruh fase dan ending dijalankan, tetapi tidak ada rekaman/penilaian pendengaran. Log memuat 17 pesan “Trying to get length of sound which is not loaded yet.” Pesan ini tidak membuktikan audio pasti gagal. | NOT VERIFIED |
| AUD-02 | SFX klik, kertas, Trust, clue, stempel terdengar | Semua jenis interaksi dijalankan; identitas, keluaran, dan volume bunyi tidak diverifikasi. | NOT VERIFIED |

### E. Pause & Resume

| ID | Skenario / Hasil yang diharapkan | Hasil aktual dan bukti | Status |
|---|---|---|---|
| PAU-01 | Pause/Esc membuka panel, menghentikan animasi/audio, memblokir input belakang | Tombol dan Esc membuka panel; klik arsip di belakang tidak membuka dokumen. Dua screenshot pause berjarak 1 detik identik byte-per-byte meski kursor berpindah. Audio belum diverifikasi. [Blokir klik](QA_Browser/FS-42-pause-blocked-click.png), [A](QA_Browser/FS-49-pause-still-a.png), [B](QA_Browser/FS-50-pause-still-b.png) | PARTIAL |
| PAU-02 | Lanjutkan/Esc memulihkan permainan dan audio | Kedua cara menutup panel; progres tetap tersimpan dan interaksi berlanjut. Audio belum diverifikasi. [Tombol](QA_Browser/FS-43-resume.png), [Esc](QA_Browser/FS-51-escape-resume.png) | PARTIAL |
| PAU-03 | Mulai Ulang mereset Morning; Menu Utama kembali ke menu | Restart menghasilkan PAGI, Trust 0/4, clue 0/4. Menu Utama dari pause mengembalikan menu fullscreen. [Reset](QA_Browser/FS-44-restart-reset.png), [menu](QA_Browser/FS-01-main-menu.png) | PASS |

### F. Verdict, Winner / Failed, & Replayability

| ID | Skenario / Hasil yang diharapkan | Hasil aktual dan bukti | Status |
|---|---|---|---|
| END-01 | A → penolakan, VERDICT INCORRECT, The Report | A pada Trust 4 menghasilkan jalur gagal dan The Report; Stay terkunci walau Trust maksimum. [Dialog](QA_Browser/FS-35-failed-dialogue.png), [hasil](QA_Browser/FS-35-failed-result.png) | PASS |
| END-02 | B + Trust 0–1 → INVESTIGATION COMPLETED, The Report dan BGM terkait | B pada Trust 0 menghasilkan status sukses dan The Report. Trust 1 belum diuji sampai ending; BGM belum diverifikasi. [Bukti](QA_Browser/FS-31-report-success-trust0.png) | PARTIAL |
| END-03 | B + Trust 2–3 → INVESTIGATION COMPLETED, The Confidant dan BGM terkait | B pada Trust 2 menghasilkan status sukses dan The Confidant dengan ilustrasi berbeda. Trust 3 belum diuji sampai ending; BGM belum diverifikasi. [Bukti](QA_Browser/FS-33-confidant-result.png) | PARTIAL |
| END-04 | B + Trust 4 → INVESTIGATION COMPLETED, Stay dan BGM terkait | B pada Trust 4 menghasilkan status sukses dan Stay dengan ilustrasi Beloved. BGM belum diverifikasi. [Bukti](QA_Browser/FS-24-stay-result.png) | PARTIAL |
| END-05 | Replay mereset Trust/clue/BGM dan memulihkan kedua kartu | Setelah ending B/Stay, replay kembali ke awal dan mencapai verdict dengan kedua kartu utuh. Replay diulang untuk jalur lain tanpa kehilangan kartu. BGM belum diverifikasi. [Reset](QA_Browser/FS-25-replay-reset.png), [kedua kartu](QA_Browser/FS-30-replay-verdict-trust0.png) | PARTIAL |
| END-06 | Menu Utama dari ending berfungsi dan BGM ending berhenti | Menu terbuka kembali dari hasil gagal dan dapat memulai permainan lagi. BGM belum diverifikasi. [Bukti](QA_Browser/FS-36-ending-back-menu.png) | PARTIAL |

### G. Akses WebGL

| ID | Skenario / Hasil yang diharapkan | Hasil aktual dan bukti | Status |
|---|---|---|---|
| WEB-01 | URL memuat game tanpa Unity lokal, proporsi 16:9, fullscreen berfungsi | Run game memuat menu dan fullscreen 1920×1080. Tidak ada pageerror/error console; empat playthrough selesai tanpa crash/blank. Ada warning framebuffer WebGL selama sesi, sehingga tidak dinyatakan bebas warning pada semua perangkat. [Bukti](QA_Browser/FS-01-main-menu.png) | PASS |
| WEB-02 | BGM/SFX berfungsi setelah interaksi pertama | Interaksi pertama dilakukan; autoplay dan keluaran suara tidak diperiksa secara auditori. | NOT VERIFIED |

### Pengujian Tambahan

| ID | Skenario | Hasil |
|---|---|---|
| EDGE-01 | Bandingkan ulang A + referensi setelah CLUE_DATE ditemukan | **PASS:** tetap 1/4; feedback “Petunjuk ini sudah ditemukan sebelumnya: CLUE_DATE.” [Bukti](QA_Browser/FS-48-duplicate-date.png) |
| EDGE-02 | Drop B di luar target Daendels | **PASS:** kartu kembali ke posisi awal, verdict tidak terkirim; berikutnya B masih dapat diserahkan dengan benar. [Bukti](QA_Browser/FS-20-drop-outside-reset.png) |

## 6. Kesesuaian dengan GDD

| Aspek | Hasil pemeriksaan |
|---|---|
| Batavia 1808, empat fase waktu | Terlihat pada menu, banner, HUD dan dialog |
| Enam dokumen, empat clue | Teruji melalui UI dan log browser |
| Trust 0–4 | Teruji pada jalur 0, 2, dan 4; toast +1 terlihat |
| Tiga ending dan pengaruh verdict | Ketiganya tercapai; verdict salah membatasi ke The Report |
| Kesesuaian GDD asli keseluruhan | Belum dapat disahkan: PDF GDD asli tidak ditelaah pada sesi ini |

## 7. Temuan Bug & Tindak Lanjut

### BUG-WEB-01 — Banner pergantian waktu bertumpuk dengan Clue Found

| Field | Detail |
|---|---|
| Severity / status | **Minor — Open**, belum diperbaiki/retest |
| Area | UI / animasi transisi / keterbacaan |
| Langkah reproduksi | Selesaikan dialog Morning; tambahkan A dan Surat Referensi ke perbandingan; tekan Bandingkan Dokumen; amati saat otomatis berpindah SIANG. |
| Expected | Informasi clue terbaca terlebih dahulu, kemudian banner transisi; atau kedua panel berada pada area terpisah. |
| Actual | Judul “SIANG — ARSIP SEMARANG” menimpa area judul Clue Found; subjudul transisi menumpuk dengan deskripsi clue. |
| Dampak | Informasi petunjuk sulit dibaca selama transisi, tetapi progres tidak terblokir. |
| Bukti | [FS-09-date-clue.png](QA_Browser/FS-09-date-clue.png) |
| Usulan, belum diterapkan | Urutkan penayangan clue dan banner atau sembunyikan clue saat banner tampil, dengan memastikan informasi tetap dapat dibaca pemain. |

### OBS-AUDIO-01 — Pesan pemuatan audio

Terdapat **17** pesan `Trying to get length of sound which is not loaded yet.` dalam log. Belum ada bukti auditori untuk menyatakan ini bug bunyi. Perlu pengujian manual BGM/SFX, pergantian fase, pause/resume, replay, dan autoplay pada browser pengguna.

### OBS-WEBGL-01 — Warning framebuffer

Log berisi warning `GL_INVALID_FRAMEBUFFER_OPERATION ... Framebuffer is incomplete ... default size is zero`. Tidak ditemukan pageerror atau console bertipe error; gameplay tetap selesai. Akar penyebab belum ditetapkan dan dapat berkaitan dengan rendering headless/resize. Jangan menyimpulkan masalah yang sama terjadi pada GPU nyata tanpa reproduksi.

### Catatan riwayat perbaikan

Versi awal laporan mencantumkan lima perbaikan: raycast panel, atlas font, integrasi dialog/Trust, pemulihan kartu B, dan penambahan fitur UAS. Status historis “Selesai” tersebut bukan bukti regression test seluruh aspek. Sesi ini membuktikan investigasi/verdict dapat dioperasikan, teks utama terbaca pada 1920×1080, progres empat section berjalan, dan kartu B pulih setelah replay. Detail atlas, Animator, dan audio tidak disahkan hanya dari kode atau catatan historis.

## 8. Lampiran Screenshot

Seluruh tautan gameplay berikut memakai screenshot fullscreen 1920×1080.

### Menu & panduan
![Main Menu](QA_Browser/FS-01-main-menu.png)
![Cara Bermain](QA_Browser/FS-02-cara-bermain.png)

### Dialog, Trust & investigasi
![Pilihan Morning](QA_Browser/FS-05-morning-choice.png)
![Trust maksimum](QA_Browser/FS-18-trust-four-toast.png)
![Enam arsip](QA_Browser/FS-12-midday-six-documents.png)
![Bug transisi clue](QA_Browser/FS-09-date-clue.png)

### Preview enam dokumen
- [Laporan A](QA_Browser/FS-45-doc-report-a.png)
- [Laporan B](QA_Browser/FS-45-doc-report-b.png)
- [Surat Referensi](QA_Browser/FS-45-doc-reference.png)
- [Catatan Pengeluaran](QA_Browser/FS-47-doc-expense.png)
- [Daftar Petugas](QA_Browser/FS-47-doc-workers.png)
- [Verifikasi Segel](QA_Browser/FS-47-doc-seal.png)

### Pause & Final Verdict
![Pause](QA_Browser/FS-42-pause-blocked-click.png)
![Final Verdict](QA_Browser/FS-19-final-verdict.png)
![Kartu pulih setelah replay](QA_Browser/FS-30-replay-verdict-trust0.png)

### Hasil empat jalur
![The Report sukses](QA_Browser/FS-31-report-success-trust0.png)
![The Confidant](QA_Browser/FS-33-confidant-result.png)
![Stay](QA_Browser/FS-24-stay-result.png)
![Verdict salah](QA_Browser/FS-35-failed-result.png)

### Akses WebGL

[Screenshot game berhasil dimuat fullscreen](QA_Browser/FS-01-main-menu.png). Halaman sumber dan URL iframe dicatat pada bagian 1 dan 4. Bukti screenshot dengan address bar browser belum tersedia; screenshot fullscreen tidak membuktikan URL dengan sendirinya.

## 9. Kesimpulan

**Alur inti berhasil dimainkan dari awal sampai akhir pada empat playthrough.** Ketiga ending, jalur verdict salah, replay, reset, serta investigasi terbukti berjalan pada build browser yang diuji.

Ringkasan **29 test case utama**: **9 PASS, 16 PARTIAL, 1 FAIL, 3 NOT VERIFIED**. Dua edge case tambahan PASS. PARTIAL bukan kelulusan penuh dan tidak dihitung sebagai PASS.

- [ ] Layak Dikumpulkan — seluruh kriteria PASS.
- [x] Perlu perbaikan minor tampilan: BUG-WEB-01.
- [x] Perlu verifikasi lanjutan audio, detail animasi/hover/zoom-pulse, dan bila diinginkan boundary ending Trust 1/3 serta browser/GPU nyata.

Tidak ditemukan blocker alur pada empat playthrough ini; ini **bukan jaminan bebas bug atau persetujuan final pengumpulan**. QA manusia perlu menyelesaikan aspek belum terverifikasi sebelum menandatangani kelayakan akhir. Kode game tidak diubah dalam sesi pengujian ini.
