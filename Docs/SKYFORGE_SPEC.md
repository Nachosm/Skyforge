<!-- A SKYFORGE_Claude_fejlesztesi_terv.odt (v1.0) szöveges másolata. A később eldöntött kérdések a SKYFORGE_PROGRESS.md-ben vannak. -->

# PROJECT: SKYFORGE

Unity fejlesztési specifikáció és Claude végrehajtási munkaterv | v1.0

Cél: egyetlen dokumentumból, külön-külön jóváhagyható lépésekben elkészíteni egy játszható, 2.5D retrofuturisztikus prototípust, majd a bővíthető játékot.

## 0. Kötelező utasítás Claude számára

- Olvasd végig ezt a dokumentumot. Ez a projekt követelményspecifikációja. Ne kezdj automatikusan több lépést végrehajtani.
- Először ellenőrizd a Unity-projekt állapotát, és kérdezd meg, melyik azonosítójú lépést végezd el. Ha a felhasználó azt írja: „Kezdd az elején”, indulj az S01 lépéssel.
- Egy körben pontosan egy Sxx lépést hajts végre. A lépés alfeladatai együtt teljesíthetők, de ne kezdj következő Sxx lépésbe külön engedély nélkül.
- Minden lépés után add meg: módosított fájlok, elkészült funkciók, futtatott tesztek és eredményük, ismert hibák, kézi Unity-ellenőrzés módja, következő javasolt Sxx azonosító.
- Minden kör végén szó szerint kérdezd meg: „Engedélyezed a következő, Sxx lépés végrehajtását?” Várj a válaszra.
- Ha nem tudsz Unityt futtatni, ne állítsd, hogy futtattad. Add meg a helyi tesztelés lépéseit. Ne törölj meglévő munkát jóváhagyás nélkül.
- Minden sikeres lépés után frissítsd a projektben a SKYFORGE\_PROGRESS.md fájlt: azonosító, státusz (TODO / IN\_PROGRESS / DONE / BLOCKED), dátum, változtatások, tesztek, következő lépés. A dokumentum maradjon a visszatérés alapja.
- Ha egy részlet nincs meghatározva, alkalmazd az itt jelzett prototípus-alapértéket, és jelöld „hangolandó” értékként. A rögzített felhasználói döntéseket ne változtasd meg önkényesen.

## 1. Rögzített játékszabályok

- Oldalnézetes, 3D objektumokat használó 2.5D játék; retro sci-fi megjelenés, kis méretű, jól elkülönülő alkatrészek.
- Az anyahajó automatikusan előre halad; nem irányítható, nem bővíthető, nem fejleszthető. A játékos csak bevethető építményeket szerkeszt.
- Építési rács: 6 oszlop × 8 sor, a képernyő bal felső részében. Harctér: 32 oszlop × 8 sor, állandó talajjal. Egy alkatrész egy mezőt foglal.
- Az alkatrészek négyirányú szomszédsággal kapcsolódnak. Beépített alkatrész nem vehető vissza. Az elkészült vagy félkész szerkezet bevethető.
- Az alkatrésztípusok cooldownnal újra elérhetők; nincs külön, képernyőváltást igénylő gyártósor. Több szerkezet építése legyen később támogatott.
- Kerék: talajon önállóan mozog. Rakéta: emel és gyorsít, önállóan működik. Csészealj: önállóan repül az 5. magassági szinten. Fúró: önálló mozgásra képtelen, ütközéskor erős.
- Az ellenfelek is ugyanezekből a moduláris alkatrészekből állnak. Saját és ellenséges építmények, valamint két saját építmény is ütközhetnek.
- Minden alkatrész külön sérülhet és megsemmisülhet. Minden alkatrészvesztés után a megmaradt szerkezet működőképességét újra kell számítani.
- Automatikus, folyamatos, csatát meg nem állító bevetési előnézet: építési kurzor mozgatásakor frissül; áttetsző halványkék (ép), sárga (sérült), piros (elpusztuló) színezés.
- A kapitány futurisztikus, részben kiborg női karakter, aki figyelmeztet a közelgő ellenfelek irányára. A harctér és az építés egyszerre látszik.

## 2. Fizikai modell: kötelező négy pillér

A játék belső koordinátái: x = 0..31, y = 0..7; a talaj az alsó sor alatt van. A mozgás lebegőpontos pozícióval történhet, a rács a megjelenítés és az alkatrészkapcsolatok alapja. A modell determinisztikus, fix időlépéssel (javaslat: 0,02 s).

### P1 – Súly, emelés és magasság

- Minden alkatrész rendelkezzen pozitív fizikai tömeggel q\_i > 0 és előjeles effektív súllyal m\_i. A rakéta m\_i értéke lehet negatív, de q\_i mindig pozitív.
- Q = Σq\_i; W = Σm\_i. A W az emelkedési/terhelési játékérték, Q az ütközési tehetetlenséghez használt tömeg.
- Rakétás szerkezet célmagassága: H\_r = clamp(1 − W, 0, 7). Önálló csészealj: H\_s = 5. Csészealjhoz kapcsolt többi alkatrésznél prototípus: H\_s = clamp(5 − Σm\_extra, 0, 7). Több csészealj esetén egyetlen, később hangolható célmagasság-szabályt használj; ne add össze automatikusan az 5-ös értékeket.
- A magasságváltás nem teleportálás: v\_y(t+dt) = clamp(v\_y(t)+a\_y·dt,−vmax\_y,vmax\_y); y(t+dt)=y(t)+v\_y(t+dt)·dt. Az a\_y a célmagasság és az aktuális y különbségéből számítható, csillapítással.

### P2 – Sebesség

- V\_target = Σv\_i,aktív / (1 + 0,1Q). Kerék sebesség-hozzájárulása csak talajkontaktuskor aktív; rakéta és csészealj a levegőben is mozgat.
- A sebesség időben fokozatosan közelítse a célértéket; ne ugorjon azonnal. A szövetséges szerkezetek is utolérhetik egymást.
- A harctérből kilépő egységekre legyen egyértelmű despawn-szabály és naplózás.

### P3 – Teherbírás és láncomlás

- Minden alkatrész: teherbírás c\_i és külön tartósság d\_i. Talajra éréskor a megtámasztott részek súlyát az alsó érintkező alkatrészek között oszd el, helyzetük alapján.
- Prototípusban az alkatrész függőleges terhelése L\_i a fölötte, kapcsolaton keresztül ráterhelt effektív súlyok nemnegatív eredője; negatív súly csökkenti a terhelést. Ha L\_i > c\_i, az alkatrész eltörik.
- Törés után: gráf újraépítése → összefüggő komponensek → teherelosztás → mozgásképesség → újabb törés. Ismételd stabil állapotig vagy teljes pusztulásig; véges iterációs korlát: legfeljebb a kezdeti alkatrészszám + 1.
- A levált, önállóan mozgásképes komponensek külön egységként tovább működhetnek. A csak fúrókból álló, mozgásképtelen rész lezuhan; becsapódáskor sérülhet.

### P4 – Ütközés és sérülés

- Érintkező alkatrész sebzése prototípusban: D = (a\_i + 0,2Q)·(1 + 0,1|V\_rel|). A V\_rel a két szerkezet ütközési irányba eső relatív sebessége; ne az abszolút sebességeket add össze automatikusan.
- Az érintkező célalkatrész aktuális tartósságából vond le a sebzést. Nulla vagy negatív tartósságnál távolítsd el, majd futtasd a P3 szerkezeti vizsgálatot és a P1/P2 mozgási újraszámítást.
- Földet érési becsapódás: D\_land = 0,15Q·v\_y²; ezt a kontaktusban lévő alsó alkatrészek között oszd el. A teherbírási törés és a becsapódási sérülés külön ellenőrzés.
- Saját–saját, saját–ellenség és ellenség–ellenség kontaktusokra ugyanaz a rendszer vonatkozzon. Egy ütközést időlépésenként csak egyszer számolj el kontaktuspáronként.

## 3. Kezdő adatállomány – kizárólag hangolható tesztértékek

| Elem | m | q | v | a | c | d |
|---|---|---|---|---|---|---|
| Kis kerék | 2 | 2 | 4 | 1 | 10 | 8 |
| Nagy kerék | 4 | 4 | 6 | 2 | 20 | 15 |
| Kis rakéta | -4 | 4 | 7 | 3 | 5 | 6 |
| Nagy rakéta | -8 | 8 | 11 | 5 | 8 | 10 |
| Kis fúró | 5 | 5 | 0 | 10 | 6 | 12 |
| Nagy fúró | 8 | 8 | 0 | 18 | 10 | 18 |
| Csészealj | 3 | 3 | 5 | 2 | 12 | 14 |

Cooldown javaslat: kis kerék 1 s; nagy kerék 3 s; kis rakéta 3 s; nagy rakéta 6 s; kis fúró 2 s; nagy fúró 5 s; csészealj 7 s. A cooldown a beépítéskor indul. Az egyes típusok külön időzítőt kapnak.

## 4. Felhasználói felület és előnézet

- Bal felső sarok: 6×8 építőrács, jól látható alkatrészikonok. Központi rész: 32×8 harctér. Külön sáv: alkatrészek, cooldownok, kapitányjelzések és érkező hullámok.
- Irányítás alapváltozata: nyilak vagy WASD mozgatják a kurzort; 1–4 alkatrésztípus, további változatok váltógombbal; Space beépítés; Enter bevetés. A végleges billentyűk konfigurálhatók.
- Minden építési kurzormozgás (A/S/D vagy nyilak) és alkatrész-elhelyezés frissíti az automatikus előnézetet. Nem kell külön előnézetgomb. A csata és a cooldownok tovább futnak.
- A várható leszállás szimulációja a valódi fizikai kód másolatán fusson, a tényleges játékállapot módosítása nélkül. A ghost elemek halványkék/sárga/piros színűek, kb. 40/50/55% opacitással. Az alkatrészek formája és körvonala továbbra is felismerhető.
- Az előnézet a jelenlegi állapot alapján becslés: az időközben beérkező ellenfelek megváltoztathatják a tényleges eredményt. Az előnézet legyen rövid, ismétlődő, ne fedje el a harcot.

## 5. Végrehajtási lépések

### S01 | Projektindítás és állapotnapló

Feladat közérthetően: Hozd létre vagy vizsgáld át a Unity 3D projektet; rögzíts Unity-verziót, mappaszerkezetet, .gitignore-t, README-t, SKYFORGE\_PROGRESS.md-t.

Elfogadási feltétel: A projekt megnyitható, a haladási napló létezik.

Claude teendője: implementálás → célzott teszt → fájllista és eredmény → SKYFORGE\_PROGRESS.md frissítése → engedélykérés.

### S02 | Rácsok és kamera

Feladat közérthetően: Építs 6×8-as építőrácsot és 32×8-as harcteret, ortografikus oldalnézetes kamerával és állandó talajjal.

Elfogadási feltétel: A két rács helyes méretű, nincs átfedő UI.

Claude teendője: implementálás → célzott teszt → fájllista és eredmény → SKYFORGE\_PROGRESS.md frissítése → engedélykérés.

### S03 | Alkatrészadatok

Feladat közérthetően: Készíts ScriptableObject PartDefinition modellt m,q,v,a,c,d,cooldown, típus és vizuális azonosító mezőkkel; töltsd fel a 7 tesztalkatrészt.

Elfogadási feltétel: Az összes elem adatból szerkeszthető, egy mezőt foglal.

Claude teendője: implementálás → célzott teszt → fájllista és eredmény → SKYFORGE\_PROGRESS.md frissítése → engedélykérés.

### S04 | Építőrács és vezérlés

Feladat közérthetően: WASD/nyilak, típusválasztás, Space beépítés; 4-irányú csatlakozás; beépített elem nem törölhető.

Elfogadási feltétel: Kurzor mozgatható; foglalt cellára nem építhető rá.

Claude teendője: implementálás → célzott teszt → fájllista és eredmény → SKYFORGE\_PROGRESS.md frissítése → engedélykérés.

### S05 | Cooldown és gyors építés

Feladat közérthetően: Minden alkatrésztípushoz külön visszatöltési idő és vizuális kijelzés; ne legyen holtidőt okozó globális várakozás.

Elfogadási feltétel: Más alkatrész használható, amíg egy típus töltődik.

Claude teendője: implementálás → célzott teszt → fájllista és eredmény → SKYFORGE\_PROGRESS.md frissítése → engedélykérés.

### S06 | Szerkezetmodell és komponensek

Feladat közérthetően: Készíts gráfalapú Structure modellt, négyirányú kapcsolatkereséssel és szétesés utáni komponensfelismeréssel.

Elfogadási feltétel: Törlés után a részek külön komponensként felismerhetők.

Claude teendője: implementálás → célzott teszt → fájllista és eredmény → SKYFORGE\_PROGRESS.md frissítése → engedélykérés.

### S07 | Súly és emelőerő (P1)

Feladat közérthetően: Valósítsd meg Q és W összegzését, rakéta- és csészealj-célmagasságot, simított függőleges mozgást.

Elfogadási feltétel: Csészealj önmagában y=5-re áll; rakéta emel, tömeg növelése csökkenti a magasságot.

Claude teendője: implementálás → célzott teszt → fájllista és eredmény → SKYFORGE\_PROGRESS.md frissítése → engedélykérés.

### S08 | Sebesség és talajkontaktus (P2)

Feladat közérthetően: Valósítsd meg V\_target képletet, kerék földi aktiválását, rakéta/csészealj mozgását és automatikus előrehaladást.

Elfogadási feltétel: Kerék levegőben nem gyorsít; eltérő szerkezetek eltérő sebességűek.

Claude teendője: implementálás → célzott teszt → fájllista és eredmény → SKYFORGE\_PROGRESS.md frissítése → engedélykérés.

### S09 | Teherbírás (P3)

Feladat közérthetően: Számítsd ki a támaszokra jutó terhelést, törést, ismételt újraértékelést; kezeld a leváló komponenseket.

Elfogadási feltétel: Stabil szerkezet túlél, túlterhelt rész fokozatosan omlik, működésképtelen rész lezuhan.

Claude teendője: implementálás → célzott teszt → fájllista és eredmény → SKYFORGE\_PROGRESS.md frissítése → engedélykérés.

### S10 | Ledobás és landolás

Feladat közérthetően: Enter bevetés, függőleges érkezés, D\_land, talajkontaktus és mindhárom landolási kimenet.

Elfogadási feltétel: Ép / részleges / teljes pusztulás reprodukálható tesztben.

Claude teendője: implementálás → célzott teszt → fájllista és eredmény → SKYFORGE\_PROGRESS.md frissítése → engedélykérés.

### S11 | Ütközési harc (P4)

Feladat közérthetően: Valósítsd meg alkatrész-kontaktust, relatív sebességet, tartósságcsökkentést, törés utáni P1–P3 újraszámítást.

Elfogadási feltétel: Egyetlen kontaktus nem okoz duplikált sebzést; sérülés után láncomlás lehetséges.

Claude teendője: implementálás → célzott teszt → fájllista és eredmény → SKYFORGE\_PROGRESS.md frissítése → engedélykérés.

### S12 | Saját és ellenséges építmények

Feladat közérthetően: Ugyanazt a szerkezeti rendszert használd az ellenfeleknél; engedélyezd a saját–saját ütközést is.

Elfogadási feltétel: Gyors saját egység utolérhet lassabbat és mindkettő sérülhet.

Claude teendője: implementálás → célzott teszt → fájllista és eredmény → SKYFORGE\_PROGRESS.md frissítése → engedélykérés.

### S13 | Automatikus bevetési előnézet

Feladat közérthetően: Kurzor- és építésváltozásra készíts izolált fizikai szimulációt, ghost animációval és áttetsző háromszínű alkatrészállapottal.

Elfogadási feltétel: Előnézet automatikus; a valódi csata nem áll meg és nem módosul.

Claude teendője: implementálás → célzott teszt → fájllista és eredmény → SKYFORGE\_PROGRESS.md frissítése → engedélykérés.

### S14 | Több párhuzamos építmény

Feladat közérthetően: Adj több építési slotot, gyors slotváltást és egymástól független bevetést; a képernyő maradjon egyetlen nézet.

Elfogadási feltétel: Két szerkezet egymástól függetlenül épül és dobható le.

Claude teendője: implementálás → célzott teszt → fájllista és eredmény → SKYFORGE\_PROGRESS.md frissítése → engedélykérés.

### S15 | Ellenséges hullámok és kapitány

Feladat közérthetően: Készíts moduláris ellenfél-spawnert, előrejelzést, futurisztikus kapitányportrét és rövid figyelmeztetéseket.

Elfogadási feltétel: Látható, melyik irányból és mikor érkezik a következő hullám.

Claude teendője: implementálás → célzott teszt → fájllista és eredmény → SKYFORGE\_PROGRESS.md frissítése → engedélykérés.

### S16 | Perfect Build tervrajzok

Feladat közérthetően: Vezess be rácselrendezésre és alkatrésztípusokra illeszkedő recepteket, átlátható bónuszokkal.

Elfogadási feltétel: Helyes recept aktiválja a bónuszt, hibás nem.

Claude teendője: implementálás → célzott teszt → fájllista és eredmény → SKYFORGE\_PROGRESS.md frissítése → engedélykérés.

### S17 | Retrofuturisztikus megjelenés

Feladat közérthetően: Készíts elkülöníthető low-poly alkatrészeket, körvonalakat, egyszerű robbanásokat és mozgás/gyorsulásérzetet.

Elfogadási feltétel: Minden jármű alkatrészei harc közben is azonosíthatók.

Claude teendője: implementálás → célzott teszt → fájllista és eredmény → SKYFORGE\_PROGRESS.md frissítése → engedélykérés.

### S18 | Tesztelés és játszható build

Feladat közérthetően: Készíts automatikus és kézi tesztlistát, javíts kritikus hibákat, dokumentáld a buildelést és a kezelést.

Elfogadási feltétel: Unityből indítható játszható build; a fő mechanikák ellenőrizhetők.

Claude teendője: implementálás → célzott teszt → fájllista és eredmény → SKYFORGE\_PROGRESS.md frissítése → engedélykérés.

## 6. Kötelező ellenőrző esetek

- T01: Egy csészealj bevetve eléri az 5. magasságot és önállóan halad.
- T02: Egyetlen fúró nem indul el önállóan.
- T03: Kerék + túl sok fúró rakéta nélkül: túlterhelés és részleges vagy teljes omlás.
- T04: Ugyanaz a szerkezet megfelelő rakétával: csökken a terhelés, túlélhet.
- T05: Egy mozgási alkatrész kilövése után újraszámítás, zuhanás és másodlagos törés.
- T06: Két saját jármű utoléri egymást és ütközési sebzést kap.
- T07: Ghost előnézet közben az ellenfelek tovább mozognak, az előnézet nem fogyaszt cooldown-t.
- T08: Azonos bemenettel és fix időlépéssel azonos fizikai eredmény.
- T09: A széteső jármű működő részei továbbhaladnak, a mozgásképtelenek nem.
- T10: Minden alkatrész és törésállapot látható, a 32×8 harctér teljes egészében követhető.

## 7. Nyitott, de prototípusban kezelhető döntések

- A pontos billentyűkiosztás, az építési slotok száma és a Perfect Build receptek még finomhangolhatók.
- A teherelosztás oldalsó kapcsolatoknál és több támasznál kezdetben egyszerűsített; később nyomatékszámítás bővítheti.
- A több csészealj magasságmodellje és a magasságstabilizálás gyorsulása tesztelendő.
- A pályák vagy végtelen túlélés, valamint a hosszú távú fejlődés rendszere még nincs véglegesítve.
- A megadott fizikai képletek játékszabályok, nem valósághű mérnöki számítások; a paramétereket teszteléssel kell kiegyensúlyozni.

## 8. Visszatérés később – másolható utasítás Claude-nak

„A PROJECT: SKYFORGE specifikáció szerint dolgozunk. Nézd meg a SKYFORGE\_PROGRESS.md fájlt. Most kizárólag az S\_\_ lépést hajtsd végre. Ne módosíts más funkciót indokolatlanul. A végén sorold fel a fájlokat, a teszteket és az eredményt, frissítsd a naplót, majd kérj engedélyt a következő lépésre.”

Ha új beszélgetésben folytatod, add át ezt a dokumentumot, a Unity-projektet és a legfrissebb SKYFORGE\_PROGRESS.md fájlt. A dokumentum önmagában specifikáció, de nem tartalmazza a később ténylegesen elkészült kód állapotát.
