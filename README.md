-->  Özellikler

Formatlı ürün listeleme

Id ile ürün seçme

Sepete ürün ekleme

Ürün bulunamadığında hata mesajı

Sepetteki ürünleri listeleme

Toplam tutar hesaplama

Döngü kontrolü ile kullanıcı çıkışı (0 ile çıkış)

-->  Kullanılan Kavramlar

Bu projede aşağıdaki C# konuları kullanılmıştır:

Class yapısı (Product)

List<T> koleksiyonu

foreach döngüsü

while(true) döngüsü ve break

Lambda expression (Find(p => p.Id == choice))

Decimal veri tipi

String formatlama

Konsol tabanlı kullanıcı etkileşimi

-->   Proje Yapısı
🔹 Product Sınıfı

Id

Ürün Adı

Fiyat

PrintInfo() metodu

🔹 Program.cs

Ürün listesinin oluşturulması

Sepet listesinin oluşturulması

Kullanıcıdan veri alma

Ürün arama ve sepete ekleme

Toplam tutar hesaplama

Program sonlandırma

-->   Çalışma Mantığı

Program başlangıçta ürün listesini ekrana yazdırır.

Kullanıcıdan ürün Id’si girmesi istenir.

Girilen Id geçerliyse ürün sepete eklenir.

Kullanıcı 0 girene kadar işlem devam eder.

0 girildiğinde sepet içeriği ve toplam tutar gösterilir.

Program bir tuşa basılana kadar bekler ve kapanır.

-->   Geliştirme Önerileri

Ürünlere adet (Quantity) eklenebilir.

Sepetten ürün silme özelliği eklenebilir.

Aynı üründen birden fazla ekleme kontrolü yapılabilir.

JSON ile veri kaydetme sistemi eklenebilir.

Cart sınıfı oluşturularak sorumluluk ayrımı yapılabilir.

TryParse ile daha güvenli input kontrolü eklenebilir.

-->   Projenin Amacı

Bu proje, başlangıç seviyesinden orta seviyeye geçiş sürecinde:

OOP mantığını kavramak

Sorumluluk ayrımını öğrenmek

Koleksiyon yönetimini pekiştirmek

Küçük çaplı bir sistem tasarlamak

amacıyla geliştirilmiştir.
