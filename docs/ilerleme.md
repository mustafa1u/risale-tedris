> **Yedekleme notu:** `docs/ilerleme.md` Git tarafindan yok sayilir ve commit edilmez. Her commit oncesinde bu dosyanin guncel kopyasini `D:\rissor-ag\docs\` klasorune `ilerleme-yyyyMMdd-HHmmss-fffffff.md` adiyla yedekleyin. Her yedekleme sirasinda yalnizca bu adlandirma bicimine uyan ve dort aydan eski yedek kopyalarini silin; diger dosyalara dokunmayin.


## 2026-12-08

### KITAP-RAF-LISTE -- Kitaplar icin raf ve liste gorunumleri

Kitap sayfasina, Turkce/Ingilizce ve kitap turu gruplarini koruyan raf ve liste gorunumu secimi eklendi. Liste gorunumunde yalnizca kitap adlari dugme gorunumlu baglantilar olarak gosterilir; secim tarayicida saklanir. Raf kapaklarinin alani onceki boyutun ucte ikisine indirildi; kapak yazilari, dil ve grup basliklari orantili kucultuldu. Turkce gorunum etiketleri UTF-8 karakterlerle duzeltildi.

Dogrulama: `npx playwright test library-views.spec.mjs --config .tmp/library-playwright.config.mjs` mobil gorunumde gecti; grup baglantilari, gorunum degistirme, secimin saklanmasi ve kapak boyutu kontrol edildi. Ilgili CSS ve kutuphane sayfasi kontrolleri gecti. Daha genis kontrollerde bu degisiklikle ilgisiz iki mevcut erisilebilirlik/CSS sozlesmesi hatasi kaldi. Tam production derlemesi bu degisiklik icin calistirilmadi.

## 2026-11-27 -- RISSOR 0.4.20 BELGE BASLIKLARI

Birlesik soru kagidi set basliklari ve flashcard etiketleri, katalogdaki Turkce orijinal parca basliklarinin ilk bes kelimesini ve gorunur sinif araligini kullanacak sekilde duzenlendi. Varsayilan slug basliklari gosterim icin cevrilir; kullanicinin ozel basligi ve mevcut DOCX/PDF dosya adi kurali korunur. Uzun flashcard etiketlerinde kutuphane tarafindaki otomatik sigdirma etkinlestirilir. Onceki export onbellekleri yeniden belge uretilmesi icin gecersizlestirildi.

Dogrulama: core ve export testleri ile export istemci testleri gecti. 11. Soz p10+p11+p12, 8-sinif icin DigitalOcean loopback canary 6 artifact uretti; soru kagidi ve flashcard DOCX basliklari istenen metinle, dosya adlari eski slug bicimiyle eslesti. Normal ve mobil PDF gorunumu incelendi. Bu surum henuz production'a alinmadi.

## 2026-11-27

### CEVAP-IPUCU-BIRLESIK-EXPORT -- Production etkinlestirme

Kod, katalog sozlesmesi, secili kelime renderer paketi, karma kaynak legacy fallback testleri ve operasyon dokumantasyonu Rissor 0.4.19 commit kapsaminda hazirlandi. Bu ilerleme dosyasi kullanicinin acik istegiyle commit icin eklendi.

Kullanici ayri production onayini verdikten sonra Rissor 0.4.19 statik yayin ile DigitalOcean export worker birlikte guncellendi. 11. Soz ve Tabiat Risalesi icin reconciled secimler kullanilir; kapsanan kitapta eksik/gecersiz secim tamamen gizlenir. Diger kitaplarda legacy ilk-kelime ipuclari korunur. Karma belgelerde secim kaynak kitaba gore uygulanir.

Netlify deploy `6b09259020a05ce11aa29809`, katalog revizyonu `568e9c73ac9da8de3357c1177b091ff3cc42a5550edaf93a2515762b2a0f0194`; worker `/opt/rissor/releases/answer-hints-568e9c73` altindadir. Production HTTPS readiness Healthy; HTTPS API CORS ve 6-artifact export kontrolu gecti. 11. Soz p01 + Kucuk Sozler p08 karma testinde 24 kapsamli ve 36 legacy soru canary sonucuyla eslesti; normal/mobil PDF ilk sayfalari incelendi. Canary stale kaynak testinde artifact uretilmedi.

Onceki Netlify deploy `6b075ad322ada71457d3e8d3`; onceki worker/assets arsivi ve service backup `/opt/rissor/hint-canary-e82a200a/` altindadir. Rollback bilgisi `docs/augmentation-export-deployment.md` icindedir. Odakli testler ve 2.492 sayfali build gecti; daha genis JavaScript testinde ilgili olmayan rota/erisebilirlik/arama/stil sozlesmelerinde 8 hata kaldi.

## 2026-11-26

### SURUM-0.4.18 -- Parca materyalleri ve birlesik siniflar Netlify uretiminde

Uygulama surumu `0.4.17`den `0.4.18`e yukseltildi. Netlify uretim derlemesinde `PUBLIC_SEARCH_ENABLED=true` ve `PUBLIC_AUGMENTATION_ENABLED=true` kullanildi. Cevap kaniti icin ayri ozellik bayragi yoktur; ilgili deste kanit varligina baglandiginda ozellik kullanilir.

Dogrulama: Varlik esitleme ve manifest yenileme tamamlandi; 15.840 PDF dogrulandi ve 2.492 sayfa derlendi. Netlify `6b075ad322ada71457d3e8d3` dagitimini canliya aldi. Canli ana sayfa, kitap ve parca sayfalarinda HTTP 200, global arama ve birlestirme penceresinin acilmasi ve ornek cevap kaniti varligina erisim kontrol edildi. Ayri belge worker'i saglik kontrolune yanit verdi; worker kaynak kodu bu Netlify dagitimiyla guncellenmedi ve canli worker kod surumu dogrulanmadi.

## 2026-11-26

### PARCA-MATERYALLERI-VE-BIRLESIK-PARCA-SINIFLARI -- Bicim secimi, sinif tercihleri ve eksik dosyalar

Normal ve birlesik parca sayfalarinda bilgi kartlari ile soru kagitlari icin Word, PDF ve mobil PDF eylemleri ayri bicim secicilerine ve `Ac / Indir` dugmelerine toplandi. Kullanilamayan bicimler secilemez; bilgi kartlarini calisma dugmesi korunur. Normal parcalarda sinif araligi onay kutulari yalnizca secilen materyalleri gosterir ve secim tarayicida normal parca sayfalari arasinda ortak saklanir.

Birlesik parcalarin sinif secimleri her bir birlesik parca icin ayri saklanir. Hazirlanan siniflar otomatik secilir; henuz hazirlanmamis siniflar devre disi ve soluk gorunur. `Diger siniflari ekle` penceresi ile ek siniflar hazirlanabilir; yeni hazirlananlar secilirken onceki gorunurluk tercihleri korunur.

Kaydedilmis belge isi yuklendiginde beklenen bilgi karti ve soru kagidi dosyalari kontrol edilir. Tum dosyalari eksik siniflar devre disi birakilir; kismen eksik siniflarda mevcut dosyalar kullanilabilir kalir ve eksik bicimler secilemez. Eksik dosyalar icin uyari ve `Eksik dosyalari hazirla` eylemi gosterilir. Erisilemeyen servis, silinmis dosya olarak yorumlanmaz. Belge servisi de dosyalari eksik bir isi yeniden kullanmak yerine yeni is olusturur. Bu son davranisin uretimde calismasi icin guncel belge servisinin ayrica yayinlanmasi gerekir.

Dogrulama:

- `node --test src/features/augmentation/augmentationExportClient.test.mjs src/features/augmentation/augmentationProject.test.mjs`: 20 test gecti; tam, kismen eksik ve tumu eksik dosyalar ile servis hatalari kapsandi.
- `dotnet run --no-restore --configuration Release --project services/Rissor.Augmentation.Export.Tests`: eksik dosyali islerin yeniden olusturulmasi dahil 8 test gecti.
- Tarayicida normal parca seciminin sayfalar arasi kaliciligi, birlesik parca seciminin ayri kaliciligi, sinif ekleme penceresi ve eksik dosya durumlari kontrol edildi. Son belge hazirlama akisi canli servisle uctan uca dogrulanmadi.
- `npm run check` mevcut ve ilgisiz Astro tip hatalari nedeniyle basarisizdi. `partDownloads.test.mjs` icindeki iki mevcut test eski `/study/` yolunu bekledigi icin basarisizdi; uygulama `/calisma/` yolunu donduruyor.

## 2026-11-23

### CEVAP-IPUCU-DENEME-TEMELI -- Izole Batch denemesi icin yerel sozlesmeler ve hazirlik komutu eklendi

Soru-cevap cevaplarinin basindan sabit bir parca gostermek yerine, secilebilecek ipucu kelimelerini 1 tabanli kelime numaralariyla tanimlayan izole deneme temeli eklendi. Mevcut soru uretimi, bagimlilik bulma, eleme ve yayinlanmis calisma destesi akislari degistirilmedi. Deneme yalnizca kaynak soru-cevap dosyasini okur; kaynak metni, soru kagidini, bagimlilik sonucunu veya uygulama varliklarini yazmaz.

`npm run hints:prepare -- --source <dosya> --out <deneme-klasoru>` komutu, her kaynak soru-cevap dosyasi icin kaynak karmasi, numarali cevap kelimeleri, soru kimlikleri ve GPT-5.4 mini icin tek dosya kapsamli Batch JSONL istegi uretir. Cikti `build/hint-trials/` altinda tutulur ve commit kapsamina girmez. Yerel denetim, kelime sayisinin yuzde 25 sinirini, kimlikleri, yinelenen veya aralik disi kelime numaralarini ve `selected` / `no_safe_hint` karar tutarliligini kontrol eder. Ilk turda ipucu donmeyen soru, tum dosyayi yeniden gondermek yerine hedefli yeniden deneme adayi olur.

Dogrulama:

- `node --test scripts\\answer-hint-trial.test.mjs`: 6/6 sozlesme testi basariyla gecti.
- 11. Soz, 11. sinif, p01 kaynak soru-cevap dosyasi icin 40 soruluk yerel snapshot ve Batch JSONL hazirlandi; API istegi gonderilmedi.
- `npm run check` baslatildi; Vite onbellegi sahiplik izni gerektirdigi icin yukseltilmis izinle yeniden calistirildi, ancak bu calisma oturumunda Astro'nun nihai tani ozeti donmedi. Bu nedenle genel denetim basarili olarak kaydedilmedi.

Sonraki deneme asamasinda `npm run hints:collect -- --snapshot <snapshot.json> --batch-output <sonuc.jsonl> --out <deneme-klasoru>` eklendi. Komut Batch sonucundaki `custom_id` degerini snapshot ile birlestirir, yapisal kurallari yeniden denetler, normalize sonucu kaydeder ve yalnizca cozumlenmemis sorulari iceren `retry-batch-input.jsonl` dosyasini uretir. Odakli sozlesme testleri bu asamada 8/8 basariyla gecti. Bu adim da API istegi gondermez.

Bu ilerleme kaydi stage alanina eklenmedi.

### PROSEDUR-PROJE-KOKU-DUZELTMESI -- PDF varlik yenileme asamasi aktif uygulama projesinden calisiyor

Birlesik soru/DOCX/PDF/uygulama-varligi prosedurunun PDF uretim asamasindaki eski `C:\dev\rissor-ag` yolu, aktif uygulama projesi olan `C:\dev\rissor-ag-github-initial` ile degistirildi. Hem aciklayici calisma dizini hem de `Set-Location` komutu ayni proje kokune yonelir.

Bu duzeltme, `npm run pdf:generate` komutunun aktif `package.json` betiklerini ve dogru `assets` agacini kullanmasini saglar. Uygulama varliklarinda veya soru isleme verilerinde degisiklik yapilmaz.

## 2026-11-21

### BILGI-KARTI-OTURUM-KALICILIGI-VE-KONTROL-DUZENI -- Calisma oturumu yenilemelerde korunuyor

Bilgi karti calisma oturumu artik tarayici yerel depolamasinda kitap, okul araligi ve parca bazinda saklanir. Sayfa yenilendiginde aktif kart, kuyruk, verilen dereceler, kartin gorulme sayisi ve gorulen kart ilerlemesi geri yuklenir. Deste degismisse kaydedilmis durum guvenle atilir ve yeni oturum baslatilir.

Kart cevabi ilk goruldugunde kartin kendisine dokunmak/tiklamak karti `Zor` olarak daha sonraki siraya alir; ayni kart tekrar goruldugunde ayni eylem `Kolay` olarak oturumu tamamlar. Cevap goruldukten sonra `Soruyu gor` eylemi karti soru yuzune dondurur; kaynak metni ve cevap kaniti vurgulari kullanilabilir kalir.

`Yeniden basla` yalnizca oturum baslangicindan sonra gorunur. Kart ilerleme sayacinin ustunde yer alir ve uygulama temasiyla uyumlu uyarili bir onay penceresiyle korunur. Kontrol satirinda `Metni Gor`, soru yuzundeki `Cevabi goster` ve cevap yuzundeki derece eylemleri ayni yatay rayda tutulur; dar ekranlarda ray yatay kaydirilarak tum eylemler erisilebilir kalir.

Uygulama surumu `0.4.16`dan `0.4.17`ye yukseltildi. Uretim yapilandirmasinda `PUBLIC_AUGMENTATION_ENABLED=true` ve `PUBLIC_SEARCH_ENABLED=true` bayraklari aciktir. Cevap kaniti vurgulama ozelligi bir bayraga bagli degildir; ilgili destede `evidenceUrl` bulundugunda etkinlesir.

Dogrulama:

- `node --test src\\features\\study\\StudyPage.markup.test.mjs src\\features\\study\\studyPageClient.test.mjs src\\features\\study\\studySession.test.mjs src\\features\\study\\studySessionStorage.test.mjs`: calisma oturumu, kalicilik ve arayuz davranisi testleri basariyla gecti.
- `npm run check`: Astro tip denetimi calistirildi; `build/releases/staging-project/rissor-ag-v0.2.0/src/features/library/PartPage.astro` altindaki mevcut ve bu degisikliklerle ilgisiz `partNo` tip hatasi goruldu.
- `npm run assets:sync`, `npm run manifest:generate`, `npm run pdf:validate` ve `npx astro build`: varlik yenilemesi, manifest uretimi, PDF hazirlik denetimi ve statik `dist` ciktisi tamamlandi.

## 2026-11-20

### 11-SOZ-CEVAP-KANITI -- Bilgi kartlarinda cevap goruldukten sonra kaynak kaniti gosteriliyor.

11. Sozun tum sinif seviyeleri ve 16 parcasi icin cevap kaniti varliklari eklendi. Her soru bankasi dosyasi ilgili `.evidence.json` manifestine `evidenceUrl` ile baglanir. Manifestler, sorunun ve cevabin metindeki hangi ayrik parcalarindan cikarilabildigini kaydeder; bu calisma mevcut soru, bagimlilik ve eleme verilerini degistirmez.

Calisma sayfasinda `Metni Gor` alani soru yuzundeyken kanit vurgusu gostermez. Cevap acildiktan sonra ayni alan, dogrulanmis kanit araliklarini vurgular. Boyutlu/numarali ifadelerde (or. `Evvelen`, `Saniyen`) kanit yalnizca ilgili paragrafa daraltilir. Kaynak icinde yeterli dogrulanmis kanit bulunamayan kartlar ise kasitli olarak isaretsiz kalir.

Dogrulama:

- API tabanli bulucu ve ikinci dogrulayici gecisinden sonra 1.554 soru-kanit eslemesi kabul edildi; 366 kartta guvenilir parca bulunamadigi icin vurgulama eklenmedi.
- `node --test src\\features\\study\\studyPageClient.test.mjs`: 9/9 test basariyla gecti.
- Yerel calisma sayfasinda 11. Soz p07 ornekleri kontrol edildi: cevap acilmadan vurgulama yok; cevap sonrasi `Evvelen` ve `Saniyen` sorulari kendi paragraflarinda vurgulaniyor.

## 2026-11-05

### ACILIR-PANEL-GEZINMESI-ILETISIM-MENUSU-VE-SURUM-0.4.16 -- Basliklar konumunu korur, iletisim eylemleri tek menude toplanir

Tum `details` tabanli acilir-kapanir paneller acildiginda baslik, ekranda bir baslik satiri yukarida bosluk kalacak bicimde konumlanir. Bu davranis sinif araligi materyal gruplari, `Risale metni`, `Parca listesi` ve diger ilgili panellerde hem dar hem genis ekranda calisir. Hash hedefli hizli gecis dugmeleri de hedef panel zaten acik olsa bile ayni kaydirma mantigini kullanir.

Kitap genel sayfasinda `Parca listesi`, `Parca birlestirme ve kaydedilmis birlesik parcalar` bolumunun ustune tasindi; hizli gecis simgelerinin sirasi da buna gore degisti. Ingilizce karsiliklari `Part list` ve `Combine parts and saved combined parts` olarak korundu.

Masaustu navbarina `Iletisim` / `Contact` acilir menusu eklendi. Menu `Bize Ulasin` / `Contact Us`, `Tanitim dersi iste` / `Ask for demo lesson` ve `Abone ol` / `Subscribe` eylemlerini bir araya getirir. Abonelik eylemi, secili dildeki ana sayfa bulten formuna gider. Burger menu mevcut iletisim ve tanitim dersi eylemlerini korur; buna abonelik eylemi de eklendi. `Soru Bankalari` ve `Iletisim` ayni gorunur `▾` acilir-menu isaretini kullanir ve hover/focus durumunda yukari doner. Daralan masaustu navigasyonunda Iletisim etiketi yerine zarf simgesi gorunur.

Uygulama surumu `0.4.15`ten `0.4.16`ya yukseltilmistir. Uretim derlemesi `PUBLIC_AUGMENTATION_ENABLED=true` ve `PUBLIC_SEARCH_ENABLED=true` bayraklariyla alinmistir. Netlify uretim yayini `https://risaletedris.com` alaninda tamamlanmistir.

Dogrulama:

- `node --test src\\layouts\\BaseLayout.markup.test.mjs src\\i18n\\uiContract.test.mjs src\\features\\library\\pageAccessibility.test.mjs`: ilgili arayuz ve yerellestirme testleri basariyla gecti.
- `npm run build`: varlik esitlemesi, manifest uretimi, PDF denetimi ve statik Astro derlemesi basariyla tamamlandi.
- Canli ana sayfa ve `/soru-bankalari/short-words/` sayfasi HTTP 200 ile dogrulandi; Iletisim menusu, ortak `▾` isareti, bulten hedefi ve parca-listesi sirasi yayinlanan HTML'de gorundu.

Bu ilerleme kaydi stage alanina eklenmedi.

## 2026-11-04

### PARCA-SAYFASI-DAR-EKRAN-GECISI-VE-SURUM-0.4.15 -- Indirme paneli hizli gecisi yalnizca gerektiginde gorunur

Parca sayfasindaki `Soru Kagitlari ve Bilgi Kartlari` hizli gecis dugmesi, genis ekranlarda gizlendi. Bu gorunumde indirme ve bilgi karti paneli sag sutunda acik ve `sticky` olarak gorundugunden, ayri bir gecis eylemine gerek kalmaz. Dar ekranlarda sag sutun normal akisa dondugu icin ayni dugme gorunmeye ve kapali indirme panelini acarak ona gitmeye devam eder. `Risale metni` hizli gecisi her ekran genisliginde korunur.

Uygulama surumu `0.4.14`ten `0.4.15`e yukseltilmistir. Uretim derlemesi `PUBLIC_AUGMENTATION_ENABLED=true` ve `PUBLIC_SEARCH_ENABLED=true` bayraklariyla alinmistir. Netlify uretim yayini `https://risaletedris.com` alaninda tamamlanmistir.

Dogrulama:

- `node --test src\\features\\library\\pageAccessibility.test.mjs`: 16/16 test basariyla gecti.
- `npm run build`: varlik esitlemesi, manifest uretimi, PDF denetimi ve statik Astro derlemesi basariyla tamamlandi.
- Canli `/soru-bankalari/supreme-sign/parts/p13/` sayfasi HTTP 200 ile dogrulandi; duyarli indirme-paneli hizli gecis sinifi ve Risale metni gecisi yayinlanan HTML'de gorundu.

Bu ilerleme kaydi stage alanina eklenmedi.

### KITAP-SAYFASI-HIZLI-GECIS-VE-SURUM-0.4.14 -- Kitap ici arama, bolum dugmelerinin yanina tasindi

Her soru bankasinin genel sayfasinda kitap ici arama, kendi acilir-kapanir basligi olmaktan cikarildi. `Bu kitapta ara` / `Search this book` eylemi, parca sayfasindaki Onceki/Sonraki eylemleriyle uyumlu gorunumdeki hizli gecis satirina alindi. Arama acildiginda panel beyaz ust bantta, dugmenin hemen altinda gorunur; sayfa dugmeyi gorunur konuma kaydirir. Arama kapatildiginda klavye odagi tekrar gorunur hizli gecis dugmesine doner.

`Bu kitapta nasil ilerlenir?`, `Parca birlestirme ve kaydedilmis birlesik parcalar` ve `Parca listesi` hem Turkce hem Ingilizce yuzeyde ayni acilir-kapanir panel gorunumune getirildi. Bu uc panel dar ve genis ekranlarda varsayilan olarak kapali baslar; durumlari kalici olarak saklanmaz. Hizli gecis simgeleri kapali hedef panelleri acarak ilgili bolume gider.

Uygulama surumu `0.4.13`ten `0.4.14`e yukseltilmistir. Uretim derlemesi `PUBLIC_AUGMENTATION_ENABLED=true` ve `PUBLIC_SEARCH_ENABLED=true` bayraklariyla alinmistir. Netlify uretim yayini `https://risaletedris.com` alaninda tamamlanmistir; Netlify yapilandirmasi da iki bayragi acik tutar.

Dogrulama:

- `node --test src\\features\\library\\pageAccessibility.test.mjs`: 16/16 test basariyla gecti.
- `npm run build`: arama ve parca birlestirme bayraklari acik uretim ciktisi olusturuldu.
- Canli `/soru-bankalari/short-words/` sayfasi HTTP 200 ile dogrulandi; hizli gecis, kitap ici arama hostu ve kapali kitap panelleri yayinlanan HTML'de gorundu.

Bu ilerleme kaydi stage alanina eklenmedi.

## 2026-11-03

### INGILIZCE-PARCA-BIRLESTIRME-KATALOGU-VE-SURUM-0.4.13 -- Ingilizce raflardaki soru kaynaklari augmentation kataloguna eklendi

`supreme-sign`, `short-words`, `11-soz-eng`, `13-soz-eng` ve `18-soz-eng` kitaplari parca birlestirme katalogunun hedef kitap listesine eklendi. Ilk iki kitap, parca dosyasi adlarindan turetilen basliklarla; son uc kitap ise kaynak adlarindaki `-with-arabic` eki uygulama kitap kimliklerine eslenerek islenir. Boylece uygulama kitap kimligi ile TextDataEditor kaynak kimligi arasindaki fark, artik augmentation importunu dislamaz.

Tam import sonucunda Ingilizce katalogda `Supreme Sign` icin 116 parca / 580 kaynak, `Short Words` icin 67 parca / 335 kaynak, `11th Word` icin 16 parca / 80 kaynak, `13th Word` icin 5 parca / 25 kaynak ve `18th Word` icin 3 parca / 15 kaynak bulunur. Ortak katalog 16 kitaba ulasti. Boylece Ingilizce raflardan birlestirme penceresi acilir ve kaynak soru bankalari yuklenir.

Uygulama surumu `0.4.12`den `0.4.13`e yukseltildi. Uretim derlemesinde `PUBLIC_AUGMENTATION_ENABLED=true` ve `PUBLIC_SEARCH_ENABLED=true` kullanildi; Netlify yapilandirmasi da bu iki bayragi acik tutar. Netlify uretim yayini `6aea4dbd6173127aa13e149c` kimligiyle tamamlandi. Uzak belge export worker'i kendi `assets/augmentation-catalog.json` kopyasini kullandigindan, Netlify statik yayiniyla ayni katalog ve augmentation-bank varliklari ayrica worker'a esitlenmelidir. Bu esitleme yapilmadan yeni Ingilizce birlestirilmis parcalar icin belge hazirlama calismaz.

Dogrulama:

- `node --test scripts\\augmentation-bank.test.mjs`: 5/5 test basariyla gecti.
- `npm run augmentation:import`: 120 yeni Ingilizce augmentation-bank dosyasi yazildi, 3.840 mevcut kaynak degismeden korundu ve hata olusmadi.
- Uretim `dist/assets/augmentation-catalog.json` icinde bes Ingilizce kitabin tum parca sayilari dogrulandi.
- Canli katalog, Ingilizce kitap sayfasi ve `11-soz-eng` augmentation-bank kaynagi HTTP 200 ile dogrulandi; arama ve birlestirme arayuzleri ayni sayfada etkin gorundu.

Bu ilerleme kaydi stage alanina eklenmedi.

### TANITIM-DERSI-ISTEGI-VE-SURUM-0.4.12 -- Ana sayfadan ve menuden yerellestirilmis tanitim dersi e-postasi aciliyor

Ana sayfaya Turkce `Tanitim dersi iste`, Ingilizce `Ask for demo lesson` dugmesi eklendi. Ayni eylem burger menude `Bize Ulasin` / `Contact Us` baglantisinin hemen altinda da bulunur. Dugme, secili site diline uygun olarak onceden doldurulmus konu ve govdeyle `risaletedris@gmail.com` adresine bir e-posta taslagi acar. Turkce taslak haftalik Risale-i Nur dersinin gunu, saati, yeri, telefon numarasi ve ad-soyad bilgisini; Ingilizce taslak bunlarin yerellestirilmis karsiliklarini ister.

Eylem genel iletisim e-postasindan ayri tutuldu; kullanici hem ana sayfada hem menude gorunur bir tanitim dersi cagrisi gorur. Diller arasi geciste hem dugme metni hem de e-posta konusu ve govdesi secili dile gore degisir.

Uygulama surumu `0.4.10`dan `0.4.12`ye yukseltildi. Uretim derlemesi `PUBLIC_AUGMENTATION_ENABLED=true` ve `PUBLIC_SEARCH_ENABLED=true` bayraklariyla alindi. Netlify uretim yayini `6aea3f2dd3396a81b06a3800` kimligiyle tamamlandi ve `https://risaletedris.com` alan adinda yayina alindi.

Dogrulama:

- `npm run build`: arama ve parca artirma etkin uretim `dist` cikti olusturuldu.
- Netlify dagitimi `ready` durumunda tamamlandi; `newsletter-subscribe` fonksiyonu dagitima dahil edildi.
- Canli Turkce ana sayfada `Tanitim dersi iste`, Ingilizce ana sayfada `Ask for demo lesson` metinleri HTTP 200 yanitlariyla dogrulandi.
- `git diff --cached --check`: stage edilmis kaynak ve surum degisikliklerinde bosluk hatasi bulunmadi.

Bu ilerleme kaydi stage alanina eklenmedi.

### OKUL-ARALIKLARI-VE-URETIM-OZELLIKLERI -- Tekil sinif adlari kaldirildi, arama ve artirma yayinlarda guvenceye alindi

Kullaniciya gorunen tekil `2. sinif`, `5. sinif`, `8. sinif` ve `11. sinif` seviye adlari, merkezi etiket sozlugunde okul araliklariyla degistirildi. Turkce yuzeyde `2-3. siniflar`, `4-6. siniflar`, `7-9. siniflar` ve `10-12. siniflar`; Ingilizce yuzeyde `Grades 2-3`, `Grades 4-6`, `Grades 7-9` ve `Grades 10-12` kullanilir. Indirme paneli bu etiketleri `2-3. siniflar icin materyaller` / `Materials for Grades 2-3` biciminde tamamlar. Dahili grade slug'lari, belge dosya adlari ve kaynak veri yapisi degistirilmedi.

Ana sayfa etiketleri, Turkce ve Ingilizce `Nasil Oluyor?` sayfalari, parca indirmeleri, calisma oturumu baglami ve kisisel parca artirma yuzeyleri ayni aralik sozlugune baglandi. Ingilizce ana sayfadaki `Content by grade level` basligi da `Content by school range` olarak duzeltildi.

Arama ve parca artirma ozellikleri uretim derlemesinde varsayilan olarak acik hale getirildi; Netlify yapilandirmasindaki acik `true` bayraklari korunuyor. Artirma istemcisinin varsayilan export API adresi de canli `https://augmentation.risaletedris.com/api/augmentation` hizmetidir. Bu sayede `dist` klasoru Netlify'da tekrar derlenmeden dogrudan yayimlansa bile arama ve artirma kapali derlenmez.

Uygulama surumu `0.4.9`dan `0.4.10`a yukseltildi ve Netlify uretim yayini `6ae8f22c5cbc4fad7b7ac490` dagitim kimligiyle tamamlandi.

Dogrulama:

- `node --test src\config\features.test.mjs src\i18n\libraryLabels.test.mjs src\i18n\uiContract.test.mjs src\features\library\pageAccessibility.test.mjs src\features\study\StudyPage.markup.test.mjs`: 37 test basariyla gecti.
- `npm run build`: 38.718 dosyali `dist` cikti uretti; 2.492 statik sayfa derlendi.
- Canli sayfalarda okul araligi metni, global arama hostu, artirma adasi ve canli export worker URL'si dogrulandi.

Bu ilerleme kaydi stage alanina eklenmedi.

## 2026-11-03

### SORU-BANKALARI-ROTA-VE-PARCA-OKUMA-ARAYUZU -- Turkce rota, artirma secimi ve parca sayfasi gezinmesi yenilendi

Turkce kitap alaninin gorunen yolu `/kitaplar/` yerine `/soru-bankalari/` olarak degistirildi; ilgili liste, kitap, parca ve kisisel artirma rotalari bu yeni dizine tasindi. Turkce menudeki ad `Soru Bankalari`, liste basligi `Soru bankalari ve Bilgi Kartlari` olarak yenilendi. Ingilizce yuzeyde de karsilik gelen adlar `Question Banks` ve `Question Sheets and Flashcards` olacak sekilde guncellendi.

Kitap parca listesine artirma girisi eklendi. Bu giris baslangicta parca secmez; kullanici ayni kitaptan araliksiz parcalar sectiginde `Komsulari Sec` eylemi etkinlesir ve secili araligin iki yanindaki parcalari ekler. Mevcut tek parca sayfasindaki kilitli acik parca davranisi korunurken, kisisel artirma ve calisma baglantilari yeni Turkce rota ile uyumlu hale getirildi.

Parca okuma sayfasinda `Bu parcayla ne yapabilirim?`, `Soru Kagitlari ve Bilgi Kartlari` ve `Risale metni` ayni gorunumde acilir-kapanir paneller haline getirildi. Ilk ve son panel her ekranda kapali baslar; indirme ve bilgi karti paneli genis ekranda acik, dar ekranda kapali baslar. Dar ekranda indirme ve bilgi karti paneli Risale metninden once siralanir. Basligin altindaki hizli gecis simgeleri bu iki bolume gider ve kapali hedef paneli otomatik acar; Onceki/Sonraki gezinmesi de bu simgelerin yanina tasindi. Dar ekranda yalnizca yon oku, genis ekranda ise parca numarasi ile kelime sinirinda kisaltilmis hedef baslik gosterilir. Indirme panelinde farkli yas gruplarinin kullanimi ve her okul araligi icin farkli alti soru kagidi oldugunu anlatan Turkce ve Ingilizce iki ayri paragraf bulunur.

Parca birlestirme akisi `Parcalari Birleştir` ve `Sorulari Hazirla` olarak adlandirildi; Ingilizce karsiliklari `Combine Parts` ve `Prepare Questions` oldu. Yeni birlestirilmis parca tarayici yerel deposuna kaydedilir, detay sayfasinda belgeleri otomatik hazirlamaya baslar ve gecici URL tetikleyicisi temizlenir. Parca adi icin `Kaydet` dugmesi yalnizca kaydedilmis addan farkli, bos olmayan bir deger girildiginde etkinlesir. Yedek disa aktarma eylemi `Yedekle` / `Back Up` olarak sadelestirildi.

Dogrulama:

- `git diff --cached --check`: stage edilen kaynak ve rota degisikliklerinde bosluk hatasi bulunmadi.
- Kullanici istegi uzerine build calistirilmadi.
- Yerel parca sayfasi `http://127.0.0.1:4321/soru-bankalari/tabiat-risalesi/parts/p06/` HTTP 200 ile dogrulandi.

Bu ilerleme kaydi stage alanina eklenmedi.

## 2026-11-01

### DERS-AKISI-VIDEO-INDIRMELERI-KALDIRILDI -- Videolar yalnizca uygulama icinde oynatilacak hale getirildi

`Ders Akisi` sayfasindaki her video kartindan ayri video indirme dugmesi kaldirildi. Tarayicinin yerlesik video denetiminde de `controlslist="nodownload"` kullanilarak destekleyen tarayicilarda indirme eylemi gizlendi. Bu bir kullanici arayuzu kisitlamasidir; bir web tarayicisina aktariilan medya dosyalarinin teknik olarak mutlak bicimde indirilmesini engellemez.

Artik kullanilmayan Turkce `Videoyu indir` ve Ingilizce `Download video` arayuz metinleri ortak yerellestirme sozlugunden kaldirildi. Erisilebilirlik/arayuz testi, video oynaticisinda indirme kisitlamasinin bulundugunu ve video dosyasina yonelik indirme baglantisinin geri gelmedigini denetleyecek sekilde guncellendi.

Uygulama surumu `0.4.8`den `0.4.9`a yukseltildi.

Dogrulama:

- `git diff --cached --check`: stage edilen degisikliklerde bosluk hatasi bulunmadi.
- `node --test src\features\library\pageAccessibility.test.mjs`: 16/16 test basariyla gecti.
- `npm run build`: `assets:sync`, manifest ve PDF denetiminden sonra 2.492 statik sayfa uretilerek `dist` yenilendi.
- Netlify uretim yayini: `6ae7763720072fef1c687625`; canli `/ders-akisi/` sayfasinda HTTP 200, `controlslist="nodownload"` ve indirme metninin kaldirildigi dogrulandi.

Bu ilerleme kaydi bilerek stage alanina eklenmedi.

## 2026-11-01

### ARTIRMA-BELGE-BASLIKLARI-VE-KATALOG-ESITLEME -- Derece basliklari, eski proje yenilemesi ve uretim bayraklari duzeltildi

Parca artirma ile uretilen Soru Kagidi ve Bilgi Karti belgelerinin basligina, tek parca belgelerde oldugu gibi sinif derecesi eklendi. Ornegin 5. sinif icin birlestirilen parcalarin belge basligi artik `5sinif P01 ... + P02 ... - Set 1` bicimindedir; dosya adindaki derece ile belge icerigi tutarlidir. Bu duzeltme normal ve mobil DOCX/PDF ciktilari ile her iki belge turune uygulanir.

Tarayicida daha once kaydedilmis bir artirma projesi, belge uretiminden hemen once guncel katalogla karsilastirilir. Katalog surumu degismisse secilmis parcalar, kaynak tarifleri ve metinler guncel katalogdan yeniden kurulur; yenilenen proje kaydedilip eski is kuyugu onbellegi temizlenir. Boylece katalog yenilenmesinden sonra "The project catalog revision is stale" hatasina yol acan yerel proje verisiyle disa aktarma yapilmaz.

Netlify yapilandirmasina global arama ve parca artirma icin derleme zamanli bayraklar eklendi. Artirma istemcisi uretimde dogrudan `https://augmentation.risaletedris.com/api/augmentation` export hizmetini kullanir. Uygulama surumu `0.4.6`dan `0.4.8`e yukseltildi; `0.4.8` statik uretim yayini Netlify'a tamamlandi. Ayrica export worker kaynak kodu ve katalog varliklarinin bu yayinla birlikte ayri sunucuda esitlenmesi gerekir; bu hizmet statik Netlify yayinindan bagimsiz dagitilir.

Dogrulama:

- `dotnet run --project services\Rissor.Augmentation.Export.Tests\Rissor.Augmentation.Export.Tests.csproj -c Release`: export baslik derecesi regresyon testi dahil tum worker testleri basariyla gecti.
- `node --test src\features\augmentation\augmentationProject.test.mjs src\features\augmentation\augmentationExportClient.test.mjs`: 17/17 test basariyla gecti.
- Yerel export worker ile olusturulan gercek 5. sinif birlestirilmis belge basliginin `5sinif` ile basladigi DOCX iceriginde dogrulandi.
- `npx astro build`: 2.492 statik sayfa uretildi; PDF hazirlik denetimi `15840/15840` sonucuyla gecti.
- Uretim derlemesinde global arama ve parca artirma denetimlerinin etkin oldugu, export worker CORS on-ucusunun `risaletedris.com` icin basarili oldugu kontrol edildi.

Bu ilerleme kaydi bilerek stage alanina eklenmedi.

## 2026-10-30

### E-POSTA-DUYURU-ABONELIGI-VE-YERELLESTIRILMIS-ROTA-ALTYAPISI -- Brevo cift onay akisi ve TR/EN kalici URL duzeni tamamlandi

Turkce ve Ingilizce ana sayfalara e-posta duyuru karti eklendi. Kart e-posta adresi, duyuru dili secimi ve acik riza onayi alir; varsayilan duyuru dili sayfanin diliyle eslesir. Formun erisilebilir canli durum mesaji ve gorunmeyen bot alani bulunur. Cift onaydan sonra gorunen sonuc sayfalari Turkce `/bulten-onayi/`, Ingilizce `/en/newsletter-confirmed/` yollarinda kullaniciya aboneligin onaylandigini bildirir.

Netlify fonksiyonu Brevo'nun cift onay API'sine baglandi. Gizli API anahtari yalnizca sunucu tarafinda kalir; uygulama e-posta adreslerini yerelde saklamaz. Abone, `RisaleTedris Announcements` listesine (kimlik: `4`) eklenir; `ANNOUNCEMENT_LANGUAGE`, `CONSENT_VERSION` ve `SIGNUP_SOURCE` Brevo kisi nitelikleri olarak kaydedilir. Brevo'daki Turkce ve Ingilizce cift-onay sablonlari ile alan adi dogrulamasi tamamlandi. Gerekli Netlify gizli ortam degiskenleri `.env.example` dosyasinda belgelendi; `/api/newsletter/subscribe` istegi fonksiyona yonlendirilir.

Gorunen uygulama yollarinin dili yerellestirildi. Turkce tarafta `/kitaplar/`, `/ders-akisi/`, `/calisma/`, `/temalar/` ve `/bulten-onayi/`; Ingilizce tarafta `/en/books/`, `/en/how-it-works/`, `/en/lesson-flow/`, `/en/study/`, `/en/themes/` ve `/en/newsletter-confirmed/` kullanilir. Dil tercihi kalici kalir ve ayni sayfanin diger dildeki yerellestirilmis yoluna gecirir. Canonical ile Turkce, Ingilizce ve `x-default` alternate baglantilari eklendi. Eski adresler ve yer imiyle acilan derin calisma destesi baglantilari, parametrelerini koruyarak kalici `301` yonlendirmelerle yeni yollara tasinir.

Bu birlesik calisma icin uygulama surumu `0.4.1`den `0.4.6`ya yukseltilmistir. Netlify uretim yayini `6ae4f455780d934a86a6f9c5` dagitim kimligiyle tamamlandi; arama ve parca artirma bayraklari etkin tutuldu.

Dogrulama:

- Newsletter fonksiyonunun e-posta ve Brevo yapilandirma denetimleri gecti; cift-onay akisi canli ortamda calisti.
- Odakli kutuphane, calisma rotasi ve parca artirma testleri `28/28` gecti.
- `npx astro build`: 2.492 statik sayfa basariyla uretildi.
- Canli `301` kontrolleri eski kitap, ders akisi, Ingilizce nasil oluyor ve derin calisma destesi adreslerinin beklenen yeni yollara gittigini dogruladi.
- `git diff --check`: kaynak degisikliklerinde bosluk hatasi bulunmadi.

Bu ilerleme kaydi bilerek stage alanina eklenmedi.

## 2026-10-18

### INGILIZCE-NASIL-OLUYOR-VE-SURUM-0.4.1 -- Tam İngilizce sayfa eşitliği sağlandı ve düzeltme sürümü yayınlandı

İngilizce `/en/nasil-oluyor/` yolundaki kısa, ayrı tasarımlı sayfa kaldırıldı. Sayfa artık Türkçe `Nasıl Oluyor?` sayfasının kullandığı ortak `HowItWorksPage` bileşenini kullanır; 14 bölümlük hikâye, karşılaştırma kartları, soru-cevap örneği, bilgi kartı görseli, ders akışı, ödül motifi ve kapanış bölümü İngilizceye çevrildi. Böylece İngilizce ve Türkçe rotalar aynı bilgi mimarisi ve görsel düzeni korurken, her rota yalnız kendi dilindeki tek `h1` ve 14 bölümü üretir.

Önceki `0.4.0` uygulama sürümünün üzerine, bu canlı düzeltme için `package.json` ve `package-lock.json` içinde `0.4.1` yama sürümü verildi. Netlify üretim yayını `6ad4cc30bdc92d79810a9891` dağıtım kimliğiyle tamamlandı. Derleme, `PUBLIC_AUGMENTATION_ENABLED=true` ve `PUBLIC_SEARCH_ENABLED=true` bayraklarıyla çalıştı; kitap varlıkları değişmediği için Netlify sıfır değişen dosya yükledi. Ayrıntılı Netlify kayıtları `docs/netlify-production-deployment.md` dosyasına eklendi.

Doğrulama:

- `node --test src/features/library/pageAccessibility.test.mjs`: 16/16 test geçti.
- `npx astro build`: 1.660 statik sayfa başarıyla üretildi.
- Canlı İngilizce sayfa: `200 OK`, 14 `how-section`, İngilizce kapanış başlığı ve ortak bilgi kartı görsel düzeni doğrulandı.

Bu ilerleme kaydı bilerek stage alanına eklenmedi.

### INGILIZCE-ARAYUZ-VE-ILETISIM-ALANI -- Dil tercihi kalıcılaştırıldı, İngilizce yüzeyler tamamlandı ve iletişim çubuğu sadeleştirildi

Üst menüdeki tema denetimi yerine karşı dile geçen dil düğmesi eklendi. Türkçe sayfalarda `English`, İngilizce sayfalarda `Türkçe` görünür; kullanıcının seçimi tarayıcı depolamasında saklanır ve sonraki ziyaretlerde karşılık gelen yerelleştirilmiş yola yönlendirilir. Tema RisaleTedris olarak sabitlendi.

İngilizce ana sayfa başlığı, kitap menüsü, iletişim alanı ve iletişim eylemi yerelleştirildi. İngilizce `How Does It Work?` sayfası artık Türkçe sayfa gövdesini göstermiyor; aynı çalışma akışını İngilizce açıklıyor.

Alt iletişim çubuğu siyah zemin üzerinde `#a4a4a7` destek metni ve beyaz ana mesaj kullanacak şekilde yeniden tasarlandı. `Contact Us` düğmesi beyaz yüzey ve siyah metinle, ilgili ana mesajla aynı hiyerarşide sunuluyor. Nötr metnin siyah zemin üzerindeki kontrastı `8.42:1` olarak doğrulandı.

Doğrulama:

- `node --test src/layouts/BaseLayout.markup.test.mjs`: 11/11 test geçti.
- `node --test src/styles/globalCssContract.test.mjs`: 20/20 test geçti.

Bu ilerleme kaydı bilerek stage alanına eklenmedi.

## 2026-10-17

### SUPREME-SIGN-VE-SABIT-ILETISIM-CUBUGU -- İngilizce Supreme Sign yayın varlıkları tamamlandı ve iletişim çubuğu pencere altına sabitlendi

İngilizce `Supreme Sign`, Türkçe Âyetü'l-Kübra ile aynı 116 bölüm üzerinden beş sınıf düzeyi için üretildi. Amerikan Müslüman hedef kitlesine yönelik soru istemi kullanılarak 580 soru-cevap dosyası hazırlandı; 580 bağımlılık yan dosyası doğrulandı, eleme ve yeniden üretim akışından geçirildi. Son çıktılar TextDataEditor `sourceLib` kaynağına, uygulama varlıklarına, 580 çalışma destesine, 2.320 DOCX ve 2.320 PDF belgesine aktarıldı. İngilizce Küçük Boy Risaleler rafında `Supreme Sign`, `Short Words` eserinin solunda yer alacak şekilde kaydedildi; kapak renkleri Türkçe Âyetü'l-Kübra ile eşitlendi.

Kısa sayfalarda iletişim çubuğunun altında kalan boşluk kaldırıldı. Sayfa gövdesi ve uygulama kabuğu esnek sütun düzenine alınarak ana içerik kalan pencere yüksekliğini dolduruyor; böylece "Sorularınız ve önerileriniz için" iletişim çubuğu hem kısa hem uzun ekranlarda pencerenin veya belgenin doğal alt sınırında kalıyor.

Doğrulama:

- `npm run pdf:validate -- --book supreme-sign --docx-root C:\\`: uygulamadaki normal ve mobil PDF çiftleri doğrulandı.
- `node --test src/styles/globalCssContract.test.mjs src/layouts/BaseLayout.markup.test.mjs`: 31/31 test geçti.
- `npx astro build`: statik kitap, 116 Supreme Sign parça sayfası ile üretildi.

Bu ilerleme kaydı bilerek stage alanına eklenmedi.

## 2026-08-30

### KULLANIM-ARAYUZU-DUZENLEMELERI -- Flashcard, kitap kapakları ve geliştirme ayarları güncellendi

`Study` sayfasında soru görünümüne yeni `Metni gör` düğmesi eklendi; cevap ekranındaki mevcut görüntüleme akışına paralel olarak soru tarafında da metin açılır davranışı tutarlı hale getirildi. Öne çıkan kart boyutlandırmaları ve kitap kapağı yüzey oranı sonrasında talep edilen görsel denge ayarlarına göre güncellendi; buna bağlı olarak kullanılabilirlik metin ölçekleri yeniden denendi. Netlify ile production yayını için `PUBLIC_SEARCH_ENABLED` ve `PUBLIC_AUGMENTATION_ENABLED` bayrakları aktif olacak şekilde ilgili build komutlandırması korunup belgelendi.

Bu ilerleme kaydı bilerek stage alanına eklenmedi.

# Ilerleme Kaydi

Bu dosya commit geçmisini teknik Türkçe ile özetler. En yeni kayit en üstte yer alir.


## 2026-08-23

### DERS-AKISI-VIDEOLAR-VE-DOSYA-KAYITLARI -- Ders akisi videolari üretim ve indirme akisina entegre edildi

"Ders Akisi" sayfasindaki video katalogi, `D:\risale-redris-egitim-videolari\\bunuÄ±larÄ± kullan` klasöründen gelen beÅŸ ders akisi videosu ile zenginlestirildi ve mevcut `bilgi-kartlari-nasil-kullanilir.mp4` dosyasiyla birlikte oynatip indirebilecek sekilde tek bir medya akisina alindi.
Video kartlarinin baslik ve açiklama metinleri ilgili locale bloklarina eklendi; hem TR hem EN akisinda `videoDownloadLabel` etiketleri ile dosya indirme islemi aktif oldu.
"Nasil Oluyor?" tarafindaki placeholder plani, yeni videolar için ayri bir akis planlandi; bu ilerleme kaydi stage edilmeden dokümantasyona düzeltildi.

Not:
- Bu `docs/ilerleme.md` dosya degisikligi özellikle bilinçli olarak stage alanina eklenmedi.

## 2026-08-01

### ARAMA-TEMA-VE-SURUM-PAKETI -- Arama, tema tercihi ve uygulama 0.3.0 paketi tamamlandi

Önceki uygulama sürümü `0.2.0`, `DERS-AKISI-VIDEO-TUTARLILIGI` commit'ine ait sürüm olarak kayda geçirildi. Bu kaydin sonunda tamamlanan arama sonuçlari ve baglamsal alintilar, kitap içi arama geçisi, sonuç baglantisinda aramanin kapanmasi ve eski Arduvaz tercihini bir defalik RisaleTedris temasina tasiyan sürümlemeli tema göçü ile birlikte yeni uygulama sürümü `0.3.0` olarak belirlendi. `0.3.0`, bu commit'in sonunda olusan uygulama durumuna aittir.

Varlik kitapliginda degisiklik yapilmadi; uygulama `0.3.0` da öncekiyle ayni `2026.08.01` asset sürümünü kullaniyor. Yeni asset ZIP'i olusturulmadi. Yalnizca yeni proje dagitim paketi hazirlandi: `build/releases/rissor-ag-v0.3.0.zip` (149.706.873 bayt; SHA-256 `75F4B4E65E103E76187B18213114C85D8CEA5D05CF66704CD332279CE4BCD2CC`). Paketteki `RELEASE-MANIFEST.json`, uygulama `0.3.0` ile `2026.08.01` asset sürümünü eslestiriyor.

Üretim çiktisi `PUBLIC_SEARCH_ENABLED=true` ve `PUBLIC_AUGMENTATION_ENABLED=true` ile olusturuldu ve Netlify production'a yayimlandi. Tema göçü eski kaydedilmis Arduvaz degerini yalnizca açik tercih isareti yoksa bir kez RisaleTedris'e çeviriyor; yeni tema seçimleri açik tercih olarak saklanip sonraki ziyaretlerde korunuyor. Bu ilerleme kaydi bilerek stage alanina alinmadi.

### SURUM-PAKETLEME -- Uygulama ve tam varlik kitapligi sürümleri paketlendi

Uygulama için önceki `0.1.0` sürümünden sonraki yeni dagitim sürümü `0.2.0` olarak belirlendi; bu sürüm `DERS-AKISI-VIDEO-TUTARLILIGI` commit'ine aittir. Bu uygulama sürümünde kullanilan tam `assets/` kitapligi `2026.08.01` sürüm numarasiyla sabitlendi. Asset kitapligi ZIP'i önce olusturuldu: `build/releases/rissor-assets-v2026.08.01.zip` (766.013.652 bayt; SHA-256 `5DF278B57A70527795DD6FF524D7635BF3110947C45515ACD880E3122821D0F7`).

Ardindan ayri proje dagitim paketi olusturuldu: `build/releases/rissor-ag-v0.2.0.zip` (149.702.657 bayt; SHA-256 `A8C26D3A8BED7115AF6799788E0AAE4FC7C763FBF573E95CDBD4EC40B75B5384`). Proje paketindeki `RELEASE-MANIFEST.json`, uygulama `0.2.0` sürümünün `2026.08.01` varlik kitapligi ile kullanilacagini ve asset ZIP özetini kaydediyor. Proje ZIP'i ayri asset ZIP'inin kurulacagi `assets/` klasörünü içermez; dagitimda iki paket birlikte kullanilmalidir.

`Ders Akisi` içindeki final soru adimi, final dosyalari yerine mevcut soru bankasindaki sorular arasindan seçim yapilacagini yansitacak sekilde belgelerde de netlestirildi. Bu ilerleme kaydi bilerek stage alanina alinmadi.

### DERS-AKISI-VIDEO-TUTARLILIGI -- Bilgi karti videosu ve ders akisi açiklamasi gerçek kullanima uyarlandi

`Ders Akisi` sayfasindaki genel `Ders videolari` ifadesi, mevcut tek videonun gerçekten anlattigi bilgi karti hazirlama ve dört bölümlü dönüsümlü kullanim sürecini açiklayacak sekilde degistirildi. Bir setin 24 karttan dört adet altisar kartlik bölüme ayrilmasi, iki setten sekiz bölüm olusabilmesi, biten bölümün ortak kart havuzuna birakilip yeni bölüm alinmasi ve bölümlerin 4'er adimli siralari (`1, 5, 9...`, `2, 6, 10...` vb.) sayfada açiklandi. Ayni açiklamalar Ingilizce arayüz sözlügüne de eklendi.

`Nasil Oluyor?` sayfasindaki henüz çekilmemis bes video yer tutucusu ve bunlarin çekim açiklamalari görünür isaretleme olmaktan çikarilip Astro/HTML yorumlarina alindi. Ileride kullanilacak hatirlatmalar kaynakta korunuyor; üretim sayfasinda bos video kutulari görünmüyor.

Üretim öncesi karar bekleyen tutarlilik notlari:

- Arayüz ve eski smoke sözlesmeleri ayni parça için `6 farkli soru seti` diyor; 2925 soru bankasi JSON dosyasinin tamaminda `sets` dizisi su anda tek elemanli. Bunun veri üretim hatti mi yoksa tanitim metni mi olarak düzeltilmesi gerektigi kararlastirilmali.
- `Ders Akisi` final dosyalari beklemek yerine mevcut soru bankasindan final sinavinda kullanilacak sorularin seçilecegini belirtiyor; bu nedenle önceki final-dosyasi tutarsizligi giderildi.
- Netlify Git build'inde DOCX/PDF varliklarinin nasil saglanacagi kesinlestirilmeli; yerel build `pdf:validate` adiminda 11700 PDF bekliyor, ancak belge klasörleri Git tarafindan yok sayiliyor.
- Üretimde artirma belge disa aktarimi için localhost varsayilani yerine erisilebilir bir export worker/API ve `risaletedris.com` özel alan adi yapilandirmasi dogrulanmali.

Dogrulama:

- `npm run check`: 162 dosyada 0 hata, 0 uyari ve 0 ipucu.
- Ders akisi erisilebilirlik ve UI sözlügü odakli testler: 26/26.
- `npm run build`: 1226 statik sayfa basariyla üretildi; 11700/11700 beklenen PDF dogrulandi.
- Bu ilerleme kaydi bilerek stage alanina alinmadi.

## 2026-07-31

### KITAP-KAPAKLARI-VE-PARCA-ARTIRMA -- Kitap raflari kapak görünümüne geçirildi ve parça artirma yönlendirmesi açiklandi

Kitaplar sayfasindaki yatay raflarda yer alan özet kartlari, dogrudan kitaplara baglanan erisilebilir kapak kartlarina dönüstürüldü. Parça ve sinif rozeti kalabaligi kaldirildi; her eser kendine özgü kapak rengi ve süslemeyle sunuldu. Kullanicinin sagladigi Barla © 001 Liva Nur yazi tipi uygulama varligi olarak paketlendi, Netlify dagitiminda ziyaretçinin bilgisayarindaki yazi tiplerine bagli kalmadan yüklenmesi saglandi ve kitap adlarinin kapak üzerindeki yazi boyutu üç katina çikarildi. Ilk kitap grubu Küçük Boy Risaleler olarak yeniden adlandirildi.

Kitap parça listeleri sadelestirildi: tekrar eden yetenek rozetleri ile ayri okuma dügmeleri kaldirildi ve parça basligi tek ana baglanti olarak birakildi. Kitap ve parça sayfalarindaki Kitaplar kirintisi ana sayfa yerine dogrudan katalog sayfasina baglandi.

Bu Parçayi Artir dügmesinin yanina, açik metnin baska Risale metinleriyle birlestirilerek daha büyük bir ders metni hazirlanabilecegini açiklayan uyarlanabilir yardim metni eklendi. Ayni metnin Ingilizce karsiligi tipli arayüz sözlügüne dahil edildi. Nasil Oluyor? sayfasinda tesvik sisteminin henüz uygulamada bulunmadigi ve final soru dosyalarinin hazirlik asamasinda oldugu açikça belirtildi.

Dogrulama:

- CSS, erisilebilirlik ve arayüz sözlügü odakli 45/45 test geçti.
- `astro check`: 162 dosyada 0 hata, 0 uyari ve 0 ipucu.
- `PUBLIC_SEARCH_ENABLED=true` ve `PUBLIC_AUGMENTATION_ENABLED=true` degerleriyle 1226 statik sayfa basariyla üretildi.
- Derlenmis çiktida ana sayfa arama denetimi ve search manifesti ile örnek parça sayfasinda augmentation launcher ve istemci adasi dogrulandi.
- Dogrulanan çikti Netlify `search-enabled-test` alias'ina deploy edildi; deploy ID: `6a6cf27b37deccf3de063ba2`.
- Test alias'i: `https://search-enabled-test--super-duckanoo-207a41.netlify.app`
- Bu ilerleme kaydi bilerek stage alanina alinmadi.

### SOZLER-NASIL-OLUYOR-TEMA-VE-ARAMA -- Kitap katalogu genisletildi, tanitim sayfasi ve arama seçenekleri yenilendi

Kitap kataloguna 11. Söz, 13. Söz, 18. Söz, 24. Söz, 31. Söz, 32. Söz ve 33. Söz eklendi. Her yeni kitap için parça metinleri, sinif düzeylerine göre soru ve artirma bankalari, kitap metadata'si, parça etiketleri ve üretilmis uygulama verileri içe aktarildi. Katalog iki görünür gruba ayrildi: mevcut dört eser Küçük Kitaplar, yeni eklenen eserler Sözler altinda toplandi. Kitaplar sayfasinda her grup yatay kaydirilabilir bir raf olarak, masaüstü Kitaplar menüsünde ise grup alt menüleri olarak sunuluyor. Üst menüde yalniz kitap adlari gösteriliyor; parça ve seviye özetleri kaldirildi.

Ana sayfanin tanitim metni ve eylemleri yenilendi. Külliyat görseli transparan rnk-kulliyat.png ile degistirildi ve görsel yüzeyi bölüm arka planini dogrudan gösterecek hale getirildi. Ortak içerik genisligi yaklasik 1080 pikselden 1320 piksele çikarildi. Navigasyon sirasi Kitaplar, Nasil Oluyor?, Ders Akisi olarak düzenlendi; Nasil Oluyor? baglantisi hem masaüstü hem burger menüsünde ayni ortak modelden üretiliyor. Geçerli menü göstergesi basligin alt sinirina tasindi, arama denetiminin yanina uyarlanabilir tema ayari eklendi ve Kitaplar oku tema metin rengini devralacak sekilde düzeltildi.

Video metninin anlatim akisi web sayfasina uyarlanarak yeni Nasil Oluyor? sayfasi hazirlandi. Anlatici metni korunurken video çekim yönergelerinin yerini kartlar, etiketler, karsilastirmalar, süreç adimlari ve ileride eklenecek ders videolari için açiklamali yer tutucular aldi. Üç farkli sinifa ait renkli bilgi karti fotografi dogru yöne çevrilmis sunumuyla sayfaya yerlestirildi.

Mürekkep temasinda logo, üst menü, açilir kitap menüleri ve ana sayfa eylemleri koyu yüzeyle uyumlu hale getirildi. Navigasyon metinleri ve kitap oku beyaz, açik mavi birincil dügmelerin metinleri siyah yapildi. Ana sayfadaki Nasil Oluyor? dügmesi beyaz zemin ve siyah metinle, Ders Akisi dügmesi beyaz metinle gösteriliyor. Tema disindaki renk düzenleri degistirilmedi.

Global arama ve kitap içi arama ayni iki düzeyli denetim modeline geçirildi. Basit düzeyde Tüm kelimeler ile Tam ifade, Gelismis düzeyde Mantiksal arama ile Yakinlik seçenekleri bulunuyor. Joker karakterler bagimsiz seçenek olmaktan çikarildi; * ve ? bütün arama biçimlerinde otomatik yorumlaniyor. Bu davranis tam ifade, mantiksal terimler, yakinlik ve p5? gibi parça numarasi kaliplarini da kapsiyor. Yakinlik aramasi seçilen kelime uzakligini gerçek token konumlari üzerinden denetleyecek sekilde tamamlandi.

Dogrulama:

- Arama odakli çalistirmada 27 takim altinda 74/74 test geçti.
- npm test: 110 üst düzey grupta 270/270 test basariyla geçti.
- npm run check: 162 dosyada 0 hata, 0 uyari ve 0 ipucu.
- git diff --check: bosluk veya birlestirme isareti hatasi bulunmadi.
- Bu kayittan önce uygulama degisiklikleri stage alanina alindi; docs/ilerleme.md bilerek stage edilmedi.

## 2026-07-28

### UST-MENU-LOGO-HERO-VE-INDIRMELER -- Üst menü, marka görseli, ana sayfa yerlesimi ve indirme katalogu düzeltildi

Ana sayfanin masaüstü üst menüsündeki `Kitaplar` açilir menüsü korundu ve Ayetül Kübra, Küçük Sözler, Meyve Risalesi ile Tabiat Risalesi ögeleri yerellestirilmis gerçek kitap yollarina baglandi. Geçici `Küçük Sözler` ve `Meyve Risalesi` üst menü ögeleri kaldirilarak önceki yapidaki `Örnek Ders Akisi` ve etkin tema baglantilari geri getirildi. Eksik `site-header__controls` sarmalayicisi onarildi; dar ekran burger menüsünün mevcut ortak navigasyon modeli korunmaya devam etti.

Sol üst marka görseli `rt.png`, göreli bir statik yol yerine Astro kaynak varligi olarak `src/assets/site/rt.png` konumuna tasindi ve `BaseLayout` tarafindan içe aktarildi. Böylece logo yalniz ana sayfada degil, iç içe kitap, parça ve çalisma yollarinda da dogru çözümleniyor. Logonun önce `assets/images` altinda tutulmasinin manifest üreticisi tarafindan bos bir `images` kitabi gibi algilanmasina yol açtigi görüldü; bos klasör kaldirildi ve üretilen katalog yeniden dört kitaba indirildi.

Ana sayfadaki `rahle-boy-kulliyat-2.webp` görselinin metne olan yatay uzakligi, basliktaki yaklasik bir büyük `R` harfi genisligine göre uyarlanabilir hale getirildi ve genis ekrandaki ek saga öteleme kaldirildi. `640px` ve altindaki tek sütunlu yerlesimde görsel ortalanip yüzdeyle saga itilmek yerine sol baslangica baglandi; yalniz ayni görsel ölçüsüne uygun küçük, uyarlanabilir bir girinti ve mevcut `0.76` ölçegi korundu.

Birlestirilen üretilmis kitap modüllerinde bütün parça `downloads` nesnelerinin bos kaldigi ve bu nedenle “Indirmeler ve Çalismalar” alaninda Word/PDF eylemlerinin görünmedigi tespit edildi. Yerel belge varliklarindan manifest yeniden üretildi. Katalog tekrar 4 kitap, 321 parça, 1605 çalisma destesi, 3210 Word belgesi, 3210 normal PDF ve 3210 mobil PDF içeriyor. Üretilmis katalogda Word sayisinin sifira düsmesini ve PDF toplamlarinin Word toplamindan ayrilmasini reddeden regresyon testi eklendi.

Dogrulama:

- Navigasyon, indirme görünüm modeli, erisilebilirlik, üretilmis veri ve yerlesim odakli çalistirmada 31/31 test geçti.
- Ayri CSS ve yerlesim sözlesmesi çalistirmasinda 19/19 test geçti.
- `npm run check`: 150 dosyada 0 hata, 0 uyari ve 0 ipucu.
- `npm run pdf:validate`: beklenen 6420/6420 PDF hazir bulundu; 3210 normal ve 3210 mobil PDF dogrulandi.
- Production build statik route üretimini tamamladi; komut çalisma ortaminin 120 saniyelik sinirina son çikti adiminda takildi. Üretilen örnek Küçük Sözler P01 sayfasinda 10 Word baglantisi bulundu ve örneklenen hedef DOCX dosyalarinin `dist/assets/` altinda mevcut oldugu dogrulandi.
- Mevcut Netlify test alias'ina veya ana production alanina yeni dagitim yapilmadi; eski test dagitimi yeniden deploy edilene kadar bos indirme katalogunu göstermeye devam eder.

## 2026-07-23

### QAGENERATORLIB-YEREL-NUGET -- Makineye bagli kaynak kod referanslari kaldirildi

Export worker ve çalisma destesi ön seçicisinin kullanici bilgisayarindaki `QAGeneratorLib.csproj` dosyasina bagli varsayilan ve sabit yollari kaldirildi. QAGeneratorLib `4.1.13`, kaynak kod içermeyen derlenmis `packages/QAGeneratorLib.4.1.13.nupkg` paketi olarak repository içindeki yerel NuGet feed'ine eklendi. Paket QAGeneratorLib DLL'ini ve OpenXML, Markdig, HtmlAgilityPack, SkiaSharp ile System.Text.Json bagimlilik metadata'sini içeriyor. Paket SHA-256 degeri ayri dosyada sabitlendi ve kaynak sözlesme testi tarafindan dogrulaniyor.

Root `NuGet.config` yerel `packages/` feed'ini tanimliyor. Export worker ve study preselector varsayilan olarak `PackageReference` kullaniyor; böylece yeni bir clone yalniz `dotnet restore` ile derlenebiliyor ve ayri QAGeneratorSolution checkout'una ihtiyaç duymuyor. QAGeneratorLib üzerinde dogrudan gelistirme yapanlar için `QAGENERATOR_LIB_PROJECT` açik kaynak override'i korundu. Study preselector `net6.0` yerine `net9.0` hedeflemeye geçirildi; tam yerel çalisma için yalniz .NET 9 SDK/runtime yeterli hale geldi.

`README.md`, temiz clone kurulumu, tam `assets/` ZIP yerlesimi, `npm run refresh`, statik ve tam worker çalisma yollari ile optional source override davranisini açiklayacak sekilde güncellendi. Tam ve sürümle eslesen `assets/` klasörü çikarildiktan sonra `npm ci`, `npm run refresh` ve `npm run dev` akisi arama, indirme, çalisma ve belge hazirlama özelliklerini yerelde sagliyor.

Dogrulama:

- Ilk kirmizi sözlesmede iki kullaniciya özel kaynak yolu ve eksik yerel NuGet feed'i için 3/3 beklenen basarisizlik görüldü.
- QAGeneratorLib paket sözlesmesi: 3/3 test geçti; package reference, optional source override, yerel feed ve SHA-256 dogrulandi.
- Bos `.tmp/portable-nuget` paket cache'iyle export worker ve study preselector restore islemleri NuGet.org bagimliliklariyla basariyla tamamlandi.
- Export worker ve `net9.0` study preselector source override kapaliyken Release modunda 0 hata ve 0 uyariyla derlendi.
- Paketli export worker izole `http://127.0.0.1:5099/health/ready` adresinde HTTP 200 ve `Healthy` döndürdü.
- Augmentation Core test harness'i 6/6, Export test harness'i 6/6 geçti.
- `npm test`: 110 üst düzey grupta 260/260 test basariyla geçti.

### MASAUSTU-GEZINME-VE-MOBIL-HERO -- Masaüstü navigasyonu ve dar ekran hero yerlesimi iyilestirildi

Genis ekranlarda kitaplara ve temel uygulama bölümlerine dogrudan erisim saglamak için görünür birincil navigasyon eklendi. `960px` ve üzerindeki görünüm masaüstü navigasyonunu, `959px` ve altindaki görünüm mevcut burger menüsünü kullaniyor. Iki sunum ayni yerellestirilmis baglanti modelinden üretiliyor, geçerli bölüm durumunu paylasiyor ve JavaScript çalismadiginda da erisilebilir baglantilar sunuyor. Arama ile burger menüsünün birbirini kapatma davranisi korundu.

Ana sayfa `640px` ve altinda tek sütuna geçtiginde kitap koleksiyonu görselini gereginden fazla asagi iten genis ekran satir boslugu ve asagi yönlü dönüsüm düzeltildi. Dar yerlesimde satir boslugu `20px` olarak sinirlandi, görselin asagi ötelenmesi kaldirildi ve ölçek baslangici üst kenara tasindi. `641px` ve üzerindeki yan yana hero sunumu degistirilmedi.

Arama ve kisisel parça artirma özellikleri birlikte etkinlestirilerek yeni çikti üretildi. Artirma belge disa aktarimlarinin çalismasi için `PUBLIC_AUGMENTATION_EXPORT_API=https://augmentation.risaletedris.com/api/augmentation` production adresi derlenmis pakete açikça katildi. Dogrulanan `dist` çiktisi ana production alanina dokunulmadan Netlify `search-enabled-test` alias'ina `--no-build` ile dagitildi.

Ilk beta belge hazirlama denemesinde worker CORS listesi yalniz production origin'lerini içerdigi için tarayici export istegini engelledi. Worker systemd yapilandirmasina ayri `beta-cors.conf` drop-in dosyasiyla `Augmentation__AllowedOrigins__3=https://search-enabled-test--super-duckanoo-207a41.netlify.app` eklendi ve `rissor-augmentation.service` yeniden baslatildi. Genel wildcard origin açilmadi; yalniz tam beta origin'i izin listesine katildi.

Dogrulama:

- Ilk kirmizi tarayici testinde `390px` görünümde eylem dügmeleri ile koleksiyon görseli arasindaki bosluk `175px` ölçüldü ve `96px` üst sinirini asti.
- Düzenleme sonrasinda ayni bosluk `20px` ölçüldü; `320px`, `390px` ve `640px` genisliklerde yatay tasma bulunmadi, `641px` görünümde iki sütunlu düzen korundu.
- Navigasyon tarayici testleri `4/4`, mobil hero regresyon testi `1/1` ve CSS sözlesme testleri `12/12` geçti.
- `npm test`: 109 üst düzey grupta 257/257 test basariyla geçti.
- Astro production build'i `PUBLIC_SEARCH_ENABLED=true`, `PUBLIC_AUGMENTATION_ENABLED=true` ve production artirma API adresiyle 668 statik sayfayi basariyla üretti.
- Derlenmis ana sayfada arama denetimi ve search manifesti, örnek parça sayfasinda artirma giris alani, istemci paketinde production artirma API adresi dogrulandi.
- Worker yeniden baslatildiktan sonra `https://augmentation.risaletedris.com/health/ready` adresi `Healthy` döndürdü.
- Beta origin'i için CORS preflight yaniti `204` ile birlikte tam `Access-Control-Allow-Origin`, `Access-Control-Allow-Methods: POST` ve `Access-Control-Allow-Headers: content-type` basliklarini döndürdü; production origin'i için mevcut CORS erisimi de korundu.
- Netlify deploy ID: `6a61a4c031afde5558d41a1c`; CLI `Deploy is live` sonucunu verdi.
- Test alias'i: `https://search-enabled-test--super-duckanoo-207a41.netlify.app`
- Ana production URL'sine `--prod` dagitimi yapilmadi.

## 2026-07-22

### ARAMA-VE-PARCA-ARTIRMA-TEST-DAGITIMI -- Arama ve parça artirma açik test alias'ina dagitildi

Arama ve kisisel parça artirma özellikleri production build ortaminda birlikte açildi. Build `PUBLIC_SEARCH_ENABLED=true`, `PUBLIC_AUGMENTATION_ENABLED=true` ve `PUBLIC_AUGMENTATION_EXPORT_API=https://augmentation.risaletedris.com/api/augmentation` degerleriyle üretildi. Ignore edilen belge kaynaklari `C:\<kitap>\<sinif>` agaçlarindan yeniden hazirlandi; 3210 normal DOCX, 3210 normal PDF ve 3210 mobil PDF katalog sözlesmesi korunarak build'e katildi.

Dogrulanan `dist` çiktisi Netlify site `b27017c2-44f5-4618-a9b4-c3c01299565f` üzerinde yalnizca `search-enabled-test` alias'ina dagitildi; ana production URL'sine `--prod` dagitimi yapilmadi. Netlify deploy kaydi `ready` durumuna geçti, hata bildirmedi ve alias baglantisini yeni deploy'a bagladi.

Dogrulama:

- `npm run pdf:validate:strict -- --mobile-docx-root C:\`: beklenen 6420/6420 PDF hazir bulundu; 3210 normal ve 3210 mobil PDF dogrulandi.
- Astro production build'i 668 statik sayfayi basariyla üretti; `dist` içinde 3210 DOCX ve 6420 PDF bulundu.
- Derlenmis ana sayfada search host/manifest, search worker dosyasi, parça sayfasinda augmentation giris alani ve augmentation bundle'inda production API adresi dogrulandi.
- `https://augmentation.risaletedris.com/health/ready`: HTTP 200 ve `Healthy` döndürdü.
- Netlify deploy ID: `6a603799d330aad8b9688faf`; API durumu `ready`, hata mesaji yok, 668 generated page ve 6428 changed asset raporlandi.
- Test alias'i: `https://search-enabled-test--super-duckanoo-207a41.netlify.app`
- Kalici deploy baglantisi: `https://6a603799d330aad8b9688faf--super-duckanoo-207a41.netlify.app`
- Bu çalisma ortamindan Netlify CDN'e yapilan son HTTP içerik istekleri TLS baglanti sifirlamasiyla engellendi. Netlify CLI'nin `Deploy is live` sonucu ve Netlify API'nin `ready` kaydi dogrulandi; tarayicidan son kullanici smoke kontrolü ayrica yapilmalidir.
- `npm run smoke:html`, arama veya augmentation eksikligi nedeniyle degil, betigin yeni ana sayfada artik bulunmayan eski tanitim metinlerini beklemesi nedeniyle basarisiz oldu. Statik smoke beklentilerinin güncel ana sayfa sözlesmesine uyarlanmasi sonraki bakim isi olarak açik birakildi.

## 2026-07-21

### ARAMA-GERI-DONUS-DURUMU -- Sonuç ve panel durumu geri dönüste korundu

Ana sayfa aramasi, exact canonical URL imzasiyla eslesen son sonuç listesini, toplam sayiyi ve scroll konumunu namespaced `history.state` snapshot'inda tutuyor. Canonical sonuç veya `Bu kitapta ara` baglantisina basilmadan hemen önce güncel scroll degeri snapshot'a yaziliyor. Back ile ana sayfaya dönüldügünde eslesen snapshot sonuçlari aninda geri getiriliyor ve `Önceki arama sonuçlari geri yüklendi` durumu gösteriliyor. URL durumu degisirse eski snapshot temizleniyor; kullanici geri yüklenen aramada ilk degisikligi yaptiginda worker/shard hatti normal biçimde yeniden hazirlaniyor.

Ilk gerçek Chrome denemesi gelistirme sayfasinin JavaScript heap'ini BFCache içinde korumadigini gösterdi: scroll tarayici tarafindan geri gelse de sayfa isaretçisi kayboldu. Davranis bu tarayici varsayimina birakilmadi. History snapshot yedegiyle ayni Back akisinda sonuçlar ve scroll geri geldi; test içi session worker sayaci birde kaldigi için ikinci worker kurulmadigi dogrulandi.

Panelin açik/kapali sunum durumu global ve kitap baglamlari için ayri tek-bit anahtarlarla `sessionStorage` içinde tutuluyor. Sorgu, biçim ve filtreler URL/history durumunda kaliyor; sunum modülü sorgu verisi veya `localStorage` kullanmiyor. Menünün aramayi kapatmasi, Escape/kapatma ve normal açma yollari bu biti güncelliyor. Planin 7.7 ve 7.8 dilimleri tamamlandi; böylece Faz 7'nin sekiz dilimi de isaretlendi.

Dogrulama:

- Ilk kirmizi kapida eksik sunum modülü ve iki ada baglantisi için 3 beklenen basarisizlik görüldü.
- URL snapshot, session sunum durumu, global/kitap ada ve i18n odak testleri: 25/25 geçti.
- Ilk Chrome kapisi BFCache varsayimini reddetti; history snapshot uygulamasindan sonra `npm run dev:web -- --port 4322` üzerinde iki tarayici dosyasi 15/15 geçti.
- `npm test`: 109 üst düzey grupta 254 test basariyla geçti.
- `npm run check`: 149 dosyada 0 hata, 0 uyari ve 0 ipucu.
- Gelistirme sunucusu dogrulamadan sonra durduruldu; production build veya dagitim yapilmadi.

### ARAMA-URL-GECMISI -- Arama durumu yenileme ve tarayici geçmisine baglandi

Global ve sabit-kitap aramasindaki sorgu, biçim, alan, kitap, yakinlik ve okul araligi geçisleri artik canonical URL parametrelerine ayni anda yaziliyor. Ortak `replaceSearchUrlState` yardimcisi geçerli pathname ile hash'i ve tarayicinin mevcut `history.state` degerini koruyarak `history.replaceState` kullaniyor. Böylece yazilan her karakter paylasilabilir/yenilenebilir duruma dönüsürken history uzunlugu artmiyor ve Back dügmesi bir tus vurusu dizisine dönüsmüyor.

Yeni history girdileri yalniz normal baglanti gezinmeleriyle olusuyor: canonical sonuç baglantisi parça sayfasina, `Bu kitapta ara` baglantisi sabit kitap baglamina ve `Tüm kitaplarda ara` baglantisi global baglama gidiyor. Gerçek Chrome testleri URL'nin refresh sonrasinda sorgu/biçim/kapsami geri kurdugunu, sonuç sayfasindan Back ile global sonuçlara dönüldügünü, Forward ile ayni parçaya yeniden gidildigini ve global-kitap baglam geçisinin Back/Forward boyunca dogru denetimleri korudugunu dogruladi.

Planin 7.5 ve 7.6 dilimleri tamamlandi. 7.7'deki scroll konumu ve canli tarayici durumu korunurken ikinci tam worker baslangicini önleme sarti bu committe tamamlanmis sayilmadi; burada yalniz görünür durum ve gezinme dogrulugu kanitlandi.

Dogrulama:

- Ilk kirmizi kapida URL helper export'u ve iki adanin baglantisi için 3 beklenen basarisizlik görüldü.
- URL durumu ile global/kitap ada kaynak sözlesmeleri: 12/12 test geçti.
- `npm run dev:web -- --port 4322` gelistirme sunucusunda iki tarayici dosyasi: 13/13 Chrome testi geçti.
- `npm test`: 108 üst düzey grupta 251 test basariyla geçti.
- `npm run check`: 147 dosyada 0 hata, 0 uyari ve 0 ipucu.
- Gelistirme sunucusu dogrulamadan sonra durduruldu; production build veya dagitim yapilmadi.

### ARAMA-SHARD-ONBELLEGI -- Kitap seçimi artimli shard yüklemesine baglandi

Global arama artik ilk açilista manifestteki bütün shard'lari kosulsuz yüklemek yerine yalniz URL/durum içinde seçili kitaplarin referanslarini yüklüyor. Shard yükleyicisine kitap slug'i ile content hash birlesimine dayanan oturum içi bellek cache'i eklendi. Seçili kitaplar degistiginde hazir shard'lar agdan yeniden istenmiyor; worker'a da yalniz yeni indirilen shard'lar `initialize` mesajiyla gönderiliyor. Worker çekirdeginin mevcut analiz cache'i böylece ayni içerik için ikinci tokenizasyonu önlüyor.

Henüz yüklenmemis bir kitap seçildiginde önce hazir kitaplardan gelen mevcut sonuçlar görünür kaliyor ve canli durum metni sonuçlarin geçici oldugunu, kaç kitabin hazir bulundugunu açikça bildiriyor. Yeni shard indirilip worker tarafindan hazirlandiktan sonra ayni sorgu tam seçili baglamla yeniden yürütülüyor ve durum `hazir` oluyor. Geciktirilmis shard içeren gerçek tarayici testi, kitabi kaldirip yeniden seçmenin ikinci bir ag istegi olusturmadigini dogruluyor.

Tarayici kapisi ayrica loader hazir olayi ile worker'in ilk `initialize` cevabi arasindaki dar bir yarisi ortaya çikardi. Arayüz artik worker gerçekten hazir olmadan `hazir` durumu yayimlamiyor; bu aralikta yapilan kitap seçiminin atlanmasi engellendi. Planin 7.3 ve 7.4 dilimleri tamamlandi.

Dogrulama:

- Ilk kirmizi kapida cache sonucu, seçim eszamanlayicisi ve geçici durum metni için 3 beklenen basarisizlik görüldü.
- Shard yükleyici, ana sayfa kaynak sözlesmesi ve i18n odak testleri: 17/17 geçti.
- `npm run dev:web -- --port 4322` gelistirme sunucusunda ana sayfa Chrome testleri: 8/8 geçti.
- `npm test`: 108 üst düzey grupta 250 test basariyla geçti.
- `npm run check`: 147 dosyada 0 hata, 0 uyari ve 0 ipucu.
- Gelistirme sunucusu dogrulamadan sonra durduruldu; production build veya dagitim yapilmadi.

### KITAP-SECICI-EYLEMLERI -- Ana sayfa kitap seçicisine toplu seçim eylemleri eklendi

Ana sayfadaki kitap filtresi mevcut daraltilabilir ayrinti denetimi içinde tutuldu ve kalici, genis bir kitap çipi satiri olusturulmadi. Denetime `Tümünü seç` ve `Seçimi temizle` eylemleri eklendi. Temizleme, üretilmis kitap sirasindaki ilk kitabi seçili birakarak en az bir kitap korumasini sürdürüyor; tümünü seçme ise seçimi manifestteki üretilmis siraya geri getiriyor. Zaten ulasilan durumun eylem dügmesi devre disi birakiliyor ve tek kalan kitabin onay kutusu mevcut reducer korumasiyla kaldirilamiyor.

Toplu seçim geçisleri ortak arama reducer'ina yalniz global baglamda çalisan açik eylemler olarak eklendi. Sabit kitap baglami bu eylemlerde ayni durum nesnesini koruyor. Türkçe ve Ingilizce dügme metinleri tipli sözlüge katildi; ortak `SearchControls` sözlesmesi ile ana sayfa baglantisi ve gerçek tarayici davranisi testlerle kapsandi. Planin 7.1 ve 7.2 dilimleri tamamlandi.

Dogrulama:

- Reducer, ortak denetim, ana sayfa ve i18n odak testleri: 23 test basariyla geçti.
- Önceden baslatilmis `npm run dev:web -- --port 4322` gelistirme sunucusunda yeni kitap seçici Chrome testi: 1/1 geçti.
- `npm test`: 108 üst düzey grupta 249 test basariyla geçti.
- `npm run check`: 147 dosyada 0 hata, 0 uyari ve 0 ipucu.
- Gelistirme sunucusu dogrulamadan sonra durduruldu; production build veya dagitim yapilmadi.

### ARAMA-BAGLAM-AKTARIMI -- Global ve kitap aramasi arasinda açik URL aktarimi eklendi

Global sonuç satirlari iki ayri gezinme amaci sunacak sekilde düzenlendi. Ana sonuç baglantisi canonical parça yoluna gitmeye devam ediyor. Ayri `Bu kitapta ara` eylemi ise mevcut sorguyu, arama biçimini, alan kapsamlarini ve yakinlik uzakligini URL üzerinden ilgili kitap sayfasina tasiyor. Kitap sayfasi bu URL durumunu açilista okuyup baglami geçerli kitaba sabitliyor, paneli arama niyetiyle açiyor ve yalniz o kitabin shard'ini hazirliyor.

Kitap paneline `Tüm kitaplarda ara` eylemi eklendi. Bu eylem JavaScript içi sessiz bir baglam degisimi yerine normal ve paylasilabilir bir baglanti üretiyor; ayni sorgu/biçim/kapsam/uzaklik degerlerini korurken kitap seçimini üretilmis siradaki dört kitabin tamamina genisletiyor. Ana sayfa URL ile gelen global durumu geri yüklüyor ve sorgu bulundugunda arama kaynaklarini arama niyeti olarak hazirliyor.

Sonuç karti stilleri canonical parça baglantisi ile kitap içi arama eylemini ayri odak hedefleri olarak gösterecek biçimde güncellendi. Dar ekranda iki hedef alt alta yerlesiyor. Planin 6.8 ve 6.9 dilimleri tamamlandi; böylece Faz 6'nin bütün uygulama dilimleri isaretlenmis oldu.

Dogrulama:

- URL/durum/bilesen/markup/CSS odak testleri: 43 test basariyla geçti.
- Gelistirme sunucusunda kitap ve ana sayfa birlikte: 9/9 Chrome testi basariyla geçti.
- `npm test`: 108 üst düzey grupta 248 test basariyla geçti.
- `npm run check`: 147 dosyada 0 hata, 0 uyari ve 0 ipucu.
- Gelistirme sunucusu testlerden sonra durduruldu; production build veya dagitim yapilmadi.
- Normal Astro sayfa geçisi yeni dedicated worker olusturdugu için sayfalar arasi analiz edilmis worker önbellegi yeniden kullanimina dair kanit kaydedilmedi; yalniz content-hash'li shard yanitlarinin tarayici önbellegine uygunlugu korunuyor. Bu mimari fark sonraki dayaniklilik/önbellek fazinda açikça ele alinmali.

### KITAP-ARAMA-WORKER-ENTEGRASYONU -- Kitap aramasi ortak denetimlerle worker hattina baglandi

Ana sayfa aramasindaki biçim, kapsam, mantiksal olusturucu, yakinlik ve yardim denetimleri `SearchControls` bilesenine ayrildi; hem global arama hem kitap aramasi artik ayni Preact denetim sistemini kullaniyor. Kitap sayfasindaki ada yalniz geçerli kitabin content-hash'li shard referansini aliyor, arama niyetiyle bu tek shard'i yüklüyor ve `book` baglamindaki worker istegini baska kitaplara genisletemiyor.

Worker'in sirali `partNo` sonuçlari önceki committe hazirlanan sunucuya baglandi. Böylece mevcut Astro parça satirlari yeniden üretilmeden tasiniyor/gizleniyor; okul sinif araligi worker istegine katiliyor ve sonuç sayaci ayni satir durumundan güncelleniyor. Shard veya worker arizasi halinde ayni giris ve okul seçimi baslik/parça numarasi metadata yedegini çalistiriyor; yeniden deneme eylemi görünür kaliyor. Eski ayri senkron DOM gizleme/sayaç kodu kaldirildi.

Gerçek tarayici kontrolü, bu checkout'ta DOCX/PDF kaynaklari ignore edildigi için üretilmis shard kayitlarindaki `gradeSlugs` alanlarinin bos kaldigini ortaya çikardi. Arama varligi üreticisi artik parça derecelerini belge indirmeleri ile mevcut sinif/parça bilgi karti destelerinin birlesiminden çikariyor. 1605 çalisma destesi bulunan yerel korpusta bu davranis, özgün dört shard hash'ini ve bes sinif degerini yeniden üretti. Eksik yerel belge kaynaklarinin neden oldugu sifir indirme metadata degisiklikleri geri alindi ve stage alanina katilmadi.

Plan durumu:

- 6.3, 6.4, 6.5, 6.7, 6.10 ve 6.11 tamamlandi; 6.6 önceki committe tamamlanmisti.
- 6.8 ve 6.9, global-kitap URL baglam aktarimi ile açik `Tüm kitaplarda ara` eylemi için sonraki commit döngüsüne birakildi.

Dogrulama:

- Odak kaynak/durum/route/sunucu testleri: 35 test basariyla geçti.
- `node --test scripts\search-index-assets.test.mjs`: 8 test basariyla geçti.
- `npm run manifest:generate`: 4 shard, 321 kayit ve 533.751 metin bayti; 667.460 JSON bayti ve 213.999 gzip bayti üretildi. Yerel eksik belge metadata çiktilari commit kapsamina alinmadi.
- Kitap Chrome testleri: tek shard, sabit kitap, metin+sinif kesisimi ve zorlanmis shard arizasi yedegi için 2/2 geçti.
- Ana sayfa Chrome regresyonu: ortak denetim ayristirmasindan sonra 6/6 geçti.
- `npm test`: 108 üst düzey grupta 246 test basariyla geçti.
- `npm run check`: 146 dosyada 0 hata, 0 uyari ve 0 ipucu.
- Gelistirme sunucusu kontrollerden sonra durduruldu; production build veya dagitim yapilmadi.

### KITAP-ARAMA-SATIR-SUNUCUSU -- Sunucu tarafli parça satirlari için siralama sunucusu eklendi

Kitap aramasinin worker sonuçlarini mevcut Astro satirlarina baglayabilmesi için kararli `partNo` degerleriyle çalisan dar kapsamli bir sunucu eklendi. Sunucu, worker sirasindaki eslesen satirlari ayni DOM dügümlerini tasiyarak öne aliyor, eslesmeyenleri gizliyor ve sonuç sayaci ile bos durumunu birlikte güncelliyor. Satirlar yeniden üretilmedigi için canonical parça baglantilari, basliklar ve yetenek rozetleri mevcut sunucu tarafli içerik olarak kaliyor.

Mevcut metadata aramasi ve okul sinif araligi filtresi de ayni sunucuyu kullanacak sekilde sadelestirildi. Böylece eski ayri DOM gizleme/sayaç kodu kaldirilirken full-text shard veya worker arizasinda kullanilacak baslik/parça numarasi yedegi korunmus oldu. Planin 6.6 dilimi tamamlandi; worker baglantisina bagli 6.5, 6.7, 6.10 ve 6.11 dilimleri çalisma halinde birakildi.

Dogrulama:

- Ilk çalistirmada eksik `createPartRowPresenter` disa aktarimi beklenen kirmizi durumu verdi.
- `node --test src\features\library\bookPageClient.test.mjs src\features\library\pageAccessibility.test.mjs`: 2 test takimi ve 19 test basariyla geçti.
- Kullanici talimati geregi production build veya dagitim yapilmadi.

### KITAP-ARAMA-KAPALI-KABUK -- Kitap aramasi daraltilabilir baglamsal denetime tasindi

Kitap sayfasindaki her zaman görünür metadata arama alani ve okul sinif araligi seçimi, yerel `details` denetimi içindeki `Bu kitapta ara` / `Search this book` tetikleyicisine tasindi. Bu ilk Faz 6 dilimi worker aramasini baglamadan önce mevcut baslik/parça numarasi filtresini ve sinif filtresini çalisir durumda tutuyor; JavaScript veya sonraki arama adimlari basarisiz oldugunda açilabilir metadata denetimleri ile sunucu tarafinda üretilmis parça satirlari kullanilabilir kaliyor.

Parça satirlarina worker sonuçlarinin sonraki dilimde güvenle baglanacagi kararli `partNo` tanimlayicisi eklendi. Regresyon sözlesmeleri okul araligi seçeneklerinin iç slug degerlerini, görünen aralik etiketlerini, canonical parça baglantilarini, yetenek rozetlerini ve sonuç sayacini koruyor. Planin 6.1 ve 6.2 dilimleri tamamlandi; plan ile bu ilerleme kaydi `.gitignore` kapsamindaki `docs/` altinda tutuldugu için stage alanina alinmadi.

Dogrulama:

- `node --test src\features\library\pageAccessibility.test.mjs src\features\library\bookPageClient.test.mjs`: 2 test takimi ve 17 test basariyla geçti.
- `npm run check`: 139 dosyada 0 hata, 0 uyari ve 0 ipucu.
- Kullanici talimati geregi production build veya dagitim yapilmadi.

## 2026-07-19

### ARAMA-SECENEKLERI-ORNEKLER-VE-MANTIKSAL-OLUSTURUCU -- Gelismis arama açiklamalari ve mantiksal arama olusturucu eklendi

Ana sayfa global aramasindaki gelismis arama seçenekleri daha açiklayici hale getirildi. `Mantiksal arama` ve `Joker karakterler` seçenekleri için Türkçe ve Ingilizce örnek kullanimlar eklendi. Boolean örnekleri `iman AND nur`, `iman OR rahmet` ve `iman AND NOT tabiat` gibi isleç davranislarini; joker karakter örnekleri `rah*`, `n?r` ve `iman*` gibi `*` ve `?` kullanimini açikliyor. Örnekler artik yalnizca kapali `Arama yardimi` ayrintisinda degil, ilgili arama biçimi seçildiginde dogrudan görünen ayri bir örnek panelinde gösteriliyor.

Mantiksal arama için satir tabanli olusturucu eklendi. Kullanici ilk metni ayri bir kutuya yaziyor, sonraki satirlarda `AND`, `OR` veya `NOT` islemini seçip yeni metni giriyor. `Satir ekle` yeni kosul satiri açiyor; `Satiri kaldir` istenmeyen kosulu kaldiriyor. Olusturucu bos satirlari sorguya katmadan güvenli biçimde tek bir Boolean sorgusu üretiyor ve ana arama kutusunu bu sorguyla esitliyor. Böylece kullanici ham `AND/OR/NOT` sözdizimini bilmeden çok kosullu arama yapabiliyor.

Arama motorunda gelismis modlarin yalniz etiket olarak kalmamasi için temel davranislar da baglandi. `Tam ifade` modu phrase eslesmesi yapiyor; `Mantiksal arama` modu `AND`, `OR` ve `NOT` isleçlerini degerlendiriyor; `Joker karakterler` modu `*` ve `?` kaliplarini normalized tokenlar üzerinde çalistiriyor. Bu ilk uygulama güvenli ve sinirli bir yerel arama davranisi sunuyor; daha kapsamli parser hata bildirimi ve gelismis proximity/wildcard sinirlari planin sonraki fazlarinda ayrintilandirilabilir.

Arayüzde `Satir ekle` ve `Satiri kaldir` dügmelerinin üzerine gelindiginde engelli imleci görünmesine neden olan genel `.button-muted` kurali düzeltildi. Aktif muted dügmeler artik normal tiklanabilir imleç gösteriyor; devre disi dügmeler ve tiklanamaz `span.button-muted` yer tutuculari `not-allowed` davranisini koruyor.

Notlar:

- `docs/some-problems-to-solve.md` bos ve bu is kapsamiyla iliskisi dogrulanmadigi için stage alanina alinmadi.
- Bu dilimde production build veya Netlify dagitimi yapilmadi.

Dogrulama:

- `node --test src\features\search\searchEngine.test.mjs src\features\search\HomeSearch.test.mjs src\i18n\uiContract.test.mjs`: 22 test basariyla geçti.
- `node --test src\styles\globalCssContract.test.mjs`: 10 test basariyla geçti.
- `node --test src\features\search\HomeSearch.test.mjs src\styles\globalCssContract.test.mjs`: 12 test basariyla geçti.
- `npm run check`: 139 dosyada 0 hata, 0 uyari ve 0 ipucu.

## 2026-07-19

### ANA-SAYFA-GORSEL-VIDEO-VE-TEST-ARAMA -- Ana sayfa görseli yenilendi, ders akisi videosu eklendi ve arama açik test yayini alindi

Ana sayfadaki çizim kitap görseli kaldirilarak `src/assets/home/rahle-boy-kulliyat-2.webp` içindeki rahle üzerindeki külliyat görseli kullanilacak hale getirildi. Mevcut hero yerlesimi korunarak görsel responsive, dekoratif ve hizli yüklenebilir sekilde Astro asset hattina baglandi.

`Örnek Ders Akisi` sayfasina yazili akistan önce video bölümü eklendi. Ilk video olarak `src/assets/lesson-flow/bilgi-kartlari-nasil-kullanilir.mp4` dosyasi yerlestirildi; bölüm metinleri Türkçe ve Ingilizce sözlüklere eklendi. Video bölümü, ileride gelecek videolarin ayni kart/grid yapisina eklenebilmesi için ayri bir medya bölümü olarak tasarlandi. Kullanici önce kisa video açiklamasini görebiliyor, videoyu sayfadan ayrilmadan oynatabiliyor ve hemen altinda mevcut yazili ders akisini okumaya devam edebiliyor.

Ana sayfa global aramasi production disi test yayini için etkinlestirildi. Arama özelligi build sirasinda `PUBLIC_SEARCH_ENABLED=true` ile açildi; üretilen HTML içinde arama tetikleyicisi, global manifest baglantisi ve kitap shard referanslari dogrulandi. Netlify yayini `--prod` kullanilmadan draft/alias olarak alindi; mevcut üretim sitesi üzerine yazilmadi.

Test yayini:

- `https://search-enabled-test--super-duckanoo-207a41.netlify.app`
- Netlify dagitim kaydi: `https://app.netlify.com/projects/super-duckanoo-207a41/deploys/6a5871e055df3878713ed228`

Notlar:

- Önceki draft adresi immutable oldugu için ayni URL üzerinde degistirilemedi; arama açik sürüm için yeni `search-enabled-test` alias yayini olusturuldu.
- Yerel ortamdan Netlify URL'sine yapilan `curl` kontrolü baglanti sifirlama hatasi verdi; Netlify CLI dagitimi canli olarak raporladi.
- `docs/some-problems-to-solve.md` bos ve bu is kapsamiyla iliskisi dogrulanmadigi için stage alanina alinmadi.

Dogrulama:

- `node --test src\features\library\pageAccessibility.test.mjs src\styles\globalCssContract.test.mjs src\i18n\uiContract.test.mjs`: 31 test basariyla geçti.
- `npm run check`: 139 dosyada 0 hata, 0 uyari ve 0 ipucu.
- `npm run build`: 668 statik sayfa basariyla üretildi; 6420/6420 beklenen PDF hazir bulundu.
- `PUBLIC_SEARCH_ENABLED=true npm run build`: arama açik production çiktisi üretildi; `dist/index.html` içinde `data-home-search-host`, arama manifesti ve `Tüm kitaplarda ara` tetikleyicisi dogrulandi.
- `netlify.cmd deploy --dir=dist --no-build --site b27017c2-44f5-4618-a9b4-c3c01299565f --alias search-enabled-test`: production disi draft/alias yayini basariyla tamamlandi.

## 2026-07-13

### GELISTIRME-SUNUCUSU-ASTRO-ONBELLEK-KURTARMA -- Windows cache kilidi için dev runner toparlamasi eklendi

`npm run dev` sirasinda Astro'nun `.astro/data-store.json.tmp` dosyasini `.astro/data-store.json` üzerine yeniden adlandirirken Windows `EPERM` hatasiyla çikabilmesi için dar kapsamli bir toparlama yolu eklendi. Dev runner artik Astro baslangici sifirdan farkli çikisla biterse ve basarisiz content-store temp dosyasi kalmissa yalniz üretilmis `.astro/data-store.json.tmp` ve `.astro/data-store.json` cache dosyalarini temizliyor, ardindan Astro'yu bir kez yeniden baslatiyor. Worker yasam döngüsü ve normal Astro hatalari için mevcut davranis korunuyor; kaynak dosyalarina veya production build hattina dokunulmadi.

Bu davranis için `scripts/dev.test.mjs` içine iki odak test eklendi: temp dosyasi yokken temizligin atlanmasi ve rename hatasindan kalan temp/store dosyalarinin temizlenmesi. Böylece Windows'a özgü bu gelistirme sunucusu arizasi kullanicinin elle `.astro` temizlemesini gerektirmeden bir sonraki baslangiçta toparlanabiliyor.

Dogrulama:

- `node --test scripts\dev.test.mjs`: 5 test basariyla geçti.
- `npm test`: 103 üst düzey gruptaki 232 testin tamami basariyla geçti.
- `npm run dev`: izinli yerel çalistirmada export worker `http://127.0.0.1:5098`, Astro `http://127.0.0.1:4321/` üzerinde hazir oldu.
- `curl.exe -I http://127.0.0.1:4321/`: ana sayfa `HTTP/1.1 200 OK` döndürdü.
- Gelistirme sunucusu dogrulamadan sonra durduruldu; `4321` ve `5098` portlarinda dinleyici kalmadi.
- Kullanici talimati geregi production build çalistirilmadi.

### PARCA-ARAMA-TDD-FAZ-5-UI -- Ana sayfa global arama dikey dilimi uygulandi

Ana sayfa üst bölümüne grid menü denetiminin hemen solunda `Tüm kitaplarda ara` dügmesi eklendi. Ilk HTML içinde küçük ve kullanilabilir bir arama host'u ile statik tetikleyici korunuyor; Preact yalniz bu host içine baglaniyor, bütün baslik veya ana sayfa hydrate edilmiyor. Arama açildiginda input odagi otomatik aliyor; fare/dokunma esdegeri tiklama, `Enter` ve `Space` ile açma çalisiyor. Arama ile yerel `<details>` grid menüsü küçük özel olaylarla birbirini kapatiyor ve arama sorgusu ile seçilmis seçenekler bu geçislerde korunuyor.

Global arama kontrolleri Faz 1'in ortak durum modeli ile Faz 3-4'ün shard loader, worker client, scheduler ve arama motoruna baglandi. Varsayilan durumda dört kitabin tamami, parça metni, baslik ve parça numarasi kapsamlari ile `Tüm kelimeler` biçimi seçili; yakinlik uzakligi kullanilacagi zamana kadar bes kelime olarak korunuyor. Tam ifade, mantiksal, joker karakter ve yakinlik seçenekleri görünür; kitap ve kapsam seçimlerinde son seçenegi kaldirma korumalari ortak reducer üzerinden devam ediyor. Global manifest, Vite worker girisi ve dört content-hashed shard ilk sayfa yükünde degil, yalniz kullanici aramayi açtiginda getiriliyor.

Gerçek worker sonuçlari tek bir kitaplar-arasi relevance listesinde sunuluyor. Her satir kitap adini, parça numarasini, parça basligini ve yerellestirilmis canonical parça baglantisini içeriyor; toplam sonuç sayisi canli bölgeyle bildiriliyor. Kapatma sorguyu ve seçenekleri koruyor; temizleme yalniz sorguyu ve sonuçlari sifirliyor. JavaScript kapali Chrome senaryosunda logo, ana baslik, `Kitaplar`, `Ders Akisi` ve üç baglantili native menü kullanilabilir kaldi.

Yerel gelistirme sirasinda Astro'nun Preact SSR renderer'i Vite iç tasima katmaninda `context.js` yüklerken tekrar üretilebilir 60 saniyelik zaman asimina ugradi. Preact bileseni korunarak Astro renderer direktifi yerine ayrilmis istemci mount modülü kullanildi ve `@astrojs/preact` Vite SSR'den dissallastirildi. Bu sinir için kaynak sözlesme testi eklendi. Böylece ön isitilan `npm run dev:web` ana sayfasi HTTP 200 verdi ve gerçek Chrome kapisi güvenilir biçimde çalisti. Büyük generated library modülünün soguk Babel dönüsümü nedeniyle Playwright'in yalniz web-server hazir olma siniri 360 saniyeye çikarildi; tekil testlerin 30 saniyelik davranis siniri degistirilmedi.

Plan durumu:

- `docs/part-search-tdd-plan.md` Faz 5 dilimleri 5.1-5.12 `[X]` olarak isaretlendi.
- Dilim 5.13 `[!]` kaldi: kaynak HTML beklentileri mevcut, fakat kullanicinin açik `build çalistirmama` talimati nedeniyle fresh built-HTML smoke yürütülmedi.
- Bu nedenle Faz 5'in görünür/dev dikey dilimi uygulanmis olsa da production build dogrulamasi tamamlanmis sayilmiyor.

Dogrulama:

- `npm run test:browser`: gerçek Chrome içinde 6/6 test geçti; worker sonucu, varsayilanlar, menü koordinasyonu, durum koruma ve JavaScriptsiz gezinme kapsandi.
- Ön isitilmis tam tarayici kapisi 12,5 saniyede tamamlandi; soguk `npm run dev:web -- --port 4322` ana sayfa istegi HTTP 200 ve 65.861 bayt döndürdü.
- `npm test`: 101 üst düzey gruptaki 230 testin tamami basarili geçti.
- `npm run check`: 139 dosyada 0 hata, 0 uyari ve 0 ipucu.
- Kullanicinin istegi dogrultusunda production build ve built-HTML smoke çalistirilmadi.

### PARCA-ARAMA-TDD-FAZ-4 -- Varsayilan tüm-kelimeler motoru ve deterministic siralama tamamlandi

Worker içinde önceden tokenize edilmis alanlari kullanan varsayilan `all` arama motoru eklendi. Bos sorgu canonical kitap/parça sirasini koruyor; normal sorgularda bütün normalized kelimelerin seçili alanlarin birlesiminde bulunmasi gerekiyor. Yinelenen sorgu kelimeleri kayit içinde ayni sayida occurrence ariyor. `text`, `title` ve `partNo` kapsamlari birbirinden bagimsiz çalisiyor; gövde metni varsayilan kapsam olmasina ragmen kullanici tarafindan kapatildiginda text-only eslesmeler sonuçtan çikiyor. Parça numarasi aramasi `P55`/`p55` gibi case farklarini normalize ediyor fakat `p01` için `p1` gibi yaklasik veya zero-padding'i bozan eslesme yapmiyor.

Global baglamdaki seçili kitap filtresi ve kitap baglamindaki sinif araligi kesisimi dogrudan worker motorunda uygulaniyor; sonuç listesi, toplam sayi ve siralama tek atomik yanittan çikiyor. Puanlar merkezi ve açik agirliklara baglandi: tam parça numarasi 1000, tam normalized baslik 800, baslikta tüm kelimeler 450, metinde tüm kelimeler 150 ve alanlara dagilmis tüm-kelime eslesmesi 100. Esit puanlarda generated kitap sirasi ve canonical `partNumber` kullaniliyor. Bir karakterlik text/title sorgulari çalistirilmiyor; geçerli tam parça numarasi sorgulari kisa olsalar da kabul ediliyor.

Worker core gerçek `search` islemini yeni motora bagladi ve runtime artik placeholder hata yerine sözlesmeyle dogrulanmis `results` yaniti döndürüyor. Bos sorgudaki canonical liste için `matchedFields` dizisinin bos olmasina sonuç sözlesmesinde izin verildi. Istemci tarafina 200 ms varsayilan debounce scheduler eklendi; hizli yazmada yalniz son sorgu çalisiyor, `Enter`, temizleme/reset ve bos sorgu ise beklemeden gönderiliyor. Var olan request-ID/stale-response korumasi scheduler'dan bagimsiz olarak devam ediyor.

Gerçek corpus performansini tekrar üretmek için `npm run search:benchmark` komutu eklendi. Dört kitap ve 321 parçada full worker analizi yerel Node ölçümünde 1.672,01 ms sürdü; analizden sonra `iman nur`, `rahmet` ve `P55` sorgularinin 100 tekrar ortalamasi 25,164–26,135 ms araliginda kaldi. Query süresi 100 ms desktop hedefinin altinda; full global baslangiç maliyeti worker ve intent-triggered yükleme kararini dogruluyor ve ilerideki ölçüm/optimizasyon fazi için açik bir sinyal olarak kaydedildi.

Dogrulama:

- Engine/scheduler/worker odak testleri tüm-kelimeler, scope, filtre, siralama, min-length, debounce ve protokol yürütmesini basarili biçimde kapsadi.
- `npm run search:benchmark`: 4 kitap, 321 kayit; sorgu ortalamalari 25,164–26,135 ms.
- `npm test`: 97 üst düzey gruptaki 224 testin tamami basarili geçti.
- `npm run check`: 132 dosyada 0 hata, 0 uyari ve 0 ipucu.
- Kullanicinin istegi dogrultusunda production build çalistirilmadi.

### PARCA-ARAMA-TDD-FAZ-3 -- Unicode analiz, worker cache ve güvenli shard yükleme temeli tamamlandi

Arama metnini görüntülenen kaynagi degistirmeden eslestirmeye hazirlayan saf `searchAnalyzer` modülü eklendi. Türkçe locale-aware küçük harf dönüsümü, noktali/noktasiz `i` esitlemesi, Unicode ayristirma, combining diacritic kaldirma, yinelenen bosluklarin daraltilmasi ve typographic tirnak normalizasyonu tek yerde uygulaniyor. Token'lar normalized degerle birlikte özgün metindeki UTF-16 `start`/`end` araliklarini ve sirali konumlarini tasiyor. Böylece ilerideki excerpt/vurgu üretimi ikinci bir yaklasik metin aramasi yapmadan canonical Türkçe ve Arapça sunumu koruyabilecek.

Tarayici ana thread'inden bagimsiz çalisan module worker girisi, browser API'sinden bagimsiz worker core ve istek runtime'i eklendi. Core, gelen shard sözlesmesini ve semantic SHA-256 özetini analizden önce dogruluyor; veriyi `bookSlug + contentHash` anahtariyla cache'liyor. Ayni shard yeniden initialize edildiginde veya global baglamdan ayni kitap baglamina geçildiginde kayitlar tekrar tokenize edilmiyor. Tek ve çoklu shard hazirligi, her kitap için `idle/ready` durumu, request ID esleme ve kontrollü `errorCode` yanitlari sözlesmeye bagli tutuldu.

Worker istemcisi artan request ID'leri atiyor, daha yeni sorgu geldiginde önceki sorguyu `SUPERSEDED` olarak sonlandiriyor, gecikmis yanitlari yok sayiyor ve dispose sonrasinda bekleyen isleri kontrollü biçimde kapatiyor. Ayri shard loader ana sayfa için varsayilan iki eszamanli istek siniri uyguluyor; kitap baglaminda tek referans dogal olarak tek istek olusturuyor. Yeni yükleme önceki network isini `AbortController` ile iptal ediyor; dispose veya supersession sonrasinda gecikmis hazir/hata durumlari UI callback'ine yayimlanmiyor. Kismi network hatalari kitap bazinda `failed` durumu olarak korunurken basarili shard'lar kullanilabilir kaliyor.

TDD sirasinda analyzer, worker core/client/runtime ve loader modüllerinin yoklugu beklenen kirmizi durumlari sagladi. Testler Türkçe/Arapça/emoji/combining mark sinirlarini, özgün offset'leri, geçersiz sema ve hash'i, cache tekrar kullanimini, stale worker yanitini, bounded concurrency'yi, network iptalini ve dispose güvenligini kapsiyor. `docs/part-search-tdd-plan.md` içindeki Faz 3'ün 11 diliminin tamami `[X]` olarak isaretlendi.

Dogrulama:

- Faz 3 odak testi: 6 suite içindeki 14 test basarili geçti.
- `npm test`: 93 üst düzey gruptaki 213 testin tamami basarili geçti.
- `npm run check`: 127 dosyada 0 hata, 0 uyari ve 0 ipucu.
- Kullanicinin istegi dogrultusunda production build çalistirilmadi.

### PARCA-ARAMA-TDD-FAZ-2 -- Deterministik arama shard'lari üretim hattina baglandi

Canonical parça metinlerinden tekrar üretilebilir arama varliklari olusturan `scripts/search-index-assets.mjs` eklendi. Üretici her kitap için özgün metni ve parça metadata'sini içeren ayri bir JSON shard ile bunlara isaret eden küçük, sürümlü bir global manifest olusturuyor. Kitap ve parça sirasi sabit tutuluyor; dosya adlari semantic SHA-256 içerik özeti tasiyor. Bir kitaptaki metin degisikligi yalniz o kitabin shard özetini ve global manifest özetini degistiriyor; diger kitaplarin URL'leri geçerli kaliyor.

Üretim iki asamaya ayrildi: canonical metinler bir kez okunup hazirlaniyor, ardindan mevcut library manifest içerigiyle birlikte ortak `generatedAt` degeri seçilerek dosyalar yaziliyor. Ayni baytlari tasiyan mevcut dosyalar yeniden yazilmiyor, eski üretilmis hash dosyalari temizleniyor. Eksik, okunamayan veya bos metinler ve tekrarli kitap/parça kimlikleri kontrollü hata ile islemi durduruyor. Yazimdan sonra sema, bire bir kitap/parça kapsami, shard URL'si, kayit sayisi, ham metin bayti, içerik özeti ve dosya adi tekrar dogrulaniyor; bu dogrulama mevcut `manifest:generate`/`prebuild` hattinin parçasi oldugu için library verisiyle arama verisi sessizce ayrisamiyor.

Hafif `libraryIndex` verisine global manifest referansi ve her kitap özeti için ayni content-hashed shard referansi eklendi; canonical gövde metni TypeScript modülüne veya ilk HTML'e tasinmadi. Üretim çiktisi kitap basina kayit, ham metin, JSON ve yerel gzip boyutlarini raporluyor. Gerçek dört kitap için 321 kayit ve 533.751 bayt canonical metin üretildi; global manifest dahil JSON toplami 667.460 bayt, yerel gzip ölçümü 214.000 bayt oldu. Ayni girdiyle ikinci `manifest:generate` çalistirmasi generation zamanini ve arama varliklarinin dosya zamanlarini korudu.

TDD kapsaminda önce eksik üretici ve eksik dogrulayici export'lariyla beklenen kirmizi durumlar alindi. Geçici fixture dizinlerinde çalisan testler deterministic çikti, degisiklik izolasyonu, hata politikasi, mtime/churn davranisi, boyut raporu ve bozuk URL/hash/kapsam reddini kapsiyor. Üretilmis library veri testi gerçek global manifest ile dört shard referansinin bire bir eslestigini ve hafif indekste gövde metni bulunmadigini dogruluyor. `docs/part-search-tdd-plan.md` içindeki Faz 2'nin 13 diliminin tamami `[X]` olarak isaretlendi.

Dogrulama:

- `node --test scripts/search-index-assets.test.mjs src/data/library.generated.test.mjs`: 2 suite içindeki 13 test basarili geçti.
- `npm run manifest:generate`: 4 kitap, 321 arama kaydi ve 5 content-hashed JSON varligi üretildi ve dogrulandi; ikinci çalisma degismeyen arama dosyalarina dokunmadi.
- `npm test`: 87 üst düzey gruptaki 199 testin tamami basarili geçti.
- `npm run check`: 117 dosyada 0 hata, 0 uyari ve 0 ipucu.
- Kullanicinin istegi dogrultusunda production build çalistirilmadi.

### PARCA-ARAMA-TDD-FAZ-0-1 -- Global ve kitap içi aramanin ölçüm, sözlesme ve durum temeli tamamlandi

Ana sayfayi öncelikli global arama giris noktasi, kitap sayfalarini ise ayni arama modelinin kitapla sinirlandirilmis biçimi olarak ele alan UX/UI sartnamesi, mimari seçenekler ve ayrintili TDD uygulama plani tamamlandi. Uygulama baslamadan önce temsilî Türkçe/Ingilizce rotalari, dört kitaptaki 321 canonical metin parçasini ve mevcut HTML/JavaScript/metadata filtre sürelerini tekrar üretilebilir sekilde ölçen `scripts/search-baseline.mjs` eklendi; sonuçlar `docs/part-search-baseline.md` içinde kaydedildi.

Gerçek tarayici dogrulamasi için Playwright gelistirme bagimliligi, ayri `npm run test:browser` komutu ve sistemdeki Chrome'u kullanan ana sayfa odak smoke testi eklendi. Üretimde geri alinabilir dagitim için `PUBLIC_SEARCH_ENABLED` bayragi tanimlandi; gelistirmede arama yolu açik tutulurken mevcut kitap metadata filtresi açikça isaretlenmis fallback olarak korunuyor. Menü denetimine daha sonraki arama/menü koordinasyonunda kullanilacak kararli veri kancalari eklendi.

Arama varliklari ve worker iletisimi için sürümlü, tarayici API'lerinden bagimsiz çalisma zamani sözlesmeleri olusturuldu. Global manifest, kitap shard'i, worker istek/yanitlari, sonuç, güvenli vurgu araligi, hazir olma, kismi hata ve parser hatasi dogrulayicilari alan yolunu belirten kontrollü hatalar üretiyor. Global ve kitap baglamlari için tek durum modeli; tüm kitaplar/tüm alanlar varsayilanlari; son kitap ve son kapsam korumalari; açik baglam genisletme/daraltma islemleri; kararli URL parse/serialize davranisi ve güvenli bilinmeyen parametre geri dönüsleri eklendi. Ham sorgu `localStorage` içinde saklanmiyor.

Türkçe ve Ingilizce typed UI sözlükleri; arama dügmeleri, placeholder'lar, bes arama biçimi, kapsamlar, kitap seçimi, yakinlik mesafesi, yardim, yükleme/hazir/kismi hata durumlari, parser hatalari, sonuç ve sonuçsuzluk yönlendirmeleri ile temizle/kapat/yeniden dene islemlerini kapsayacak sekilde genisletildi. Türkçe noktali/noktasiz `i`, combining mark, Arapça, noktalama, tekrar ve bilinen yakinlik konumlarini içeren ortak arama test fixture'i hazirlandi. `docs/part-search-tdd-plan.md` içindeki Faz 0 ve Faz 1 dilimlerinin tamami `[X]` olarak isaretlendi; siradaki çalisma deterministic kitap shard'lari ve global manifest üretimidir.

Dogrulama:

- `npm test`: Faz 1 sonrasinda 86 üst düzey gruptaki 191 testin tamami basarili geçti.
- `npm run check`: 115 dosyada 0 hata, 0 uyari ve 0 ipucu.
- `npm run test:browser`: ana sayfanin açilmasi ve grid menü tetikleyicisinin gerçek Chrome içinde odaklanmasi testi basarili geçti.
- Faz 0 ölçümü sirasinda `npm run build:timed`: 668 statik sayfa üretildi; Astro adimi 301,32 saniye, toplam süre 336,29 saniye olarak kaydedildi.
- Bu kayittan sonraki uzun gelistirme çalismasinda production build çalistirilmayacak; yerel görüntüleme için `npm run dev` ve hedefli/full testler kullanilacak.

## 2026-07-12

### RISALE-TEDRIS-ANA-SAYFA-VE-TEMA -- Ana sayfa, tam ekran menü ve kirmizi varsayilan tema yenilendi

Uygulamanin ana sayfasi verilen RisaleTedris tasarimina göre yeniden düzenlendi. Her sayfada kullanilan üst bölümde saglanan RisaleTedris logosu yer aliyor; logo disaridaki mutlak bir dosya yoluna bagimli kalmamasi için uygulama içine gömüldü. Sag üstteki `Menü` denetimi tam ekran gezinme panelini açiyor. Menü sirasiyla `Kitaplar`, `Örnek Ders Akisi` ve etkin temanin adini gösteren tema seçimi baglantilarini içeriyor.

Ana sayfa yalniz tanitim metni, iki temel islem dügmesi ve responsive kitap kompozisyonunu gösteren sade bir giris ekranina dönüstürüldü. Ana sayfadaki `Kitaplar` dügmesi ile menüdeki `Kitaplar` ögesi ayni `/books/` sayfasina baglandi; mevcut kitaplar ve sinif belgeleri bu ayri sayfada listeleniyor. `Ders Akisi` dügmesi ile menüdeki `Örnek Ders Akisi` ögesi ayni `/lesson-flow/` sayfasina baglandi. Daha önce ana sayfaya dagilmis ders yürütme adimlari, karisik yas grubu açiklamalari, fayda kartlari ve masaüstü uygulama notu bu sayfada toplandi. Ayni yapi Ingilizce rotalarda da korundu.

Mevcut dört temaya `RisaleTedris` adli besinci tema eklendi ve yeni varsayilan tema yapildi. Bu tema marka tasarimina uygun kirmizi islem renkleri, sicak açik yüzeyler ve uyumlu metin/sinir tonlari kullaniyor. Önceki `Arduvaz`, `Saha`, `Mürekkep` ve `Okul` temalari tema seçim sayfasinda kullanilabilir durumda kaldi. Kullanicinin seçtigi tema mevcut `localStorage` akisiyla korunuyor; menüdeki üçüncü ögenin etiketi de etkin temaya göre çalisma zamaninda güncelleniyor. Üst baslik, menü paneli ve ana sayfa yüzeyleri sabit beyaz renkler yerine tema degiskenlerini kullanacak sekilde düzenlendi.

Dogrulama:

- `npm test`: ana sayfa ve rota ayrimindan sonra 160 testin tamami basariyla geçti.
- `node --test src\config\themes.test.mjs src\layouts\BaseLayout.markup.test.mjs src\styles\globalCssContract.test.mjs src\i18n\uiContract.test.mjs`: yeni tema ve menü sözlesmelerini kapsayan 22 test basariyla geçti.
- `npm run check`: tema eklemesinden sonra Astro denetimi 0 hata, 0 uyari ve 0 ipucuyla tamamlandi.
- `npx astro build`: ana sayfa ve yeni rotalar eklendikten sonra 668 statik sayfa basariyla üretildi.
- Yerel `http://127.0.0.1:4321/`, `/books/`, `/lesson-flow/` ve `/themes/` sayfalari `200 OK` verdi; varsayilan `risaleTedris` temasi, bes temali çalisma zamani yapilandirmasi, üçüncü menü baglantisi ve bes tema karti HTML çiktisinda dogrulandi.

## 2026-07-03

### KISISEL-PARCA-ARTIRMA-UX-VE-EXPORT-DURUMU -- Belge hazirlama arayuzu ve hazir belge geri yukleme duzeltildi

Kisisel parca artirma arayuzunde sinif secimi varsayilani degistirildi. Artirma penceresi artik uygun siniflarin tamamini otomatik secili getirmiyor; kullanici hic sinif secmeden basliyor ve gerekirse `Tum Uygun Araliklari Sec` dugmesiyle tum uygun siniflari tek seferde secebiliyor. Bu dugme sinif checkbox listesinin ustunden altina tasindi.

Birlestirilmis kaynak metinde her parcanin basina eklenen basliklar ortak `partText` yardimcilariyla tespit edilmeye baslandi. `---` ayiraciyla bolunmus artirilmis metinlerde bolum basliklari hem kisisel detay sayfasinda hem de bilgi karti kaynak metni diyalogunda daha kalin ve biraz daha buyuk gosteriliyor; normal tek parca metinlerinde bu stil uygulanmiyor. CSS ve erisilebilirlik sozlesme testleri bu yeni siniflari koruyacak sekilde guncellendi.

`Belgeleri Hazirla` durum mesajlari ozet kolonundan indirme paneline, dugmenin hemen altina tasindi. Worker tek export isi icin yalniz `queued/running/ready/failed` durumlarini dondurdugu ve guvenilir yuzde bilgisi vermedigi icin determinate progress bar yerine indeterminate spinner kullanildi. Hazirlaniyor, hazir ve hata mesajlari bu yerel export durum alanindan gosteriliyor.

Belge hazirlandiktan sonra `Bilgi Kartlarini Calis` sayfasina gidip tarayici geri tusuyla kisisel detay sayfasina donuldugunde indirme linklerinin kaybolmasi duzeltildi. Export istemcisi artik proje id'si ve compact export request imzasi ile `localStorage` icinde son kullanilabilir export job bilgisini sakliyor. Detay sayfasi acilirken eslesen, suresi dolmamis `queued/running/ready` job varsa yeni `POST /exports` istegi atmadan `GET /exports/{id}` ile job durumunu dogruluyor; hazirsa linkleri hemen geri yukluyor, kuyrukta veya calisiyorsa polling'e devam ediyor. Suresi dolmus, terminal veya proje tarifiyle eslesmeyen cache girdileri temizleniyor. Proje yeniden adlandirilinca veya silinince export cache'i de temizleniyor.

Dogrulama:

- `node --test src\features\augmentation\augmentationExportClient.test.mjs src\features\library\pageAccessibility.test.mjs src\features\library\partText.test.mjs src\features\study\studyPageClient.test.mjs src\features\augmentation\augmentationProject.test.mjs src\styles\globalCssContract.test.mjs`: 46 test basariyla gecti.
- `npm run dev`: yerelde worker `http://127.0.0.1:5098/health/ready` icin `Healthy` dondu, Astro `http://127.0.0.1:4321/` adresinde `200 OK` verdi.
- `npm run build` calistirilmadi; bu turda yalniz yerel gelistirme sunucusu ve hedefli testler kullanildi.

## 2026-06-30

### KISISEL-PARCA-ARTIRMA-DOMAIN -- Worker gerçek alan adina tasindi

Kisisel parça artirma export worker'i geçici `sslip.io` adresinden `augmentation.risaletedris.com` alt alan adina tasindi. Squarespace DNS tarafinda `augmentation.risaletedris.com` için `138.197.190.74` IP adresine giden A kaydi kullanildi. DigitalOcean sunucusundaki Caddy yapilandirmasi bu alan adi için güncellendi ve Let's Encrypt sertifikasi otomatik olarak alindi.

Netlify proxy yaklasimi yeni alan adina geçiste tekrar denendi; worker dogrudan saglik ve export isteklerine cevap verirken Netlify proxy üzerinden yapilan test istekleri baglanti reseti ile sonlanabildi. Bu nedenle production frontend, belge üretimi için `/api/augmentation` Netlify rewrite'i yerine `https://augmentation.risaletedris.com/api/augmentation` adresini dogrudan kullanacak sekilde yeniden derlendi. Worker CORS yapilandirmasi production Netlify origin'ine izin verecek sekilde korunuyor.

`public/_redirects` dosyasindan artirma worker proxy kurali kaldirildi; dosyada yalniz eski çalisma sayfalarini yeni study route'una yönlendiren kurallar birakildi. Site `PUBLIC_AUGMENTATION_ENABLED=true` ve `PUBLIC_AUGMENTATION_EXPORT_API=https://augmentation.risaletedris.com/api/augmentation` ile yeniden build edilip Netlify production ortamina `--no-build` deploy edildi.

Dogrulama:

- `Resolve-DnsName augmentation.risaletedris.com`: A kaydi `138.197.190.74` adresine çözümlendi.
- `curl https://augmentation.risaletedris.com/health/ready`: `Healthy`.
- Direct worker smoke export: Küçük Sözler P08+P09, 5. sinif tarifi `ready` durumuna geçti ve 6 artifact üretti (`SK` DOCX/PDF/Mobil PDF, `BK` DOCX/PDF/Mobil PDF).
- Netlify production dagitimi: `https://super-duckanoo-207a41.netlify.app` ve unique deploy `https://6a443217f594186550357eb1--super-duckanoo-207a41.netlify.app`.

## 2026-06-29

### KISISEL-PARCA-ARTIRMA-PRODUCTION-WORKER -- DigitalOcean export worker ve Netlify proxy devreye alindi

Kisisel parca artirma arayuzu production ortaminda `PUBLIC_AUGMENTATION_ENABLED=true` ile yeniden derlenip Netlify'a dagitildi. Ilk production denemesinde `Belgeleri Hazirla` istegi `/api/augmentation/exports` icin 404 dondu; sebebin statik Netlify sitesinde export worker bulunmamasi oldugu dogrulandi. Belge uretimi LibreOffice, QAGeneratorLib, gecici is dizini ve polling durumunu gerektirdigi icin worker'in kalici bir sunucuda calismasi gerektigi netlestirildi.

DigitalOcean Frankfurt bolgesindeki `138.197.190.74` IP'li Ubuntu 24.04 x64 Droplet uzerine ASP.NET export worker dagitildi. Worker Windows gelistirme makinesinde Linux x64 self-contained olarak publish edildi; pakete yalniz calisan worker dosyalari, `assets/augmentation-catalog.json` ve dort kitabin `augmentation-bank` JSON kaynaklari dahil edildi. Sunucuda LibreOffice, Caddy ve gerekli font paketleri kuruldu. Worker `/opt/rissor/augmentation-worker` altinda, kaynaklar `/opt/rissor/assets` altinda, gecici isler `/var/lib/rissor-augmentation/jobs` altinda tutuluyor.

Worker `rissor-augmentation.service` systemd servisi olarak `127.0.0.1:5098` uzerinde calisacak sekilde yapilandirildi. Caddy, `https://138.197.190.74.sslip.io` adresinden worker'a TLS sonlandirmali reverse proxy sagliyor. Netlify tarafinda `public/_redirects` icine `/api/augmentation/* https://138.197.190.74.sslip.io/api/augmentation/:splat 200!` kurali eklendi; boylece tarayici ayni origin altindaki `/api/augmentation` yolunu kullanmaya devam ediyor.

Yerel `.deploy/` klasoru worker publish paketi ve gecici dagitim arsivi icin kullanildigindan `.gitignore` listesine eklendi. Bu klasor repoya alinmayacak; worker yeniden dagitimi gerektiginde publish adiminda tekrar uretilecek.

Dogrulama:

- `curl https://138.197.190.74.sslip.io/health/ready`: `Healthy`.
- Netlify uzerinden bos export istegi: 404 yerine worker kaynakli 400 validation problemi dondu; proxy'nin aktif oldugu dogrulandi.
- Production smoke export: Kucuk Sozler P08+P09, 5. sinif tarifi `ready` durumuna gecti ve 6 artifact uretti (`SK` DOCX/PDF/Mobil PDF, `BK` DOCX/PDF/Mobil PDF).
- Netlify production dagitimi: `https://super-duckanoo-207a41.netlify.app` ve unique deploy `https://6a41dfdfff0f54c9171e548b--super-duckanoo-207a41.netlify.app`.

## 2026-06-28

### DOCX-PDF-YENILEME-DEVAMI -- Dort kitap yenilendi, manifest ve production build dogrulandi

Dort kitap icin yenilenen DOCX kaynaklari uzerinden PDF yenileme proseduru tamamlandi. Ilk tek seferlik betik calismasi LibreOffice'in Meyve Risalesi 11. sinif normal PDF uretimi sirasinda `SfxBaseModel::impl_store` hatasiyla durdu. Devam isleminde `soffice.com` kullanildi ve LibreOffice kullanici profili `SOFFICE_USER_INSTALLATION` ile izole edildi; boylece mevcut LibreOffice profil kilidi veya bozuk oturum durumlari yenileme hattini etkilemeden devam edebildi. Bu ihtiyac icin `scripts/generate-pdfs.mjs` ortam degiskeninden gelen izole profil parametresini LibreOffice komutuna ekleyecek sekilde guncellendi.

Meyve Risalesi PDF uretimi kaldigi yerden tamamlandi. Windows yol uzunlugu/LibreOffice cikti davranisi sebebiyle normal cikti klasorunde eksik kalan iki uzun dosya adi kisa gecici cikti klasorune donusturulup hedef uzun yollara kopyalandi. Ardindan Tabiat Risalesi icin normal ve mobil PDF uretimi tamamlandi. Diger iki kitapta onceki yenileme ciktisi korunarak tum kitaplar icin PDF kapsami yeniden sayildi.

DOCX ve PDF dosyalari `assets` ve `public/assets` tarafina esitlendi. Dort kitap icin calisma desteleri ve soru bankasi JSON'lari yeniden ice aktarildi; soru bankasi ciktisi public varliklara da esitlendi. Manifest tekrar uretildi ve site verisi 4 kitap, 321 parca, 1605 calisma destesi, 3210 DOCX, 3210 normal PDF ve 3210 mobil PDF olarak guncellendi.

Tek seferlik yenileme betigi `scripts/one-refresh-proc.ps1` repoya alindi. Gecici LibreOffice profilleri ve kisa PDF cikti klasorleri icin `.tmp/` ignore listesine eklendi; bu klasor yenileme sirasinda yerel gecici calisma alani olarak kalmali, repoya girmemeli.

Dogrulama:

- PDF kapsami: 6420/6420 beklenen PDF mevcut; 3210 normal ve 3210 mobil PDF.
- `npm run manifest:generate`: 4 kitap, 321 parca, 1605 calisma destesi, 3210 DOCX, 3210 normal PDF ve 3210 mobil PDF ile basariyla tamamlandi.
- `npm run pdf:validate`: 6420/6420 PDF hazir.
- `npm run build:timed`: varlik esitleme, manifest, PDF dogrulamasi ve Astro production build basariyla tamamlandi; 664 sayfa uretildi, toplam sure yaklasik 687 saniye.

### KISISEL-PARCA-ARTIRMA-DEVAM -- Dagitim, kaynak metni ve mobil calisma duzeltmeleri tamamlandi

Kisisel parca artirma paketinin takip duzeltmeleri TDD yaklasimiyla uygulandi. QAGeneratorLib 4.1.13 icindeki yeni soru dagitim mantigi tarayici tarafindaki `augmentationDomain` ve belge uretiminde kullanilan .NET `AugmentationEngine` tarafina paralel olarak tasindi. Sorular artik kaynak setlerdeki soru pozisyonuna gore `S1Q1, S2Q1, S1Q2...` sirasi ile duzlestiriliyor; bagimlilikli sorular ayni blokta tutuluyor ve bloklar en az dolu hedef sete atanarak secili parca sirasi ve bagimliliklar yeniden dagitimdan sonra da korunuyor. Bu uygulamada 60 ve alti soru icin ilk 6 set sabit kural oldugu icin QAGeneratorLib'deki sonraki `TrimExcess` adimi alinmadi; aksi halde kucuk artirmalarda gecerli bagimlilik cocuklari kirpilabiliyordu.

Parca ve kisisel artirma sayfalarinda sinif gruplari varsayilan olarak kapali hale getirildi. Boylesi ozellikle telefon ekranlarinda 2. sinif materyallerinin acik gelip diger siniflari asagi itmesini engelliyor. Artirma penceresindeki sinif sirasi alfabetik siradan okul ilerleyisine cekildi; `11. sinif` artik `8. sinif`tan sonra ve `Lise sonrasi seviye`den once geliyor. Artirilmis belge adlari yalnizca `P05 + P06` yerine mevcut slug dosya adinin ilk bes tokenini kullanarak `P05 ... + P06 ...` seklinde daha acik uretiliyor. Turkce belge ciktilarinda cevap kelime sayisi `6` yerine `6 kelime` olarak yaziliyor.

Kisisel artirilmis calismalar icin kaynak metni de artik artiriliyor. Artirma katalogu her parcanin metin URL'sini tasiyor; proje olusturma sirasinda secili parca metinleri secili parca sirasina gore yuklenip tek bir `sourceText` alaninda saklaniyor. Bu alan workspace yedegiyle birlikte disari aktarilip geri alinabiliyor. Eski kaydedilmis projelerde `sourceText` yoksa kisisel detay sayfasi katalogdan parca metinlerini en iyi caba ile yeniden yukleyip projeye geri kaydediyor.

Bilgi karti calismasinda yerel artirilmis desteler de artik kaynak metni tasiyor. Calisma kabugu sadece `sourceTextUrl` olan statik destelerde degil, inline `sourceText` olan kisisel destelerde de `Metni Gor` dugmesini gosteriyor ve mevcut kaynak metin diyalogunu kullanarak birlestirilmis metni aciyor. Telefon tarayicilarinda `Metni Gor` dugmesinin puanlama dugmelerine gore ortalanmis gorunmesine sebep olan mobil CSS kurali da duzeltildi; ana kontrol satiri mobilde tekrar alttan hizalaniyor, puanlama satiri ise kendi icinde merkezli kalabiliyor.

Kisisel artirilmis parca detay sayfasina, `Belgeleri Hazirla`, `Yedegi Disa Aktar` ve indirme kontrollerinin bulundugu sayfada gorunen `Birlestirilmis metin` bolumu eklendi. Bu bolum normal parca sayfalarindaki `part-text` bicimlendirmesini ve Latin/Arapca segment ayirimini yeniden kullaniyor; ozet ve metin sol kolonda, belge/calisma paneli sag kolonda sticky kalacak sekilde yerlestirildi. Mobilde sayfa tek kolona dusuyor.

`.gitignore` tekrar incelendi. Yeni degisiklikler kaynak kod, test, katalog ve dokumantasyon niteliginde oldugu; gecici betik dosyasi veya uretilmis belge ciktisi kalmadigi icin yeni ignore kuralina ihtiyac gorulmedi. Ilgisiz `docs/some-problems-to-solve.md` untracked bir calisma notu olarak stage disinda birakildi.

Dogrulama:

- `dotnet run --no-restore --project services\Rissor.Augmentation.Core.Tests\Rissor.Augmentation.Core.Tests.csproj`: 6 test basariyla gecti.
- `dotnet run --no-restore --project services\Rissor.Augmentation.Export.Tests\Rissor.Augmentation.Export.Tests.csproj`: 6 test basariyla gecti.
- `node --test scripts\augmentation-bank.test.mjs src\features\augmentation\augmentationProject.test.mjs src\features\augmentation\augmentationStudy.test.mjs src\features\study\studyPageClient.test.mjs`: hedefli artirma/metin/calisma testleri basariyla gecti.
- `node --test src\features\augmentation\augmentationProject.test.mjs src\features\library\pageAccessibility.test.mjs src\styles\globalCssContract.test.mjs src\i18n\uiContract.test.mjs`: kisisel detay metni, erisilebilirlik, CSS ve i18n sozlesmeleri basariyla gecti.
- `npm test`: 21 test takimi ve 156 test basariyla gecti.
- `npm run check`: 96 dosyada 0 hata, 0 uyari ve 0 ipucu.
- `git diff --check` ve `git diff --cached --check`: bosluk hatasi yok; yalniz Git'in mevcut LF -> CRLF uyarilari goruldu.
- `npm run build` calistirilmadi; kullanici bu is akisi icin uzun production build'i sona birakmayi tercih etti.

## 2026-06-27

### KISISEL-PARCA-ARTIRMA -- TDD plani duzeltildi ve tarayici/worker paketi uygulandi

`docs/augmentation-tdd-plan.md` uygulamadan once TDD acisindan genisletildi. Ozellikle 60/61/70 soru sinirlari, parca sirasi, kaynak kimligi cakismalari, bagimliliklarin nihai soru kimliklerine yeniden yazilmasi, sinif bazli kismi hatalar, IndexedDB surum/cakisma/ithalat guvenligi, gecici belge islerinin izolasyonu ve LibreOffice ortam farklari ayri test yukumluluklerine donusturuldu. Uygulama sonunda plan gercek duruma gore isaretlendi; tarayiciya ozgu kota/eviction fault injection, kaydedilmis bir projeyi sonradan yeniden birlestirme ve coklu kaynak metni diyalogu ilk surum disinda birakildi.

Tam soru verisi icin `npm run augmentation:import` hatti eklendi. Text Data Editor kaynak manifestleri ve asil `SveC_*.txt` dosyalari kullanilarak dort kitap, 321 parca ve bes okul araligi icin 1605 tembel yuklenen parca/sinif JSON'u ile surumlu `augmentation-catalog.json` uretildi. Kaynak sorular, setler, ipuclari, kelime sayilari, bagimliliklar ve kitap/parca provenance bilgisi korunuyor; 24 kartlik mevcut calisma desteleri tam kaynak yerine kullanilmiyor.

Preact adasi canonical parca sayfasina ortam bayragi arkasinda eklendi. Acik parca kilitli ve merkezde, komsular isaretli, ayni veya baska kitaptan herhangi bir parca secilebilir. Ayni kitap otomatik manifest sirasini, diger kitaplar secim sirasini kullanir; kullanici erisilebilir yukari/asagi kontrolleriyle nihai sirayi degistirebilir. Bir veya tum siniflar bagimsiz uretilir, basarisiz sinif digerlerini bozmaz. Kisisel projeler IndexedDB'de revision kontroluyle saklanir, kitap listesinin ustunde yerel olarak gorunur, JSON workspace olarak yedeklenip geri alinabilir ve mevcut calisma sayfasi uzerinden en fazla 24 kartla calisilabilir.

Belge uretimi icin .NET 9 ASP.NET Core isci eklendi. Istemciden soru metni degil surumlu tarif alinir; worker canonical katalog ve kaynaklari tekrar okuyup ayni artirma motorunu calistirir. QAGeneratorLib standart/mobil soru kagidi ve bilgi karti DOCX'lerini uretir, izole LibreOffice profiliyle PDF'lere cevirir ve her aktif sinif icin Word/PDF/Mobil PDF olmak uzere alti gorunur artifact sunar. Kuyruk sinirli, is kimlikleri rastgele, ayni aktif tarif idempotent, dosyalar is bazinda izole, iptal/timeout/expiry/restart temizligi ve rate-limit/health/readiness uclari mevcuttur. Tek worker replica ve same-origin proxy siniri `docs/augmentation-export-deployment.md` icinde belgelendi.

Gercek pilotta Kucuk Sozler P08+P09, 5. sinif tarifi basariyla tamamlandi. Iki DOCX gecerli ZIP paketi, dort PDF `%PDF-` basligi ve toplam alti indirilebilir artifact verdi. Ilk pilotta gorulen LibreOffice profil cakismasi ile Windows Event Log izin hatasi izole profil ve yalniz console logger kullanilarak giderildi.

Ozellik `npm run dev` sirasinda otomatik aciliyor. Uretim derlemelerinde varsayilan olarak kapali ve `PUBLIC_AUGMENTATION_ENABLED=true` ile aciliyor. Statik site-worker adresi `PUBLIC_AUGMENTATION_EXPORT_API` ile yapilandiriliyor; worker ve katalog ayni revizyonda dagitilmadan uretim bayragi acilmamali.

Belge hazirlama sirasinda gorulen ham `NetworkError`, gelistirme sunucusunun export worker'i baslatmamasi ve `/api/augmentation` proxy'sinin bulunmamasi olarak tespit edildi. `npm run dev` artik once .NET worker'i baslatip readiness kontrolunu bekliyor, sonra Astro'yu same-origin proxy ile aciyor. Yalniz statik arayuz icin `npm run dev:web`, worker'i ayri calistirmak icin `npm run augmentation:worker` komutlari eklendi. Worker erisilemezse arayuz ham tarayici hatasi yerine yerellestirilmis aciklama gosteriyor.

Dogrulama:

- `npm test`: 21 test takimi ve 139 test basariyla gecti.
- `npm run check`: 92 dosyada 0 hata, 0 uyari ve 0 ipucu.
- Core test kosucusu: 4/4; export entegrasyon test kosucusu: 5/5.
- `npm run dev`: ana sayfa, kitap, P08 parca, kisisel detay, calisma, katalog ve tembel soru bankasi rotalari 200 dondu.
- Gercek QAGeneratorLib/LibreOffice pilotu: 6/6 artifact indirildi ve yapisal imzalari dogrulandi.
- Tek final `npm run build`: 6420/6420 PDF hazir, 664 statik sayfa, toplam Astro build 603,73 saniye.
- `npm run smoke:html -- --augmentation`: temel ve artirma-ozel taze `dist` kontrolleri basariyla gecti.

## 2026-06-20

### UX-MATERYAL-ODAKLI-ARAYUZ-PAKETI -- Dil secimi, ana sayfa chipleri ve parca akordeonlari birlestirildi

Turkce materyal odakli UX duzeltmeleri tek commit kaydi altinda birlestirildi. Mevcut materyaller yalnizca Turkce oldugu icin ust gezinmedeki gorunur dil secenegi Turkce ile sinirlandi. `BaseLayout` icinde gorunur diller `VISIBLE_LOCALES` listesi uzerinden yonetiliyor; Ingilizce i18n/route altyapisi gelecekte Ingilizce kitaplar yuklendiginde geri acilabilecek sekilde korunuyor.

Interaktif bilgi karti calismasindaki uzun okul araligi notu kaldirildi. Sayfa basligi alaninda tek kez `Kartin sorusunu okuyun, cevabi düsünün, sonra karti çevirin. Bu çalisma derse hazirlik veya tekrar için kullanilabilir.` yonergesi gosteriliyor ve secili okul araligi satiriyla ayni hizda sola dayali tutuluyor. Alt kisimdaki ikinci yonerge kopyasi kaldirildi; obsolete `rangeNote` i18n girdisi, istemci selector'u ve CSS yolu temizlendi.

`docs/UX-tasarim-3.md` icindeki tavsiye edilen ana sayfa cozumune gecildi. Uzun okul araligi satiri ve ayrica gosterilen okul/medrese notu kaldirildi; `Seviyeler okul siniflarina göredir. Siniflar ayri bir medrese siniflandirmasi degildir.` cumlesi ve hemen altinda iki satirli seviye chip/kart dizilimi kullanildi. Chip verisi `libraryHome` icindeki `getHomepageGradeRanges` yardimcisindan ve merkezi `getGradeRangeDisplay` etiketlerinden geliyor. Ana sayfa hero basligi da `Risale-i Nur dersleri için hazir soru kagitlari ve bilgi kartlari` olarak netlestirildi. Ayni UX metin degisikliklerinin Ingilizce karsiliklari da i18n tarafinda guncellendi, ancak Ingilizce dil secenegi gorunur degil.

Parca sayfasindaki indirme ve calisma panelinde okul araligi materyal gruplarina ac/kapat oku eklendi. Native `details` akordeon davranisi korunurken `summary` icindeki uzun etiket ayri bir label span'ine, ok ise `aria-hidden` bir span'e tasindi. Tarayici varsayilan disclosure marker'i gizlendi ve ozel ok collapsed durumda saga, acik durumda asagi bakacak sekilde donduruldu.

`docs/ux-development-tdd-plan.md` icinde 15-17. fazlar bu paket icin tamamlanmis olarak islendi. `docs/UX-tasarim-3.md` de takip edilen tasarim notu olarak repoya alindi. `.gitignore` incelendi; yeni eklenen dosyalar proje dokumani veya test dosyasi oldugu icin ignore kuralina ihtiyac gorulmedi.

Dogrulama:

- `node --test src\layouts\BaseLayout.markup.test.mjs src\features\study\StudyPage.markup.test.mjs src\features\study\studyPageClient.test.mjs src\i18n\uiContract.test.mjs src\styles\globalCssContract.test.mjs src\features\library\pageAccessibility.test.mjs scripts\static-html-smoke.test.mjs`: 7 test takimi ve 42 test basariyla gecti.
- `node --test src\features\library\libraryHome.test.mjs src\features\library\pageAccessibility.test.mjs src\i18n\uiContract.test.mjs src\styles\globalCssContract.test.mjs scripts\static-html-smoke.test.mjs`: 5 test takimi ve 35 test basariyla gecti.
- `node --test src\features\library\pageAccessibility.test.mjs src\styles\globalCssContract.test.mjs`: parca sayfasi akordeon oklari icin 2 test takimi ve 17 test basariyla gecti.
- `node --test src\i18n\uiContract.test.mjs scripts\static-html-smoke.test.mjs`: hero basligi kopya duzeltmesi icin 2 test takimi ve 14 test basariyla gecti.
- `npm test`: 21 test takimi ve 100 test basariyla gecti.
- `npm run check`: Astro tip denetimi 69 dosyada 0 hata, 0 uyari ve 0 ipucu ile gecti.
- `npm run build` ve `npm run smoke:html` calistirilmadi; kullanici bu turda build calistirilmamasini istedi.

### GELISTIRME-HATTI-FAZ-6 -- Calisma sayfalari tek statik kabuga tasindi

`development-pipeline-plan.md` icindeki 6. faz uygulandi. Calisma sayfalari artik her kitap, sinif ve parca icin ayri Astro HTML sayfasi uretmiyor. Eski per-deck modeldeki 1605 calisma destesi iki dilde 3210 statik calisma sayfasi uretirken, yeni model Turkce `/study/` ve Ingilizce `/en/study/` kabuk sayfalarini kullaniyor. Secili deste `book`, `grade` ve `part` query parametrelerinden cozuluyor.

Manifest uretimi calisma kabugu icin hafif `src/data/study-index.generated.json` dosyasini da uretecek sekilde genisletildi. Bu indeks kitap slug/baslik bilgisini, calisma destesi basligini, kart sayisini, deste JSON adresini ve kaynak parca bilgisini tasiyor; tam indirme verisi yine kitap bazli uretilen modullerde kaliyor. Statik endpoint `/assets/study-index.generated.json` bu dosyayi build ciktisina koyuyor; mevcut deste JSON dosyalari `/assets/...` altinda cachelenebilir statik varlik olarak kaldi.

Parca sayfalarindaki calisma baglantilari merkezi `studyDeckPath` yardimcisi uzerinden yeni query route bicimine tasindi. Eski `/books/:bookSlug/study/:gradeSlug/:partNo/` ve `/en/books/:bookSlug/study/:gradeSlug/:partNo/` adresleri icin `public/_redirects` altinda Netlify wildcard yonlendirmeleri eklendi. Calisma sayfasi istemci tarafinda hafif indeksi yukleyip secili desteyi buluyor, baslik/kart sayisi/kaynak bilgisini guncelliyor ve ardindan ilgili deste JSON'unu yukleyerek mevcut tekrar oturumunu baslatiyor. JavaScript gerektiren kabuk icin statik fallback mesaji korunuyor.

Route hacmi ve build suresi icin `npm run routes:report` ve `npm run build:timed` komutlari eklendi. Guncel raporda Phase 5 tabani 3864 HTML sayfa, Phase 6 sonrasi 656 HTML sayfa ve 1 JSON cikti olarak gorunuyor; boylece 3208 calisma HTML sayfasi uretimden kalkti.

Dogrulama:

- `npm run routes:report`: 3864 HTML sayfadan 656 HTML sayfaya inildigi ve 1 ek JSON ciktisi uretildigi dogrulandi.
- `npm test`: 20 test takimi ve 98 test basariyla gecti.
- `npm run check`: Astro tip denetimi 0 hata, 0 uyari ve 0 ipucu ile gecti.
- `npm run build:timed`: varlik esitleme 7.73s, manifest uretimi 3.20s, PDF dogrulamasi 3.25s, Astro build 325.09s, toplam 339.27s ile tamamlandi; Astro 656 sayfa uretti.
- Astro build ayrintisi: statik entrypoint asamasi 184.14s, statik route uretimi 9.82s olarak olculdu.
- `npm run smoke:html`: fresh build ciktisi uzerinde statik HTML smoke kontrolleri basariyla gecti.

### GELISTIRME-HATTI-FAZ-5 -- Uretilen kutuphane verisi kitap bazinda bolundu

`development-pipeline-plan.md` icindeki 5. faz dilimlere ayrildi ve uygulandi. Tek buyuk `src/data/library.generated.ts` dosyasi yerine kucuk bir uretilen indeks ve kitap bazli `src/data/books/<kitap>.generated.ts` modulleri uretiliyor. Indeks; genel istatistikleri, kitap ozetlerini, parca sayilarini, calisma destesi sayilarini ve statik route uretimi icin hafif parca/calisma route bilgisini tasiyor. Tam parca, indirme ve deste verisi ilgili kitap modulunde kaliyor.

`scripts/generate-manifest.mjs` kitap modullerini uretmeye, eski kitap modulu kalintilarini temizlemeye ve icerik degismediyse `generatedAt` alanini korumaya devam edecek sekilde guncellendi. Uretilen indeks `loadBook(bookSlug)` ile tek kitap yuklemeyi ve ihtiyac halinde `loadLibrary()` ile tam manifesti olusturmayi destekliyor.

Ana sayfa artik kitap kartlari ve istatistikler icin kucuk `libraryIndex` verisini kullaniyor. Turkce ve Ingilizce kitap, parca ve calisma route dosyalari `getStaticPaths` icin indeks route bilgisini kullaniyor; sayfa render edilirken yalnizca ilgili kitap `loadBook` ile yukleniyor. Boylece yeni kitaplar eklendikce yerel gelistirme tarafinda her sayfa icin tek buyuk manifesti okumaya bagimlilik azaltilmis oldu.

Dogrulama:

- `npm run manifest:generate`: `src/data/library.generated.ts` ve 4 kitap modulu uretildi.
- `node --test src\data\library.generated.test.mjs src\features\library\libraryHome.test.mjs`: 2 test takimi ve 6 test basariyla gecti.
- `npm test`: 19 test takimi ve 86 test basariyla gecti.
- `npm run check`: Astro tip denetimi 0 hata, 0 uyari ve 0 ipucu ile gecti.
- Ilk `npm run build` denemesi 240 saniyelik komut zaman asimina takildi; bu noktada varlik esitleme, manifest uretimi ve PDF dogrulamasi basariyla tamamlanmisti.
- Daha uzun zaman asimiyla `npm run build`: 6420/6420 PDF dogrulamasi ve 3864 statik sayfa uretimi basariyla tamamlandi.
- `npm run smoke:html`: fresh build ciktisi uzerinde statik HTML smoke kontrolleri basariyla gecti.

### UX-DEVAM-HANDOFF-DOGRULAMASI -- Devam UX kapsami build ve smoke ile dogrulandi

`docs/ux-development-tdd-plan.md` içindeki 14. asama tamamlandi. Okul sinif araligi sözlügü, ana sayfa karisik yas dersi metinleri, kitap sayfasi filtresi, parça indirme görünümü, çalisma sayfasi baglami ve responsive CSS sözlesmeleri için odakli devam testleri yeniden çalistirildi. Ardindan tam test, Astro tip denetimi, statik build ve HTML smoke dogrulamasi yapildi.

Fresh build sonrasindaki ilk HTML smoke kontrolü, çalisma sayfasi okul araligi notunda Türkçe metnin `için için` tekrarina düsebildigini yakaladi. Bunun sebebi açiklayici okul araligi etiketinin zaten `için` ile bitmesi ve çalisma notunun ayrica `için` eklemesiydi. Çalisma notu Türkçe ve Ingilizcede `Bu deste su okul araligi için hazirlanmistir: ...` / `This deck is prepared for this school range: ...` biçimine çekildi; i18n sözlesmesi ve statik HTML smoke beklentileri bu kullaniciya görünen düzeltmeyi denetleyecek sekilde güncellendi.

Build hatti da tam olarak çalistirildi. `assets:sync` degisen varlik bulmadi, manifest 4 kitap, 321 parça, 1605 çalisma destesi, 3210 DOCX, 3210 normal PDF ve 3210 mobil PDF ile yeniden üretildi. PDF dogrulamasi 6420/6420 beklenen PDF dosyasini hazir buldu. Astro statik build 3864 sayfa üretti ve sonrasinda temsilî Türkçe/Ingilizce ana sayfa, kitap sayfasi, parça sayfasi ve çalisma sayfasi HTML smoke kontrolünden geçti.

Dogrulama:

- `node --test src\i18n\libraryLabels.test.mjs src\i18n\uiContract.test.mjs src\features\library\pageAccessibility.test.mjs src\features\library\bookPageClient.test.mjs src\features\library\partDownloads.test.mjs src\features\study\StudyPage.markup.test.mjs src\features\study\studyPageClient.test.mjs src\styles\globalCssContract.test.mjs scripts\static-html-smoke.test.mjs`: 9 test takimi ve 48 test basariyla geçti.
- `node --test src\i18n\uiContract.test.mjs scripts\static-html-smoke.test.mjs`: çalisma notu kopya `için` düzeltmesi için 2 test takimi ve 13 test basariyla geçti.
- `npm test`: 18 test takimi ve 83 test basariyla geçti.
- `npm run check`: Astro tip denetimi 0 hata, 0 uyari ve 0 ipucu ile geçti.
- `npm run build`: varlik esitleme, manifest üretimi, 6420/6420 PDF dogrulamasi ve 3864 sayfalik Astro build basariyla tamamlandi.
- `npm run smoke:html`: fresh build çiktisi üzerinde statik HTML smoke kontrolleri basariyla geçti.

## 2026-06-18

### UX-CALISMA-SAYFASI-OKUL-ARALIGI-VE-RESPONSIVE-INCELEME -- Çalisma baglami ve responsive kontrol tamamlandi

`docs/ux-development-tdd-plan.md` içindeki 12. asama uygulandi. Çalisma sayfasi basliginin altindaki bilgi satiri artik yalnizca kisa seviye etiketini degil, seviye ile okul sinif araligini birlikte gösteren açiklayici etiketi kullaniyor. Böylece kullanici hangi destegi açtigini ilk ekranda `8. sinif seviyesi - 7-9. okul siniflari için` gibi net bir ifadeyle görebiliyor.

Ayni alana kisa bir not eklendi: bu destegin seçilen okul araligi için hazirlandigi, ayni parçayi çalisan diger talebelerin kendi okul araligina uygun desteyi kullanabilecegi anlatiliyor. Kart öncesi çalisma yönergesi, kaynak metnin yalnizca cevap açildiktan sonra görülebilmesi ve cevap açildiginda puanlama kontrollerine otomatik kaydirma davranisi korunuyor.

Ardindan 13. asamadaki responsive inceleme tamamlandi. Ana sayfa, kitap sayfasi, parça sayfasi ve çalisma sayfasi yerel Astro gelistirme sunucusunda Chrome DevTools Protocol ile 320px, 390px, 640px, 860px ve 1280px genisliklerinde kontrol edildi. Son ölçümlerde tüm temsilî sayfalarda `clientWidth == scrollWidth` sonucu alindi; yatay belge tasmasi ölçülmedi. Inceleme notu `docs/responsive-review-20260619.md` dosyasina kaydedildi.

Ilk dar ekran geçisinde görülen baslik ve üst menü kirpilmalari için `body`, `.page-title` ve `h1` genislik/sarma kurallari sikilastirildi; mobilde üst aksiyon satiri ve gezinme kontrolleri tam satir genisligine alindi. Uzun okul araligi metinleri, ana sayfa seviye satiri ve parça basliklari için sarmalama sözlesmesi eklendi. Çalisma karti telefon genisliklerinde tekrar küçültüldü; uzun seçili okul araligi baglami eklendikten sonra da cevap açma sonrasi kaynak/puanlama kontrollerinin erisilebilir kalmasi hedeflendi.

Dogrulama:

- `node --test src\i18n\uiContract.test.mjs src\features\study\StudyPage.markup.test.mjs src\features\study\studyPageClient.test.mjs src\styles\globalCssContract.test.mjs scripts\static-html-smoke.test.mjs`: çalisma sayfasi okul araligi baglami için odakli testler basariyla geçti.
- `node --test src\styles\globalCssContract.test.mjs`: responsive CSS sözlesmesi için 10 test basariyla geçti.
- `npm test`: 18 test takimi ve 83 test basariyla geçti.
- `npm run check`: Astro tip denetimi 0 hata, 0 uyari ve 0 ipucu ile geçti.
- `npm run build` çalistirilmadi; tam build ve HTML smoke dogrulamasi planin 14. asamasindaki handoff adimina birakildi.

### UX-PARCA-SAYFASI-KARISIK-YAS-MATERYAL-SECIMI -- Parça indirmelerinde okul araligi baglami netlestirildi

`docs/ux-development-tdd-plan.md` içindeki 11. asama uygulandi. Parça sayfasindaki `Indirmeler ve Çalismalar` paneline, farkli yaslardan talebelerin ayni parçayi çalisip kendi okul sinif araligina uygun bilgi karti veya soru kagidini kullanabilecegini anlatan kisa bir açiklama eklendi.

Indirme gruplarindaki sinif basliklari artik yalnizca seviye adini degil, seviye ile okul sinif araligini birlikte gösteren açiklayici etiketi kullaniyor. Ayni etiket `summary` erisilebilirlik açiklamasina da tasindi; böylece ekran okuyucu kullanicilari hangi okul araligi materyalini açip kapattigini duyabiliyor. Yerel `details` akordeon yapisi korunurken indirme görünüm modeli için Study/Word/PDF/Mobil PDF baglantilarinin degismedigini dogrulayan test genisletildi.

Dogrulama:

- `node --test src\i18n\uiContract.test.mjs src\features\library\pageAccessibility.test.mjs src\features\library\partDownloads.test.mjs src\styles\globalCssContract.test.mjs scripts\static-html-smoke.test.mjs`: odakli testler basariyla geçti.
- `npm test`: 18 test takimi ve 81 test basariyla geçti.
- `npm run check`: Astro tip denetimi 0 hata, 0 uyari ve 0 ipucu ile geçti.
- `npm run build` çalistirilmadi; tam build ve HTML smoke dogrulamasi planin 14. asamasindaki handoff adimina birakildi.
- Yogun parça mobil tarayici kontrolü bu turda çalistirilmadi; 13. asamadaki responsive incelemeye birakildi.

### UX-KITAP-SAYFASI-OKUL-ARALIGI-FILTRESI -- Kitap sayfasi filtresi okul araligina göre netlestirildi

`docs/ux-development-tdd-plan.md` içindeki 10. asama uygulandi. Kitap sayfasindaki sinif filtresi artik `Sinif` yerine `Okul sinif araligi` kavramini kullaniyor; tüm seçenek etiketi `Tüm okul araliklari` oldu. Seçeneklerin görünen metni kisa okul araligi etiketlerine tasindi (`2-3. okul siniflari`, `grades 2-3` gibi), fakat filtre degerleri mevcut `2-sinif`, `5-sinif`, `8-sinif`, `11-sinif` ve `lisans` iç kimlikleriyle kaldi.

Kitap yönlendirme metni her parçanin birden çok okul sinif araligi için materyal içerebilecegini açiklayacak sekilde güncellendi. Parça kartlarindaki kapasite rozeti de `5 seviye` yerine `5 okul araligi` / `5 school ranges` çizgisine çekildi. Daha uzun filtre etiketleri için dar araç çubuklarinda tasmayi azaltan CSS sözlesmesi eklendi. Ayni çalisma içinde ana sayfadaki kisa `Aç` dügmesinin dar alanda `A` ve `ç` olarak iki satira kirilmasi da giderildi; genel dügme sarmalama kurali `break-word` çizgisine çekildi ve kitap karti aksiyon dügmesi tek satirda tutuldu.

Dogrulama:

- `node --test src\i18n\uiContract.test.mjs src\features\library\pageAccessibility.test.mjs src\features\library\bookPageClient.test.mjs src\styles\globalCssContract.test.mjs scripts\static-html-smoke.test.mjs`: odakli testler basariyla geçti.
- `npm test`: 18 test takimi ve 80 test basariyla geçti.
- `npm run check`: Astro tip denetimi 0 hata, 0 uyari ve 0 ipucu ile geçti.
- `npm run build` çalistirilmadi; tam build ve HTML smoke dogrulamasi planin 14. asamasindaki handoff adimina birakildi.

### UX-ANA-SAYFA-KARISIK-YAS-AKISI -- Ana sayfaya karisik yas dersi vurgusu eklendi

`docs/ux-development-tdd-plan.md` içindeki 9. asama uygulandi. Ana sayfa artik okul sinif araligi bilgisini kisa bir baglam notuyla gösteriyor ve bu etiketlerin medrese sinifi degil normal okul sinifi araliklari oldugunu ilk ekranda netlestiriyor.

Deger kartlarina karisik yas gruplariyla ayni derste çalisma senaryosu eklendi. Ders akisi; kitap/parça seçimi, her talebe için uygun okul araligi materyalini belirleme, ayni parçayi farkli seviyedeki kart veya soru kagitlariyla çalisma, metin açikken cevaplama ve cevabi dogrudan söylemeden ilgili paragrafa yönlendirme adimlarini anlatacak sekilde güncellendi. Akisin ana kismi görünür kalirken karisik sinif uygulamasi için yerel `details` açiklamasi eklendi.

Dogrulama:

- `node --test src\i18n\uiContract.test.mjs src\features\library\pageAccessibility.test.mjs src\styles\globalCssContract.test.mjs scripts\static-html-smoke.test.mjs`: odakli testler basariyla geçti.
- `npm test`: 18 test takimi ve 75 test basariyla geçti.
- `npm run check`: Astro tip denetimi 0 hata, 0 uyari ve 0 ipucu ile geçti.
- `npm run build` çalistirilmadi; tam build ve HTML smoke dogrulamasi planin 14. asamasindaki handoff adimina birakildi.

### UX-OKUL-SINIF-ARALIGI-SOZLUGU -- Sinif etiketleri okul araligi kavramina tasindi

`docs/UX-tasarim-2.md` devam notuna göre UX planinin 8. asamasi uygulandi. Mevcut `2-sinif`, `5-sinif`, `8-sinif`, `11-sinif` ve `lisans` iç kimlikleri degistirilmeden, kullaniciya gösterilecek sinif ifadeleri merkezi bir okul sinif araligi yardimcisina tasindi. Yardimci artik kisa etiket, seviye etiketi, aralik etiketi ve açiklayici etiketi Türkçe/Ingilizce olarak üretiyor.

Ingilizce kullanici yüzündeki `Undergraduate` anlami, mevcut `lisans` materyal kovasinin gerçek kullanimini daha iyi anlatan `Post-high-school level` ifadesine çevrildi. Türkçe tarafta da `Lise sonrasi seviye` ve okul sinif araligi notlari eklendi. `src/i18n/index.ts` içine okul sinif araligi, normal okul sinifi açiklamasi, karisik yas grubu notu ve lise sonrasi seviye sözlesmesi eklendi.

Dogrulama:

- `node --test src\i18n\libraryLabels.test.mjs src\i18n\uiContract.test.mjs`: odakli testler basariyla geçti.
- `npm test`: 18 test takimi ve 72 test basariyla geçti.
- `npm run check`: Astro tip denetimi 0 hata, 0 uyari ve 0 ipucu ile geçti.
- `npm run build` çalistirilmadi; tam build ve smoke dogrulamasi planin 14. asamasindaki handoff adimina birakildi.

## 2026-06-17

### KISMI-DOCX-PDF-SEL-YENILEME -- Yenilenen dosyalar seçili olarak esitlendi

`C:\<kitap>\backup-redistribution-redo-20260617-001330` klasörlerinde yedegi alinan dosyalar yenilenen kaynak listesinin siniri olarak kullanildi. Yalnizca bu listedeki DOCX ve SEL dosyalari `C:\<kitap>\<sinif>` ve `C:\<kitap>\<sinif>\mobile` klasörlerindeki yeni sürümlerden alindi; diger DOCX/PDF ve çalisma desteleri yeniden üretilmedi.

Normal ve mobil DOCX dosyalari `assets` ve `public/assets` altina esitlendi. LibreOffice dönüstürmesi, mevcut LibreOffice profilinde takilma görüldügü için izole geçici kullanici profiliyle çalistirildi; dönüsüm yarida kaldiginda eksik PDF listesi yedek dosya adlarindan tekrar çikarildi ve yalnizca eksik hedefler yeniden denendi. Kalan LibreOffice geçici `.tmp` dosyalari temizlendi.

SEL seçim dosyalarindan yalnizca yenilenen 975 etkilesimli çalisma destesi yeniden üretildi ve `public/assets` altina kopyalandi. Manifest yeniden üretildi.

Dogrulama:

- Yenilenen kaynak sayimi: 3900 DOCX ve 975 SEL dosyasi islendi.
- Kitap bazinda SEL güncellemesi: Küçük Sözler 181, Âyetü'l-Kübra 387, Tabiat Risalesi 123 ve Meyve Risalesi 284 deste yazildi.
- Yenilenen DOCX/PDF kontrolü: 3900/3900 PDF `assets` ve `public/assets` altinda bulundu; eksik hedef kalmadi.
- `npm run manifest:generate`: manifest 4 kitap, 321 parça, 1605 çalisma destesi, 3210 DOCX, 3210 normal PDF ve 3210 mobil PDF ile üretildi.
- `npm run pdf:validate:strict`: `6420/6420` beklenen PDF hazir bulundu.
- `npm test`: 17 test takimi ve 66 test basariyla geçti.
- `npm run build`: 3864 statik sayfa basariyla üretildi.

## 2026-06-16

### UX-MOBIL-BILGI-KARTI-KONTROLLERI -- Mobil çalisma karti ve cevap dügmeleri erisilebilir hale getirildi

Çalisma ekraninda mobil telefonda kart çok yüksek kaldigi için cevap açildiginda `Metni Gör`, `Tekrar`, `Zor` ve `Kolay` kontrolleri görünür alanin altinda kalabiliyordu. Bu nedenle telefon genisliklerinde çalisma karti için ayri bir yükseklik kurali eklendi: kart artik daha küçük bir `clamp` yüksekligi kullaniyor, uzun cevaplar kart içinde kaydirilabiliyor ve metin boyutu mobilde daha siki ayarlaniyor.

Cevap gösterildiginde çalisma kontrollerinin kullaniciya gelmesi için `scrollAnswerControlsIntoView` yardimcisi eklendi. Kart çevrildiginde önce `Metni Gör` ve degerlendirme satiri görünür hale getiriliyor, ardindan degerlendirme satiri yumusak sekilde görünür alana kaydiriliyor. Böylece kullanici çalisma sirasinda yukari kaydirmis olsa bile cevap sonrasinda puanlama dügmelerine ulasmak için ayrica asagi inmek zorunda kalmiyor.

Dogrulama:

- `node --test src\features\study\studyPageClient.test.mjs src\styles\globalCssContract.test.mjs`: odakli testler basariyla geçti.
- `npm test`: 17 test takimi ve 66 test basariyla geçti.
- `npm run check`: Astro tip denetimi 0 hata, 0 uyari ve 0 ipucu ile geçti.
- `npm run build` çalistirilmadi.

### UX-GORSEL-SISTEM-ERISILEBILIRLIK -- Odak görünürlügü ve tasma sözlesmeleri eklendi

`docs/ux-development-tdd-plan.md` içindeki 6. asamanin testlenebilir kismi tamamlandi. Yeni `globalCssContract` testi; ana sayfa deger kartlari, ders akisi, yönlendirme panelleri, rozetler, indirme gruplari ve çalisma yönergesi için CSS sözlesmesini denetliyor. Kart/panel köse yariçaplarinin 8px çizgide kalmasi, yeni yüzeylerin tema degiskenleriyle çalismasi ve yeni/ögrenme çalisma durumlarinin tek renkli bir palete dönüsmemesi de test kapsamina alindi.

Klavye kullanicilari için arama alani, sinif filtresi, gezinti baglantilari, parça basligi baglantilari ve indirme `summary` kontrollerinde görünür `focus-visible` çizgileri eklendi. Kompakt kontrollerde uzun Türkçe/Ingilizce metinlerin tasmasini azaltmak için dügmeler, rozetler, istatistik metinleri, indirme özetleri ve indirme dügmeleri üzerinde `overflow-wrap` ve genislik sinirlari güçlendirildi. Ayrica sayfa bilesenlerinde tek `h1`, etiketli istatistik bölümü, yönlendirme panelleri, parça gezinmeleri, indirme alani ve çalisma kaynak metin diyalogu için statik erisilebilirlik sözlesmesi eklendi.

Dogrulama:

- `node --test src\styles\globalCssContract.test.mjs src\features\library\pageAccessibility.test.mjs`: odakli testler basariyla geçti.
- `npm test`: 17 test takimi ve 62 test basariyla geçti.
- `npm run check`: Astro tip denetimi 0 hata, 0 uyari ve 0 ipucu ile geçti.
- `npm run build` çalistirilmadi; kullanici bu turda build çalistirilmamasini istedi.
- Manuel responsive ekran notlari henüz alinmadi; ilgili plan dilimi açik birakildi.

### UX-CALISMA-SAYFASI-YONLENDIRME -- Çalisma sayfasina kisa kart yönergesi eklendi

`docs/ux-development-tdd-plan.md` içindeki 5. asama büyük ölçüde tamamlandi. Çalisma sayfasinda kartin üstüne kisa bir yönerge eklendi: kullanici önce soruyu okuyacak, cevabi düsünecek, sonra karti çevirecek. Bu açiklama tur veya uzun onboarding eklemeden çalisma akisini ilk ekranda daha anlasilir hale getiriyor.

Çalisma sayfasi için yeni statik markup sözlesmesi eklendi. Testler yönergenin etkilesimli karttan önce geldigini, ilk kart tarafinin soru olarak kaldigini ve `Metni Gör` dügmesinin baslangiçta gizli davranisini korudugunu dogruluyor. Kaynak metnin yalnizca cevap gösterildikten sonra açilabilmesi `canOpenSourceText` yardimcisiyla testlenebilir hale getirildi; oturum kuyrugu ve mevcut kaynak metin modal davranisi degistirilmedi.

Dogrulama:

- `node --test src\features\study\studyPageClient.test.mjs src\features\study\StudyPage.markup.test.mjs src\i18n\uiContract.test.mjs`: odakli testler basariyla geçti.
- `npm test`: 15 test takimi ve 52 test basariyla geçti.
- `npm run check`: Astro tip denetimi 0 hata, 0 uyari ve 0 ipucu ile geçti.
- `npm run build` çalistirilmadi; kullanici bu turda build çalistirilmamasini istedi.
- Mobil görsel yerlesim kontrolü henüz yapilmadi; ilgili plan dilimi açik birakildi.

### UX-PARCA-SAYFASI-AKIS-VE-INDIRME -- Parça sayfasi is akisi ve indirme gruplari netlestirildi

`docs/ux-development-tdd-plan.md` içindeki 4. asama büyük ölçüde tamamlandi. Parça okuma sayfasinda metnin üstüne kisa bir "Bu parçayla ne yapabilirim?" paneli eklendi. Panel kullaniciya metni okuma, sinif düzeyini seçme, bilgi karti çalistirma veya soru kagidi indirme akisini kisa adimlarla gösteriyor.

Indirme paneli `src/features/library/partDownloads.js` yardimcisina tasinan testli bir görünüm modeliyle yeniden düzenlendi. Her sinif düzeyi native `details` bölümü olarak gösteriliyor; ilk sinif açik geliyor, diger siniflar JavaScript gerektirmeden açilip kapanabiliyor. Her sinif içinde Bilgi Karti ve Soru Kagidi ayri materyal bloklari olarak görünüyor. Bilgi Karti için hazirlik/tekrar açiklamasi, Soru Kagidi için metin açikken cevaplama açiklamasi eklendi. Word, PDF, Mobil PDF ve mevcutsa çalisma baglantilari ayni URL'leri koruyacak sekilde render ediliyor.

Dogrulama:

- `node --test src\features\library\partDownloads.test.mjs src\i18n\uiContract.test.mjs`: odakli testler basariyla geçti.
- `npm test`: 13 test takimi ve 48 test basariyla geçti.
- `npm run check`: Astro tip denetimi 0 hata, 0 uyari ve 0 ipucu ile geçti.
- `npm run build` çalistirilmadi; kullanici bu turda build çalistirilmamasini istedi.

### UX-KITAP-SAYFASI-YONLENDIRME -- Kitap sayfasina parça seçimi yönlendirmesi ve materyal rozetleri eklendi

`docs/ux-development-tdd-plan.md` içindeki 3. asama tamamlandi. Kitap sayfasinin görevi ayni kaldi: kullanici bu ekranda isleyecegi veya çalisacagi parçayi seçiyor. Bu akisi daha açik hale getirmek için filtrelerin üstüne kisa bir yönlendirme paneli eklendi; panel, parçayi seçince metin, sinif düzeyine göre soru kagitlari ve bilgi kartlarinin birlikte gelecegini söylüyor.

Parça satirlarina küçük materyal rozetleri eklendi. Rozetler parçada metin bulundugunu, kaç seviye için materyal oldugunu, bilgi karti ve soru kagidi bulunup bulunmadigini `LibraryPart` verisinden türetiyor. Bu mantik `src/features/library/libraryBook.js` yardimcisina tasindi ve regresyon testleri eklendi. Kitap sayfasindaki arama ve sinif filtresi de `src/features/library/bookPageClient.js` içine alindi; Türkçe arama normalizasyonu ve sinif filtreleme davranisi testlerle güvence altina alindi.

Dogrulama:

- `node --test src\features\library\libraryBook.test.mjs src\features\library\bookPageClient.test.mjs src\i18n\uiContract.test.mjs`: odakli testler basariyla geçti.
- `npm test`: 12 test takimi ve 44 test basariyla geçti.
- `npm run check`: Astro tip denetimi 0 hata, 0 uyari ve 0 ipucu ile geçti.
- `npm run build` çalistirilmadi; kullanici bu turda build çalistirilmamasini istedi.

### UX-ANA-SAYFA-TDD -- Ana sayfa ders materyali kütüphanesi olarak yeniden konumlandirildi

`docs/ux-development-tdd-plan.md` planindaki ilk UX dilimleri uygulanmaya baslandi. Planin baslangiç/test altyapisi, ana sayfa içerik sözlesmesi ve ana sayfa ilk ekran düzeni dilimleri tamamlandi olarak isaretlendi; kitap, parça ve çalisma sayfasi iyilestirmeleri sonraki asamalara birakildi. Manuel responsive ekran kontrolü henüz tamamlanmadigi için ilgili dilim açik birakildi.

Ana sayfa artik dogrudan belge arsivi gibi baslamiyor; ilk ekranda Risale dersleri için hazir soru kagitlari ve bilgi kartlari mesajini, `Kitaplari Gör` ve `Örnek Ders Akisi` çagrilarini, sinif düzeyleri satirini ve kitap/parça/seviye/format özetini gösteriyor. Devaminda dört kisa fayda karti, örnek ders akisi ve web uygulamasinin soru düzenleme programi olmadigina dair açiklama eklendi. Mevcut kitap kartlari korunarak yeni `#books` bölümüne tasindi.

Ana sayfa verisi için `src/features/library/libraryHome.js` yardimcisi ve testleri eklendi. `src/i18n/index.ts` içine Türkçe/Ingilizce ana sayfa metin sözlesmesi eklendi; `src/i18n/uiContract.test.mjs` bu anahtarlarin iki dilde de bulunmasini ve masaüstü düzenleme notunun hero mesajina tasinmamasini denetliyor. `scripts/static-html-smoke.mjs` ve `npm run smoke:html` komutu eklendi; bu kontrol ana sayfalarla birlikte temsilî kitap, parça ve çalisma rotalarinin build çiktisinda beklenen metin ve baglantilari içerdigini dogruluyor.

Dogrulama:

- `node --test src\features\library\libraryHome.test.mjs src\i18n\uiContract.test.mjs scripts\static-html-smoke.test.mjs`: odakli testler basariyla geçti.
- `npm test`: 10 test takimi ve 39 test basariyla geçti.
- `npm run check`: Astro tip denetimi 0 hata, 0 uyari ve 0 ipucu ile geçti.
- `npm run build`: PDF dogrulamasi `6420/6420` beklenen PDF dosyasini hazir buldu ve 3864 statik sayfa basariyla üretildi. Ilk deneme 5 dakikalik komut zaman asimina takildigi için build daha uzun süre siniriyla tekrar çalistirildi.
- `npm run smoke:html`: Türkçe/Ingilizce ana sayfa, temsilî kitap sayfasi, parça sayfasi ve çalisma sayfasi smoke kontrolleri basariyla geçti.

## 2026-06-15

### CALISMA-KAYNAK-METIN-GORUNTULEME -- Cevap sonrasi kaynak metin görüntüleme eklendi

Bilgi karti çalisma ekranina, cevap gösterildikten sonra ayni oturum içinde kaynak parça metnini açan `Metni Gör` / `View Text` dügmesi eklendi. Bu dügme soru tarafi görünürken gizli kaliyor; yalnizca cevap açildiktan sonra kullanilabiliyor. Kaynak metin ayri bir sayfaya yönlendirmeden, çalisma sayfasindaki modal görüntüleyicide açiliyor. Böylece çalisilan kart sayisi, yeni/ögrenme sayaçlari, mevcut kart ve oturum kuyrugu korunuyor. Modal açikken degerlendirme tiklamalari ve klavye kisayollari islenmiyor; kullanici `Çalismaya dön` / `Return to study` ile ayni oturuma devam ediyor.

Kaynak metinler çalisma sayfalarinin HTML çiktisina gömülmek yerine mevcut parça metni URL'sinden ihtiyaç aninda yükleniyor. Bu, 1605 çalisma destesinin iki dilde ürettigi statik sayfalarda ayni metnin tekrar tekrar çogaltilmasini engelliyor ve build çiktisini daha küçük tutuyor. Normal parça okuma sayfasi ile çalisma içi kaynak metin görüntüleyicisi ayni paragraf ve Arapça/Latin metin ayristirma mantigini kullanacak sekilde `src/features/library/partText.js` ortak yardimcisina tasindi; bu yardimci için regresyon testleri eklendi.

`flashcard-study-tdd-plan.md` dosyasinda kaynak metin görüntüleme dilimi tamamlandi olarak isaretlendi. Kabul ölçütlerine, kaynak metnin soru tarafinda açilamamasi ve aç-kapat isleminin çalisma oturumunu sifirlamamasi eklendi.

Dogrulama:

- `npm test`: 7 test takimi ve 30 test basariyla geçti.
- `npm run check`: Astro tip denetimi 0 hata, 0 uyari ve 0 ipucu ile geçti.
- `npm run build`: PDF dogrulamasi `6420/6420` beklenen PDF dosyasini hazir buldu ve 3864 statik sayfa basariyla üretildi.
- Örnek çalisma sayfasi çiktisinda `Metni Gör` dügmesinin gizli basladigi, `Good` dügmesinin görünmedigi, kaynak metin URL'sinin bulundugu ve kaynak metnin HTML'e gömülmedigi dogrulandi.

## 2026-06-14

### ANKI-OTURUM-RENKLERI-VE-DUGME-SADELESTIRME -- Çalisma oturumunda yeni/ögrenme durumu ve üç dügmeli degerlendirme eklendi

Çalisma ekraninda uzun dönem tekrar istatistigi tutulmadan Anki'ye daha yakin bir oturum içi durum gösterimi eklendi. Her kart oturum basinda mavi/yeni olarak basliyor; `Again` ve `Hard` verilen kartlar ayni oturum içinde kirmizi/ögrenme durumuna geçiyor. Kalici tekrar geçmisi olmadigi için yesil/gözden geçirme durumu simdilik arayüzde gösterilmiyor. Çalisma sayfasi aktif destedeki yeni ve ögrenme karti sayilarini canli olarak gösteriyor; kartin kenarligi ve taraf etiketi de kartin oturum durumuna göre renklendiriliyor.

Degerlendirme dügmelerinin üstüne gerçek zaman araligi iddiasi tasimayan kisa sonuç etiketleri eklendi: `Again` için `Soon`/`Yakinda`, `Hard` için `Later`/`Sonra`, `Easy` için `Done`/`Bitti`. Zaman ölçümü ve kalici zamanlayici henüz olmadigi için `Good` dügmesi görünür arayüzden ve klavye kisayollarindan kaldirildi; kullanici su anda `Again`, `Hard` ve `Easy` ile çalisiyor. Iç oturum kuyrugu `Good` degerini desteklemeye devam ediyor, böylece zaman tabanli tekrar algoritmasi eklenince dügme geri getirilebilecek.

`flashcard-study-tdd-plan.md` dosyasinda tamamlanan dilimler isaretlendi; zaman tabanli ögrenme adimlari, dakika/gün etiketleri ve `Good` dügmesinin farkli bir aralikla geri getirilmesi ileri gelistirme maddesi olarak kaydedildi.

Dogrulama:

- `npm test`: 6 test takimi ve 27 test basariyla geçti.
- `npm run check`: Astro tip denetimi 0 hata, 0 uyari ve 0 ipucu ile geçti.
- `npm run build`: PDF dogrulamasi `6420/6420` beklenen PDF dosyasini hazir buldu ve 3864 statik sayfa basariyla üretildi.
- Netlify üretim yayini güncellendi; canli çalisma sayfasinda yalnizca `Tekrar`, `Zor` ve `Kolay` dügmeleri ile `Yakinda`, `Sonra`, `Bitti` etiketleri dogrulandi.

### DORT-KITAP-DOCX-PDF-SEL-TEKRAR-YENILEME -- Dört kitap yenilenen kaynaklardan bastan esitlendi

Âyetü'l-Kübra, Küçük Sözler, Meyve Risalesi ve Tabiat Risalesi için DOCX kaynaklari yeniden `C:\<kitap>` klasörlerinden alindi. Önce eski PDF çiktilari dört kitap için `assets` altinda temizlendi; ardindan `scripts/generate-pdfs.mjs` ile normal `BK_`/`SK_` ve mobil `BK6_`/`SK6_` PDF dosyalari yeniden üretildi. Üretilen PDF dosyalari `public/assets` altina tekrar esitlendi.

DOCX dosyalari da ayni kaynak klasörlerden `assets` ve `public/assets` altina yeniden kopyalandi. Etkilesimli bilgi karti desteleri dört kitap için `SEL_*.json` kaynaklarindan yeniden üretildi ve `public/assets` altindaki soru bankalari da yenilendi. Böylece mobil flashcard PDF'lerinde kullanilan seçimler ile tarayicidaki etkilesimli bilgi kartlari tekrar ayni `SEL` seçimlerine baglandi.

Dogrulama:

- PDF üretimi: Âyetü'l-Kübra 1160 normal + 1160 mobil, Küçük Sözler 670 normal + 670 mobil, Meyve Risalesi 1060 normal + 1060 mobil, Tabiat Risalesi 320 normal + 320 mobil PDF ile tamamlandi.
- PDF/DOCX sayimi: `assets` ve `public/assets` altinda toplam 6420 PDF ve 6420 DOCX bulundu; kitap bazinda Âyetü'l-Kübra 2320, Küçük Sözler 1340, Meyve Risalesi 2120 ve Tabiat Risalesi 640 dosya eslesti.
- `npm run study:import:bulk`: Âyetü'l-Kübra 580/580, Küçük Sözler 335/335, Meyve Risalesi 530/530 ve Tabiat Risalesi 160/160 deste yazildi.
- SEL kontrolü: 1605/1605 çalisma destesi `selection.source = "SEL"` olarak üretildi. Kaynak seçimlere uygun olarak yalnizca `ayetul-kubra/8-sinif/p07` 23 kart, `kucuk-sozler/2-sinif/p29` 17 kart ve `meyve-risalesi/8-sinif/p99` 18 kart içeriyor.
- `npm run manifest:generate`: manifest 4 kitap, 321 parça, 1605 çalisma destesi, 3210 DOCX, 3210 normal PDF ve 3210 mobil PDF ile üretildi.
- `npm run pdf:validate` ve `npm run pdf:validate:strict`: `6420/6420` beklenen PDF hazir bulundu.
- `npm test`: 6 test takimi ve 25 test basariyla geçti.
- `npm run build`: Astro statik build basariyla tamamlandi.

### MEYVE-RISALESI-YENILEME -- DOCX/PDF çiktilari ve SEL çalisma desteleri yenilendi

Meyve Risalesi için yenilenen kaynaklar `C:\meyve-risalesi` klasöründen alindi. Her sinif düzeyinde 106 parça için normal `BK_`/`SK_` DOCX dosyalari ve mobil `BK6_`/`SK6_` DOCX dosyalari islendi. Eski Meyve PDF çiktilari `assets/meyve-risalesi` altinda temizlendi; ardindan `scripts/generate-pdfs.mjs` ile normal ve mobil PDF dosyalari yeniden üretildi. Yenilenen DOCX ve PDF dosyalari `assets` ve `public/assets` altindaki Meyve Risalesi klasörlerine esitlendi.

Etkilesimli bilgi karti çalismalari da ayni kaynak klasördeki `SEL_*.json` seçim dosyalarindan yeniden üretildi. 530 çalisma destesinin tamami `selection.source = "SEL"` olacak sekilde yazildi; böylece Meyve Risalesi için tarayicidaki çalisma kartlari da flashcard belgelerinde kullanilan seçilmis kartlarla ayni hale geldi. `8-sinif/p99` destesinin 18 kart içermesi kaynak `SEL_` dosyasindaki `flashcardQuestions = 18` degeriyle uyumlu olarak korundu.

PDF dogrulama betigi, yenilenen belge yapisindaki mobil DOCX dosyalarinin dogrudan `mobile` klasöründe bulunmasini da destekleyecek sekilde güncellendi. Böylece `pdf:validate` artik `mobile/docx` yaninda `mobile` klasörlerini de tariyor ve mobil PDF beklentilerini dogru sayiyor. DOCX/PDF yenileme runbook'u Meyve Risalesi komutlari, sayimlari ve `SEL_` içe aktarma adimiyla genisletildi.

Dogrulama:

- `npm run pdf:generate -- --book meyve-risalesi --docx-root C:\ --mode all --force`: 1060 normal ve 1060 mobil PDF isiyle tamamlandi.
- DOCX/PDF sayimi: `assets` ve `public/assets` altinda Meyve Risalesi için 1060 normal DOCX, 1060 mobil DOCX, 1060 normal PDF ve 1060 mobil PDF bulundu.
- `npm run study:import:bulk -- --source-root C:\meyve-risalesi --assets-root assets --report build\study-import-meyve-risalesi-sel-report.json`: 530/530 deste yazildi; bos veya atlanan deste olmadi.
- SEL sayimi: Meyve Risalesi 530/530 çalisma destesi `selection.source = "SEL"` olarak üretildi; yalnizca `8-sinif/p99` destesi kaynak seçim dosyasina uygun olarak 18 kart içeriyor.
- Temsilî `8-sinif/p99` kontrolünde `SEL` flashcard kimlikleri ile etkilesimli deste kimlikleri 18/18 ayni sirada eslesti.
- `npm run manifest:generate`: manifest 4 kitap, 321 parça, 1605 çalisma destesi, 3210 DOCX, 3210 normal PDF ve 3210 mobil PDF ile üretildi.
- `npm run pdf:validate` ve `npm run pdf:validate:strict`: `6420/6420` beklenen PDF hazir bulundu; 3210 normal ve 3210 mobil PDF dogrulandi.
- `npm test`: 6 test takimi ve 25 test basariyla geçti.

### SECILI-BILGI-KARTI-DESTELERI -- Etkilesimli çalisma desteleri SEL seçimleriyle esitlendi

Küçük Sözler, Âyetü'l-Kübra ve Tabiat Risalesi için yenilenen belge klasörlerindeki `SEL_*.json` dosyalari etkilesimli bilgi karti çalismasinin kaynak verisi yapildi. Bu dosyalardaki `flashcards.questions` listesi, `questionSheet.questions` içindeki soru ve cevaplarla birlestirilerek `assets/<kitap>/question-bank/<sinif>/<parça>.json` çalisma destelerine yaziliyor. Böylece mobil flashcard PDF'lerinde kullanilan seçilmis kartlar ile tarayicidaki etkilesimli çalisma kartlari ayni soru kümesini ve ayni sirayi kullaniyor.

Toplu içe aktarma hatti `SEL_*.json` dosyalarini `SveC_*.txt` kaynaklarina tercih edecek sekilde güncellendi. `SEL_` bulunmayan eski kaynaklar için mevcut QAGeneratorLib ön seçim yolu korunuyor; ancak bu üç kitapta tüm ilgili desteler `SEL` seçimiyle üretildi. Çalisma destesi üretimi için `scripts/study-question-bank.mjs` içine `SEL` seçim JSON'undan deste kuran yol eklendi ve `flashcardIndex` sirasinin korunmasi için regresyon testi yazildi.

DOCX/PDF yenileme runbook'u `docs/docx-pdf-refresh-procedure.md` içinde `SEL_` tabanli etkilesimli deste yenileme adimini, kullanilan komutlari ve dogrulama kontrolünü içerecek sekilde genisletildi. Üretilen çalisma desteleri `public/assets` altina da esitlendi; geçici `build/` raporlari commit kapsami disinda birakildi.

Dogrulama:

- `npm run study:import:bulk -- --source-root C:\ayetul-kubra --assets-root assets --report build\study-import-ayetul-kubra-sel-report.json`: 580/580 deste yazildi; bos veya atlanan deste olmadi.
- `npm run study:import:bulk -- --source-root C:\kucuk-sozler --assets-root assets --report build\study-import-kucuk-sozler-sel-report.json`: 335/335 deste yazildi; bos veya atlanan deste olmadi.
- `npm run study:import:bulk -- --source-root C:\tabiat-risalesi --assets-root assets --report build\study-import-tabiat-risalesi-sel-report.json`: 160/160 deste yazildi; bos veya atlanan deste olmadi.
- SEL sayimi: Âyetü'l-Kübra 580/580, Küçük Sözler 335/335 ve Tabiat Risalesi 160/160 çalisma destesi `selection.source = "SEL"` olarak üretildi.
- Temsilî Âyetü'l-Kübra `11-sinif/p01` kontrolünde `SEL` flashcard kimlikleri ile etkilesimli deste kimlikleri 24/24 ayni sirada eslesti.
- `npm test`: 6 test takimi ve 25 test basariyla geçti.
- `npm run manifest:generate`: manifest 4 kitap, 321 parça, 1605 çalisma destesi, 3210 DOCX, 3210 normal PDF ve 2680 mobil PDF ile üretildi.
- `npm run pdf:validate`: `3740/3740` beklenen PDF hazir bulundu; 3210 normal ve 530 mobil PDF dogrulandi.

## 2026-06-13

### ARAYUZ-METNI-VE-PARCA-GEZINMESI -- Uygulama adi, açiklamalar ve parça gezinmesi güncellendi

Uygulama adi locale bazli hale getirildi. Türkçe sayfalarda marka basligi `Risale Tedris Ag Uygulamasi`, Ingilizce sayfalarda `Risale Tadrees Web Application` olarak gösteriliyor; Ingilizce arayüzde `Ag Uygulamasi` karsiligi `Web Application` yapildi. Türkçe ve Ingilizce kitap listesi ile kitap detay açiklamalari Word/PDF indirmelerini ve etkilesimli bilgi karti çalismalarini ayri satirda gösterecek sekilde güncellendi.

Parça okuma sayfalarinda metin paragraflara ayrildi; sadece Arapça yazidan olusan paragraflar ortalaniyor, Türkçe/Arapça veya Ingilizce/Arapça karisik paragraflar mevcut sol hizali akisi koruyor. Ayni kitabin önceki ve sonraki parçasina dogrudan geçmek için parça metninin üstüne ve altina gezinme dügmeleri eklendi.

Dogrulama:

- `npm run check`: Astro tip denetimi 0 hata, 0 uyari ve 0 ipucu ile geçti.
- `http://127.0.0.1:4321/books/kucuk-sozler/parts/p28/`: HTTP 200 döndü; sayfada `p27` ve `p29` baglantilari bulundu.
- `http://127.0.0.1:4321/`, `http://127.0.0.1:4321/en/`, `http://127.0.0.1:4321/books/kucuk-sozler/` ve `http://127.0.0.1:4321/en/books/kucuk-sozler/`: güncellenen açiklama metinleri ayri satirlarla render edildi.

### AYETUL-KUBRA-KUCUK-SOZLER-YENILEME -- Soru bankalari ve PDF çiktilari yenilendi

Ayetül Kübra ve Küçük Sözler kitaplari için yeni bölümleme, etiket, soru-cevap ve bagimlilik çiktilari yerel varliklara islendi. Ayetül Kübra parça dosyalari ve `part-labels.json` yeni bölüm adlariyla esitlendi; Küçük Sözler mevcut parça yapisini korudu. Iki kitap için soru bankasi JSON dosyalari yeniden toplu içe aktarildi ve QAGeneratorLib tarafindan bagimlilik destekli 24 kart seçimiyle üretilen çalisma desteleri güncellendi.

Yeni DOCX kaynaklari `C:\ayetul-kubra` ve `C:\kucuk-sozler` altindan kullanilarak normal ve mobil PDF dosyalari yeniden üretildi. `scripts/generate-pdfs.mjs` dosyasina `--docx-root` destegi eklendi; mobil kaynaklarin `C:\<kitap>\<sinif>\mobile` altinda bulunmasi desteklendi ve ayni PDF çikti adinin birden fazla kaynak kökünden iki kez islenmesi engellendi. Üretilen PDF dosyalari `assets/` altina yazildi ve hedeflenen PDF klasörleri `public/assets/` altina esitlendi.

Belge çiktilarinin commit kapsaminda kalmamasi için `.gitignore` içinde üretilen DOCX, mobil DOCX, normal PDF ve mobil PDF klasörleri açik sekilde yok sayildi. Degisiklikler stage alanina alindi; DOCX/PDF ve `public/assets/` çiktilari yok sayilmaya devam ediyor.

Dogrulama:

- `npm run pdf:generate -- --book ayetul-kubra --docx-root C:\ --mode all --force`: 1160 normal ve 1160 mobil PDF isiyle tamamlandi.
- `npm run pdf:generate -- --book kucuk-sozler --docx-root C:\ --mode all --force`: 670 normal ve 670 mobil PDF isiyle tamamlandi.
- Hedef PDF sayimi: `assets` ve `public/assets` altinda Ayetül Kübra için 1160 normal + 1160 mobil, Küçük Sözler için 670 normal + 670 mobil PDF bulundu.
- `npm run manifest:generate`: manifest 4 kitap, 321 parça, 1605 çalisma destesi, 3210 DOCX, 3210 normal PDF ve 2520 mobil PDF ile üretildi.
- `npm run pdf:validate`: `3900/3900` beklenen PDF hazir bulundu; 3210 normal ve 690 mobil PDF dogrulandi.
- `npm test`: 6 test takimi ve 23 test basariyla geçti.
- `npm run refresh`: `assets:sync` adiminda 15 dakikadan uzun süre takildi; kalan Node süreçleri durduruldu. Bu nedenle manifest üretimi ve hedeflenen PDF esitlemesi ayri komutlarla tamamlandi.

## 2026-06-10

### CALISMA-DESTESI-ON-SECIMI -- Bagimlilik destekli 24 kart seçimi QAGeneratorLib tarafina tasindi

Çalisma destesi seçimi tarayici tarafindan içe aktarma hattina tasindi. `QAGeneratorLib` içine DOCX üretmeden bagimliliklari dikkate alan 24 bilgi karti verisi döndüren bir köprü metodu eklendi. `rissor-ag` toplu içe aktaricisi bu metodu kullanarak her kitap, sinif ve parça için yalnizca seçilmis 24 karti JSON'a yaziyor. Tarayici tarafinda bagimlilik çözümleme kaldirildi; çalisma ekrani gelen JSON sirasini koruyarak kartlari gösteriyor.

`hierarchy_preview` alani çok derin olan bir bagimlilik sidecar dosyasi için QAGeneratorLib JSON okuma derinligi artirildi ve regresyon testi eklendi. Böylece toplu içe aktarim sirasinda sidecar verisi geçersiz sayilmadan QAGeneratorLib tarafinda okunabiliyor.

Dogrulama:

- `dotnet test C:\Users\musta\source\repos\QAGeneratorLib\QAGeneratorLib.Tests\QAGeneratorLib.Tests.csproj --no-restore`: 70 test basariyla geçti.
- `dotnet build scripts\study-preselector\StudyPreselector.csproj`: basariyla geçti; yalnizca mevcut .NET 6 destek sonu uyarilari görüldü.
- `npm test`: 6 test takimi ve 23 test basariyla geçti.
- `npm run study:import:bulk`: 1605 planlanan destenin tamami yazildi; bos veya atlanan deste olmadi.
- Çalisma destesi sayimi: 1605 JSON dosyasinin tamami 24 kart içeriyor; tamami `QAGeneratorLib` seçimiyle üretildi, fallback yok.
- `npm run check`: Astro tip denetimi 0 hata, 0 uyari ve 0 ipucu ile geçti.
- `npm run build`: 3864 statik sayfa basariyla üretildi.

### BILGI-KARTI-CALISMA-MODU -- Parça bazli çalisma oturumu ve soru bankasi içe aktarimi eklendi

Bu committe mobil PDF sayfalarini çalisma kaynagi olarak kullanmak yerine yapilandirilmis soru bankasi JSON dosyalarini kullanan Bilgi Karti çalisma modu eklendi. `QAGeneratorLib` tarafindan kullanilan soru bankasi çiktilarindan statik deste olusturmak için tekil ve toplu içe aktarma betikleri yazildi. Toplu içe aktarma hatti tüm kitap, sinif ve parça eslesmeleri için `assets/<kitap>/question-bank/<sinif>/<parça>.json` dosyalarini üretti; toplam 1605 çalisma destesi manifestte görünür hale geldi. Geçici toplu içe aktarma raporu `.gitignore` kapsamina alindi.

Çalisma modu Astro uygulamasinda statik route olarak eklendi. Her parça sayfasinda, ilgili soru bankasi destesi varsa Flashcard indirme satirinin altinda `Study Flashcards` / `Bilgi Kartlarini Çalis` dügmesi gösteriliyor. Çalisma sayfasi her oturumda en fazla 24 kart seçiyor, önce soruyu gösteriyor, kartin kendisine tiklama/dokunma veya `Show answer` dügmesiyle cevabi açiyor ve oturum içi `Again`, `Hard`, `Good`, `Easy` siralamasiyla Anki benzeri kisa tekrar davranisi sagliyor. Uzun dönem kayit tutma bu ilk sürümde eklenmedi.

Uygulama metinleri de bu özellige göre güncellendi. Parça sayfasindaki bölüm basligi Ingilizcede `Downloads and Studies`, Türkçede `Indirmeler ve Çalismalar` oldu. Çalisma dügmesi Ingilizcede `Study Flashcards`, Türkçede `Bilgi Kartlarini Çalis` olarak degistirildi; Türkçe çalisma ekranindaki aksanli metinler düzeltildi. Çalisma özelliginin TDD plani `flashcard-study-tdd-plan.md` dosyasina kaydedildi ve tamamlanan dilimler isaretlendi.

Dogrulama:

- `npm run study:import:bulk`: 1605 planlanan destenin tamami yazildi; bos veya atlanan deste olmadi.
- `npm run manifest:generate`: çalisma desteleri manifestte 1605 adet olarak üretildi.
- `npm run assets:sync`: yeni soru bankasi JSON varliklari `public/assets/` altina esitlendi.
- `npm test`: 6 test takimi ve 24 test basariyla geçti.
- `npm run check`: Astro tip denetimi 0 hata, 0 uyari ve 0 ipucu ile geçti.
- `npm run build`: 3864 statik sayfa basariyla üretildi.

## 2026-06-09

### TEMA-VE-METIN-TIPOGRAFISI -- Tema önizlemesi sadelestirildi ve parça metni tipografisi ayristirildi

- Parça okuma sayfasinda kaynak metin Latin/Türkçe ve Arapça yazi araliklarina göre ayristirilarak ayri yazi tipi siniflariyla islendi.
- Türkçe ve Ingilizce metinler Souvenir öncelikli yazi tipi ailesiyle, Arapça pasajlar Uthman Taha öncelikli yazi tipi ailesiyle gösterilecek hale getirildi; uygun sistem fallback fontlari korundu.
- Tema sayfasindaki ayri `Secondary action` / `Button theme` denemesi kaldirildi; bagimsiz dügme temasi seçimi gerçek bir özellik olmadigi için sayfada yalnizca ana tema seçimi birakildi.
- Tema açiklamasi Türkçede `Bir tema seçin.`, Ingilizcede `Select a theme.` olarak sadelestirildi.
- Tema kartlarinin kendi tema degiskenlerinden gelen metin renklerini kullanmasi saglandi; böylece Ink ve açik temalar arasinda geçis yapildiginda diger tema kartlarinin metinleri görünmez olmadi.
- `.button-secondary` genel uygulama dügmeleri için tekrar muted surface davranisina döndürüldü.
- Degisiklikler Netlify üretim ortamina dagitildi.

Dogrulama:

- `npm run check` basariyla tamamlandi.
- `npm run build` basariyla tamamlandi; 654 statik sayfa üretildi ve 4815/4815 PDF dogrulamasi geçti.
- `netlify deploy --dir=dist --prod` basariyla tamamlandi.
- Üretim adresi: `https://super-duckanoo-207a41.netlify.app`
- Dagitim adresi: `https://6a28412ae6c7ad81826c6b0d--super-duckanoo-207a41.netlify.app`
- `/`, `/themes/`, `/books/ayetul-kubra/parts/p03/` ve örnek mobil PDF baglantisi HTTP 200 ile kontrol edildi.

## 2026-06-08

### GELISTIRME-HATTI-VE-ARAYUZ-DUZELTMELERI -- Gelistirme hatti hizlandirildi ve arayüz davranislari iyilestirildi

Bu committe yerel gelistirme hatti, küçük arayüz degisikliklerinde binlerce belge dosyasini yeniden kopyalamayacak sekilde düzenlendi. `predev` betigi kaldirildi; `npm run dev` Astro gelistirme sunucusunu dogrudan baslatacak hale getirildi. Varlik ve manifest yenileme islemi `npm run refresh` komutuna ayrildi. `scripts/sync-assets.mjs` tam silme ve yeniden kopyalama yerine degisen dosyalari kopyalayan, degismeyenleri atlayan ve artik kaynakta bulunmayan hedef dosyalari temizleyen artimli esitleme mantigina geçirildi. `scripts/generate-manifest.mjs`, katalog içerigi degismediginde `generatedAt` alanini koruyacak sekilde güncellendi; böylece yalnizca zaman damgasi yüzünden `src/data/library.generated.ts` kirlenmedi. `.netlify/` yerel yayin durumu klasörü commit kapsami disinda birakildi.

Arayüzde uygulama adi `Rissor Ag Uygulamasi` olarak degistirildi. Tema seçimi gelistirici amaçli kullanim için çalisir hale getirildi; seçilen tema tarayici depolamasinda saklandi, sayfaya uygulandi ve tema kartlarindaki durum bilgisi güncellendi. Kitap sayfasindaki arama ve sinif filtresi listeyi gerçekten filtreleyecek hale getirildi; bulunan sonuç sayisi ve sonuç yok mesaji eklendi. Indirme panellerindeki gereksiz Word/PDF sayi özetleri kaldirildi. Türkçe ve Ingilizce arayüz metinleri bu degisikliklere uygun sekilde güncellendi.

Gelistirme hatti için `development-pipeline-plan.md` dosyasi eklendi. Planda hizli gelistirme baslangici, build/deploy dogrulamasinin korunmasi, artimli varlik esitlemesi, istege bagli yerel Windows junction kullanimi ve ileride kitap bazli manifest bölme adimlari kaydedildi. Ilk üç asama uygulanmis olarak isaretlendi.

Dogrulama:

- `npm run assets:sync`: kararli durumda 0 dosya kopyalandi, 9959 dosya degismemis olarak atlandi.
- `npm run manifest:generate`: manifest 4 kitap, 321 parça, 3210 DOCX, 3210 normal PDF ve 1605 mobil PDF ile üretildi; içerik degismediginde `generatedAt` alani korunacak hale geldi.
- `npm run check`: Astro tip denetimi 0 hata, 0 uyari ve 0 ipucu ile geçti.
- `npm run build`: PDF dogrulamasi `4815/4815` beklenen PDF dosyasini hazir buldu ve 654 statik sayfa basariyla üretildi.
- `npm run dev -- --port 4329`: varlik esitlemesi çalismadan Astro gelistirme sunucusu yaklasik 21 saniyede hazir hale geldi.

## 2026-06-07

### PARCA-ETIKETLERI-VE-ARAYUZ-METNI -- Parça basliklari ve indirme metinleri iyilestirildi

Bu committe kitap ve parça basliklari slug tabanli dosya adlarindan türetilmek yerine yerel metadata ve etiket dosyalarindan okunacak sekilde düzenlendi. `assets/<kitap>/book.json` dosyalari eklendi; Ayetül Kübra, Küçük Sözler, Meyve Risalesi ve Tabiat Risalesi kitap adlari manifestte dogru Türkçe karakterlerle kaydedildi. `assets/<kitap>/part-labels.json` dosyalari eklendi ve Âyetü'l-Kübra, Küçük Sözler, Meyve Risalesi ile Tabiat Risalesi için daha düzgün Türkçe parça etiketleri kaydedildi. `scripts/generate-manifest.mjs` bu metadata ve etiketleri okuyup manifestteki kitap ve parça basliklarina uygulayacak sekilde güncellendi; veri bulunmadiginda eski slug tabanli baslik üretimi yedek davranis olarak korundu. `src/data/library.generated.ts` yeni basliklarla yeniden üretildi.

Arayüz metinleri de sadelestirildi. PDF baglantilarinin üretim durumunu ve statik indirme mantigini açiklayan gereksiz metinler kaldirildi. Görünen DOCX ifadeleri Word olarak degistirildi. Türkçe sayaçlarda sayidan sonra tekil adlar kullanildi. Parça satirlarinda Word çesidi sayisini belirten metin kaldirildi. Kitap özetlerinde ve parça sayfasindaki indirme türü etiketlerinde BK/SK kisaltmalari yerine Türkçede Bilgi Karti/Soru Kagidi, Ingilizcede Flashcard ve Question Sheet ifadeleri kullanildi.

Dogrulama:

- `node scripts\generate-manifest.mjs`: manifest 4 kitap, 321 parça, 3210 DOCX, 3210 normal PDF ve 1605 mobil PDF ile yeniden üretildi.
- `npm run check`: Astro tip denetimi 0 hata, 0 uyari ve 0 ipucu ile geçti.

## 2026-06-04

### COK-DILLI-ARAYUZ-VE-MOBIL-PDF -- Türkçe varsayilan dil yapildi ve mobil PDF kaynagi yenilendi

Bu committe uygulamanin arayüz metinleri Türkçe varsayilan olacak sekilde yeniden düzenlendi. Ingilizce seçenegi `/en/...` yollari altinda korunarak ayni kitap, tema ve parça sayfalari için paylasilabilir statik sayfalar üretildi. `src/i18n/` altinda tipli sözlükler, yerellestirilmis sinif etiketleri ve yol yardimcilari eklendi. Sayfa gövdeleri `src/features/` altindaki locale-aware bilesenlere tasindi; Türkçe ve Ingilizce route dosyalari bu ortak bilesenleri kullanacak sekilde inceltildi.

Gezinme yapisi `src/config/navigation.ts` üzerinden merkezi hale getirildi. Tema adi ve açiklamalari gibi görünen metinler tema yapilandirmasindan ayrilip i18n sözlüklerine tasindi. `BaseLayout` dil bilgisini, dil seçicisini, yerellestirilmis üst menüyü ve alt bilgi metnini destekleyecek sekilde güncellendi.

Mobil PDF üretim hatti da yenilendi. `scripts/generate-pdfs.mjs` artik mobil PDF için normal DOCX dosyalarini UNO ile yeniden sayfa boyutlandirmak yerine `C:\<kitap>\<sinif>\mobile\docx` altindaki mobil amaçli DOCX dosyalarini dogrudan LibreOffice ile PDF'e çevirdi. `scripts/generate-manifest.mjs` mobil indirme baglantilarini bu yeni `BK6_...pdf` dosyalarina yönlendirecek sekilde güncellendi; eski `BK_...` ve `SK_...` mobil PDF dosyalari indirme baglantisi olarak kullanilmadi. `scripts/validate-pdfs.mjs` normal PDF'leri normal DOCX kaynaklarindan, mobil PDF'leri ise mobil DOCX kaynaklarindan bekleyecek sekilde degistirildi.

Yerelde 1605 adet `BK6_...pdf` mobil PDF dosyasi üretildi ve `public/assets/` esitlendi. Mobil kaynaklarda `SK6_...docx` dosyalari bulunmadigi için SK satirlarinda mobil PDF dügmeleri pasif kaldi; bu durum eski SK mobil PDF dosyalarina baglanti verilmesini engelledi.

Dogrulama:

- `node scripts\generate-pdfs.mjs --mode mobile --book meyve-risalesi --grade 11-sinif --limit 1 --force`: örnek mobil DOCX dogrudan `BK6_...pdf` dosyasina basariyla çevrildi.
- `node scripts\generate-pdfs.mjs --mode mobile`: 1605 mobil PDF dosyasi yerelde üretildi.
- `node scripts\validate-pdfs.mjs --strict`: `4815/4815` beklenen PDF dosyasi hazir bulundu; 3210 normal ve 1605 mobil PDF dogrulandi.
- `node scripts\generate-manifest.mjs`: manifest 4 kitap, 321 parça, 3210 DOCX, 3210 normal PDF ve 1605 mobil PDF ile yeniden üretildi.
- `node scripts\sync-assets.mjs`: üretilen varliklar `public/assets/` altina esitlendi.
- `npm run check`: Astro tip denetimi 0 hata ve 0 uyari ile geçti.
- `npm run build`: PDF dogrulamasi ve manifest üretimiyle birlikte 654 statik sayfa basariyla üretildi.
- Örnek `meyve-risalesi` parça sayfasinda mobil PDF baglantisinin `BK6_...pdf` dosyasina gittigi, eski `SK_...` mobil baglantisinin kullanilmadigi dogrulandi.

### ILK-KURULUM -- Astro tabanli kitap ve belge indirme uygulamasi kuruldu

Bu committe Astro tabanli statik web uygulamasi kuruldu. Kitap listesi, kitap detay sayfalari, parça okuma sayfalari, sinif düzeyi indirme panelleri ve tema önizleme sayfasi eklendi. Uygulama `assets/` altindaki hafif metin parçalarini kaynak veri olarak kullandi; DOCX, normal PDF ve mobil PDF baglantilari üretilen manifest üzerinden gösterildi.

Dosya sistemi taramasiyla `src/data/library.generated.ts` üretildi. `scripts/generate-manifest.mjs`, `scripts/sync-assets.mjs`, `scripts/validate-pdfs.mjs` ve `scripts/generate-pdfs.mjs` ile varlik esleme, manifest üretimi, PDF dogrulama ve LibreOffice tabanli PDF üretimi hazirlandi. Mobil PDF üretimi için LibreOffice UNO kullanan `scripts/libreoffice-mobile-export.py` eklendi.

`.gitignore` proje kapsamina uygun hale getirildi. Bagimlilik klasörleri, Astro/Vite çiktilari, `public/assets/`, günlük dosyalari, geçici betik çiktilari, yerel ortam dosyalari, editör/isletim sistemi artiklari, Office dosyalari ve büyük belge çiktilari commit kapsami disinda birakildi. Bu nedenle DOCX ve PDF dosyalari yerelde üretilip dogrulanmis olsa da stage alanina alinmadi; yalnizca kaynak kod, yapilandirma, belge, görev notu ve parça metinleri stage edildi.

Dogrulama:

- `npm run check`: Astro tip denetimi 0 hata ve 0 uyari ile geçti.
- `npm run pdf:validate:strict`: `6420/6420` beklenen PDF dosyasi yerelde hazir bulundu.
- `npm run build`: 327 statik sayfa basariyla üretildi.
- `Invoke-WebRequest http://127.0.0.1:4321/`: gelistirme sunucusu ana sayfasi `200 OK` döndürdü.
- `node -e "fetch(...)"`: örnek parça sayfasinda Türkçe UTF-8 içerik, normal PDF baglantisi ve mobil PDF baglantisi dogrulandi; mojibake görülmedi.
- Örnek normal PDF ve mobil PDF dogrudan indirme adresleri `200` döndürdü.

## Biçim Açiklamasi ve Uyarilar

- Yeni kayitlar her zaman bu dosyanin en üstündeki ilk tarihli kayit olarak eklenir.
- Commit mesaji biçimi `KISA-ETIKET -- Düzenli commit mesaji` seklindedir.
- Commit mesaji Türkçe yazilir; Ingilizce ve Türkçe kelimeler gereksiz sekilde karistirilmaz.
- Teknik terimler gerektiginde özgün adiyla kullanilir, ancak açiklama dili düzgün ve anlasilir Türkçe olmalidir.
- Dogrulama kismina çalistirilan komutlar ve sonuçlari yazilir; çalistirilamayan kontroller ayrica belirtilir.
- Geçici çikti klasörleri, Office dosyalari, islem geçmisi, API anahtarlari ve büyük belge çiktilari commit kapsamina alinmaz.
