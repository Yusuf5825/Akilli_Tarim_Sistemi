🌾 Akıllı Tarım Sistemi (Smart Farming System) Proje Raporu 🚜
👤 Geliştiriciler: Yusuf Demir, İbrahim Yahya Ekinci, Yusuf Enes Işık

GÖREV DAĞILIMI:
Yusuf Demir:AI eğitimi(Python tarafı) ve projeye Entegre edilmesi(AIAnalizServisi.cs) ve Dosya Işlemleri(json tarafı,DosyaYonetimi.cs)
İbrahim Yahya Ekinci: Fronted kısmı web sayfasının oluşturulmasi(Razor kısımlari ve html,css kısmı) ve entegre edilmesi
Yusuf Enes Işık: Backend kısmı genel ana mimarinin yazılmasi.(Modeller ve Servis kısmı ve Program.cs)

📊 Veri Seti Kaynağı: [Kaggle - PlantVillage (dataset_v2)](https://www.kaggle.com/datasets/yusuf2558/planet-village)

🎯 1. Projenin Amacı ve Genel Bakış
Bu proje, geleneksel tarım ve bahçe yönetimini modern yazılım teknolojileriyle dijitalleştirmeyi hedefleyen web tabanlı bir sistemdir. Kullanıcıların bitkilerini kolayca takip etmelerini, verilerini güvenle saklamalarını ve yapay zeka desteğiyle bitki hastalıklarını erken teşhis etmelerini sağlayan yenilikçi bir çözüm sunmaktadır.

💻 2. Teknik Mimari ve Nesne Yönelimli Tasarım (OOP)
Projenin iskeleti, sürdürülebilir ve esnek bir yapı sunması amacıyla Nesne Yönelimli Programlama (OOP) prensiplerine tam uyumlu olarak C# ile geliştirilmiştir. Ekran görüntüsünde de yer alan Modeller, Pages ve Servisler klasör yapısı, projenin profesyonel bir katmanlı mimariye sahip olduğunu göstermektedir.

🧬 Kalıtım (Inheritance): Sistemdeki tüm bitkilerin ortak özelliklerini barındıran temel bir Bitki sınıfı oluşturulmuştur. Daha spesifik özellikler taşıyan bitkiler için bu sınıftan türetilen MeyveAgaci sınıfı kullanılarak güçlü bir kalıtım yapısı kurulmuş ve kod tekrarı engellenmiştir.

🔄 Çok Biçimlilik (Polymorphism): Farklı bitki türlerinin kendilerine has bakım ihtiyaçları bulunduğu göz önüne alınarak, temel sınıfta yer alan OzelBakimOnerisi metodu alt sınıflarda (örneğin MeyveAgaci sınıfında) ezilmiş (override edilmiştir). Bu sayede sistem, her bitkinin kendi türüne dinamik olarak uyum sağlayan özel bakım tavsiyeleri üretebilmektedir.

🔒 Kapsülleme (Encapsulation): Bitkilere ait kimlik bilgileri, nem oranları ve tür detayları private değişkenler ve kontrollü Properties yapıları üzerinden yönetilerek veri güvenliği sağlanmıştır.

🌐 3. Web Arayüzü ve Veri Yönetimi
Uygulamanın kullanıcı ile etkileşime giren ön yüzü, modern ve dinamik bir deneyim sunan Blazor / Razor mimarisiyle web tabanlı olarak tasarlanmıştır.

📝 Kullanıcı Etkileşimi (CRUD): Hazırlanan Razor sayfaları (Bahcem.razor, BitkiDetay.razor vb.) üzerinden kullanıcılar kolayca yeni bitki ekleyebilir, mevcut bitkilerini güncelleyebilir ve silebilirler.

💾 Kalıcı Veri Saklama: Sistemdeki bitki envanteri ve ayarlar Newtonsoft.Json kütüphanesi kullanılarak JSON formatında yerel olarak saklanmaktadır. Böylece uygulama kapatılıp açıldığında dahi veri kaybı yaşanmaz.

🧠 4. Yapay Zeka ve FastAPI Entegrasyonu
Projenin en dikkat çekici özelliği, C# tabanlı web arayüzü ile Python tabanlı yapay zeka modelinin kusursuz entegrasyonudur. Sisteme entegre edilen AI modeline (AiAnaliz.razor ve AIAnalizServisi üzerinden) kullanıcı tarafından bir bitki yaprağı fotoğrafı yüklendiğinde, arka planda şu süreç işler:

C# servisi, görsel veriyi doğrudan bir API isteğine dönüştürür.

Bu istek, Python tarafında hazırlanan hızlı ve modern FastAPI sunucusuna iletilir.

PlantVillage veri seti ile eğitilmiş görüntü işleme modeli, görseli analiz ederek bitkinin durumunu veya olası hastalığını tespit eder.

FastAPI üzerinden C# arayüzüne saniyeler içinde dönen bu teşhis sonucu, kullanıcıya anlık bir rapor olarak sunulur.

Bu modüler API mimarisi sayesinde uygulamanın ön yüzü ve yapay zeka motoru birbirinden bağımsız, hızlı ve performanslı bir şekilde çalışmaktadır. 🚀
