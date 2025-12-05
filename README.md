🚀 Semantic Kernel & SignalR: Real-Time Gemini AI Assistant
Bu proje, Microsoft Semantic Kernel ve Google Gemini modellerini kullanarak, SignalR üzerinden gerçek zamanlı (streaming) yanıt verebilen akıllı bir sohbet asistanıdır. Ayrıca "Function Calling" (Native Plugins) yeteneği sayesinde harici API'lerden veri çekip bu veriyi doğal dil ile yorumlayabilir.

🌟 Özellikler
⚡ Gerçek Zamanlı Akış (Streaming): Gemini'den gelen yanıtlar, kelime kelime (token-by-token) istemciye iletilir. Bekleme süresi yoktur.

🧠 Google Gemini Entegrasyonu: Google'ın en yeni modelleri (Gemini 1.5 Flash / Pro veya 2.0) ile entegre çalışır.

🔌 Akıllı Eklenti (Plugin) Mimarisi: LLM, gerektiğinde kendi içindeki C# fonksiyonlarını çağırarak (örneğin: ProductsPlugin) dış dünyadan güncel veri alabilir.

💾 Sohbet Geçmişi Yönetimi: Her kullanıcı (bağlantı ID'si) için ayrı ve Thread-Safe (ConcurrentDictionary) sohbet geçmişi tutulur.

🛠️ Modern .NET Mimarisi: Dependency Injection, Minimal API ve Semantic Kernel Builder desenlerinin en güncel kullanımı.

🏗️ Mimari Bakış
Proje, istemciden gelen isteği şu akışla işler:

İstemci (Client): SignalR üzerinden sohbeti başlatır veya HTTP POST ile mesaj gönderir.

AIService: Mesajı alır, geçmişe ekler ve Semantic Kernel'ı tetikler.

Semantic Kernel: İstemi (Prompt) analiz eder. Eğer bir fonksiyon çağrısı gerekiyorsa (örn: "En çok satanlar neler?"), ilgili Plugin'i çalıştırır.

ProductsPlugin: Harici ürün API'sine HTTP isteği atar ve JSON verisini Kernel'a geri döner.

Gemini AI: Toplanan veriyi ve sohbet geçmişini işleyerek doğal dilde bir yanıt üretir.

SignalR Hub: Yanıt, oluşturulduğu anda parça parça istemciye (Frontend) iletilir.

🚀 Kurulum ve Çalıştırma
Ön Gereksinimler
.NET 8.0 SDK veya üzeri.

Bir Google AI Studio API Anahtarı. (Buradan ücretsiz alabilirsiniz)

1. Projeyi Klonlayın
Bash

git clone https://github.com/kullaniciadi/proje-adi.git
cd proje-adi
2. API Anahtarını Ayarlayın
Güvenlik nedeniyle API anahtarını kod içinde saklamıyoruz. .NET User Secrets kullanmanızı öneririz:

Bash

dotnet user-secrets init
dotnet user-secrets set "ModelSettings:Key" "AIzaSy_BURAYA_SIZIN_ANAHTARINIZ_GELECEK"
Alternatif olarak appsettings.json dosyasını düzenleyebilirsiniz (Git'e göndermemeye dikkat edin!):

JSON

{
  "ModelSettings": {
    "Key": "AIzaSy....."
  }
}
3. Harici Veri Kaynağını Simüle Edin (Opsiyonel)
Proje, ürünleri çekmek için ProductsPlugin kullanır. Bu plugin http://localhost:5005/best-selling-products adresine istek atar. Program.cs dosyasındaki mock API bunun için hazırdır.

4. Uygulamayı Başlatın
Bash

dotnet run
💻 Kullanım Örnekleri
Uygulama ayağa kalktıktan sonra Postman veya herhangi bir SignalR istemcisi ile test edebilirsiniz.

Endpoint: /chat (POST)
SignalR bağlantı ID'si ve mesajı alır, yanıtı Socket üzerinden stream eder.

Request:

JSON

{
  "connectionId": "kullanici_socket_id",
  "prompt": "Mağazamızda en çok satan ürünler nelerdir?"
}
Akış (Stream) Yanıtı: Gemini, Plugin'i kullanarak veriyi çeker ve şöyle bir yanıt oluşturur:

"Şu an en çok satan ürünlerimiz şunlardır:

Ürün 6 (60 adet)

Ürün 5 (50 adet) ..."

📂 Proje Yapısı
├── Hubs/
│   └── AIHub.cs              # SignalR bağlantı noktası
├── Plugins/
│   └── ProductsPlugin.cs     # Harici API ile konuşan "Native Function"
├── Services/
│   ├── AIService.cs          # Semantic Kernel ve Chat mantığının olduğu servis
│   └── HistoryService.cs     # Thread-safe sohbet geçmişi yönetimi
├── ViewModels/
│   └── ChatRequestVM.cs      # İstek modeli
├── Program.cs                # DI Konfigürasyonu ve Pipeline kurulumu
└── appsettings.json          # Yapılandırma dosyası
🔧 Teknik Detaylar
Semantic Kernel & DI Entegrasyonu
Projede Kernel manuel olarak build edilmek yerine, .NET'in IServiceCollection yapısına entegre edilmiştir. Bu sayede Plugin'ler HttpClient gibi servisleri constructor üzerinden otomatik alabilir.

C#

// Program.cs
builder.Services.AddHttpClient<ProductsPlugin>(); 

builder.Services.AddKernel()
    .AddGoogleAIGeminiChatCompletion(...)
    .Plugins.AddFromType<ProductsPlugin>();
Prompt Execution Settings
Gemini'nin fonksiyonları otomatik çağırabilmesi için AutoInvokeKernelFunctions ayarı aktif edilmiştir.

C#

// AIService.cs
GeminiPromptExecutionSettings settings = new()
{
    ToolCallBehavior = GeminiToolCallBehavior.AutoInvokeKernelFunctions,
    Temperature = 0.7
};

Credits: 
Gençay Yıldız
https://www.youtube.com/playlist?list=PLQVXoXFVVtp3lR4I0GRJAVOisVN0nO-pa
