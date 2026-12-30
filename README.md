# Shadow Keep: Cursed Dungeon (3D Stealth & Action)

**Geliştirici:** Firdevs Turgut  
**Motor & Sürüm:** Unity 6 (Universal Render Pipeline - URP)

## Proje Hakkında
**Shadow Keep: Cursed Dungeon**, kralın son muhafızı olarak karanlık bir kale avlusunda uyandığımız 3D aksiyon ve gizlilik oyunudur. Amacım; avludaki altın enerji kürelerini toplamak, farklı yeteneklere sahip üç lanetli muhafızı alt edip **3 Kadim Ruh Taşı'nı (Soul Stones)** ele geçirmek, kuzey kapısındaki büyülü sunağı aktive ederek mührü kırmak ve çıkış portalından kaçmaktır.

## Oynanış ve Kontroller
* **WASD / Yön Tuşları:** Karakter hareketi ve yürünen yöne yumuşak yönelim
* **Space:** Enerji küresi saldırısı (`ObjectPool` destekli)
* **Q:** Hızlı atılma (Dash)
* **E (Basılı Tutma):** 3 Ruh Taşı toplandığında kapı sunağını aktive etme

---

## Düşman Sınıfları ve Oyun Dengesi

Her düşman sınıfı `EnemyDataSO` veri kartları ve polimorfik sınıflar üzerinden farklı can, zırh ve saldırı dengesine sahiptir:

| Muhafız Sınıfı | Saldırı Türü | Dayanıklılık | Özel Yetenek |
| :--- | :--- | :--- | :--- |
| **Emerald Archer** (Yeşil Okçu) | Uzak Menzil (Ok) | **3 İsabet** (75 HP) | Kendi bölgesinde devriye gezer ve menzile girildiğinde hızlı ok atar. |
| **Cobalt Warlock** (Mor Büyücü) | Uzak Menzil (Buz Büyüsü) | **3 İsabet** (75 HP) | `FrostBolt` isabet ettiğinde oyuncuyu geçici olarak yavaşlatır. |
| **Crimson Knight** (Kırmızı Şövalye) | Yakın Dövüş | **10 İsabet** (150 HP + Zırh) | `TakeDamage` override edilerek zırh hasar azaltması uygulanır. |

---

## Kullandığım Yazılım Mimarisi ve Teknik Özellikler

Eğitim boyunca işlediğimiz temel prensipleri ve performans tekniklerini projemde aşağıdaki modüler yapıyla uyguladım:

| Teknik Kriter | Uygulama Detayı | İlgili Dosyalar |
| :--- | :--- | :--- |
| **Interface (Arayüzler)** | Hasar alma ve etkileşim sistemlerini birbirinden bağımsız yönetmek için arayüzler kullandım. | `IDamageable.cs`, `IInteractable.cs` |
| **Abstract Sınıf, Kalıtım & Polimorfizm** | Ortak düşman davranışlarını `BaseEnemy` altında toplayıp her muhafızın saldırı ve savunma tepkisini kendine özgü (`override`) kodladım. | `BaseEnemy.cs`, `RangedEnemy.cs`, `EmeraldArcher.cs`, `CobaltWarlock.cs`, `CrimsonKnight.cs`, `FrostBolt.cs` |
| **ScriptableObject (Veri Odaklı Tasarım)** | Düşman can/hız/görüş değerlerini ve silah özelliklerini koddan ayırıp veri kartları üzerinden yönettim. | `EnemyDataSO.cs`, `WeaponDataSO.cs` |
| **Static C# Events (Olay Tabanlı Mimari)** | Skor, can değişimi, kristal sayacı ve oyun sonu durumlarını sınıflar arası sıkı bağımlılık kurmadan haberleştirdim. | `GameEvents.cs` |
| **Singleton Tasarım Deseni** | Sahne geçişlerinde kesintisiz müzik ve ses efektlerini tek merkezden yönettim. | `AudioManager.cs` |
| **Object Pooling (Nesne Havuzu)** | Sürekli `Instantiate` ve `Destroy` maliyetinden kaçınarak Garbage Collector yükünü sıfırlamak için mermi havuzu kurdum. | `PlayerCombat.cs`, `RangedEnemy.cs` |
| **New Input System** | Yeni giriş sistemi üzerinden hareket, saldırı, `Q` ile dash ve etkileşim girdilerini temiz aboneliklerle yönettim. | `PlayerController.cs`, `PlayerCombat.cs` |
| **AI Navigation & Raycast Görüş** | `NavMeshSurface`, `NavMeshAgent` ve açılan kapıda yolu dinamik güncelleyen `NavMeshObstacle (Carve)` ile bölge sınırlı devriye/kovalama/arama yapay zekası kurdum. | `BaseEnemy.cs`, `EnemyVision.cs`, `LaserDoor.cs` |
| **Unity Editor Otomasyon Aracı** | Sahne kurulumunun tekrarlanabilir olması için layer, materyal, prefab, NavMesh ve UI yerleşimini kodla kuran özel bir editör aracı geliştirdim. | `Assets/Editor/ShadowKeepBuilder.cs` |
| **Kalıcı Veri Kaydı (`PlayerPrefs`)** | Oyuncunun elde ettiği en yüksek skoru kaydedip ana menüde gösterdim. | `GameManager.cs`, `MainMenuController.cs` |
| **UI & Performans Optimizasyonu** | Statik ve dinamik arayüz elemanlarını ayrı `Canvas` katmanlarına böldüm, gereksiz `Raycast Target` işaretlerini kapattım ve `StringBuilder` + `SetText` kullandım. | `PlayerHUD.cs`, `GameManager.cs` |

---

## Kurulum ve Çalıştırma
1. Projeyi **Unity 6 (URP)** ile açın.
2. Üst menüden **`Tools > Shadow Keep > Build Project`** seçeneği ile sahne, katman, NavMesh ve UI kurulumunu tek tıkla oluşturun.
3. **`Assets/Scenes/MainMenuScene`** sahnesinden **`Play`** butonuna basarak oyunu başlatın.
