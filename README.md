# Skyforge

Oldalnézetes, 2.5D retrofuturisztikus játék: a játékos moduláris járműveket épít egy rácson, majd csata közben ledobja őket a harctérre.

- **Specifikáció:** [Docs/SKYFORGE_SPEC.md](Docs/SKYFORGE_SPEC.md)
- **Haladás és eldöntött kérdések:** [SKYFORGE_PROGRESS.md](SKYFORGE_PROGRESS.md)
- **Felhasznált anyagok és licencek:** [CREDITS.md](CREDITS.md)

## Megnyitás

1. Telepítsd a Unity **6000.3.2f1** verziót a Unity Hubból.
2. A Hubban: *Add → Add project from disk*, majd válaszd ki ezt a mappát.

A projekt az Universal Render Pipeline-t (URP) és az új Input Systemet használja.

## A játék célja

Bírd ki egy pálya összes hullámát úgy, hogy az anyahajó életereje ne fogyjon el. Negyven pálya van öt fejezetben, egyre nehezebbek, mindegyik más alkatrészkészlettel. Néhány hullámonként rövid szünet jön; utána gyorsabb a csata. A hullámokkal érkező ládákat egy járművel szedheted fel: a zöld javítja az anyahajót, a sárga egy ideig gyorsítja a cooldownokat.

## Profilok

Legfeljebb három profil lehet, mindegyik külön haladással. A főmenü *Profile* pontjában látszik, melyik pályák vannak teljesítve, és ott lehet váltani vagy törölni. Egy pálya akkor nyílik meg, ha az előzőt már teljesítetted.

## Prológus

Az első indításkor a játék nyelvet kérdez, majd lejátszik egy rövid, elmesélt bevezető filmet. Az Esc a filmet átugorja. Utána a gyakorlópálya következik, amelyet egyszer végig kell játszani: tizenhárom rövid lépésben tanítja az építést, a bevetést, a magasságokat, a váltást és a ládákat. Közben az anyahajó nem pusztulhat el, és az elszalasztott ellenfél újra eljön.

Később a prológus nem indul el magától; a fejezetválasztó bal felső sarkából játszható újra. Az állapota minden profilra közös.

## Történet

A kapitány zsoldos, akinek a fejére is vérdíj van kitűzve. Króm bárót üldözi, aki a szabad bolygókat akarja elfoglalni. A bolygókon csak a Báró társát találja meg, az űrállomások pedig nem engedik át, mert őt is körözik. A féreglyuk előbb egy rossz univerzumba dobja, onnan a Boszorkány viszi haza, végül a nagyvárosban kapja el a Bárót.

## Fejezetek

1. **A szabad bolygók:** nyolc pálya több bolygón, talajjal; a végén a Báró társával.
2. **A blokád:** nyolc pálya a féreglyukat védő óriási űrállomások és hajók fölött, a végén a Kapuőrrel. Van, ahol a fedélzet a talaj, és van, ahol nincs alattunk semmi.
3. **A féreglyukban:** nyolc pálya talaj nélkül, a végén a Leviatánnal.
4. **A varázsvilág:** a féreglyuk rossz univerzumba dobott ki, és csak a Boszorkány tud hazavinni. Nyolc pálya várak és felhők között, saját eszközkészlettel; a végén a legyőzött Boszorkány kegyelmet kap, és kaput nyit haza.
5. **A nagyváros:** az eredeti úti cél. Nyolc pálya felhőkarcolók és repülő forgalom között, a végén a körözött Króm báróval.

Egy fejezet az előző végigvitele után nyílik meg.

## Fejlődő eszköztár

Az eszközök fejlődési vonalakat alkotnak, például kis fúró, körfűrész, őrlőhenger, dokkolókarom. Minden pályán a vonal akkor elérhető legjobb tagja választható; a régi változat ilyenkor kikerül a készletből. A második pályától minden pálya hoz legalább egy új vagy továbbfejlesztett eszközt, ezt a pályaválasztó, az eszközválasztó és a győzelem felirata is jelzi.

A készlet mindig a kiválasztott pályához igazodik, ezért egy korábbi pályát újrajátszva is az ottani eszközökkel játszol. Az eszközválasztóban látszik, mennyivel jobb egy eszköz az elődjénél, és melyik pályán jön a következő változata.

Kettőnek különleges képessége van. A tükörpáncélt és a vele érintkező alkatrészeket nem sebzi a lézerkapu. A giroszkópkorongos járművet nem mozdítja el a mágneses és a gravitációs hullám.

## Fejezet- és pályaválasztás

A *Play* után a prológus képe, valamint egy bolygó, egy űrállomás, egy féreglyuk, egy varázsgömb és egy nagyváros közül választhatsz: az utóbbi öt a fejezet. A fejezeten belül a pályák egy útvonalon sorakoznak. Mindegyiknél látszik egy kép az ellenfeleivel, a nehézsége, a leírása és a veszélyei.

A bal és jobb nyíl lépeget, az Enter vagy a Space belép, az Esc visszalép. Egérrel a bolygókra és a képekre lehet kattintani; a pályáknál az első kattintás kiválaszt, a második belép.

A pályák képei a játékból készültek (`Art/Pictures`). Ha egy pálya ellenfelei megváltoznak, a képét is érdemes újra elkészíteni.

## Eszközválasztás

Minden pálya előtt kiválaszthatod a hét eszközt, amelyet magaddal viszel. A sárga jel a pályára ajánlottakat mutatja, a kék négyzet azokat, amelyek a tökéletes építményekhez kellenek. A pálya két tervrajza és egy rövid tanács is látszik. A választásod pályánként megmarad.

| Billentyű | Művelet |
|---|---|
| Nyilak | Mozgás az eszközök között |
| Space vagy kattintás | Eszköz betétele, kivétele |
| R | Az ajánlott készlet visszaállítása |
| Enter | A pálya indítása |
| Esc | Vissza a pályákhoz |

## Építési tudnivalók

- Kerékre érkezve a jármű sértetlen marad. A kerekek teherbírása véges, a túlterhelt alkatrész eltörik.
- A rakéta és a ballon súlya negatív: két egységnyi súly egy szintet jelent. Az építőrács mellett olvasható, melyik szinten fog repülni a jármű, és épen érkezik-e.
- Pályánként két tervrajz van felül, egy földi és egy légi; a féreglyukban mindkettő repül. Aki pontosan megépíti, bónuszt kap; az azonos típusú alkatrészek felcserélhetők.

## Csomagok

Az ellenfelek ládákat vihetnek. A fölöttük lévő felirat megmondja, mi van benne, és mennyi életerőt visz el az ellenfél, ha átér.

- **Jutalom** (javítókészlet, gyors gyártás, védett érkezés): pusztítsd el a szállítóját, majd szedd fel egy járművel. Védett érkezés alatt a ledobott jármű nem sérül és nem omlik össze.
- **Ártó csomag:** csak akkor hat, ha átér. A bomba többet sebez, a rácszár egy ideig letiltja az építőrács alsó sorait, a töltéslassító lassítja a cooldownokat.

## Az üldözés (8. pálya)

A kalóz zászlóhajó előttünk menekül, és ionágyúval lő. Lövés előtt kék jel villog abban a sorban, ahová céloz: ha egy járműved ott van, felfogja a lövedéket, különben az anyahajót éri. Az utolsó hullámban a hajó szembefordul: erősebb, narancssárga lövedékekkel lő, és kisebb építményeket küld ellened. A burkolatán át kell törni, és az izzó magját elpusztítani; a mag tartóssága a hajó fölött olvasható.

## Az űrállomások (9–16. pálya)

- **Lövegtornyok** (10., 15., 16.): a lövéseiket csak az útjukba kerülő jármű állítja meg.
- **Nincs talaj** (11., 14.): ami túl nehéz, a mélybe zuhan, és kereket sem lehet vinni.
- **Mágneses padló** (12., 15.): időnként lehúzza a repülő járműveket.
- **Lézerkapuk** (13., 14., 16.): piros jelzés után egy oszlop két sorát zárják el, és a járműveidet égetik. Menj át más magasságban, vagy vigyél tükröt.

A Kapuőr magját pajzs védi, amíg az 1. és az 5. szinten lévő generátora közül legalább az egyik működik. Előbb ezeket kell elpusztítani, utána a magot a 3. szinten.

## A féreglyuk (17–24. pálya)

Itt nincs talaj. Ami túl nehéz ahhoz, hogy lebegjen, a mélybe zuhan és elvész; az előnézet előre szól. Kereket és más, talajon hajtó eszközt nem lehet vinni. Az ellenfelekre is ugyanez igaz: ha letöröd az emelőjüket, lezuhannak, és nem sebzik az anyahajót.

Pályánként más veszélyre kell számítani: gravitációs hullám húz lejjebb (18., 22.), feláramlás emel feljebb (21.), vagy hasadékokból jönnek lövedékek (19., 22., 23.). A lila nyilak a húzás irányát mutatják.

A 24. pálya végén a Leviatán vár:

- **Hasadékok:** a lövedékei a harctér közepén nyíló, rózsaszín örvényekből jönnek.
- **Gravitációs hullám:** figyelmeztetés után néhány másodpercig két szinttel lejjebb húzza a járműveidet. Aki a 3. szint alatt repül, lezuhan.
- **Helyváltás:** minden hullám után másik magasságba megy, vele a szeme is, amelyet el kell pusztítani.

## A varázsvilág (25–32. pálya)

Itt a korábbi eszközök nem működnek. Felhőn repülő hajókat kell építeni fából, vitorlából és varázslatból; ezek az eszközök is pályáról pályára fejlődnek. Talaj nincs: minden hajóba kell vitorla, ballon, seprű vagy felhő.

- **Villámok** (27., 31.): villogás után csapnak le egy oszlop két sorára. A lovagi pajzs és a varázspajzs magát és a szomszédait védi.
- **Altató bűbáj** (28., 31., 32.): néhány másodpercre lelassítja a hajóidat. Az egyszarvúszarv és a varázskard ébren tartja a hajóját.
- **Hajítógépek** (29.) és **forró feláramlás** (30.).

A Boszorkány rontást szór, altat, és időnként köddé válik. Ilyenkor nem sebezhető, és másik magasságban tér vissza. A szíve közvetlenül a seprű fölött van.

## A nagyváros (33–40. pálya)

A régi eszközök újra működnek, és tíz új változattal fejlődnek tovább. Minden második pályán van talaj.

- **Gyorsforgalmi sáv** (34., 38., 40.): a fénylő, két sor magas sávban a hajóid 60%-kal gyorsabbak, ezért nagyobbat is ütnek. A sáv időnként másik magasságba kerül.
- **Forró gőz** (35.): megemeli a járműveidet.
- **Elektromágneses impulzus** (36., 39.): néhány másodpercre szinte leállítja a hajtóműveket. A szigetelt giroszkópos jármű nem érzi.
- **Biztonsági kapuk** (37., 38.): lézerkapuk. A krómpáncél magát és a szomszédait védi.
- **Bandarakéták** (39., 40.).

Króm báró páncélozott limuzinnal menekül. Időnként hologramot hagy maga helyén: ilyenkor nem sebezhető, és másik magasságban tér vissza. A limuzin közepén lévő széfet kell feltörni.

## Nyelv

A játék angolul indul. A *Settings → Language* sorban magyarra váltható, a kapitány hangja is.

## Irányítás

| Billentyű | Művelet |
|---|---|
| Bal / jobb nyíl | Alkatrész választása; leeresztés után az alkatrész mozgatása az oszlopok között |
| Space | A kiválasztott alkatrész leeresztése, majd ledobása az oszlop legalsó szabad mezőjébe |
| Fel nyíl vagy Backspace | A leeresztett alkatrész visszatétele |
| Tab vagy le nyíl | Váltás a három építmény között |
| Enter | Bevetés: a szerkesztett, kész vagy félkész építmény ledobása |
| R | Pálya újrakezdése a végén |
| Esc | Szünet és menü |
| M | Minden hang némítása |

A kiosztás az `Assets/Skyforge/Input/SkyforgeControls.inputactions` fájlban módosítható.

## Mappaszerkezet

A játék minden saját fájlja az `Assets/Skyforge` alatt van. A többi `Assets` mappa a Unity URP-sablonjából származik.

| Mappa | Tartalom | Állapot |
|---|---|---|
| `Scripts/Core` | Szimuláció és játékszabályok, Unity-függőség nélkül | megvan |
| `Tests/EditMode` | Automatikus tesztek a szabályokra és az adatokra | megvan |
| `Tests/PlayMode` | Tesztek a futó jelenetben, szimulált billentyűzettel | megvan |
| `Scripts/Game` | Megjelenítés, bemenet, felület | megvan |
| `Scenes` | Játékjelenetek; a játék a `Menu` jelenettel indul, a csata a `Battle` | megvan |
| `Data` | Alkatrészek, ellenfelek, pályák és hullámok, tervrajzok (ScriptableObject) | megvan |
| `Input` | Billentyűkiosztás | megvan |
| `Prefabs` | Alkatrészek, felületelemek, effektek | megvan |
| `Art`, `Audio` | Modellek, anyagok, árnyaló, háttérképek, betűtípus, hangok | megvan |

A `Core` szándékosan nem hivatkozik a Unity motorra. Így a szimuláció determinisztikus marad, és az előnézet ugyanazt a kódot futtathatja.

## Tesztek

Unityben: *Window → General → Test Runner*, majd az *EditMode* és a *PlayMode* fülön is *Run All*.

Parancssorból (a projekt közben ne legyen nyitva a Unityben; a PlayMode tesztekhez írd át a `-testPlatform` értékét):

```powershell
& "C:\Program Files\Unity\Hub\Editor\6000.3.2f1\Editor\Unity.exe" -batchmode -nographics -projectPath . -runTests -testPlatform EditMode -testResults Logs\test-results.xml -logFile Logs\test.log | Out-Null
```
