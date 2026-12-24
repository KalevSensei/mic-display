# Mic Stand Audio Display
[TOC]
## Johdanto
### Idean synty
Idea lähti luokkakaverini Einon mikrofonista. Eino oli suunnitellut ja rakentanut mikrofonilleen (Blue Yeti) oman varren, mutta varressa olevaan mikrofoniin puhuessa ei koskaan oikein tiedä, mitä tietokone kuulee: onko taso liian matala, leikkautuuko ääni tai onko mikrofoni kokonaan mykistetty. Kirjoitin idean ylös omin sanoin 14.11.2026: näyttö, joka on kiinni hänen mikrofonitelineessään, on yhteydessä hänen tietokoneeseensa ja näyttää mikrofonin tilan, ”ehkä jopa jonkinlaisena mittaritauluna”.

Minä tein näyttöyksikön, laiteohjelmiston, Windows-sovelluksen ja selaimessa toimivan apusivun. Eino suunnitteli varren ja myöhemmin myös kiinnikkeen, joka pitää näytön varressa. Rakensin ja testasin kaiken ensin omalla tietokoneellani, jotta näyttö voitaisiin lopuksi siirtää Einon varteen.

### Projektin rakenne
Sovimme 9.12. opettajiemme kanssa, että projekti arvioidaan kahtena osaprojektina. Tässä raportissa ne ovat tuoteosa ja ohjelmisto-osa:

- **Microphone Display Product (3 op):** fyysinen tuote eli näytön pidikkeet D01, D02 ja D03, MI-1-liitos, kiinnikkeet A10–A12, Einon A20–A22 ja nuppi P15 sekä CAD-suunnittelu, tulostus, kiinnitystarvikkeet, kokoonpano ja sovitus varteen.
- **Microphone Display Software (2 op):** laiteohjelmisto (piirtäminen, yksi näkymä, kuvan kääntö sekä tilat ”Quiet” ja ”Muted”), Windows-sovellus (mittaus, äänekkyys, protokolla), apusivu ja julkaisu avoimena lähdekoodina.

Kummallakin osalla on oma historiansa, ongelmansa, ratkaisunsa ja oppinsa, ja johtopäätökset kattavat molemmat.

Koko projekti on julkaistu avoimesti GitHubissa: [https://github.com/KalevSensei/mic-display](https://github.com/KalevSensei/mic-display). ”Avoin lähdekoodi” tarkoittaa, että kuka tahansa voi avata sivun ja lukea kaiken: ohjelmakoodin, 3D-mallit ja dokumentit. Sivun historiasta näkee, miten ohjelmisto rakentui vaihe vaiheelta, ja jokaisen muutoksen kohdalla on päivämäärä ja syy. Tiedostoon docs/ENGINEERING.md on koottu kohtaamamme ongelmat ja niiden ratkaisut. Kuka tahansa saa käyttää työtä uudelleen MIT-lisenssillä (ohjelmisto) ja CC BY 4.0 -lisenssillä (mallit ja dokumentit), kunhan meidät mainitaan tekijöinä.

### Projektin tarkoitus
Tarkoituksena oli oppia, miten pieni sulautettu näyttö voi näyttää tietokoneen reaaliaikaista tietoa ja miten suunnitellaan tulostettuja osia, jotka sopivat oikeaan tuotteeseen ja oikeaan telineeseen. Oppimistavoitteeni olivat:

- **CAD ja sovitteet:** tulostettavien osien suunnittelu koodina CadQueryllä, niiden tarkistaminen valmistajan 3D-mallia vasten ja yhden liitoksen määrittely, jota kaikki telinesovittimet voivat käyttää.
- **Sulautettu ohjelmointi:** pyöreällä kosketusnäytöllä varustetun ESP32-S3-kortin ohjelmointi ja tiedon lähettäminen sille tietokoneesta USB:n kautta.
- **Äänen mittaaminen:** sen ymmärtäminen, mitä dBFS-taso ja LUFS-äänekkyys tarkoittavat, ja niiden mittaaminen oikein.

Käytin tekoälypohjaista koodausavustajaa CAD-skriptien, laiteohjelmiston ja Windows-sovelluksen kirjoittamiseen ja tarkistamiseen antamieni ohjeiden mukaan. Jokainen päätös, testi ja tuloste on kirjattu päivämäärineen samaan GitHub-projektiin. Sen tekninen dokumentti numeroi ongelmat §1–§11 (Soininen & Laakso, 2026), ja tämä raportti viittaa samoihin numeroihin, joten raportti ja koodi kertovat saman tarinan.

(Voiko mikrofonivarressa oleva pieni näyttö näyttää, mitä tietokone kuulee, niin nopeasti ja selkeästi, että sen lukee yhdellä vilkaisulla?)

## Teoreettinen viitekehys
Kaksi ensimmäistä periaatetta kuuluvat tuoteosaan ja kaksi viimeistä ohjelmisto-osaan.

### Ulokepalkkiin perustuva napsautusliitos
Napsautusliitos on joustava, koukkupäinen kynsi, joka taipuu, kun kaksi osaa painetaan yhteen, ja palautuu reunan taakse. Kun kynnen poikkileikkaus on suorakulmainen ja koko matkalta sama, sallittu taipuma on y = 0,67·ε·l²/h, jossa ε on venymä kynnen tyvessä, l kynnen pituus ja h sen paksuus (Bayer MaterialScience, n.d.).

- **D03:n kynnet:** näytön pidikkeen toinen versio (D03) tarttuu näyttöön viidellä PETG-kynnellä. Kukin on 10,8 mm pitkä ja 1,6 mm paksu, ja sen pitää taipua 0,65 mm (0,60 mm:n tartunta ja 0,05 mm:n välys):

$$ε=(1,5×1,6×0,65)/(10,8^2 )=0,0134=1,34 "%"$$

Tulos 1,34 % on selvästi alle 2,5 %:n rajan, jonka asetin PETG:lle CAD-tarkistuksissa (PETG myötää noin 4–5 %:n venymässä), joten kynnet kestävät monta kiinnitystä ja irrotusta.

### Ruuvin kiristysmomentista saatava puristusvoima
Ruuvin aksiaalivoima saadaan kaavasta T = K·F·d, jossa T on kiristysmomentti, d ruuvin halkaisija ja K ≈ 0,2 kuivalle teräkselle (The Engineering ToolBox, 2018). Einon varren ensimmäisessä kiinnikkeessä on kaksi M4-pidätinruuvia, jotka kiristetään kevyesti noin 0,1 N·m:n momenttiin:

$$F=(2×0,1)/(0,2×0,004)=250 "N"$$

Kun kitkakerroin on 0,25 ja kosketuspintoja on kaksi, 20 N:n työntö palkin suunnassa vaatii vain 40 N:n puristusvoiman. Varmuuskerroin on siis 6,2.

### Signaalin taso täydestä asteikosta (dBFS)
Digitaalinen äänisignaali on jono lukuja väliltä −1…+1. Tasot ilmoitetaan desibeleinä suurimpaan mahdolliseen arvoon verrattuna, joten 0 dBFS on suurin digitaalinen taso ja jokainen todellinen signaali on dBFS-arvoltaan negatiivinen (Wikipedia contributors, n.d.).

- **Logaritminen asteikko:** jos näytteen amplitudi on A, sen taso on 20·log10(A), joten puolet täydestä asteikosta on noin −6 dBFS. Siksi näytön tasorengas ulottuu arvosta −60 arvoon 0: jokainen 20 dB vastaa amplitudin kymmenkertaistumista.
- **Leikkautuminen:** täyteen asteikkoon yltävä signaali litistyy huipuistaan, eikä sitä voi korjata jälkikäteen. Windows-sovellukseni laskee leikkautumiseksi arvon, joka on vähintään 98 % täydestä asteikosta eli hieman alle 0 dBFS:

$$L_"leikk"=20×log_10 (0,98)=−0,18 "dBFS"$$

### Äänekkyys LUFS-yksikössä (ITU-R BS.1770)
Taso kertoo, kuinka lähellä signaali on maksimia, mutta ei sitä, kuinka kovalta se kuulostaa. ITU-R BS.1770 mittaa äänekkyyden niin, että signaali viedään K-taajuuspainotuksen läpi, siitä lasketaan neliöllinen keskiarvo ja tulos portitetaan 400 ms:n lohkoissa, jotka limittyvät 75 %. Absoluuttinen portti on −70 LKFS ja suhteellinen portti 10 dB mitatun tason alapuolella (International Telecommunication Union, 2023). LKFS ja LUFS ovat sama yksikkö.

- **Vakio −0,691:** se kumoaa K-painotuksen vahvistuksen 1 kHz:n taajuudella, joten täyden asteikon 1 kHz:n siniaalto antaa lukeman −3,01 LKFS (International Telecommunication Union, 2023).
- **Tarkistuslasku:** siniaallon, jonka huippuamplitudi on 0,1 (−20 dBFS), neliöllinen keskiarvo on 0,1²/2, joten:

$$L_K=10×log_10 ((0,1^2)/2)=−23,0 "LUFS"$$

Windows-sovellukseni näytti 1 kHz:n ja −20 dBFS:n siniäänelle täsmälleen −23,0 LUFS sekä 48 kHz:n että 44,1 kHz:n näytteenottotaajuudella, joten painotus ja portitus on toteutettu oikein.

## Tuote: osien suunnittelu ja valmistus
### Näyttöyksikkö, versio 1 (kuori D01 ja takakansi D02)
Näyttö on Waveshare ESP32-S3-Touch-AMOLED-1.75: pyöreä 1,75 tuuman AMOLED-näyttö, jonka tarkkuus on 466 × 466 kuvapistettä. Samalla kortilla ovat CO5300-näytönohjain, kosketusohjain ja prosessori (Waveshare, n.d.). Yksi USB-C-kaapeli tuo virran ja siirtää tiedon.

Ensimmäisessä kotelossa oli kaksi tulostettua osaa: kuori D01 pitää lasin paikallaan 1,2 mm:n reunuksen takana, ja takakansi D02 sulkee kotelon M2×6-ruuveilla. Takakannessa on myös kiinnitysliitoksen naaraspuoli. Yhdessä osien koko on Ø53,4 × 20,0 mm. Tarkistin molemmat CadQueryssä Wavesharen kortin 3D-mallia vasten: päällekkäisyyttä ei ollut, ja välystä jäi 0,22 mm lasin ympärille ja 0,57 mm piikkiriman taakse (Kuva 1).

### Kiinnitysliitos MI-1 ja pöytäjalka A00
Saman näyttöyksikön piti sopia kaikkiin telineisiin, joten telineen mukaan vaihtuu vain pieni sovitin. Osat kohtaavat yhdessä vakioliitoksessa, MI-1:ssä. Se on lohenpyrstöura, jonka leveys on pohjassa 20,00 mm ja pinnassa 16,54 mm, syvyys 3,00 mm ja kylkien kulma 60°. Uroskiskon ja kylkien väliin jää 0,20 mm, ja joustavan kielen 1,2 mm:n nysty napsahtaa 0,4 mm:n uraan 0,15 mm:n esijännityksellä, joten näyttö ei heilu. Näyttö liukuu paikalleen ja irti ilman työkaluja. Pöytäjalassa A00 on sama kisko, ja se pitää näyttöä pöydälläni 15° taakse kallistettuna, joten pystyin testaamaan liitosta ennen kuin varren kiinnike oli olemassa.

![Ensimmäinen näyttöyksikkö CAD-kuvina: kuori D01 (vasemmalla), takakansi D02 ja MI-1-lohenpyrstön naaraspuoli (keskellä) sekä näyttö pöytäjalassa A00 (oikealla).](img/fig01_a_d01_shell.png|img/fig01_b_d02_back.png|img/fig01_c_desk_foot_assembly.png)

### Telinesovitin, versio 1 Einon varteen (A10, A11, A12)
Eino lähetti minulle vartensa SolidWorksin Pack and Go -pakettina 17.11. Sovitin kiinnittyy varren ylempään palkkiin, joka on 30 × 15 × 1,5 mm:n alumiiniputki, 72 mm:n päähän mikrofonipään nivelpultista:

- **Kiinnikkeen satula A10:** palkin alla roikkuva U-kappale, jonka seinämät jäävät 0,5 mm palkin yläpinnan alapuolelle, jotta Yetin voi yhä taittaa alas.
- **Painepala A11:** kaksi M4×10-pidätinruuvia painaa sitä vain 2,5 mm:n kaistoilta putken seinämien vierestä, joten putken pinnat eivät taivu.
- **Kallistuspala A12:** MI-1-uroskisko ja kitkasarana, jonka M5×25-ruuvi pitää 1,31 N·m:n momentin. Lasin reunaan kohdistuva 5 N:n painallus aiheuttaa vain 0,27 N·m.

Näyttö on 110 mm sivussa käyttäjän oikealla puolella, jonka Eino valitsi 19.11. Kävin CAD-mallissa läpi 117 mikrofonipään asentoa ja 137 varren asentoa: näyttö ei osu mihinkään ja pysyy 389–401 mm:n päässä silmästä. Kaikki 31 sovitustarkistusta menivät läpi.

### Telinesovitin, versio 2: Einon kiinnike (A20, A21, A22, P15)
Eino päätti 3.12. siirtää näytön toiseen kohtaan varressaan ja suunnitella kiinnikkeen itse uudelleen SolidWorksissa. Siinä on kiinnikkeen runko (A20), painepala (A21), kallistuspala (A22), jossa on sama MI-1-kisko, ja tähtinuppi (P15), kaikki M6-ruuveille. En saanut hänen CAD-mallejaan käyttööni, joten mittasin jokaisen reiän hänen tulostustiedostonsa liikeradoista (Kuva 2):

- **Kiristysruuvi:** M6×20-ruuvin kanta on nupin Ø10,39 mm:n syvennyksessä, jossa 4,85 mm:n kuusiotappi pyörittää sitä. Ruuvi kulkee 12,4 mm:n seinämän ja 1,7 mm:n raon läpi painepalaan, ja kiristettynä nupin ja seinämän väliin jää 5,1 mm.
- **Kallistussarana:** aluslevyn, saranakorvakkeen ja nyloc-lukkomutterin yhteispaksuus on 1,6 + 14,7 + 6,0 = 22,3 mm. Kun mutterin yli jätetään kaksi kierrettä, ruuviksi tulee M6×25.
- **Kiinnikkeen mutteri:** toinen lukkomutteri sopii A20:n 10,4 mm:n kuusiokoloon.

Ruuvit, aluslevy ja kaksi lukkomutteria saatiin JHC:n varastosta 9.12., joten mitään ei ostettu. Vaiheet ovat kuvallisessa kokoonpano-ohjeessa: [https://kalevsensei.github.io/mic-display/docs/assembly/](https://kalevsensei.github.io/mic-display/docs/assembly/).

![Einon tulostettu kiinnikkeen runko A20 (vasemmalla), nuppi P15 ja syvennys M6×20-ruuvin kannalle (keskellä) sekä D03 kiinni Einon kallistuspalassa A22 MI-1-liitoksella (oikealla).](img/fig02_a_a20_a22_printed.jpg|img/fig02_b_p15_knob.jpg|img/fig02_c_d03_on_a22.jpg)

## Tuote: suunnitteluratkaisut
### Kortti: osista koottu vai Wavesharen AMOLED
Laskin 14.11. hinnan yksinkertaiselle osista kootulle versiolle, jossa olisi ollut Seeed XIAO ESP32C3 ja erillinen 240 × 240 kuvapisteen LCD-näyttö. Se olisi maksanut 308 SEK (noin 27 €), mutta vaatinut johdotusta ja juottamista. Valitsin Wavesharen kortin, koska siinä näyttö, kosketus ja prosessori ovat samassa kappaleessa ja siitä on 3D-malli suunnittelun pohjaksi. Se maksoi The Pi Hutista 68,28 £ ja lisäksi 5,00 € tuontimaksua.

### Liitos ja kiinnike: liu’utus ja kitka vai ruuvit ja poraus
Ruuviliitos vaatii työkalun aina, kun näyttö siirretään telineestä toiseen. Napsahtava lohenpyrstö ei vaadi, mutta sen hintana on tiukka toleranssi, joka on määritelty yhdessä yhteisessä paikassa. Einon varteen ei saanut porata, joten molemmat kiinnikkeet pysyvät paikallaan kitkalla: U-kappale ei pääse kiertymään, ja ruuvi painaa painepalaa palkkia vasten. Alkuperäisessä suunnitelmassani oli myös valoanturi Yetissä. Luovuin siitä heti ensimmäisenä päivänä, joten tuotteessa ei ole elektroniikkaa mikrofonin päällä.

## Tuote: ensimmäinen tuloste
### Tulostusasetukset
Tulostin ensimmäiset osat 19.11. JHC:n 3D-tulostimella 2, joka oli Prusa MK4S ja jossa oli 0,4 mm:n high-flow-suutin. D01, D02, A10, A11 ja A12 mahtuivat samalle alustalle, ja viipaloin ne PrusaSlicer 2.9.7:llä projektiin tallennetulla profiililla. Tulostus kesti 1 h 54 min 37 s ja kulutti 54,86 g muovia eli noin 1,40 €:n edestä.

- **PETG, 0,20 mm:n kerrokset, 2 seinämäkierrosta, 15 %:n täyttö:** kiinnikkeen jännitykset ovat 6,3 MPa U-kappaleen seinämässä ja 7,1 MPa painepalassa, selvästi alle noin 50 MPa:n, jossa PETG myötää.

### Toleranssit ja sovitteet
Annoin jokaiselle sovitettavalle piirteelle oman välyksen yhden yleistoleranssin sijaan:

- **Lasin aukko:** 49,40 mm lasille, jonka halkaisija on 48,96 mm, eli 0,22 mm puolellaan, koska PETG:stä tulostetut reiät jäävät hieman pieniksi.
- **Kiinnikkeen U-kappale:** 22,7 mm (+0,3/−0,1), johon mahtuvat 15,0 mm:n palkki, 6,0 mm:n painepala, 1,0 mm:n ruuvin liike ja kaksi 0,1 mm:n rakoa.
- **Mutterikolot:** avainväli 7,2 mm (+0,3/−0,05), kun M4-mutterin avainväli on 7,0 mm. Mutteri putoaa paikalleen mutta ei pääse pyörimään.

Nämä rajat on merkitty kiinnikkeen piirustuksiin (Kuva 3).

![Kiinnikkeen satulan A10 piirustus toiminnallisine rajoineen (vasemmalla) sekä kallistuspala A12, jossa on MI-1-uroskisko ja napsahtava kieli (oikealla).](img/fig03_a_a10_drawing.png|img/fig03_b_a12_tilt_block.png)

## Tuote: prototyypin arviointi
### Kokoonpano
Aloin 19.11. sovittaa korttia tulostettuun kuoreen. Kortti oli tullut Wavesharen ”-B”-versiona, valmiiksi Wavesharen omassa kotelossa. Pyöreä lasi oli kiinni kotelon eturenkaassa, joten korttia ei saanut irti vaarantamatta lasia ja sen lattakaapelia.

### Testitulokset ja pidike D03
Ensimmäisen tulosteen tulos oli kaksijakoinen. Kiinnike (A10, A11, A12) sopi kerralla, mutta näytön pidikettä (D01, D02) ei voinut käyttää, koska näyttö oli koteloineen liian leveä D01:een. Juurisyy oli se, että olin tarkistanut D01:n ja D02:n Wavesharen paljaan kortin mallia vasten enkä sitä osaa vasten, joka minulla oikeasti oli. CAD-tarkistus todistaa sovitteen vain sille mallille, joka sille annetaan (§6). Päätin samana päivänä jättää kotelon ehjäksi ja suunnittelin sen ympärille uuden pidikkeen, D03:n:

- **Napsahtava kuppi:** se riippuu vain Wavesharen kotelopiirustuksen ulkomitoista (Ø51,00 mm, etureunan viiste, painikkeet, USB-C-portti) eikä tarvitse ruuveja.
- **Viisi kynttä, joissa on 45°:n huuli,** tarttuvat kotelon viisteeseen 0,60 mm:n matkalta 1,34 %:n venymällä. Kuusi kokoon painuvaa ripaa poistaa väljyyden, ja lovet sekä 13 × 7,5 mm:n aukko jättävät tilaa painikkeille ja USB-C-liittimelle.
- **Sama MI-1:** lohenpyrstö leikataan samalla koodilla kuin D02:ssa, jonka tilavuus pysyi arvossa 9 438,65 mm³, kun koodi siirrettiin yhteiseksi. D03 liukuu siis jokaiseen kiskoon kuten D02.

D03:n koko on Ø54,6 × 18,3 mm, ja se läpäisi kaikki 16 sovitustarkistustaan (Kuva 4).

![Pidike D03, joka korvasi osat D01 ja D02: kuppi, viisi kynttä ja kokoon painuvat rivat (vasemmalla) sekä takapuoli, jossa on sama MI-1-lohenpyrstön naaraspuoli (oikealla).](img/fig04_a_d03_inside.png|img/fig04_b_d03_back.png)

## Tuote: versio 2 ja kokoonpano
### Yksi liitos, kaksi suunnittelijaa
Kun Eino otti kiinnikkeen vastuulleen, kokosin liitoksesta yhteisen paketin, joka luodaan samalla koodilla kuin D03:n ura. Siinä on mallikisko, D03 liitoksen koordinaatistossa ja tarkistin, joka hyväksyy oikean osan ja hylkää osan, jota on siirretty 0,3 mm (§7). Einon A22:n kisko on hänen tulostustiedostostaan mitattuna 19,25, 16,07 ja 2,75 mm, ja oma kiskoni on 19,25, 16,08 ja 2,75 mm, joten D03:a ei tarvinnut muuttaa.

### Tulostin vaihtui
Tulostin 2 on ollut 3.12. lähtien Prusa MK3S tavallisella 0,4 mm:n suuttimella, joten MK4S:lle tehty tiedostoni ei enää sopinut koneeseen. Tein toisen viipalointiprofiilin ja viipaloin D03:n uudelleen (§8). Einon osat tulostettiin 4.12. (4 h 19 min, 46 g) ja D03 8.12. (1 h 03 min, 11,07 g).

### Ensimmäinen täysi kokoonpano
Kokosin koko laitteen ensimmäisen kerran 9.12. Kortti napsahti D03:een, D03 liukui Einon A22:een, saranaan tuli M6×25-ruuvi aluslevyineen ja lukkomuttereineen ja nuppiin P15 M6×20-ruuvi. Vaneriseen testipylvääseen kiinnitettynä laite pysyi pystyssä, kaapeli lähti alhaalta ja näyttö toimi reaaliajassa Windows-sovelluksen tiedoilla (Kuva 5).

![Koottu laite vanerisessa testipylväässä laiteohjelmistolla 0.4.1, lukemina Live, −56 dB ja −59 LUFS (vasemmalla), sekä A22:n M6-sarana ja nuppi P15 rungossa A20 (oikealla).](img/fig05_a_assembled_live.jpg|img/fig05_b_hinge_and_knob.jpg)

SolidWorks-kokoonpano näyttää tuotteen Einon varressa (Kuva 6). Fyysisesti tekemättä ovat vielä asennus Einon oikeaan varteen ja käyttö hänen äänityksissään.

![SolidWorks-kokoonpano Einon varresta, jossa näyttömme on hänen kiinnikkeessään A20–A22 (vasemmalla), ja lähikuva, jossa on laiteohjelmiston 0.4.2 näkymä (oikealla). Kiinnikkeen paikka on alustava, kunnes Eino valitsee sen.](img/fig06_a_model_whole_arm.png|img/fig06_b_model_closeup.png)

### Tuoteosan tärkeimmät havainnot
- **Tarkista sitä osaa vasten, joka sinulla on:** D01 ja D02 läpäisivät kaikki CAD-tarkistukset eivätkä silti sopineet, koska malli kuvasi paljasta korttia (§6).
- **Yksi yhteinen, testattava liitos:** MI-1:n ansiosta kaksi ihmistä suunnitteli kahdella CAD-ohjelmalla liitoksen puolikkaat, joiden mitat täsmäävät 0,01 mm:n tarkkuudella (§7).
- **Varmista kone:** tulostinkohtainen viipalointiprofiili, joka säilytetään osan rinnalla, kesti tulostimen vaihtumisen (§8).

## Ohjelmisto: ensimmäinen prototyyppi
### Apusivu ja laiteohjelmisto 0.2.0
Ennen kuin kortti saapui, tein mittaritaulun verkkosivuna. Tämä apusivu toimii Chromessa tai Edgessä, mittaa mikrofonia ja piirtää mittaritaulun täsmälleen sellaisena kuin se näkyisi näytöllä (Kuva 7).

Ensimmäinen laiteohjelmiston käännös 15.11. kaatui grafiikkakirjastoon: Library Managerin ”GFX Library for Arduino” 1.6.4 ei käänny ESP32-ytimen 3.3.10 kanssa, mutta Wavesharen kopio samasta versiosta kääntyy. Lukitsin tämän kopion sen Git-commitiin yhdessä ytimen ja työkalujen kanssa ja kirjoitin jokaiselle käyttöjärjestelmälle yhden asennusskriptin, joka rakensi työkaluketjun 18.11. alusta asti uudelleen (§1). Samalla viikolla huomasin, että leikkautumisesta varoittava punainen rengas olisi säteellä 219–231 kuvapistettä jäänyt piiloon D01:n reunuksen alle, joka peittää kaiken 212 kuvapisteen ulkopuolella. Siirsin renkaan säteelle 207,5–211,5 ja tein esikatselutyökalun, joka varjostaa reunuksen alle jäävän alueen (§3).

Asensin laiteohjelmiston 0.2.0 kortille 18.11. Kortti vastaanotti 15 sekunnissa 297 tasoriviä kannettavani mikrofonista käynnistymättä uudelleen, ja osoitin seurasi ääntäni. Arvioni oli, että mittari ”toimii jo aika hyvin”. Heikkoutena kuva päivittyi enintään 25 kertaa sekunnissa, joten osoitin liikkui nykien.

![Apusivu esittelysignaalin pyöriessä (vasemmalla) ja sama mittaritaulu sellaisena kuin laiteohjelmisto 0.2.0 piirtää sen pyöreälle näytölle (oikealla).](img/fig07_a_companion_page.png|img/fig07_b_dial_face.png)

## Ohjelmisto: kuvataajuuden laskenta
### Tavoitteen perustelu
Tietokone lähettää uuden tason 20 kertaa sekunnissa, ja laiteohjelmistossa 0.2.0 osoitin hyppäsi suoraan jokaiseen arvoon. Tavoitteeni oli jopa 60 kuvaa sekunnissa, jotta taso voi liukua arvosta toiseen.

### Laskenta
Näytössä on 466 × 466 kuvapistettä, kukin 2 tavua, ja sitä ohjataan neljän datalinjan SPI-väylällä (quad SPI) 40 MHz:n taajuudella. Neljällä datalinjalla kirjoitusnopeus tavuina sekunnissa on kellotaajuus jaettuna kahdella (Espressif Systems, n.d.) eli 2 × 10⁷ tavua sekunnissa. Yhden täyden kuvan lähetys kestää vähintään:

$$t_"kuva"=(466×466×2)/(2×10^7 )=0,0217 "s"=21,7 "ms"$$

Se on enemmän kuin yhden kuvan aika 60 kuvan sekuntinopeudella (16,7 ms), joten 60 kuvaa sekunnissa on mahdotonta, kun jokainen kuva lähetetään kokonaan. Laiteohjelmisto 0.2.0 piirsi kuvan ulkoiseen PSRAM-muistiin ja lähetti vasta sitten kaikki 434 kilotavua, joten kuvia tuli enintään 25 sekunnissa (§2).

Laiteohjelmisto 0.3.0 piirtää kuvan 8 kaistaleena, joissa on 60 riviä, kahteen 55,9 kilotavun puskuriin nopeassa sisäisessä muistissa. Se laskee jokaiselle riville tiivisteen ja lähettää vain muuttuneet rivit, ja suoritinydin 1 piirtää seuraavaa kaistaletta samalla, kun ydin 0 lähettää edellistä. Yhden kuvan aika on silloin näistä kahdesta hitaampi eikä niiden summa. Kortilla piirtäminen kesti 16,6–16,9 ms ja lähettäminen 0,8–1,2 ms, joten piirtäminen määrää rajan:

$$f_"max"=(1000 "ms")/(16,9 "ms")≈59 "kuvaa/s"$$

Kortti ilmoittaa oman nopeutensa 5 sekunnin välein, ja mitattu tulos oli 51–59 kuvaa sekunnissa. Se yltää laskettuun ylärajaan ja on yli kaksi kertaa version 0.2.0 nopeus, joka oli 25.

## Ohjelmisto: versio 2 ja arviointi
### Mikä laiteohjelmistossa muuttui
Nähtyäni version 0.2.0 oikealla näytöllä halusin selkeämmän, Applen tyylisen ulkoasun ja nopeammin reagoivan näytön. Laiteohjelmisto 0.3.0, jonka asensin 19.11., toi **kahdeksan kellotaulun kaltaista näkymää** ja edellä kuvatun piirtotavan (Kuva 8).

| Ominaisuus | Laiteohjelmisto 0.2.0 | Laiteohjelmisto 0.3.0 | Miksi parempi |
|---|---|---|---|
| Kuvataajuus | Enintään 25 kuvaa sekunnissa | 51–59 kuvaa sekunnissa, mitattu | Taso liikkuu sulavasti |
| Piirtomuisti | Koko kuva ulkoisessa PSRAM-muistissa | Sisäinen muisti, 2 × 55,9 kt, 8 kaistaletta | Sisäinen muisti on nopeampi |
| Siirto kuvaa kohti | Kaikki 434 kt | Vain muuttuneet rivit | Siirrettävää on paljon vähemmän |
| Piirtäminen ja lähettäminen | Peräkkäin | Rinnakkain kahdella ytimellä | Kuvan aika on näistä hitaampi |
| Liike | Hyppäsi 20 kertaa sekunnissa | Liukuu (30 ms ylös, 80 ms alas) | Näyttää oikealta mittarilta |

![Kolme laiteohjelmiston 0.3.0 kahdeksasta näkymästä: renkaat (vasemmalla), suuri numero (keskellä) ja moduulinäkymä, jossa ovat näytteenottotaajuus, leikkautumiset ja äänekkyys (oikealla).](img/fig08_a_rings.png|img/fig08_b_big_number.png|img/fig08_c_modular.png)

### Windows-sovellus
Versiossa 0.3.0 jokaisen tietokoneasetuksen kohdalla näytöllä luki ”Needs the PC app” (vaatii Windows-sovelluksen). Selain ei saa muuttaa Windowsin ääniasetuksia, mikä on tietoturvarajoitus eikä virhe (§4). Siksi kirjoitin Pythonilla pienen, Windowsin ilmaisinalueella toimivan sovelluksen, joka korvaa selaimen tiedon lähteenä. Se löytää kortin USB-tunnisteen perusteella, mittaa oletusmikrofonia näyte näytteeltä (taso 20 kertaa ja BS.1770-äänekkyys 4 kertaa sekunnissa) ja ohjaa mykistystä, laitteita ja äänenvoimakkuuksia Windowsin Core Audion kautta.

Vain yksi ohjelma voi pitää sarjaporttia auki, ja lepotilan jälkeen portti voi näyttää avoimelta, vaikka mitään ei tule perille. Kun portti on varattu, sovellus kehottaa sulkemaan apusivun ja yrittää uudelleen 2 sekunnin välein. Kortti lähettää tervehdyksen 5 sekunnin välein, joten jos siltä ei tule 12 sekuntiin yhtään riviä, sovellus tulkitsee yhteyden katkenneeksi (§5).

### Ensimmäinen testi
Kaikki 22 päästä päähän -tarkistusta menivät läpi kannettavallani 19.11. laiteohjelmistolla 0.3.1. Komennot lähetettiin sarjayhteyden kautta täsmälleen niin kuin näyttö ne lähettää. Ne muuttivat Windowsin asetuksia, ja uusi arvo oli näytöllä 0,03–0,12 s myöhemmin. Windowsissa tehty muutos näkyi näytöllä 0,08–0,5 s:n kuluttua. Varattu portti tai sovelluksen toinen käynnissä oleva kopio ei kaatanut mitään.

## Ohjelmisto: versio 3, yksi näkymä
### Mitä oikea laite paljasti
Ensimmäinen ongelma oikealla laitteella oli teksti ”No signal” (ei signaalia) aina, kun huone oli hiljainen (Kuva 9). Kun mittasin sanojen välistä hiljaisuutta, kannettavan AMD-mikrofoniryhmä lähetti kohinanvaimennuksensa takia täsmällisiä digitaalisia nollia: 2,5 sekunnin ajan 100 % näytteistä oli nollia. Laiteohjelmisto näytti ”No signal”, kun taso oli ollut 3 sekuntia alle −55 dBFS, joten toimiva mikrofoni hiljaisessa huoneessa täytti ehdon. Laiteohjelmisto 0.4.0 nimeää tilan sanalla ”Quiet” (hiljaista). Signaali puuttuu oikeasti vasta, kun tietokoneelta ei tule lainkaan rivejä (”Waiting for PC”), ja mykistetyn mikrofonin tila ”Muted” luetaan Windowsista (§9).

Toinen ongelma olivat valikot. Kahdeksan näkymää ja yhdentoista ruudun kosketusasetukset tekivät laitteesta kellon, ja jokainen napautus varressa olevaan näyttöön kuuluu mikrofonissa. Lisäksi kaiken valikosta säädettävän voi muuttaa tietokoneella. Laiteohjelmistosta 0.4.1 poistettiin asetukset kokonaan, noin 350 riviä koodia (§11). Kirkkaus, sammumisaika, huipun pito ja kuvan suunta ovat nyt kiinteitä, kosketus vain herättää näytön, ja tekijöiden nimet siirtyivät 2 sekunnin käynnistysruutuun. Laiteohjelmisto 0.4.2 poisti näkymästä myös sanan ”Live” ja kellon. Jäljellä ovat 240°:n tasorengas (vihreä arvoon −18 dBFS asti, keltainen arvoon −6 asti ja sen yli punainen, sekä huippumerkki), taso desibeleinä tai ”Quiet”, äänekkyys LUFS-yksikössä, leikkautumisten määrä, jos niitä on ollut, punainen ”Muted”, kun mikrofoni on mykistetty, ja alareunassa ”By Kalev & Eino” (Kuva 10).

![Versiota 0.4.0 vanhempi laiteohjelmisto näyttää hiljaisessa huoneessa ”No signal” (vasemmalla), ja sama tilanne laiteohjelmistolla 0.4.2 on ”Quiet” (oikealla).](img/fig09_a_no_signal_on_desk.jpg|img/fig09_b_quiet.png)

![Laiteohjelmisto 0.4.2 oman koodinsa piirtämänä: käynnistysruutu (vasemmalla), puhe (keskellä) ja mykistetty mikrofoni (oikealla).](img/fig10_a_startup.png|img/fig10_b_live.png|img/fig10_c_muted.png)

### Kuvan suunta ohjelmallisesti
D03:ssa USB-C-kaapeli lähtee alhaalta, mutta näyttöpaneelin omassa pystyasennossa portti on vasemmalla, ja CO5300-ohjain osaa peilata mutta ei kääntää kuvaa. Kaikki piirretään nyt loogisissa koordinaateissa, ja jokainen kuvapiste käännetään paneelin suuntaan kirjoitettaessa, joten toinen asennussuunta on yksi arvo koodissa (§10). Laiteohjelmisto 0.4.1, kooltaan 622 592 tavua eli 20 % ohjelmatilasta, toimi kootussa laitteessa oikein päin (Kuva 5).

### Ohjelmisto-osan tärkeimmät havainnot
- **Mittaa ensin, optimoi sitten:** laiteohjelmiston nopeusraportti muutti tunteen ”tämä on hidas” luvuiksi, ja vain muuttuneiden rivien lähetys nosti nopeuden 25:stä 51–59 kuvaan sekunnissa (§2).
- **Lukitse ja erota:** työkaluketju syntyi uudelle koneelle lukituista versioista, ja sama tekstiprotokolla palvelee sekä apusivua että Windows-sovellusta (§1, §4, §5).
- **Testaa oikeassa ympäristössä:** analogiselle mikrofonille sopiva ”No signal” -sääntö on väärä mikrofonille, jossa on digitaalinen kohinanvaimennus (§9).
- **Poista ennen kuin lisäät:** kun kahdeksan näkymän tilalle jäi yksi ja valikko poistui, näyttö vastaa siihen yhteen kysymykseen, jota varten se on tehty (§10, §11).

## Johtopäätökset
**Tuote:** suunnittelin pidikkeet koodina ja tarkistin ne valmistajan malleja vasten. Ensimmäinen pidike epäonnistui, koska lasi on kiinni kotelossaan. Sen korvannut napsahtava D03 säilytti saman liitoksen ja sopi Einon omaan kiinnikkeeseen muutoksitta, ja koko laite seisoi koottuna testipylväässä. Viimeisenä on asennus Einon varteen.

**Ohjelmisto:** laiteohjelmisto piirtää yhtä näkymää 51–59 kuvaa sekunnissa, Windows-sovellus mittaa äänekkyyden standardin mukaisesti ja läpäisi 22/22 päästä päähän -tarkistusta, ja koodi ja CAD-mallit ovat avoimia.

Mikrofonitelineessä oleva pieni näyttö voi siis näyttää, mitä tietokone kuulee, niin nopeasti ja selkeästi, että sen lukee yhdellä vilkaisulla.

## Lähteet
- Bayer MaterialScience. (n.d.). Snap-fit joints for plastics: A design guide. https://fab.cba.mit.edu/classes/S62.12/people/vernelle.noel/Plastic_Snap_fit_design.pdf
- Espressif Systems. (n.d.). SPI master driver: ESP32-S3. ESP-IDF Programming Guide. https://docs.espressif.com/projects/esp-idf/en/stable/esp32s3/api-reference/peripherals/spi_master.html
- International Telecommunication Union. (2023). Algorithms to measure audio programme loudness and true-peak audio level (Recommendation ITU-R BS.1770-5). https://www.itu.int/rec/R-REC-BS.1770
- Soininen, K., & Laakso, E. (2026). Engineering challenges and solutions. Mic Stand Audio Display [Lähdekoodi ja dokumentaatio]. GitHub. https://github.com/KalevSensei/mic-display/blob/main/docs/ENGINEERING.md
- The Engineering ToolBox. (2018). Bolt torque calculator: Loads and preloads. https://www.engineeringtoolbox.com/bolt-torque-load-calculator-d_2065.html
- Waveshare. (n.d.). ESP32-S3-Touch-AMOLED-1.75. Waveshare Wiki. https://www.waveshare.com/wiki/ESP32-S3-Touch-AMOLED-1.75
- Wikipedia contributors. (n.d.). dBFS. Wikipedia. https://en.wikipedia.org/wiki/DBFS
