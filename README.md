# Akıllı Ev Simülatörü · 3. Hafta

Bu C# konsol uygulamasında lamba, klima ve güvenlik sistemi eklenebilir, listelenebilir, açılabilir ve kapatılabilir. Lamba parlaklığı ve klima sıcaklığı ayarlanabilir. Başarılı ekleme, açma, kapatma ve ayarlama işlemlerinin ardından konsola bildirim yazılır.

Önceki hafta dosyaları elde olmadığı için yönergede tarif edilen cihaz yapısı ve temel işlemler bu teslimde yeniden oluşturuldu. Yönerge ayar aralıklarını belirtmediği için lamba parlaklığı %0–100, klima sıcaklığı 16–30 °C olarak seçildi. Uygulama boş bir cihaz listesiyle başlar ve cihazları çalışma süresince bellekte tutar.

## Çalıştırma

.NET 10 SDK ile bu dosyanın bulunduğu klasörde şu komutu çalıştırın.

```sh
dotnet run --project Hafta3/AkilliEvSimulatoru.csproj
```

Menüden `1` ile `Salon Lambası` adlı bir lamba ekleyip kimliğini `1` verin. `3` ile bu cihazı açın, `5` ile parlaklığını `75` yapın ve `2` ile durumunu listeleyin. `5` seçeneğinde `101` girdiğinizde program uyarı gösterir ve menüye döner.

## Yönergedeki sorular

### `CihazYoneticisi` neden oluşturuldu?

Cihaz listesini ve ekleme, bulma, listeleme, açma, kapatma ve ayarlama işlemlerini tek yerde yönetmek için oluşturuldu. `Program` menüyü yürütür, girişleri okur ve işlem sonuçlarını gösterir.

### `CihazYoneticisi` neden doğrudan `KonsolBildirimServisi` sınıfına bağlı değildir?

`CihazYoneticisi`, mesaj göndermek için `IBildirimServisi` arayüzünü kullanır. Örneğin ileride SMS kullanmak için aynı arayüzü uygulayan bir servis yazılıp `Program` üzerinden verilebilir. Cihaz yönetiminin kodu aynı kalır.

### Bildirim servisi neden constructor üzerinden veriliyor?

Yönetici oluşturulurken hangi servisin kullanılacağı belli olur. `Program` gerçek uygulamada `KonsolBildirimServisi` nesnesini verir. Bir testte aynı arayüzü uygulayan ve mesajları belleğe kaydeden bir servis verilebilir.

### Hangi SOLID ilkeleri kullanıldı?

| İlke | Kullanım amacı |
| --- | --- |
| Tek Sorumluluk (SRP) | Menü, cihaz yönetimi ve bildirim yazdırma ayrı sınıflarda yürütülür. Her cihaz kendi durumunu ve davranışını yönetir. |
| Açık/Kapalı (OCP) | Yeni bildirim kanalları, `IBildirimServisi` için yeni uygulamalar eklenerek kullanılabilir. |
| Liskov Yerine Geçme (LSP) | Lamba, klima ve güvenlik sistemi ortak `Cihaz` türü olarak kullanılabilir. Üçü de kimlik, açma ve kapatma davranışlarını aynı sözleşmeyle sunar. |
| Arayüz Ayrımı (ISP) | `IAyarlanabilir` arayüzünü yalnızca lamba ve klima uygular. Güvenlik sistemi kendi açma ve kapatma davranışlarını sunar. |
| Bağımlılığın Tersine Çevrilmesi (DIP) | Yönetici bildirim için `IBildirimServisi` arayüzüne bağımlıdır. Kullanılacak somut servis `Program` içinde seçilir ve constructor ile yöneticiye verilir. |
