# Mic Stand Audio Display
[TOC]
## Sissejuhatus
### Idee sünd
Idee sai alguse minu kursusekaaslase Eino mikrofonist. Eino oli oma Blue Yeti mikrofonile ise varre projekteerinud ja ehitanud, kuid varre otsas olevasse mikrofoni rääkides ei tea kunagi täpselt, mida arvuti kuuleb: kas tase on liiga madal, kas heli lõikub või on mikrofon hoopis vaigistatud. 14. novembril 2026 panin idee oma sõnadega kirja: ekraan, mis on kinnitatud tema mikrofonistatiivi külge, ühendatud tema arvutiga ja näitab mikrofoni hetkeseisu, „võib-olla isegi nagu mingi osutiga näidik“.

Mina tegin ekraaniploki, püsivara, Windowsi rakenduse ja brauseris töötava abilehe. Eino projekteeris varre ja hiljem ka klambri, mis ekraani varre küljes hoiab. Ehitasin ja katsetasin kõike kõigepealt oma arvutiga, et ekraani saaks lõpuks Eino varrele panna.

### Projekti ülesehitus
9. detsembril leppisime õppejõududega kokku, et projekti hinnatakse kahe alamprojektina. Selles aruandes on need tooteosa ja tarkvaraosa:

- **Microphone Display Product (3 EAP):** füüsiline toode ehk ekraanihoidikud D01, D02 ja D03, liides MI-1, klambrid A10–A12, Eino A20–A22 ja nupp P15 ning CAD-projekteerimine, printimine, kinnitusvahendid, kokkupanek ja varrele sobitamine.
- **Microphone Display Software (2 EAP):** püsivara (pildi joonistamine, üks vaade, pildi pööramine, olekud „Quiet“ ja „Muted“), Windowsi rakendus (mõõtmine, valjus, protokoll), abileht ja avaldamine avatud lähtekoodiga.

Kummalgi osal on oma ajalugu, probleemid, lahendused ja õppetunnid ning kokkuvõte vastab mõlema eest.

Kogu projekt on avalikult üleval GitHubis: [https://github.com/KalevSensei/mic-display](https://github.com/KalevSensei/mic-display). „Avatud lähtekood“ tähendab, et igaüks võib selle lehe avada ja kõike lugeda: programmikoodi, 3D-mudeleid ja dokumente. Lehe ajaloost on näha, kuidas tarkvara samm-sammult valmis sai, ja iga muudatuse juures on kuupäev ja põhjus. Failis docs/ENGINEERING.md on kirjas probleemid, millega kokku puutusime, ja nende lahendused. Igaüks võib tööd edasi kasutada MIT-litsentsi (tarkvara) ja CC BY 4.0 litsentsi (mudelid ja dokumendid) alusel, kui ta meid autoritena nimetab.

### Projekti eesmärk
Eesmärk oli õppida, kuidas väike manussüsteemi ekraan saab näidata arvuti andmeid reaalajas ja kuidas projekteerida prinditud osi, mis sobivad päris toote ja päris statiiviga. Minu õpieesmärgid olid:

- **CAD ja sobivus:** prinditavate osade projekteerimine koodina CadQuerys, nende kontrollimine tootja 3D-mudeli järgi ja ühe liidese määratlemine, mida saavad kasutada kõik statiiviadapterid.
- **Manustarkvara:** ümmarguse puuteekraaniga ESP32-S3 plaadi programmeerimine ja andmete saatmine arvutist sellele USB kaudu.
- **Heli mõõtmine:** arusaamine, mida tähendavad tase dBFS-ides ja valjus LUFS-ides, ning nende õige mõõtmine.

Kasutasin tehisintellektil põhinevat programmeerimisabilist, et minu juhiste järgi CAD-skripte, püsivara ja Windowsi rakendust kirjutada ja kontrollida. Iga otsus, katse ja printimine on kuupäevaga samas GitHubi projektis kirjas. Projekti tehniline dokument nummerdab probleemid §1 kuni §11 (Soininen & Laakso, 2026) ja see aruanne viitab samadele numbritele, nii et aruanne ja kood räägivad sama lugu.

(Kas väike ekraan mikrofonivarrel suudab näidata, mida arvuti kuuleb, nii kiiresti ja selgelt, et selle saab ühe pilguga ära lugeda?)

## Teoreetiline raamistik
Kaks esimest põhimõtet kuuluvad tooteosa juurde, kaks viimast tarkvaraosa juurde.

### Konsoolne klõpsliide
Klõpsliide on painduv konksuga sõrm, mis kahe osa kokkusurumisel paindub ja serva taga tagasi vetrub. Kui sõrme ristlõige on ristkülikukujuline ja kogu pikkuses ühesugune, on lubatud läbipaine y = 0,67·ε·l²/h, kus ε on suhteline pikenemine sõrme juurel, l sõrme pikkus ja h selle paksus (Bayer MaterialScience, n.d.).

- **D03 sõrmed:** teine ekraanihoidik (D03) hoiab ekraani viie PETG-sõrmega. Iga sõrm on 10,8 mm pikk ja 1,6 mm paks ning peab painduma 0,65 mm (0,60 mm haaret ja 0,05 mm lõtku):

$$ε=(1,5×1,6×0,65)/(10,8^2 )=0,0134=1,34 "%"$$

1,34% on selgelt alla 2,5% piiri, mille ma CAD-kontrollides PETG jaoks seadsin (PETG hakkab voolama umbes 4–5% juures), nii et sõrmed peavad vastu paljudele kinnitamistele ja eemaldamistele.

### Kruvi pingutusmomendist tekkiv survejõud
Kruvi telgjõud tuleneb valemist T = K·F·d, kus T on pingutusmoment, d kruvi läbimõõt ja K ≈ 0,2 kuiva terase puhul (The Engineering ToolBox, 2018). Eino varre esimesel klambril on kaks M4 seadekruvi, mis on pingutatud kergelt, umbes 0,1 N·m momendiga:

$$F=(2×0,1)/(0,2×0,004)=250 "N"$$

Kui hõõrdetegur on 0,25 ja kontaktpindu on kaks, vajab 20 N suurune tõuge piki latti ainult 40 N survejõudu, seega on varu 6,2-kordne.

### Signaali tase täisskaala suhtes (dBFS)
Digitaalne helisignaal on arvude jada vahemikus −1 kuni +1. Tasemed antakse detsibellides suurima võimaliku väärtuse suhtes, nii et 0 dBFS on suurim digitaalne tase ja iga päris signaali dBFS-väärtus on negatiivne (Wikipedia contributors, n.d.).

- **Logaritmiline skaala:** kui sämpli amplituud on A, on selle tase 20·log10(A), nii et pool täisskaalast on umbes −6 dBFS. Seepärast ulatub ekraani tasemerõngas −60-st 0-ni: iga 20 dB tähendab amplituudi kümnekordset muutust.
- **Lõikumine:** täisskaalani ulatuva signaali tipud lõigatakse lamedaks ja seda ei saa hiljem parandada. Minu Windowsi rakendus loeb lõikumiseks väärtuse, mis on vähemalt 98% täisskaalast ehk veidi alla 0 dBFS:

$$L_"lõik"=20×log_10 (0,98)=−0,18 "dBFS"$$

### Valjus LUFS-ides (ITU-R BS.1770)
Tase ütleb, kui lähedal on signaal maksimumile, mitte seda, kui valjult see kõlab. ITU-R BS.1770 mõõdab valjust nii, et signaal läbib K-sageduskaalumise, sellest võetakse ruutude keskmine ja tulemust lävendatakse 400 ms plokkidena, mis kattuvad 75%. Absoluutne lävi on −70 LKFS ja suhteline lävi 10 dB mõõdetud tasemest allpool (International Telecommunication Union, 2023). LKFS ja LUFS on sama ühik.

- **Konstant −0,691:** see tühistab K-kaalumise võimenduse sagedusel 1 kHz, nii et täisskaalas 1 kHz siinus annab näidu −3,01 LKFS (International Telecommunication Union, 2023).
- **Kontrollarvutus:** siinuse, mille tippamplituud on 0,1 (−20 dBFS), ruutude keskmine on 0,1²/2, seega:

$$L_K=10×log_10 ((0,1^2)/2)=−23,0 "LUFS"$$

Minu Windowsi rakendus näitas 1 kHz tooni puhul tasemel −20 dBFS täpselt −23,0 LUFS-i nii 48 kHz kui ka 44,1 kHz juures, seega on kaalumine ja lävendamine õigesti tehtud.

## Toode: osade projekteerimine ja valmistamine
### Ekraaniploki 1. versioon (korpus D01 ja tagakaas D02)
Ekraan on Waveshare ESP32-S3-Touch-AMOLED-1.75: ümmargune 1,75-tolline AMOLED-ekraan, 466 × 466 pikslit, CO5300 kontroller, puutekontroller ja protsessor ühel plaadil (Waveshare, n.d.). Üks USB-C kaabel annab toite ja edastab andmed.

Esimesel korpusel oli kaks prinditud osa. Korpus D01 hoiab klaasi 1,2 mm serva taga ning tagakaas D02 sulgeb selle M2×6 kruvidega ja kannab kinnitusliidese emaspoolt. Koos on nende mõõdud Ø53,4 × 20,0 mm. Mõlemat kontrollisin CadQuerys Waveshare plaadi 3D-mudeli järgi: osad ei lõikunud kuskil, klaasi ümber jäi 0,22 mm ja viigupistiku taha 0,57 mm vaba ruumi (Joonis 1).

### Kinnitusliides MI-1 ja lauajalg A00
Üks ekraaniplokk peaks sobima igale statiivile, nii et statiivi vahetudes muutub ainult väike adapter. Need kohtuvad ühes kindlas liideses, MI-1: kalasabasoon, mis on põhjas 20,00 mm ja suudmes 16,54 mm lai, 3,00 mm sügav ja 60° külgedega. Isaspoole siin jääb külgedest 0,20 mm kaugusele ning painduv keel klõpsab 1,2 mm muhu 0,4 mm soonde 0,15 mm eelpingega, nii et ekraan ei logise. Ekraan libiseb peale ja maha ilma tööriistadeta. Lauajalal A00 on sama siin ja see hoiab ekraani mu laual 15° tahapoole kallutatuna, nii sain liidest proovida enne, kui varreklamber valmis oli.

![Pildil on esimene ekraaniplokk CAD-renderdustena: korpus D01 (vasakul), tagakaas D02 emaspoolse MI-1 kalasabaga (keskel) ja ekraan lauajalal A00 (paremal).](img/fig01_a_d01_shell.png|img/fig01_b_d02_back.png|img/fig01_c_desk_foot_assembly.png)

### Statiiviadapteri 1. versioon Eino varrele (A10, A11, A12)
Eino saatis mulle oma varre 17. novembril SolidWorksi Pack and Go paketina. Adapter istub varre ülemisel latil, 30 × 15 × 1,5 mm alumiiniumtorul, 72 mm kaugusel pea pöördpoldist:

- **Klambrisadul A10:** U-kujuline osa, mis ripub lati all ja mille seinad jäävad lati ülaservast 0,5 mm allapoole, et Yeti saaks endiselt alla pöörduda.
- **Surveplaat A11:** kaks M4×10 seadekruvi suruvad seda ainult toru seinte kõrval olevatel 2,5 mm ribadel, et toru küljed ei painduks.
- **Kaldeplokk A12:** MI-1 isaspoole siin ja hõõrdehing M5×25 kruvil, mis hoiab 1,31 N·m, samas kui 5 N vajutus klaasi servale tekitab 0,27 N·m.

Ekraan ulatub varrest 110 mm välja kasutajast paremale, sinna poolele, mille Eino 19. novembril valis. CAD-is läbi proovitud 117 pea asendis ja 137 varre asendis ei puutu see millegi vastu ja jääb silmast 389–401 mm kaugusele. Kõik 31 sobivuskontrolli läksid läbi.

### Statiiviadapteri 2. versioon: Eino klamber (A20, A21, A22, P15)
3. detsembril otsustas Eino ekraani varrel teise kohta viia ja klambri ise SolidWorksis ümber projekteerida: klambri kere (A20), surveplaat (A21), kaldeplokk (A22) sama MI-1 siiniga ja tähtnupp (P15), kõik M6 kinnitusvahenditele. Tema CAD-failid polnud mulle kättesaadavad, seega mõõtsin kõik augud tema prindifaili tööradadelt (Joonis 2):

- **Klambri kruvi:** M6×20 istub nupu Ø10,39 mm süvendis, kus seda pöörab 4,85 mm kuuskant. Kruvi läbib 12,4 mm seina ja 1,7 mm vahe plaadini ning pingutatult jääb nupu ja seina vahele 5,1 mm.
- **Kaldehing:** seib, liigendi kõrv ja lukustusmutter teevad kokku 1,6 + 14,7 + 6,0 = 22,3 mm. Kui mutrist jääb välja kaks keeret, on vaja M6×25 kruvi.
- **Klambri mutter:** teine lukustusmutter sobib A20 10,4 mm kuuskantpesasse.

Kruvid, seib ja kaks lukustusmutrit saime 9. detsembril JHC varust, nii et midagi ei ostetud. Sammud on näha piltidega kokkupanekujuhendis: [https://kalevsensei.github.io/mic-display/docs/assembly/](https://kalevsensei.github.io/mic-display/docs/assembly/).

![Pildil on Eino prinditud klambri kere A20 (vasakul), nupp P15 süvendiga M6×20 kruvi pea jaoks (keskel) ja D03 koos Eino kaldeplokiga A22 MI-1 liidesel (paremal).](img/fig02_a_a20_a22_printed.jpg|img/fig02_b_p15_knob.jpg|img/fig02_c_d03_on_a22.jpg)

## Toode: projekteerimisotsused
### Plaat: lihtne komplekt või Waveshare AMOLED
14. novembril arvutasin välja lihtsa komplekti hinna: Seeed XIAO ESP32C3 koos eraldi 240 × 240 LCD-ekraaniga maksnuks 308 SEK (umbes 27 €), kuid vajanuks juhtmeid ja jootmist. Valisin Waveshare plaadi: ekraan, puude ja protsessor ühes tükis ning 3D-mudel, mille järgi projekteerida. See maksis The Pi Hutist 68,28 £, lisaks 5,00 € imporditasu.

### Liides ja klamber: libisemine ja hõõrdumine või kruvid ja puurimine
Kruvidega liide nõuab tööriista iga kord, kui ekraan statiivi vahetab. Klõpsuga kalasaba ei nõua ühtegi, kuid selle hind on range tolerants, mida hoitakse ühes jagatud määratluses. Eino vart ei tohtinud puurida, nii et mõlemad klambrid püsivad hõõrdumisega: U, mis ei saa pöörduda, ja plaat, mida surub kruvi. Minu esimeses plaanis oli ka valgusandur Yeti küljes. Jätsin selle juba esimesel päeval välja, nii et mikrofoni külge ei tule mingit elektroonikat.

## Toode: esimene print
### Printimisseaded
Esimesed osad printisin 19. novembril JHC 3D-printeriga nr 2, Prusa MK4S, millel oli 0,4 mm suure vooluhulgaga düüs: D01, D02, A10, A11 ja A12 ühel alusel, viilutatud PrusaSlicer 2.9.7-ga projekti salvestatud profiili järgi. Aega kulus 1 h 54 min 37 s ja filamenti 54,86 g ehk umbes 1,40 € eest.

- **PETG, 0,20 mm kihid, 2 perimeetrit, 15% täidet:** klambri pinged on U seinas 6,3 MPa ja plaadis 7,1 MPa, kaugelt alla umbes 50 MPa, mille juures PETG voolama hakkab.

### Tolerantsid ja sobivus
Iga sobituv koht sai ühe üldtolerantsi asemel oma varu:

- **Klaasi ava:** 49,40 mm, kui klaas on 48,96 mm, ehk 0,22 mm kummalgi pool, sest PETG-st prinditud avad jäävad veidi väiksemaks.
- **Klambri U:** 22,7 mm (+0,3/−0,1), et ära mahuksid 15,0 mm latt, 6,0 mm plaat, 1,0 mm kruvi käiku ja kaks 0,1 mm vahet.
- **Mutripesad:** võtmelaius 7,2 mm (+0,3/−0,05) M4 mutrile, mille võtmelaius on 7,0 mm, nii et mutter läheb sisse, kuid ei pöörle.

Need piirid on klambri joonistel (Joonis 3).

![Pildil on klambrisadula A10 joonis funktsionaalsete piirmõõtudega (vasakul) ja kaldeplokk A12 MI-1 isaspoole siini ja klõpskeelega (paremal).](img/fig03_a_a10_drawing.png|img/fig03_b_a12_tilt_block.png)

## Toode: prototüübi hindamine
### Kokkupanek
19. novembril hakkasin plaati prinditud korpusesse sobitama. Plaat oli tulnud Waveshare „-B“ versioonina ehk Waveshare enda korpuses ja ümmargune klaas oli kinnitatud selle korpuse esirõnga külge. Plaati ei saanud välja võtta ilma klaasi ja selle lintkaablit ohtu seadmata.

### Katsetulemused ja hoidik D03
Esimese prindi tulemus oli kahetine. Klamber (A10, A11, A12) sobis esimese korraga. Ekraanihoidikut (D01, D02) kasutada ei saanud, sest koos korpusega oli ekraan D01 jaoks liiga lai. Algpõhjus: olin D01 ja D02 kontrollinud Waveshare palja plaadi mudeli järgi, mitte selle osa järgi, mis mul päriselt oli, ja CAD-kontroll tõestab sobivust ainult selle mudeliga, mis talle ette antakse (§6). Samal päeval jätsin korpuse terveks ja projekteerisin selle ümber uue hoidiku, D03:

- **Klõpsuga kinnituv tops:** see sõltub ainult Waveshare korpuse joonisel olevatest välismõõtudest (Ø51,00 mm, esiserva faas, nupud, USB-C pesa) ega vaja kruvisid.
- **Viis 45° huulega sõrme** haaravad korpuse faasist 0,60 mm ulatuses 1,34% pikenemisega, kuus muljutavat ribi võtavad lõtku ära ning sälgud ja 13 × 7,5 mm aken jätavad nupud ja USB-C pistiku vabaks.
- **Seesama MI-1:** kalasaba lõikab sama kood mis D02-l, mille ruumala jäi koodi jagamisel samaks, 9438,65 mm³, nii et D03 libiseb igale siinile nagu D02.

D03 mõõdud on Ø54,6 × 18,3 mm ja see läbis kõik 16 sobivuskontrolli (Joonis 4).

![Pildil on hoidik D03, mis asendas D01 ja D02: tops viie klõpssõrme ja muljutavate ribidega (vasakul) ning selle tagakülg sama MI-1 emaspoolse kalasabaga (paremal).](img/fig04_a_d03_inside.png|img/fig04_b_d03_back.png)

## Toode: 2. versioon ja kokkupanek
### Üks liides, kaks projekteerijat
Kui Eino klambri üle võttis, panin liidese jagatud komplekti, mis luuakse samast koodist, mis lõikab D03: näidissiin, D03 liidese koordinaatides ja kontrollprogramm, mis laseb õige osa läbi ja lükkab tagasi 0,3 mm võrra nihutatud osa (§7). Tema A22 siin on prindifailist mõõdetuna 19,25, 16,07 ja 2,75 mm, minu oma 19,25, 16,08 ja 2,75 mm, nii et D03 ei vajanud ühtegi muudatust.

### Printer vahetus
Alates 3. detsembrist on printer nr 2 Prusa MK3S tavalise 0,4 mm düüsiga, nii et minu MK4S-i fail masinale enam ei sobinud. Tegin teise viilutusprofiili ja viilutasin D03 uuesti (§8). Eino alus prinditi 4. detsembril (4 h 19 min, 46 g) ja D03 8. detsembril (1 h 03 min, 11,07 g).

### Esimene täielik kokkupanek
9. detsembril panin kogu seadme esimest korda kokku: plaat klõpsas D03 sisse, D03 libises Eino A22 peale, hing sai M6×25 kruvi koos seibi ja lukustusmutriga ning nupp P15 M6×20 kruvi. Vineerist katseposti külge kinnitatuna seisis see püsti, kaabel väljus alt ja ekraan töötas Windowsi rakenduse andmetega otseajas (Joonis 5).

![Pildil on kokkupandud seade vineerist katsepostil püsivaraga 0.4.1, näit Live, −56 dB ja −59 LUFS (vasakul), ning M6 hing osal A22 koos nupuga P15 osal A20 (paremal).](img/fig05_a_assembled_live.jpg|img/fig05_b_hinge_and_knob.jpg)

SolidWorksi koost näitab toodet Eino varrel (Joonis 6). Füüsiliselt on veel teha: ekraani paigaldamine Eino päris varrele ja kasutamine tema salvestustel.

![Pildil on Eino varre SolidWorksi koostumudel meie ekraaniga tema A20–A22 klambril (vasakul) ja lähivaade 0.4.2 vaatega (paremal). Klambri asukoht on esialgne, kuni Eino selle välja valib.](img/fig06_a_model_whole_arm.png|img/fig06_b_model_closeup.png)

### Tooteosa peamised järeldused
- **Kontrolli selle osa järgi, mis sul päriselt on:** D01 ja D02 läbisid kõik CAD-kontrollid ega sobinud ikkagi, sest mudel oli paljast plaadist (§6).
- **Üks jagatud ja kontrollitav liides:** tänu MI-1-le said kaks inimest kahes CAD-programmis projekteerida pooled, mis sobivad 0,01 mm täpsusega (§7).
- **Tee masin kindlaks:** igal printeril oma viilutusprofiil, mida hoitakse osa kõrval, elas printeri vahetuse üle (§8).

## Tarkvara: esimene prototüüp
### Abileht ja püsivara 0.2.0
Enne plaadi saabumist tegin näidiku veebilehena, millest sai abileht. See töötab Chrome’is või Edge’is, mõõdab mikrofoni ja joonistab näidiku täpselt nii, nagu ekraan seda teeks (Joonis 7).

Püsivara esimene kompileerimine ebaõnnestus 15. novembril graafikateegi tõttu: Library Manageri „GFX Library for Arduino“ 1.6.4 ei kompileeru ESP32 tuumaga 3.3.10, Waveshare koopia samast versioonist aga küll. Lukustasin selle koopia Giti muudatuse tunnuse järgi koos tuuma ja tööriistadega ning kirjutasin kummagi operatsioonisüsteemi jaoks ühe paigaldusskripti. 18. novembril ehitas see kogu tööriistaahela nullist üles (§1). Samal nädalal avastasin, et punane lõikumisrõngas raadiusega 219–231 px jääks D01 serva alla, mis katab kõik väljaspool 212 px, nii et tõin selle 207,5–211,5 px peale ja tegin eelvaatetööriista, mis serva varjutab (§3).

18. novembril laadisin plaadile püsivara 0.2.0. Plaat võttis 15 s jooksul mu sülearvuti mikrofonist vastu 297 tasemerida ilma ühegi taaskäivituseta ja osuti liikus mu häälega kaasa. Minu hinnang oli, et näidik „töötab juba päris hästi“. Nõrk koht: pilt uuenes kõige rohkem 25 korda sekundis, nii et osuti liikus hüpetega.

![Pildil on abileht töötava näidissignaaliga (vasakul) ja sama näidik nii, nagu püsivara 0.2.0 selle ümmargusele ekraanile joonistab (paremal).](img/fig07_a_companion_page.png|img/fig07_b_dial_face.png)

## Tarkvara: kaadrisageduse arvutus
### Miks selline kaadrisagedus
Arvuti saadab uue taseme 20 korda sekundis ja püsivaraga 0.2.0 hüppas osuti iga väärtuse peale. Minu siht oli kuni 60 pilti sekundis, et tase saaks väärtuste vahel sujuvalt liikuda.

### Arvutus
Ekraanil on 466 × 466 pikslit, igaüks 2 baiti, ja andmed liiguvad neljarealise SPI kaudu 40 MHz juures. Nelja andmeliini puhul on kirjutuskiirus baitides sekundis taktsagedus jagatud 2-ga (Espressif Systems, n.d.), seega 2 × 10⁷ baiti sekundis. Üks täispilt võtab vähemalt:

$$t_"kaader"=(466×466×2)/(2×10^7 )=0,0217 "s"=21,7 "ms"$$

See on pikem kui üks 60 kaadrit/s kaader (16,7 ms), nii et 60 kaadrit sekundis on võimatu, kui iga pilt saadetakse tervikuna. Püsivara 0.2.0 joonistas pildi välisesse PSRAM-mällu ja saatis siis kõik 434 KB, üks töö teise järel: kõige rohkem 25 pilti sekundis (§2).

Püsivara 0.3.0 joonistab 8 ribana, igaühes 60 rida, kahte 55,9 KB puhvrisse kiires sisemälus, arvutab igale reale räsi ja saadab ainult muutunud read. Samal ajal kui tuum 0 saadab eelmist riba, joonistab tuum 1 järgmist. Kaadriaeg on siis kahest tööst aeglasema aeg, mitte nende summa. Plaadil võttis joonistamine 16,6–16,9 ms ja saatmine 0,8–1,2 ms, seega seab piiri joonistamine:

$$f_"max"=(1000 "ms")/(16,9 "ms")≈59 "kaadrit/s"$$

Plaat annab oma kiirusest teada iga 5 s järel ja mõõtis 51–59 kaadrit sekundis, mis on arvutatud lae juures ja üle kahe korra rohkem kui püsivara 0.2.0 kõige rohkem 25 kaadrit.

## Tarkvara: 2. versioon ja hindamine
### Mis püsivaras muutus
Kui olin 0.2.0 päris ekraanil näinud, soovisin puhtamat, Apple’i-laadset välimust ja kiiremini reageerivat ekraani. 19. novembril plaadile laaditud püsivara 0.3.0 tõi **kaheksa sihverplaati** ja eespool kirjeldatud joonistusviisi (Joonis 8).

| Omadus | Püsivara 0.2.0 | Püsivara 0.3.0 | Miks 0.3.0 on parem |
|---|---|---|---|
| Kaadrisagedus | Kõige rohkem 25 sekundis | 51–59 sekundis, mõõdetud | Tase liigub sujuvalt |
| Joonistusmälu | Terve pilt välises PSRAM-is | 8 riba kahes 55,9 KB sisemises puhvris | Sisemälu on kiirem |
| Andmeid kaadri kohta | Kõik 434 KB | Ainult muutunud read | Enamik kaadreid saadab palju vähem |
| Joonistamine ja saatmine | Üks teise järel | Korraga kahel tuumal | Kaadriaeg on kahest aeglasem |
| Liikumine | Hüppas 20 korda sekundis | Sujub igas kaadris (30 ms üles, 80 ms alla) | Loetav nagu päris mõõdik |

![Pildil on kolm püsivara 0.3.0 kaheksast sihverplaadist: rõngad (vasakul), suur number (keskel) ja moodulvaade diskreetimissageduse, lõikumiste ja valjusega (paremal).](img/fig08_a_rings.png|img/fig08_b_big_number.png|img/fig08_c_modular.png)

### Windowsi rakendus
Versioonis 0.3.0 seisis ekraanil iga arvutiseade juures „Needs the PC app“ (vajab arvutirakendust): brauser ei tohi Windowsi heliseadeid muuta ja see on turvapiirang, mitte viga (§4). Seepärast kirjutasin Pythonis väikese Windowsi tegumiriba rakenduse, mis on brauseri asemel andmeallikas. See leiab plaadi USB-tunnuse järgi, mõõdab vaikemikrofoni sämpel sämpli haaval (tase 20 korda sekundis, BS.1770 valjus 4 korda sekundis) ning lülitab vaigistust, seadmeid ja helitugevusi Windows Core Audio kaudu.

Jadaporti saab korraga kasutada ainult üks programm ja pärast unerežiimi võib port paista avatud, kuigi midagi kohale ei jõua. Rakendus teatab „busy: close the companion page“ (hõivatud: sulge abileht) ja proovib iga 2 s järel uuesti. Plaat annab endast märku iga 5 s järel ja kui sellelt pole 12 s ühtegi rida tulnud, loeb rakendus ühenduse katkenuks (§5).

### Esimene katse
19. novembril läksid mu sülearvutis püsivaraga 0.3.1 läbi kõik 22 otsast lõpuni kontrolli. Jadaühenduse kaudu täpselt ekraani moodi saadetud käsud muutsid Windowsi seadeid ja ekraanil oli uus väärtus 0,03–0,12 s hiljem. Windowsis tehtud muudatus jõudis ekraanile 0,08–0,5 s pärast ning hõivatud port ega rakenduse teine eksemplar ei jooksutanud midagi kokku.

## Tarkvara: 3. versioon, üks vaade
### Mida päris seade näitas
Päris seadmel oli esimene probleem „No signal“ (signaal puudub), mis ilmus alati, kui toas oli vaikne (Joonis 9). Sõnade vahel salvestades saatis sülearvuti AMD mikrofonimassiiv mürasummutuse tõttu täpseid digitaalseid nulle: 2,5 s jooksul olid 100% sämplitest nullid. Püsivara näitas „No signal“, kui tase oli 3 s olnud alla −55 dBFS, nii et ka töötav mikrofon vaikses toas vastas sellele reeglile. Püsivaras 0.4.0 on selle oleku nimi „Quiet“ (vaikne). Päris signaalikadu tähendab, et arvutist ei tule ühtegi rida („Waiting for PC“, ootan arvutit), ja vaigistatud mikrofoni kohta tuleb Windowsist „Muted“ (vaigistatud) (§9).

Teine probleem olid menüüd. Kaheksa sihverplaati ja üheteistkümne kuvaga puutetundlik seadete rakendus tegid sellest kella. Iga puudutus varrel kandub aga mikrofoni ja kõike, mida menüü muutis, saab muuta ka arvutis. Püsivara 0.4.1 eemaldas seadete rakenduse koodist, umbes 350 rida (§11): heledus, ekraani uni, tipu hoidmine ja pildi suund on kindlad väärtused, puudutus ainult äratab ekraani ning autorite nimed läksid 2 s avakuvale. Püsivara 0.4.2 võttis vaatelt maha ka sõna „Live“ ja kella. Alles jäi 240° tasemerõngas (roheline kuni −18 dBFS, kollane kuni −6, sealt edasi punane, koos tipumärgiga), tase detsibellides või „Quiet“, valjus LUFS-ides, lõikumiste arv, kui midagi on lõikunud, punane „Muted“, kui mikrofon on vaigistatud, ja all „By Kalev & Eino“ (Joonis 10).

![Pildil on versioonist 0.4.0 vanem püsivara, mis näitab vaikses toas „No signal“ (vasakul), ja sama olek püsivaras 0.4.2, „Quiet“ (paremal).](img/fig09_a_no_signal_on_desk.jpg|img/fig09_b_quiet.png)

![Pildil on püsivara 0.4.2 nii, nagu selle enda kood seda joonistab: avakuva (vasakul), kõne ajal (keskel) ja vaigistatuna (paremal).](img/fig10_a_startup.png|img/fig10_b_live.png|img/fig10_c_muted.png)

### Pildi suund tarkvaras
Hoidikus D03 väljub USB-C kaabel alt, kuid paneeli enda ülemise serva järgi on pesa vasakul, ja CO5300 kontroller oskab pilti peegeldada, aga mitte pöörata. Nüüd käib kogu joonistamine loogilistes koordinaatides ja pikslikirjutaja pöörab iga piksli paneeli järgi, nii et teine paigaldussuund on püsivaras üks väärtus (§10). Püsivara 0.4.1, 622 592 baiti ehk 20% programmimälust, näitas kokkupandud seadmel pilti õiget pidi (Joonis 5).

### Tarkvaraosa peamised järeldused
- **Kõigepealt mõõda, siis kiirenda:** püsivarasse ehitatud kiirusaruanne tegi tundest „see on aeglane“ arvud ja ainult muutunud ridade saatmine tõstis sageduse 25-lt 51–59 kaadrini sekundis (§2).
- **Lukusta versioonid ja hoia osad lahus:** lukustatud teekidega sai tööriistaahela uues arvutis uuesti üles ehitada ning ühe tekstiprotokolliga juhivad sama püsivara nii veebileht kui ka Windowsi rakendus (§1, §4, §5).
- **Katseta päris keskkonnas:** „No signal“ reegel, mis sobib analoogmikrofonile, on vale mikrofoni puhul, millel on digitaalne mürasummutus (§9).
- **Enne eemalda, siis lisa:** kaheksa vaate asemel üks ja menüü puudumine panid ekraani vastama oma ainsale küsimusele (§10, §11).

## Kokkuvõte
**Toode:** projekteerisin hoidikud koodina ja kontrollisin neid tootja mudelite järgi. Esimene hoidik ei sobinud, sest klaas on korpuse küljes kinni. Selle klõpsuga asendaja D03 säilitas sama liidese ja sobis Eino enda klambriga ilma muudatusteta. Kogu seade seisis kokkupanduna katsepostil ja viimane samm on paigaldamine Eino varrele.

**Tarkvara:** püsivara joonistab üht vaadet 51–59 kaadrit sekundis, Windowsi rakendus mõõdab valjust standardi kontrolltooni järgi õigesti ja läbis 22-st otsast lõpuni kontrollist kõik 22 ning kood ja CAD on avatud lähtekoodiga.

Seega suudab väike ekraan mikrofonistatiivil näidata, mida arvuti kuuleb, nii kiiresti ja selgelt, et selle saab ühe pilguga ära lugeda.

## Kasutatud allikad
- Bayer MaterialScience. (n.d.). Snap-fit joints for plastics: A design guide. https://fab.cba.mit.edu/classes/S62.12/people/vernelle.noel/Plastic_Snap_fit_design.pdf
- Espressif Systems. (n.d.). SPI master driver: ESP32-S3. ESP-IDF Programming Guide. https://docs.espressif.com/projects/esp-idf/en/stable/esp32s3/api-reference/peripherals/spi_master.html
- International Telecommunication Union. (2023). Algorithms to measure audio programme loudness and true-peak audio level (Recommendation ITU-R BS.1770-5). https://www.itu.int/rec/R-REC-BS.1770
- Soininen, K., & Laakso, E. (2026). Engineering challenges and solutions. Mic Stand Audio Display [Source code and documentation]. GitHub. https://github.com/KalevSensei/mic-display/blob/main/docs/ENGINEERING.md
- The Engineering ToolBox. (2018). Bolt torque calculator: Loads and preloads. https://www.engineeringtoolbox.com/bolt-torque-load-calculator-d_2065.html
- Waveshare. (n.d.). ESP32-S3-Touch-AMOLED-1.75. Waveshare Wiki. https://www.waveshare.com/wiki/ESP32-S3-Touch-AMOLED-1.75
- Wikipedia contributors. (n.d.). dBFS. Wikipedia. https://en.wikipedia.org/wiki/DBFS
