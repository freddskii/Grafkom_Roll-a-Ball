# Roll-a-Ball: Laporan Proyek Unity

Game bola 3D yang dibuat mengikuti tutorial **Roll-a-Ball** dari Unity Learn, dengan beberapa fitur tambahan dan perbaikan kontrol.

## Gambaran Game

Mengumpulkan **12 kubus kuning** di arena sambil menghindari **musuh merah** yang terus mengejar.
Menang jika semua kubus terkumpul, kalah jika tersentuh musuh.

**Kontrol:** `WASD` / panah untuk bergerak, `Space` untuk lompat, `R` untuk restart.

## Tambahan 

- **Lompat**: hanya bisa saat bola menyentuh tanah (dicek dengan raycast).
- **Timer**: waktu bermain, berhenti saat permainan selesai.
- **Restart**: tombol di layar setelah menang/kalah, atau tekan `R` kapan saja.
- **Efek partikel & suara**: saat mengambil kubus, melompat, menang, dan kalah.
- **Kontrol responsif**: lihat bagian berikut.

## Perbaikan Kontrol

Script asli memakai `rb.AddForce(movement * speed)`, yang mendorong bola sedikit demi sedikit.
Akibatnya bola lambat mencapai kecepatan penuh, masih meluncur setelah tombol dilepas, dan terasa delay.

Sekarang `PlayerController.cs` langsung mengatur kecepatan bola menuju kecepatan target:

```csharp
Vector3 target = Vector3.ClampMagnitude(new Vector3(moveInput.x, 0f, moveInput.y), 1f) * maxSpeed;
Vector3 current = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
Vector3 next = Vector3.MoveTowards(current, target, acceleration * Time.fixedDeltaTime);
rb.AddForce(next - current, ForceMode.VelocityChange);
```

Bola mencapai kecepatan penuh dalam sekitar 0,1 detik dan langsung berhenti saat tombol dilepas.
Hanya sumbu X dan Z yang diubah, jadi lompatan tetap normal. Penyesuaian lainnya:

- **Gravitasi ekstra saat jatuh** (`fallGravityMultiplier`), agar lompatan tidak melayang.
- **Interpolasi Rigidbody**, agar gerakan bola dan kamera lebih mulus.

Nilai bisa diubah di Inspector objek **Player**: `Max Speed` 8, `Acceleration` 60, `Jump Force` 3.5, `Fall Gravity Multiplier` 2.

## Info Proyek

- **Unity:** 6000.7.0f1 (URP)
- **Scene:** `Assets/Scenes/MiniGame.unity`
- **Script:** `PlayerController`, `GameManager`, `CameraController`, `EnemyMovement`, `Rotator`
- **Package:** Input System, AI Navigation

## Cara Menjalankan

Buka proyek di Unity Hub dengan versi **6000.7.0f1**, buka scene **MiniGame**, lalu tekan **Play**.

## Referensi

Unity Learn, *3D Beginner Game: Roll-a-Ball*: https://learn.unity.com/course/roll-a-ball