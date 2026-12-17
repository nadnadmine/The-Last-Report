# Core System Documentation (`feat/gina-core-system`)

## 1. Gambaran Sistem
- **DialogueManager**: mengatur penampilan nama pembicara (`speaker`), ekspresi (`expressionKey`), teks dialog (`dialogueText`), navigasi klik kiri (`NextDialogue`), percabangan pilihan (`DialogueChoice`), serta tampilan & notifikasi perubahan `Trust`.
- **TrustManager**: menyimpan nilai `Trust` selama satu playthrough dan mencegah penerapan perubahan `Trust` berulang untuk aksi/pilihan yang sama lewat `TryApplyTrustOnce`.
- **ProgressionManager**: mengatur progres empat bagian cerita (`Morning`, `Midday`, `Afternoon`, `Night` -> `Completed`) berbasis objektif, mencatat temuan clue & Final Verdict, serta mengevaluasi tiga ending (`The Report` / `ProfessionalOne`, `The Confidant` / `CompanionOne`, `Stay` / `BelovedOne`).

## 2. Cara Memasukkan Dialog & Menghubungkan Pilihan
1. Pilih `GameObject` **DialogueManager** di `Hierarchy` lalu atur **Start Dialogue ID** (default: `morning_001`).
2. Pada array **Dialogue Nodes**, isi setiap `DialogueNode`:
   - **Dialogue ID**: ID unik node (misalnya `morning_001`).
   - **Speaker** & **Expression Key**: nama pembicara dan kunci ekspresi.
   - **Dialogue Text**: isi teks dialog atau narasi.
   - **Next Dialogue ID**: ID node berikutnya jika dialog berlanjut lewat klik kiri tanpa pilihan.
   - **Complete Section On Finish**: centang jika penyelesaian node menandai objektif section selesai.
   - **Choices**: isi daftar `DialogueChoice` (`Choice ID`, `Choice Text`, `Next Dialogue ID`, `Trust Change`, `Tone`) jika ada percabangan.
3. Hubungkan **Trust Manager**, **Progression Manager**, elemen UI (`Speaker Name Text`, `Dialogue Text`, `Trust Text`, `Trust Notification Text`), serta **Choices Container** dan **Choice Button Prefab** di `Inspector`.

## 3. Kontrak Integrasi untuk Tim
- **Investigasi & Final Verdict (Mechanics)**:
  - `ProgressionManager.Instance?.RegisterClueFound(clueId);`
  - `ProgressionManager.Instance?.SubmitFinalVerdict(isCorrectReport, verdictActionId);`
- **Progres & Ending (UI / Ending / Sistem Lain)**:
  - `ProgressionManager.Instance?.SetObjectiveCompleted(true);`
  - `ProgressionManager.Instance?.CompleteCurrentSection();`
  - `ProgressionManager.Instance?.OnSectionChanged`
  - `ProgressionManager.Instance?.OnClueCountChanged`
  - `ProgressionManager.Instance?.OnFinalVerdictEvaluated`
  - `ProgressionManager.Instance?.OnEndingTriggered`
  - `TrustManager.Instance?.OnTrustChanged`

## 4. Sinkronisasi dengan Naskah (`The Last Report`)
- **Alur 4 Section**:
  - `Morning` (*The Discrepancy*): pembukaan di ruang kerja Daendels, tutorial memeriksa & membandingkan dokumen, serta temuan ketidaksesuaian pertama (tanggal logistik).
  - `Midday` (*The Deep Investigation*): pemeriksaan dokumen pendukung, dialog pendukung 1–3, dan pilihan dialog interaksi personal.
  - `Afternoon` (*The Confrontation & Proof*): pilihan dialog keputusan utama, dialog lanjutan, dan dialog penutup menuju malam.
  - `Night` (*The Final Verdict*): penyerahan laporan (**Laporan B** valid; **Laporan A** salah) dan evaluasi ending.
- **6 Dokumen Investigasi**:
  1. Laporan Proyek A
  2. Laporan Proyek B
  3. Surat Referensi (Pengiriman Logistik)
  4. Catatan Pengeluaran
  5. Daftar Nama Pekerja
  6. Dokumen Pendukung Segel Resmi
- **4 Clue & Kunci Jawaban Final Verdict**:
  - Clue 1 — Ketidaksesuaian Tanggal: Laporan A mencatat 15 Agustus 1808, sedangkan Surat Referensi mencatat 20 Agustus 1808.
  - Clue 2 — Ketidaksesuaian Pengeluaran: Laporan A mencatat pengeluaran 25.000 gulden, sedangkan Catatan Pengeluaran membuktikan total 20.000 gulden (selisih 5.000 gulden).
  - Clue 3 — Ketidaksesuaian Jumlah Pekerja: Laporan A mencatat 150 pekerja, sedangkan Daftar Nama mencatat arsip terverifikasi 120 orang.
  - Clue 4 — Ketidaksesuaian Segel: nomor registrasi Laporan A tidak ditemukan di buku registrasi resmi, sedangkan Laporan B memiliki nomor registrasi yang terdaftar.
  - Jawaban Final Verdict: **Laporan B**. Kesalahan memilih laporan pada Final Verdict tidak menghentikan cerita, tetapi mengunci ending terbaik ke arah `The Report` (`ProfessionalOne`).
- **Aturan Trust & Threshold Naskah**:
  - Membuka dokumen saja tidak menambah `Trust`.
  - Perubahan `Trust` pada respons dialog: Profesional / Netral (`+1`), Terbuka / Bersahabat (`+2`), Personal / Perhatian (`+2`), dan tidak sesuai konteks (`+0`), dengan total maksimum 4 poin dari dua keputusan dialog.
  - Rekomendasi threshold di naskah: `The Report` (`0-2` poin, atau jika Final Verdict salah / Trust rendah `0-1`), `The Confidant` (Final Verdict benar dan Trust `3-4` poin pada tabel / `2-3` poin pada catatan syarat tambahan), dan `Stay` (Final Verdict benar dan Trust `4` poin / rentang `5-6` pada tabel). Selaraskan `trustChange`, `companionMinTrust`, `belovedMinTrust`, dan `wrongVerdictTrustPenalty` di `Inspector` / kesepakatan tim saat integrasi.