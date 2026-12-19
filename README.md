# ☕ Black Aura Coffee

Oturduğun yerden kahveni sipariş et, öde, hazır olunca bildirim al. **Black Aura Coffee**, bir kafenin sipariş sürecini baştan sona dijitalleştiren full-stack bir web uygulamasıdır. Menüyü bilen yapay zekâ asistanı **Aura** ne içeceğine karar veremeyenlere öneri yapar.

> Bu bir portfolyo projesidir, gerçek bir işletme değildir. Ödemeler iyzico **sandbox** (test) ortamında yapılır, gerçek para çekilmez.

🔗 **Canlı demo:** https://kind-mud-069586100.5.azurestaticapps.net

> Backend ücretsiz planda çalıştığı için bir süre kullanılmadığında uykuya geçer. İlk açılışta menünün gelmesi 10–30 saniye sürebilir.

---

## ✨ Öne çıkanlar

- **Aura, yapay zekâ asistanı (Google Gemini):** Sadece menüdeki ve stokta olan ürünleri önerir, kullanıcının geçmiş siparişlerini dikkate alır, önerdiği ürünler için "Menüde gör" bağlantısı gösterir. Günlük mesaj limiti vardır, başarısız istekler kotadan düşmez.
- **Gerçek zamanlı sipariş takibi (SignalR):** Yeni sipariş kasa paneline anında düşer. Sipariş hazır olunca müşteriye bildirim gider.
- **Gerçek ödeme akışı (iyzico):** Kart bilgisi uygulamada hiçbir zaman tutulmaz. Sipariş oluşturulamazsa ödeme otomatik olarak iade edilir.
- **Eşzamanlılık kontrolü (RowVersion):** Aynı ürünü iki kişi aynı anda satın alırken stok tutarsızlığı oluşmaz.
- **25 unit test + CI/CD:** Her push'ta testler GitHub Actions'ta çalışır. Geçerse backend ve frontend Azure'a otomatik olarak yüklenir.
- **Tek komutla çalıştırma (Docker):** `docker compose up` ile veritabanı, e-posta test sunucusu, backend ve frontend birlikte ayağa kalkar.

---

## 📸 Ekran görüntüleri

![Ana sayfa](docs/screenshots/home.jpg)

| Kategoriler | Menü |
|---|---|
| ![Kategoriler](docs/screenshots/categories.jpg) | ![Menü](docs/screenshots/menu.jpg) |
| **Aura asistan** | **Sepet** |
| ![Aura asistan](docs/screenshots/aura.jpg) | ![Sepet](docs/screenshots/cart.jpg) |
| **Sipariş onayı** | **Siparişlerim** |
| ![Sipariş onayı](docs/screenshots/order-success.jpg) | ![Siparişlerim](docs/screenshots/orders.jpg) |
| **Kasa paneli** | **Yönetici paneli: ürünler** |
| ![Kasa paneli](docs/screenshots/cashier.jpg) | ![Yönetici paneli: ürünler](docs/screenshots/admin-products.jpg) |
| **Yönetici paneli: yeni ürün** | **Yönetici paneli: personel** |
| ![Yönetici paneli: yeni ürün](docs/screenshots/admin-new-product.jpg) | ![Yönetici paneli: personel](docs/screenshots/admin-staff.jpg) |
| **Yönetici paneli: günlük rapor** | |
| ![Yönetici paneli: günlük rapor](docs/screenshots/admin-report.jpg) | |

---

## 👥 Roller ve özellikler

**Müşteri**
- Kayıt olma, giriş yapma, şifre değiştirme, e-posta ile şifre sıfırlama
- Kategorilere göre menü, boyut ve ekstra seçenekleri (ekstra shot, laktozsuz süt vb.)
- Sepet, iyzico ile ödeme, sipariş geçmişi
- Hazırlanmaya başlamamış siparişi iptal etme (otomatik iade)
- "Siparişin hazır" bildirimi
- Aura asistanı

**Kasa**
- Aktif siparişleri durumlarına göre görme: Ödendi → Hazırlanıyor → Hazır → Teslim edildi
- Siparişi bir sonraki duruma geçirme, iptal ve iade
- Yeni siparişlerin anında ekrana düşmesi

**Yönetici**
- Ürün ekleme, satışa açma/kapatma, stok ve fiyat güncelleme
- Personel (kasa) hesabı açma, pasifleştirme, şifre sıfırlama
- Günlük satış raporu

---

## 🛠️ Teknolojiler

| Katman | Teknolojiler |
|---|---|
| **Backend** | ASP.NET Core Web API (.NET 10 LTS), Entity Framework Core 10, SQL Server, SignalR, JWT Authentication, FluentValidation, Serilog |
| **Frontend** | React 19, TypeScript, Vite, React Router, Bootstrap 5, SignalR client |
| **Dış servisler** | Google Gemini API (Aura), iyzico (ödeme), SMTP / Gmail (e-posta) |
| **Test** | xUnit, Moq |
| **DevOps** | Docker, Docker Compose, nginx, GitHub Actions |
| **Bulut** | Azure App Service, Azure SQL Database, Azure Static Web Apps |

---

## 🏗️ Mimari

```mermaid
flowchart LR
    U[Tarayıcı] --> SWA[Azure Static Web Apps<br/>React + TypeScript]
    U -->|REST API + SignalR| API[Azure App Service<br/>ASP.NET Core .NET 10]
    API --> DB[(Azure SQL)]
    API --> G[Google Gemini]
    API --> I[iyzico Sandbox]
    API --> M[Gmail SMTP]
    GH[GitHub Actions] -->|test + deploy| API
    GH -->|build + deploy| SWA
```

Backend katmanlı bir yapıdadır:

- **Controllers:** HTTP isteklerini karşılar, kullanıcı kimliğini token'dan alır.
- **Services:** İş kuralları (sipariş oluşturma, iptal ve iade, ödeme doğrulama, asistan limiti vb.).
- **Repositories:** Veritabanı erişimi (EF Core).
- **External:** Dış servis entegrasyonları (Gemini, iyzico, SMTP). Arayüzler sayesinde testlerde sahteleriyle değiştirilebilir.
- **Middleware:** Hataları tek yerden yakalayıp doğru HTTP durum koduna çevirir (400, 401, 404, 409, 429, 500).

---

## 📁 Proje yapısı

```
Black-Aura-Coffee/
├── backend/
│   ├── BlackAuraCoffee.Api/       ASP.NET Core Web API
│   └── BlackAuraCoffee.Tests/     xUnit testleri
├── frontend/                      React + TypeScript (Vite)
├── frontend-legacy/               Projenin ilk, statik HTML/CSS sürümü
├── .github/workflows/             CI/CD (backend ve frontend için ayrı)
└── docker-compose.yml
```

---

## 🚀 Kendi bilgisayarında çalıştırma

### Docker ile (önerilen)

Gereken tek şey [Docker Desktop](https://www.docker.com/products/docker-desktop/).

1. Repo'yu indir:
   ```
   git clone https://github.com/ZehraAslantas/Black-Aura-Coffee.git
   cd Black-Aura-Coffee
   ```
2. Kök klasörde bir `.env` dosyası oluştur ve kendi değerlerini gir:
   ```
   SA_PASSWORD=
   JWT_KEY=
   IYZICO_API_KEY=
   IYZICO_SECRET_KEY=
   GEMINI_API_KEY=
   SEED_KASA_PHONE=
   SEED_KASA_PASSWORD=
   SEED_ADMIN_PHONE=
   SEED_ADMIN_PASSWORD=
   ```
   - `SA_PASSWORD`: SQL Server parolası (en az 8 karakter, büyük harf, küçük harf, rakam ve sembol)
   - `JWT_KEY`: En az 32 karakterlik rastgele bir metin
   - iyzico anahtarları: [iyzico sandbox](https://sandbox-merchant.iyzipay.com) hesabından
   - Gemini anahtarı: [Google AI Studio](https://aistudio.google.com/apikey)
   - `SEED_*`: İlk açılışta oluşturulacak kasa ve yönetici hesaplarının telefon ve parolaları
3. Çalıştır:
   ```
   docker compose up --build -d
   ```

| Adres | Ne |
|---|---|
| http://localhost:3000 | Site |
| http://localhost:8080 | Backend API |
| http://localhost:5050 | smtp4dev (gönderilen e-postalar burada görünür) |

Uygulama ilk açılışta veritabanı tablolarını (migration) kendisi oluşturur. Menü, kasa ve yönetici hesapları da otomatik olarak eklenir.

### Geliştirme modunda

1. Veritabanı ve e-posta sunucusunu başlat:
   ```
   docker compose up -d sqlserver smtp4dev
   ```
2. Backend için gizli ayarları User Secrets'a gir (`backend/BlackAuraCoffee.Api` klasöründe):
   ```
   dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost,1450;Database=BlackAuraCoffee;User Id=sa;Password=<SA_PASSWORD>;TrustServerCertificate=True"
   dotnet user-secrets set "Jwt:Key" "<JWT_KEY>"
   dotnet user-secrets set "Iyzico:ApiKey" "<IYZICO_API_KEY>"
   dotnet user-secrets set "Iyzico:SecretKey" "<IYZICO_SECRET_KEY>"
   dotnet user-secrets set "Gemini:ApiKey" "<GEMINI_API_KEY>"
   dotnet user-secrets set "Seed:KasaPhone" "<telefon>"
   dotnet user-secrets set "Seed:KasaPassword" "<parola>"
   dotnet user-secrets set "Seed:AdminPhone" "<telefon>"
   dotnet user-secrets set "Seed:AdminPassword" "<parola>"
   ```
3. Backend'i çalıştır:
   ```
   dotnet run --launch-profile https
   ```
4. Frontend'i çalıştır (`frontend` klasöründe):
   ```
   npm install
   npm run dev
   ```
   Site http://localhost:5173 adresinde açılır.

### Test kartı

iyzico sandbox ortamı için: `5528 7900 0000 0008`, son kullanma `12/30`, CVC `123`.

---

## 🧪 Testler

```
cd backend/BlackAuraCoffee.Tests
dotnet test
```

25 unit test, kritik iş kurallarını korur:

- **Sipariş:** İptal ve iade akışı, kimin hangi durumda iptal edebileceği, stoğun geri eklenmesi, tutar kontrolü, eşzamanlılık çakışmasında iade yoluna girilmesi
- **Ödeme:** Başarısız ödemede sipariş oluşturulmaması, sipariş oluşturulamazsa iade, iade de başarısız olursa kullanıcıya doğru mesaj
- **Kimlik doğrulama:** Yanlış bilgiyle giriş, pasif hesap, şifre sıfırlamada tek e-posta gönderilmesi, kayıtlı olmayan e-postaların sızdırılmaması
- **Asistan:** Mesaj kontrolü, günlük limit, başarısız istekte kotanın düşmemesi, önerilen ürünlerin doğruluğu

Dış servisler (Gemini, iyzico, SMTP, SignalR) testlerde Moq ile taklit edilir.

---

## 🔄 CI/CD

İki ayrı GitHub Actions workflow'u vardır, her biri sadece kendi klasörü değişince çalışır:

- **Backend:** .NET 10 kurulur → 25 test çalışır → testler geçerse API derlenir → Azure App Service'e yüklenir
- **Frontend:** React uygulaması canlı API adresiyle derlenir → Azure Static Web Apps'e yüklenir

Bir test bile başarısız olursa yayına hiçbir şey çıkmaz.

---

## 🔒 Güvenlik

- Kart bilgileri uygulamada tutulmaz, ödeme formu iyzico tarafından sunulur.
- Parolalar hash'lenerek saklanır. Şifre sıfırlama token'ları da veritabanında hash'li tutulur ve 30 dakika geçerlidir.
- Gizli anahtarlar koda gömülmez: Yerelde User Secrets, Docker'da `.env`, Azure'da uygulama ayarları kullanılır.
- Şifre sıfırlamada, e-postanın kayıtlı olup olmadığı dışarıya belli edilmez.
- Aura'ya kullanıcının adı, telefonu veya e-postası gönderilmez. Sadece menü ve kullanıcının sorusu gönderilir.

---

## 🗺️ Gelecekte eklenebilecekler

- Kampanyalar ("9 kahve al, 10. bedava" gibi) ve Aura'nın aktif kampanyaları önermesi
- Gerçek veritabanıyla entegrasyon testleri
- Siparişlerim sayfasının "sipariş hazır" bildirimiyle otomatik yenilenmesi

---

## 👩‍💻 Geliştirici

**Zehra Aslantaş**, Bilgisayar Mühendisliği öğrencisi, Sivas Cumhuriyet Üniversitesi
GitHub: [@ZehraAslantas](https://github.com/ZehraAslantas)
