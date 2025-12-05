# 🚀 Semantic Kernel & SignalR: Real-Time Gemini AI Assistant

![.NET](https://img.shields.io/badge/.NET-8.0%20%7C%209.0-purple?style=flat-square&logo=dotnet)
![Semantic Kernel](https://img.shields.io/badge/Semantic%20Kernel-1.x-blue?style=flat-square)
![Google Gemini](https://img.shields.io/badge/Model-Gemini%201.5%20Flash-orange?style=flat-square&logo=google)
![SignalR](https://img.shields.io/badge/SignalR-Streaming-green?style=flat-square)

Bu proje, **Microsoft Semantic Kernel** framework'ünü ve Google'ın ücretsiz **Gemini API**'sini kullanarak geliştirdiğimiz, gerçek zamanlı (streaming) yanıt verebilen akıllı bir sohbet asistanıdır.

Proje, **Native Function Calling (Plugin)** mimarisi sayesinde, yapay zekanın harici API'lerden (örn: en çok satan ürünler) veri çekmesini ve bu veriyi doğal dil ile yorumlayarak kullanıcıya sunmasını sağlar.

## 🌟 Temel Özellikler

* **⚡ Gerçek Zamanlı Akış (Streaming):** Gemini'den gelen yanıtlar, tamamlanması beklenmeden kelime kelime (token-by-token) SignalR üzerinden istemciye iletilir.
* **🧠 Google Gemini Entegrasyonu:** `Microsoft.SemanticKernel.Connectors.Google` paketi ile en güncel Gemini modellerini (1.5 Flash/Pro, 2.0) destekler.
* **🔌 Akıllı Plugin Mimarisi:** LLM, gerektiğinde `ProductsPlugin` gibi C# fonksiyonlarını otomatik olarak çağırarak güncel veriye erişir.
* **🛡️ Thread-Safe Geçmiş Yönetimi:** Çoklu kullanıcı senaryolarında çakışmayı önlemek için `ConcurrentDictionary` tabanlı bir sohbet geçmişi mimarisi kullanır.
* **🏗️ Modern .NET Mimarisi:** Minimal API, Dependency Injection (DI) ve Semantic Kernel Builder entegrasyonu en iyi uygulama (best-practice) standartlarına göre yapılmıştır.

---

## 🏗️ Mimari Akış

Sistem aşağıdaki adımları izleyerek çalışır:

1.  **İstemci (Client):** `/chat` endpoint'ine POST isteği atar (SignalR Connection ID ve Prompt içerir).
2.  **AIService:** İsteği karşılar, kullanıcının geçmişini yükler ve Semantic Kernel'i çalıştırır.
3.  **Semantic Kernel (Planlama):** Kullanıcının sorusunu analiz eder.
    * *Örnek:* "En çok satan ürünler neler?" sorusu gelirse, Kernel bunun için `ProductsPlugin`'e gitmesi gerektiğini anlar.
4.  **Plugin Çalıştırma:** `ProductsPlugin`, harici API'ye (Mocked Endpoint) HTTP isteği atar ve ham veriyi (JSON) çeker.
5.  **Yanıt Üretimi:** Gemini, çekilen veriyi alır ve doğal bir dille yanıt üretir.
6.  **Streaming:** Üretilen yanıt, anlık olarak SignalR Hub üzerinden istemciye stream edilir.

---

## 🚀 Kurulum ve Başlangıç

### Ön Gereksinimler

* [.NET 8.0 SDK](https://dotnet.microsoft.com/download) veya üzeri.
* Visual Studio 2022 veya VS Code.
* **Google AI Studio API Key:** [aistudio.google.com](https://aistudio.google.com/) adresinden ücretsiz alabilirsiniz.

### 1. Projeyi Klonlayın

```bash
git clone [https://github.com/kullaniciadi/semantic-kernel-gemini-signalr.git](https://github.com/kullaniciadi/semantic-kernel-gemini-signalr.git)
cd semantic-kernel-gemini-signalr
```

### 2. Gerekli Paketleri Yükleyin
Proje dizininde terminali açın ve bağımlılıkları yükleyin. (Google konektörü henüz önizleme aşamasında olduğu için --prerelease bayrağı önemlidir).

dotnet restore
# Eğer manuel eklemeniz gerekirse:
dotnet add package Microsoft.SemanticKernel.Connectors.Google --prerelease

### 3. API Anahtarını Yapılandırın
Güvenlik için API anahtarınızı kod içine yazmayın. .NET User Secrets kullanın:

dotnet user-secrets init
dotnet user-secrets set "ModelSettings:Key" "BURAYA_GOOGLE_API_KEY_GELECEK"

Alternatif olarak : appsettings.json dosyasına ekleyebilirsiniz ancak bu dosyanın .gitignore ile gizlendiğinden emin olun.
{
  "ModelSettings": {
    "Key": "AIzaSy....."
  }
}

### 4. Uygulamayı Başlatın
dotnet run

### Kullanım ve Test

Startup projesi olarak Products.API ve SemanticKernel.SignalR.Streaming.Handler.Example seçin. 

3. maddede belirtilen işlemi yapın.

Projeyi ayağa kaldırın.

UI klasörüne gidin ve index.html'i çalıştırın.

Chat ekranından sohbet etmeye başlayabilirsiniz!





