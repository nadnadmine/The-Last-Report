# Core System Documentation (`feat/gina-core-system`)

## 1. Gambaran Sistem
- **DialogueManager**: mengatur penampilan nama speaker, teks dialog, klik kiri lanjut dialog (`NextDialogue`), percabangan pilihan (`DialogueChoice`), serta tampilan & notifikasi perubahan `Trust`.
- **TrustManager**: menyimpan nilai `Trust` selama satu playthrough dan mencegah penerapan perubahan `Trust` berulang untuk aksi/pilihan yang sama lewat `TryApplyTrustOnce`.
- **ProgressionManager**: mengatur progres empat bagian cerita (`Morning`, `Midday`, `Afternoon`, `Night` -> `Completed`) berbasis objektif, menerima status clue & Final Verdict, serta mengevaluasi tiga ending (`The Report` / `ProfessionalOne`, `The Confidant` / `CompanionOne`, `Stay` / `BelovedOne`).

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

## 4. Catatan Sinkronisasi dengan Naskah (`The Last Report`)
- **Alur 4 Section**: `Morning` (*The Discrepancy*), `Midday` (*The Deep Investigation* & pilihan interaksi personal), `Afternoon` (*The Confrontation & Proof* & pilihan keputusan utama), dan `Night` (*The Final Verdict* dengan penyerahan **Laporan B** sebagai laporan valid).
- **Penalti Verdict Salah**: kesalahan memilih laporan pada Final Verdict tidak menghentikan cerita, tetapi mengunci ending terbaik ke arah `The Report` (`ProfessionalOne`).
- **Skala Trust & Threshold**: sesuaikan nilai `Trust Change`, `companionMinTrust`, `belovedMinTrust`, dan `wrongVerdictTrustPenalty` di `Inspector` / kesepakatan tim saat integrasi naskah dan mekanik dilakukan (pada naskah terdapat dua keputusan dialog dengan aturan perubahan `+1`, `+2`, `+2`, atau `+0`, serta tiga ending `The Report`, `The Confidant`, dan `Stay`).