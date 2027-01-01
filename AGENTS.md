# Dralek — Geliştirme Rehberi

Bu dosya, Dralek Unity projesinde çalışan kod ajanları için proje bağlamını, geliştirme kurallarını ve devam edilecek işi tanımlar. Proje kökünde (`Assets`, `Packages`, `ProjectSettings` klasörlerinin yanında) bulunmalıdır.

## 1. Çalışma biçimi

- Kullanıcıyla Türkçe iletişim kur. C# kodunda İngilizce, anlaşılır sınıf/metot/değişken adları ve kısa Türkçe açıklamalar kullan.
- Önce ilgili yerel scriptleri, prefabları, sahneleri ve referanslarını incele. Bu belgedeki geçmiş bilgiler yol göstericidir; diskteki güncel kod esas alınır. Belge ile proje farklıysa farkı bildir, çalışan kodu tahmin ederek değiştirme.
- Kullanıcı dosya erişimi verdiyse kodu doğrudan ilgili mevcut dosyalarda düzenle. Kullanıcıdan zaten erişebildiğin kodları tek tek kopyalamasını isteme. Kodun sohbetten verilmesi gerekiyorsa tam scripti ver; ZIP kullanma.
- Küçük, anlaşılır ve işlevsel değişiklikler yap. Gereksiz manager, event ağı, kalıtım, soyutlama, paket veya genel refactor ekleme. Nesne yönelimli yapıyı koru; sorumlulukları uygun mevcut sınıflarda tut.
- Mevcut adım numaralarını sürdür. Birbiriyle ilgili kod ve Inspector işlemlerini tek adımda topla. Gereksiz ara testler yerine hedefli bir toplu test yap. Kullanıcı onaylamadan ilgisiz sonraki özelliklere geçme.
- Hız ve bitirilebilirlik önceliklidir. İlk haritanın tamamlanması, oynanabilir build, fragman ve sunum için zaman bırakılması; ek içerik ve görsel ayrıntılardan önce gelir.
- Bir işlem sonunda değişen dosyaları, yapılan değişiklikleri, gerçekten çalıştırılan testleri, kalan manuel Unity işlemlerini ve varsa belirsizlikleri kısaca bildir. Derlemeyi veya Play Mode testini gerçekleştiremediysen başarılı olduğunu iddia etme.
- Önemli tasarım değişikliklerini, yeni bağımlılıkları veya veri kaybı yaratabilecek işlemleri kullanıcıya danışmadan yapma. Sıradan küçük kod düzeltmelerini doğrudan yap.

## 2. Unity proje güvenliği

- Unity sürümünü `ProjectSettings/ProjectVersion.txt`, paketleri `Packages/manifest.json` üzerinden doğrula. Mevcut sürüm ve API'leri kullan. Gönderilmiş scriptler `Rigidbody2D.linearVelocity` kullanıyor; eski API'ye kendiliğinden geçme.
- Mevcut `.meta` dosyalarını ve GUID'leri koru. Script kopyaları oluşturma. Bir dosyayı başka klasöre taşıyacaksan Unity referanslarını koru. Inspector'da serileştirilmiş alan adlarını değiştirmekten kaçın; zorunluysa referansları/verileri güvenli biçimde taşı.
- Prefab, scene ve Animator varlıklarını değiştirirken mevcut GUID, fileID, component referansı ve prefab override ilişkilerini kontrol et. Editor üzerinden güvenli düzenleme mümkünse tercih et; YAML değişikliği gerekiyorsa küçük ve doğrulanabilir tut. Binary dosyaları metin gibi düzenleme.
- Mevcut çalışma alanındaki kullanıcı değişikliklerini koru. Git varsa önce `git status` ve ilgili diff'leri incele. Kullanıcının çalışmasını geri alma, reset/clean yapma, kendiliğinden commit/push etme.
- `Library`, `Temp`, `Obj`, `Logs`, `Builds` gibi üretilen klasörleri kaynak kod olarak düzenleme. Gerekirse logları sadece tanı amacıyla oku. Save dosyalarını, proje ayarlarını veya varlıkları izinsiz silme.
- Aynı sınıfı ikinci defa tanımlama. Daha önce yanlış scriptin SlimeMovement içine yapıştırılması CS0101/CS0111 hatalarına neden oldu; değişikliklerde dosya adı ve sınıf eşleşmesini doğrula.
- Unity Editor açıksa ikinci bir Unity süreciyle aynı projeyi zorla açma. Mümkün olan mevcut derleme/test yöntemlerini kullan; erişim yoksa kullanıcıya kısa Inspector/Play Mode kontrol listesi ver. Test için geçici kod eklersen temizle.

## 3. Projenin genel yapısı

Dralek, Unity ile geliştirilen 2D pixel art arena/survival oyunudur. Oyuncu yatay olarak sürekli hareket eder, yön değiştirir, zıplar ve havada Ground Slam yapabilir. Normal düşmanlardan sonra Boss aşaması gelir. Ana amaç çalışan ilk haritayı tamamlamaktır.

- `MainMenu`: karakter seçimi, Equipment, Upgrades, Coin göstergesi, mod seçimi (SOLO).
- `MainScene`: oyuncu, arena, düşman üretimi, Augment, Boss, Pause ve Game Over akışı.
- Art kaynağı: Pixel-boy'un Ninja Adventure Asset Pack'i. Mevcut sprite'ları kullan; gereksiz yeni varlıklar üretme.
- Kaynak dizinleri genel olarak `Assets/Scripts`, `Assets/Sprites`, `Assets/Animations`, `Assets/Prefabs` altındadır. Gerçek dosya yollarını projede ara; burada yazılan dizinleri körü körüne oluşturma.

### Görsel standartlar

- Pixel art: genel animasyon hızı 4 FPS, Point (no filter), Compression None, genellikle 16 PPU, Full Rect ve Center pivot. Gerçek spritesheet kare boyutunu varlıktan doğrula.
- Kareler arasında yumuşak sprite geçişi yok. Animasyonlarda yalnızca gerekli SpriteRenderer Sprite kanallarını kullan; fiziksel Transform ve Collider animasyonla yanlışlıkla değişmesin.
- Aynı Sorting Layer içindeki mevcut sıra: silahlar 0, düşman gövdeleri 1, Player 2, ok görselleri 3; Boss hedef uyarısı için 5 önerildi. Silahlar gövdenin arkasında görünmelidir.
- Görsel yön değiştirme mümkünse `SpriteRenderer.flipX` ile yapılır. Ana fizik nesnesinin Scale değerini değiştirme. Silah görseli ile oyun içi temas alanı bağımsız ayarlanabilmelidir.
- Mevcut Collider/Layer/Tag/Trigger ilişkilerini koru; görsel değişiklikleri mekanikleri bozmasın.

## 4. Tamamlanmış sistemler (geçmiş test sonuçlarına göre)

### Kalıcı veri ve oyun döngüsü

- `GameDataManager`: kalıcı singleton, sahneler arasında seçilen karakter/silah verisini ve hesaplanmış karakter özelliklerini taşır; `SaveData`, `CharacterHealth`, `CharacterMoveSpeed`, `SelectedCharacterData`, `SelectedWeaponData`, `SetCharacterStats`, `SetCharacterData`, `SetWeaponData` gibi üyeler mevcuttur.
- `SaveSystem`, `PlayerSaveData`: kalıcı Coin, karakter/silah kimlikleri, kilit açma kayıtları, karakter yükseltmeleri, Augment ilerlemesi. Mevcut kayıt biçimi ve geriye uyumluluk korunmalıdır. Başarısız kayıtta önceki veriye dönme davranışını koru.
- Tur Coin'leri ayrı tutulur, tur sonunda kalıcı bakiyeye tek kez aktarılır. Golden Sword kesirli Coin bonuslarını sonraki toplamalara taşır. `OnRunCoinsChanged` UI için kullanılır.
- `GameOverManager`, `PauseManager`, mevcut oyun akış yöneticisi: oyun bitişi, yeniden başlatma, menüye dönüş, zaman ölçeği ve Coin aktarımı. Gerçek Boss üretim/yönetim sınıfı henüz son konuşmada doğrulanmadı; proje içinde bulunmalıdır.
- Önceki oyun akışında yaklaşık 60 saniyelik hayatta kalma aşaması, yarı sürede Augment ve süre sonunda Boss aşaması bulunuyordu. Mevcut Inspector değerlerini ve kodu doğrula; bunu değiştirmek sıradaki görev değildir.

### Karakterler ve yükseltmeler

- Knight, Samurai, Archer, Warrior; `CharacterData` ScriptableObject, `CharacterUnlockManager`, `CharacterSelectionManager`, `CharacterSelectionUI`, `UpgradeManager`, `MainMenuController`.
- `CharacterData` alanları: `characterId`, `characterName`, `unlockedByDefault`, `unlockCost`, `maxUpgradeLevel`, `baseHealth`, `baseMoveSpeed`, `characterSprite` (menü portresi), `gameplaySprite`, `animatorController`.
- Karakterlerin sağlık ve hareket hızı yükseltmeleri ayrıdır. Seçili karakterin hesaplanan özellikleri MainScene'e aktarılır. Menü portresi gameplay sprite ile karıştırılmamalıdır.
- `PlayerController`: yatay yön sürekli korunur (A/D veya oklar); Space/W/yukarı ile zıplama, S/aşağı ile havada Ground Slam. Ground Slam gecikmesi 0.15 sn varsayılan. `FacingDirection`, `IsGrounded`, `IsGroundSlamming`, `MultiplyMoveSpeed` diğer sistemlere açılır.
- `PlayerHealth`: karakter canı, UI, temas hasarı, görsel geri bildirim, Heal ve Augment can katsayısı, GameOver bağlantısı. Ölümden sonra iyileştirme yapma.
- `PlayerAnimator`: Run, Jump, GroundSlam state'leri; IsGrounded ve IsGroundSlamming Bool parametreleri; Idle yok. Run → GroundSlam doğrudan geçişi yok. Dört karakter ayrı Override Controller kullanır. `PlayerController` seçili controller ve gameplay sprite'ı uygular.
- Player duvar ve Boss temasında sürtünme kaynaklı yapışma sorunu giderildi: `Player_NoFriction` Physics Material 2D ayarını koru.

### Silahlar ve Augment

- `WeaponData`, `WeaponManager`, `WeaponSelectionUI`, `WeaponDamage`, `WeaponFollow`, `WeaponEffects`.
- Equipment ekranı mevcut basit WeaponCard düzenindedir. Envanter grid/preview tasarımına dönüşme; kullanıcı onu iptal etti.
- Sword (varsayılan açık, hasar 1, uzunluk 1), Vampire Sword (100 Coin, 1.2 uzunluk, 50 normal düşmanda 1 can), Golden Sword (150 Coin, uzunluk 1, Coin x1.5). Bunlar önceki ayarlardır; güncel varlıkları doğrula.
- `WeaponFollow`: Weapon ana nesnesinde Collider ve takip kodu, `WeaponVisual` alt nesnesinde SpriteRenderer. Inspector'dan yatay/dikey konum, slam offset, visual offset, animasyon FPS ve amplitude ayarlanır. Görsel animasyon Hitbox'ı hareket ettirmez.
- Player silahı 4 FPS, geri → merkez → ileri → merkez; havada ve Ground Slam sırasında görsel ileri geri animasyonu durur, yere inişte geriden başlar. Warrior silahı farklıdır: sadece geri → ileri, iki kare, 4 FPS. Bunları eşitleme.
- Augment yükseltmeleri ortak, önceki kurallar `AugmentRules` max 6. Mevcut `AugmentManager` / Augment UI ve Pause ikonları korunmalıdır. Örnek etkiler: Glass Runner (hız x3, max can x0.5), ArrowBurst (her 10 normal düşmanda iki oyun içi ok).
- `PlayerArrowMovement`: Rigidbody2D hareketi, işlenen hedefler için HashSet, sağ/sol görsel yönü düzeltildi. Düşman Arrow görsel yönü de düzeltildi. Son toplu test başarılıydı.

### Normal düşmanlar

`EnemySpawner` sayıya göre prefab üretir. Düşmanların doğuş ve hareket mekanikleri kendi scriptlerinde bulunur; Spawner içine taşınmamalıdır. Boss aşamasında üretim durdurulup normal düşmanlar ödül/Coin/Score üretmeden temizlenebilmelidir (`StopSpawning`, `ClearAllEnemies`).

- Slime (`SlimeMovement`): zeminin altından Rise animasyonuyla çıkar, sonra rastgele sağ/sol hareket eder. Beklemede iki kareli Idle, hareket Move. `SlimeAnimator`: Rise, Move, Idle. Yön flipX. Bu düzenleme test edildi.
- Fly (`FlyMovement`): üstten iki aşamalı iniş, balon hareketi, aralıklı dikey dalış ve önceki Y konumuna dönüş. Kullanıcı sekiz yön animasyonunu iptal etti. `FlyAnimator` sadece Right animasyonunu kullanır; sola giderken isteğe bağlı aynalama. Eski balon/dalış hesaplarını değiştirme.
- Archer (`ArcherMovement`): kenardan gelir, hedefte Aim/Shoot döngüsü, mevcut atış aralığına uyumlu hazırlık, sonra geldiği taraftan çıkar. `ArcherAnimator`: Run, Aim, Shoot. `ReleaseArrow` Animation Event son sprite karesine bağlı; yedek gerçek animasyon ilerleme kontrolü ve aynı atışta çift ok engeli mevcut. Son testte uyarı yoktu.
- Warrior (`WarriorMovement`): zeminin altında bekler, dışarı gider, kavisle arenaya girer, sonra rastgele yatay hareket. `WarriorAnimator`: Run, Jump; GroundSlam iptal edildi. Spawn tarafına göre ilk andan itibaren silah doğru tarafta olmalı. `EnemyWeapon` altındaki `WeaponVisual` iki kareli 4 FPS ileri-geri animasyonu yalnızca yürürken oynar; Jump/bekleme sırasında sabit. Hitbox etkilenmez. Son doğrulanmış adım 33.12.3.
- Normal düşmanların ana Collider, Contact Trigger, silah konumu ve çizim sıraları toplu testte doğrulandı (33.12). Bu sistemlere görev dışı değişiklik yapma.
- Düşman animasyonları kodla doğrudan `Animator.Play` üzerinden yönetiliyor; Parameters/Transitions ekleme zorunluluğu yok. State çağrılarında tam layer/state adı veya hash kullan, `HasState` ile doğrula. Animasyonu her kare baştan başlatma.

## 5. Güncel çalışma: Giant Slime Boss

### Nerede kaldık?

- **33.13–33.13.2:** Giant Slime tasarımı kesinleşti.
- **33.14 (kullanıcı onayladı):** Giant Slime sprite ve Idle/Jump/Laser/Death animasyonları, `GiantSlimeAnimator`, `Boss_GiantSlime` prefabı, Max Health 3 ve Collider uyumu hazır. Knight prefabı kopyalandı, yeni prefabda eski `BossAI` pasifleştirildi. Knight korunuyor.
- **33.15 (kod sohbetten verildi, uygulandığı henüz doğrulanmadı):** `BossHealth.cs` güncellemesi ve yeni `GiantSlimeBossAI.cs`; uyarı prefabı/Inspector bağlantısı ve zıplama karşı saldırısı. Önce yerel projede bu dosyaların ve bağlantıların gerçekten mevcut olup olmadığını kontrol et. Gerekirse tamamla veya güncel uygulamayı düzelt. Kullanıcının ilerlemesini yeniden yapma.
- **Sıradaki 33.16:** Üst/alt lazerlerin otomatik üretimi, Boss'un mevcut oyun akışına bağlanması. Bunun öncesinde 33.15'in durumu doğrulanmalıdır.
- Sonraki işler: Boss yenilme ve Death animasyonu senkronizasyonu; zıplama temas hasarı; dengelenmiş Collider/uyarı/animasyon; ilk haritanın toplu testi.

### Kullanıcının kesinleştirdiği Boss davranışı

Giant Slime ilk haritanın Boss'udur. Canı 3'tür. İki saldırı türü vardır: alt/üst yatay oyun içi göz lazerleri ve zıplayarak karşı saldırı. Oyuncu lazerlerden kaçarak yavaş yavaş yaklaşmalı, Boss'a vurmalıdır. Her kabul edilmiş hasarda Boss anında dokunulmaz olur; yarım saniye geçtikten sonra oyuncunun konumunu kaydeder. Uyarı sembolü bu konumda yanıp söner. Boss sabitlenen konuma zıplar, bekler, kendi başlangıç konumuna geri zıplar, bir süre bekler ve lazerlere döner. Son vuruşta yenilir, yeni karşı saldırı yapmaz.

Hedef oyuncuyu sürekli izlememelidir. Oyuncu havadaysa hedefin X koordinatı alınır, iniş Y değeri Boss'un zemin seviyesine göre belirlenir. Bu, önceki tasarımda kabul edilen uygulamadır.

### Onaylanan zaman çizelgesi (Inspector üzerinden ayarlanabilir)

| Karşı saldırı aşaması | Süre |
|---|---:|
| Hasar kabulü, dokunulmazlık | Anında |
| Hedef belirleme öncesi gecikme | 0.5 sn |
| Hedefi kaydetme + yanıp sönen uyarı | 1.5 sn |
| Hedefe zıplama | 1 sn |
| Hedefte bekleme | 1 sn |
| Başlangıç konumuna geri zıplama | 1 sn |
| Geri dönüşten sonra bekleme | 1 sn |
| Dokunulmazlığın bitişi, lazer aşaması | Toplam yaklaşık 6 sn sonra |

- Hasar bağışıklığı uyarı, gidiş, iniş, dönüş ve dinlenme boyunca devam eder. Aynı fizik karesinde birden fazla vuruş kabul edilmemelidir.
- İlk iki başarılı vuruş karşı saldırı başlatır; üçüncü vuruş yenilme ile sonuçlanır. Önceki 33.15 taslağı her kabul edilen vuruşun Giant Slime'a tam 1 can götürmesini öngörüyor; bu özel kural silah hasar sistemini diğer Boss'larda değiştirmemelidir. Son taslak kullanıcı tarafından henüz uygulanmış/test edilmiş olarak onaylanmadı.
- Alt ve üst lazerler farklı zamanlarda gönderilir; alt lazerden zıplayarak, üst lazerden yerde kalarak kaçılabilmesi tasarım hedefidir. Kesin lazer hızları, aralıkları, sprite, konum ve yükseklik değerleri henüz belirlenmedi; mevcut oyun alanında Inspector üzerinden ayarlanabilmelidir.
- Geri dönüşte oyuncu konumunu tekrar hedefleme. Başlangıç konumu gerçek spawn tamamlandıktan sonra kaydedilmeli.
- Uyarı bir oyun içi görsel işarettir, Collider/hasar içermez. Boss yenilince veya sahneden kaldırılınca uyarı ve aktif saldırı akışları temizlenmeli. Oyun duraklatıldığında oyun zamanı ile birlikte durmalı.

### 33.15 için önerilmiş yerel bileşenler (mevcudiyetini doğrula)

- `BossHealth`: `maxHealth`, `CurrentHealth`, `MaxHealth`, `IsDefeated`, `BossDefeated` eventi. `TakeDamage(int damage)` diğer sistemlerin kullandığı giriş noktasıdır. Knight için mevcut `BossAI.IsAttacking` koruması; Giant Slime için `CanTakeDamage`, `OnAcceptedHit`, `OnDefeated` bağlantıları. Pasif Knight AI, Giant Slime hasarını engellememeli. Yenilme eventi yalnızca bir kez çalışmalı.
- `GiantSlimeBossAI`: `player` (Tag Player ile bulabilir), `targetDelay=0.5`, `warningPrefab`, `warningY=-1`, `warningDuration=1.5`, `blinkInterval=0.25`, `jumpDuration=1`, `jumpHeight=3`, `landingWait=1`, `restDuration=1`; `homePosition`, `targetPosition`, `canTakeDamage`. Uyarı ve karşı saldırı coroutine'leri, Idle/Jump/Death oynatma. 33.15 taslağında `StartLaserPhase()` henüz lazer üretmiyor, yalnızca Idle ve hasara açıklık ayarlıyor. Yeni kod gelmişse yerel sürüm öncelikli.
- `BossJumpWarning`: SpriteRenderer, önerilen Order in Layer 5, Collider/Rigidbody/Animator/script yok. Yanıp sönme AI tarafından yönetilir. `warningY` ve `jumpHeight` yalnızca başlangıç önerileridir; gerçek arena boyutlarına göre ayarlanır.
- `Boss_GiantSlime`: `BossHealth` Max Health=3; yeni AI, Animator, SpriteRenderer, Kinematic Rigidbody2D ve mevcut Collider/Tag/Layer; eski `BossAI` ve Knight MeleeHitbox pasif. `GiantSlimeAnimator` Idle, Jump, Laser, Death; Idle loop, diğerleri non-loop, 4 FPS; animasyon doğrudan koddan oynatılır. Death varlığı hazır, ancak ölümün oyun bitişiyle sırası henüz tamamlanmadı.

### Eski Knight sistemi ve lazer için yeniden kullanım

Son paylaşılan eski kodda:
- `BossAI` yakın saldırı ve T tuşuyla test edilen iki dalga üretimi içerir. `slashWavePrefab`, `highSlashWavePrefab`, `waveSpawnPoint`, `waveSpawnPointHigh`, `secondWaveDelay`, `meleeHitbox`; `IsAttacking` eski hasar kontrolü için kullanılır.
- `BossSlashWave` mevcut oyun içi yatay dalga hareketini yönetir: `moveSpeed=6`, `lifeTime=5`, `damage=1`, `SetDirection(Vector2)`, tek oyuncu teması ve sonra yok olma. Bu scripti kullanan prefabları ve GUID referanslarını yerel projede bul. Yalnız sınıf adı araması prefab kullanımının tamamını göstermeyebilir.
- Knight'ın `SpawnWave()` metodu dalgayı sağa gönderiyordu. Giant Slime için gerçek arena yerleşimine göre görsel/yön ayarı gerekir. Knight prefabı ve davranışı bozulmamalı. Lazer görseli için mevcut dalga prefablarını kopyalayıp yeniden kullanmak uygun olabilir.
- Giant Slime lazer saldırıları T tuşuna bağlı olmamalı; savaş akışı otomatik çalışmalı. Hasar alır almaz yeni lazer üretimi kesilmeli. Aktif lazerlerin karşı saldırı sırasında ne zaman temizleneceği henüz kesinleşmedi; bu konuda güvenli, sade oyun davranışı öner ve bildir.

## 6. İlk oturumda yapılacaklar

1. Projeyi salt okunur incelemeyle başlat: Unity sürümü, Git durumu (varsa), ilgili C# dosyaları ve prefab/scene referansları.
2. `BossHealth`, `GiantSlimeBossAI`, `BossAI`, `BossSlashWave`, `BossDefeated`, `Boss_GiantSlime`, `Boss_Knight`, Boss üretimi, `GameOverManager` ve ilgili `EnemySpawner` kullanımlarını ara. `BossDefeated` aboneliğinin nerede olduğunu ve sahne Boss'unun nasıl oluşturulduğunu bul.
3. 33.15 taslağının uygulanıp uygulanmadığını tespit et. Mevcut çalışan sisteme göre eksikleri tamamla; özellikle ilk hasarın bağışıklığı, 0.5 sn sonra tek hedef kaydı, uyarının temizlenmesi, doğru başlangıç konumu ve dönüş akışını doğrula.
4. Kullanıcı 33.16 ile devam etmeni istediğinde lazerleri otomatik olarak mevcut akışa bağla. Üst/alt lazer prefabları, spawn noktaları, animasyon ve yön bağlantıları için mevcut varlıkları kullan. Uygun referans yoksa gerekli Inspector işlemlerini açıkça belirt. Eski Knight'ı silme.
5. Boss üretim sisteminde Giant Slime'ın doğru sahne konumunda kullanıldığını, event aboneliğini ve yenilme sonrası oyun bitişini kontrol et. Death animasyonu ile mevcut bitiş akışı çakışıyorsa bunu çöz; ikinci kez Coin aktarımı veya bitiş event'i oluşturma.
6. Mümkünse bir derleme ve hedefli oyun testi yap. Başarı ölçütleri: üç can, ilk/ikinci hasarda anlık dokunulmazlık, yarım saniye sonra konum kaydı, sabit uyarı, gidiş ve geri dönüş, lazerlerin yeniden başlaması, son vuruşta tek yenilme, Console hatası olmaması, mevcut Player/düşman/silah/save davranışlarının korunması. Manuel test gerektiren kısımları belirt.

## 7. Sonraki geliştirme öncelikleri

Boss mekanikleri tamamlandıktan sonra ilk haritanın görsel ve oynanış bütünlüğü, UI, ses/müzik, ayarlar ve çalışır build. İkinci harita, yeni düşmanlar ve zırh/kask/pantolon gibi ek ekipman sistemleri sonraki kapsamdır. Kullanıcı önceliği değiştirmedikçe bunlara erken başlama. Önceki planlara göre ek zırh parçaları oyun içinde görünmeyecek; karakter ve silah görünür kalacak.

## 8. Bağlamı güncel tutma

Bir adım kullanıcı tarafından doğrulandığında bu belgedeki güncel durum bölümünü kısa şekilde güncelle. Onaylanmış sonuçları ve henüz test edilmemiş kod önerilerini birbirinden ayır. Gereksiz tüm konuşma geçmişini ekleme; gerçek proje dosyaları birincil kaynaktır.
