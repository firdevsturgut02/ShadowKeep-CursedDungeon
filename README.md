# Shadow Keep: Cursed Dungeon (3D Stealth & Action)

**Motor & Sürüm:** Unity 6 (Universal Render Pipeline - URP)

## Proje Hakkında
**Shadow Keep: Cursed Dungeon**, kralın son muhafızı olarak karanlık bir kale avlusunda uyandığımız 3D aksiyon ve gizlilik oyunudur. Amacım; avludaki altın enerji kürelerini toplamak, farklı yeteneklere sahip üç lanetli muhafızı atlatıp veya alt edip **3 Kadim Ruh Taşı'nı (Soul Stones)** ele geçirmek, kuzey kapısındaki büyülü sunağı aktive ederek mührü kırmak ve çıkış portalından kaçmaktır.

## Oynanış ve Kontroller
* **WASD / Yön Tuşları:** Karakter hareketi ve yürünen yöne yumuşak yönelim
* **Space:** Enerji küresi saldırısı (Object Pool destekli)
* **Left Shift:** Hızlı atılma (Dash)
* **E (Basılı Tutma):** 3 Ruh Taşı toplandığında kapı sunağını aktive etme

---

## Kullandığım Yazılım Mimarisi ve Teknik Özellikler

Eğitim boyunca işlediğimiz temel prensipleri ve performans tekniklerini projemde aşağıdaki modüler yapıyla uyguladım:

| Teknik Kriter | Uygulama Detayı | İlgili Dosyalar |
| :--- | :--- | :--- |
| **Interface (Arayüzler)** | Hasar alma ve etkileşim sistemlerini birbirinden bağımsız yönetmek için arayüzler kullandım. | `IDamageable.cs`, `IInteractable.cs` |
| **Abstract Sınıf, Kalıtım & Polimorfizm** | Ortak düşman davranışlarını `BaseEnemy` altında toplayıp her muhafızın saldırı ve savunma tepkisini kendine özgü (`override`) kodladım. | `BaseEnemy.cs`, `RangedEnemy.cs`, `EmeraldArcher.cs`, `CobaltWarlock.cs`, `CrimsonKnight.cs`, `FrostBolt.cs` |
| **ScriptableObject (Veri Odaklı Tasarım)** | Düşman can/hız/görüş değerlerini ve silah özelliklerini koddan ayırıp veri kartları üzerinden yönettim. | `EnemyDataSO.cs`, `WeaponDataSO.cs` |
| **Static C# Events (Olay Tabanlı Mimari)** | Skor, can değişimi, kristal sayacı ve oyun sonu durumlarını sınıflar arası sıkı bağımlılık (coupling) kurmadan haberleştirdim. | `GameEvents.cs` |
| **Singleton Tasarım Deseni** | Sahne geçişlerinde kesintisiz müzik ve ses efektlerini tek merkezden yönettim. | `AudioManager.cs` |
| **Object Pooling (Nesne Havuzu)** | Sürekli `Instantiate` ve `Destroy` maliyetinden kaçınarak Garbage Collector yükünü sıfırlamak için mermi havuzu kurdum. | `PlayerCombat.cs`, `RangedEnemy.cs` |
| **New Input System** | Yeni giriş sistemi üzerinden hareket, saldırı, dash ve etkileşim girdilerini temiz aboneliklerle yönettim. | `PlayerController.cs`, `PlayerCombat.cs` |
| **AI Navigation & Raycast Görüş** | `NavMeshSurface`, `NavMeshAgent` ve açılan kapıda yolu dinamik güncelleyen `NavMeshObstacle (Carve)` ile engel kontrollü devriye/kovalama/arama yapay zekası kurdum. | `BaseEnemy.cs`, `EnemyVision.cs`, `LaserDoor.cs` |
| **Kalıcı Veri Kaydı (`PlayerPrefs`)** | Oyuncunun elde ettiği en yüksek skoru kaydedip ana menüde gösterdim. | `GameManager.cs`, `MainMenuController.cs` |
| **UI & Performans Optimizasyonu** | Statik ve dinamik arayüz elemanlarını ayrı `Canvas` katmanlarına böldüm, gereksiz `Raycast Target` işaretlerini kapattım ve metin güncellemelerinde `StringBuilder` + `SetText` kullandım. | `PlayerHUD.cs`, `GameManager.cs` |

## Klasör Yapısı
* `Scripts/Interfaces`: Temel oyun arayüzleri
* `Scripts/ScriptableObjects`: Silah ve düşman veri şablonları
* `Scripts/Events`: Merkezi olay kanalları
* `Scripts/Player`: Oyuncu hareket, can, savaş ve mermi sistemleri
* `Scripts/Enemies`: Yapay zeka görüş sistemi ve polimorfik muhafız sınıfları
* `Scripts/Managers`: Oyun akışı, kapı/portal mekanikleri, kamera takibi ve ses yönetimi
* `Scripts/UI`: Oyun içi HUD ve ana menü kontrolcüleri
