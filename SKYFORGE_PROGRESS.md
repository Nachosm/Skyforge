# SKYFORGE – haladási napló

Specifikáció: [Docs/SKYFORGE_SPEC.md](Docs/SKYFORGE_SPEC.md) · Körönként egy Sxx lépés, a következőhöz mindig engedély kell. Minden kész lépés külön commit.

**Következő lépés:** S18 – Tesztelés és játszható build (engedélyre vár)

## Állapot

| Lépés | Tárgy | Státusz | Dátum |
|---|---|---|---|
| S01 | Projektindítás és állapotnapló | DONE | 2026-12-26 |
| S02 | Rácsok és kamera | DONE | 2026-12-26 |
| S03 | Alkatrészadatok | DONE | 2026-12-26 |
| S04 | Építőrács és vezérlés | DONE | 2026-12-26 |
| S05 | Cooldown és gyors építés | DONE | 2026-12-26 |
| S06 | Szerkezetmodell és komponensek | DONE | 2026-12-26 |
| S07 | Súly és emelőerő (P1) | DONE | 2026-12-26 |
| S08 | Sebesség és talajkontaktus (P2) | DONE | 2026-12-26 |
| S09 | Teherbírás (P3) | DONE | 2026-12-26 |
| S10 | Ledobás és landolás | DONE | 2026-12-26 |
| S11 | Ütközési harc (P4) | DONE | 2026-12-26 |
| S12 | Saját és ellenséges építmények | DONE | 2026-12-26 |
| S13 | Automatikus bevetési előnézet | DONE | 2026-12-26 |
| S14 | Több párhuzamos építmény | DONE | 2026-12-26 |
| S15 | Ellenséges hullámok és kapitány | DONE | 2026-12-26 |
| S16 | Perfect Build tervrajzok | DONE | 2026-12-26 |
| S17 | Retrofuturisztikus megjelenés | DONE | 2026-12-26 |
| S18 | Tesztelés és játszható build | TODO | |

## Eldöntött kérdések

A specifikáció hiányosságainak pótlása. A felhasználó 2026-12-26-án elfogadta; az értékek hangolandók.

| Kérdés | Döntés | Lépés |
|---|---|---|
| Esési sebesség | Legfeljebb kb. 4 mező/s (hangolandó). 5-nél a magában landoló nagy kerék már összetörne: 0,15·4·25 = 15 = d. | S07, S10 |
| Magas szerkezet kilógása a harctérből | A célmagasság úgy korlátozott, hogy a szerkezet teteje se menjen a 7. sor fölé. | S07 |
| Vereség | A harctéren áttörő ellenfél az anyahajót sebzi; 0 életerőnél vége a játéknak. Az életerő értéke hangolandó. | S12, S15 |
| Hangok | Alap hangeffektek az S17 részeként. | S17 |
| Fizika | Saját, fix időlépésű C# szimuláció a `Skyforge.Core`-ban, a Unity beépített fizikája nélkül. | S06-tól |
| Assetek | Csak ingyenesek, akkor letöltve, amikor egy lépéshez kellenek. A forrás és a licenc a `CREDITS.md`-be kerül. | főleg S17 |
| Kapcsolódás építéskor | Az első alkatrész bármelyik oszlopba eshet, a többi csak oda, ahol oldalával meglévőhöz ér; üres oszlop nem hagyható ki. Claude alapértéke, hangolandó. | S04 |
| Építőrács mérete | 7 × 8 a specifikáció 6 × 8-a helyett, hogy mind a 7 alkatrész elférjen fölötte. A felhasználó döntése. | S04, S05 után |
| Választósáv | Az építőrács fölött, mezőnyi méretű alkatrészekkel; pontosan annyi alkatrész választható, ahány oszlopa van a rácsnak. A cooldown az alkatrészen, a kiválasztott alatt lefelé mutató nyíl. A felhasználó döntése. | S04, S05 után |
| Irányítás | Két szakasz: a nyilak alkatrészt választanak, Space leereszti; ezután a nyilak oszlopról oszlopra viszik, Space ledobja az oszlop legalsó szabad mezőjébe. A magasság nem választható. A felhasználó döntése, felülírja a specifikáció 4. fejezetét. A fel nyíl (visszatétel) Claude kiegészítése. | S10 után |
| Több csészealj | Minden csészealj a saját súlyát tartja, a célmagasság ettől nem nő: 5 − a többi alkatrész súlya. Claude alapértéke, hangolandó. | S07 |
| Zuhanás emelőerő nélkül | Ha a célmagasság 0, a szerkezet csillapítás nélkül esik (10 mező/s², legfeljebb 4 mező/s). A simított beállás a talaj előtt lefékezné, és a becsapódási sebzés mindig 0 lenne. Claude alapértéke, hangolandó. | S07, S10 |
| Kerék talajkontaktusa | Csak a talajon álló szerkezet legalsó sorában lévő kerék hajt. Claude alapértéke, hangolandó. | S08 |
| Kilépés a harctérről | Az egység akkor törlődik, ha a haladási irányában teljesen elhagyta a harcteret; ez a naplóba kerül. A túloldalról érkező egység és a mozgásképtelen roncs nem törlődik. Claude alapértéke. | S08 |
| Teherelosztás | A legalsó sor támaszkodik a talajra. Minden alkatrész a talajhoz vezető legrövidebb kapcsolati utakon, egyenlően adja tovább a súlyát; így az oldalt kilógó elem is terhel. A repülő szerkezet nincs terhelve. Claude alapértéke, hangolandó. | S09 |
| Omlás üteme | Időlépésenként egy töréshullám; a leváló részek leesnek, és földet éréskor újra ellenőrzi őket a játék. Minden hullám legalább egy alkatrészt elpusztít, ezért külön iterációs korlát nem kell. Claude alapértéke. | S09 |
| Ledobás sebessége | A bevetett szerkezet kb. fél másodperc alatt ér a talajra (a felhasználó kérése: a csatánál gyorsabb legyen), a csata tempójától függetlenül. Legfeljebb 20 mező/s-mal ereszkedik, és a talaj előtt 2,5 mező/s-ra fékez, így a becsapódási sebzés nem nő. A leváló vagy lelőtt részek 4 mező/s-ig gyorsulva zuhannak, a csata tempójában. A számok hangolandók. | S10, S13 |
| Gyenge emelőerő | A felszálláshoz gyenge rakéta vagy csészealj is lassítja az esést (legkisebb szorzó 0,3), így a T04 szerint megmentheti a szerkezetet. Claude alapértéke, hangolandó. | S10 |
| Ledobás iránya | A szerkezet az építés helyéről függőlegesen ereszkedik; a hajtása a földet éréskor vagy a repülési magasság elérésekor indul. | S10 |
| Ütközés utáni mozgás | Az egységek lendületmegmaradással szétpattannak (rugalmasság 0,3, legalább 1 mező/s), majd hajtásuk újra egymásnak viszi őket. Egy érintkezés így csak egyszer sebez, és az egységek nem haladnak át egymáson. Claude alapértéke, hangolandó. | S11 |
| Anyahajó életereje | 50 (a felhasználó döntése). Az áttörő ellenfél annyit sebez, amennyi a megmaradt tömege (Q); ez Claude alapértéke, hangolandó. | S12, S17 után |
| Pályák és hullámok | Öt pálya 6, 8, 8, 8 és 8 hullámmal (a pályák száma a felhasználó döntése): Peremváros, Vörös sivatag, Jéghold, Viharöv, Acélbolygó. Mindegyik az elejétől választható. A nehézség az ellenséges építmények méretétől, számától és a tempótól függ. Minden a `Data/Levels` assetekben hangolható. | S17 után |
| Alkatrészkészletek | Összesen 16 alkatrész; minden pályán más 7 használható, oszloponként egy (a felhasználó döntése). Az összeállítás és az értékek Claude alapértékei, hangolandók. | S17 után |
| Páncél típus | Új alkatrésztípus: nem hajt és nem emel, csak véd. A magában maradó páncél mozgásképtelen, ezért megsemmisül. | S17 után |
| Szünetek | Az 1. pályán 2, a többin 3 hullámonként, amint elfogytak az ellenfelek, 30 valós másodperc; ilyenkor a kapitány beszél. A szünet a felhasználó döntése, a gyakoriság és a hossz Claude alapértéke, hangolandó. | S17 után |
| Pálya mozgása | A talaj, a harctér oszlopvonalai és a háttér folyamatosan balra mozognak, teljes tempónál 5 mező/s-mal (a felhasználó döntése). Ez látvány: a szimulációt nem befolyásolja. | S17 után |
| Jutalmak | A hullámokkal érkező ládák, amelyeket saját jármű érintése szed fel (a felhasználó döntése). Javítókészlet: +25 életerő az anyahajónak. Gyors gyártás: 15 másodpercig 2,5-szer gyorsabb cooldown. Ellenfél nem szedi fel, a bal szélen elvész. A számok Claude alapértékei, hangolandók. | S17 után |
| Az ellenfelek iránya | Minden ellenfél jobbról jön; a figyelmeztetés a talajt és a levegőt különbözteti meg. A jelzés 10 valós másodperccel előbb indul. Claude alapértéke, hangolandó. | S15 |
| Perfect Build szabálya | Az egész szerkezetnek pontosan a rajz szerint kell állnia: hiányzó, fölösleges vagy tükrözött alkatrésszel nincs bónusz. A rácson elfoglalt hely és az alkatrészek mérete nem számít. Claude alapértéke, hangolandó. | S16 |
| Perfect Build bónuszok | Kosfej +50% támadás, Páncélkocsi +60% tartósság, Légi lándzsa +40% sebesség, Üstökös +25% sebesség és támadás, Bástya +70% tartósság, Rohampajzs +50% sebesség. Pályánként az első négy olyan rajz érhető el, amely az ottani alkatrészekből megépíthető. A bónusz bevetéskor kerül minden alkatrészre, és széteséskor is megmarad. Claude alapértéke, hangolandó. | S16 |
| Csata tempója | Az 1. pálya 2,5-szer lassabban indul (0,4), és a pálya során gyorsul (a felhasználó döntése). Pályánként: 0,40→0,65, 0,43→0,75, 0,45→0,80, 0,46→0,85 és 0,48→0,90, 4–5 perc alatt. Az építés, a cooldownok és a szünetek valós időben futnak. A számok Claude alapértékei, hangolandók. | S13, S17 után |
| Mozgásképtelen egység | A talajon rekedt egység, amelyet semmi sem hajt, megsemmisül (a felhasználó döntése), saját és ellenséges egyaránt. Fél másodperc játékidő után tűnik el (Claude alapértéke, hangolandó). A még mozgó jármű hajtás nélküli alkatrészei, például a fúrók, megmaradnak. | S14 |
| Építési helyek száma | 3. Tab vagy le nyíl vált; a cooldownok közösek, a leeresztett alkatrész váltáskor a kézben marad. Claude alapértéke, hangolandó. | S14 |

## Napló

### S01 – Projektindítás és állapotnapló

**DONE, 2026-12-26**

Változtatások:
- Rögzített Unity-verzió: 6000.3.2f1 (URP 17.3.0, Input System 1.17.0). A `.gitignore` már korábban elkészült.
- Mappaszerkezet az `Assets/Skyforge` alatt; `Skyforge.Core` (Unity-független) és `Skyforge.Tests.EditMode` assembly.
- `GameRules`: a két rács mérete és a 0,02 s-os időlépés.
- README, haladási napló, a specifikáció Markdown-változata.
- A termék neve a Project Settingsben `My project (1)` helyett `Skyforge`.

Tesztek: a projekt parancssorból (batchmode) megnyílt és hiba nélkül lefordult; EditMode 3/3 sikeres (`ProjectSetupTests`). Az Editor grafikus felületén még nem ellenőrzött.

Ismert hibák: nincs.

Megjegyzés: a régi `My project (1).slnx` a gépen maradt, de már nem használt; a Unity `Skyforge.slnx` néven hozott létre újat. A git egyiket sem követi.

### S02 – Rácsok és kamera

**DONE, 2026-12-26**

Változtatások:
- `Assets/Skyforge/Scenes/Battle.unity`: az új fő jelenet a két ráccsal, a talajjal, a fénnyel és a kamerával. A build listájában a `SampleScene` helyére került; a `SampleScene` fájl megmaradt.
- `ScreenLayout`, `Area` (Core): az egyetlen nézet felosztása. 1 mező = 1 egység, a harctér (0, 0) mezője a világ origója, a talaj felszíne y = −0,5.
- `GridView`: rács kirajzolása; a helyi (x, y) koordináta a mező középpontja.
- `CameraFitter`: ortografikus oldalnézet, amely a képarányhoz igazodva a teljes nézetet mutatja.
- Az építőrács melletti 25 × 8 egységnyi `Info` terület az alkatrészeknek, cooldownoknak és kapitányjelzéseknek van fenntartva.
- A színek, vonalvastagság és térközök hangolandók.

Tesztek: EditMode 14/14 sikeres (rácsméretek, átfedésmentesség, talaj, kamera 16:9, 16:10, 4:3 és 21:9 képarányon). Renderelt kép átnézve 16:9, 4:3 és 21:9 képarányon. Az Editorban Play módban még nem ellenőrzött.

Ismert hibák: nincs. 16:9-nél szélesebb képernyőn a nézet középen marad, ezért az építőrács nem ér ki a képernyő bal széléig.

### S03 – Alkatrészadatok

**DONE, 2026-12-26**

Változtatások:
- `PartDefinition` (ScriptableObject): név, típus, vizuális azonosító, m, q, v, a, c, d és cooldown. Új alkatrész: *Create → Skyforge → Part Definition*.
- `PartType`, `PartStats` (Core): ugyanezek az értékek a szimuláció számára, a Unitytől függetlenül.
- `Assets/Skyforge/Data/Parts`: a 7 tesztalkatrész a specifikáció 3. fejezetének értékeivel. Mind hangolandó.
- Minden alkatrész egy mezőt foglal, ezért a modellben nincs méretmező.

Tesztek: EditMode 22/22 sikeres. A tesztek a szabályokat ellenőrzik, a konkrét számokat nem, így a hangolás nem töri el őket. A kezdőértékek egyszeri összevetése a specifikációval: mind egyezik. Az Inspectorban még nem ellenőrzött.

Ismert hibák: nincs.

### S04 – Építőrács és vezérlés

**DONE, 2026-12-26**

Változtatások:
- `GridCell`, `BuildGrid` (Core): a rács tartalma és a beépítés szabályai. Eltávolító művelet nincs, mert a beépített elem nem vehető vissza.
- `BuildController`: kurzor (WASD/nyilak), típusválasztás (1–4), méretváltás (Q), beépítés (Space). A kiosztás a `SkyforgeControls.inputactions` fájlban módosítható.
- `PartSelector`, `PartCatalog`: a választható alkatrészek; típusonként az utoljára használt méret marad kiválasztva.
- `PartPalette`, `PartSlotView`: választósáv az `Info` területen. `CursorView`: zöld keret, ha a mezőre lehet építeni, piros, ha nem.
- `PartVisualLibrary` és 7 prefab: egyszerű formák, vizuális azonosító alapján. A végleges megjelenés az S17-ben készül; akkor elég a prefabokat cserélni.

Tesztek: EditMode 37/37, PlayMode 4/4 sikeres. A PlayMode tesztek a Battle jelenetet szimulált billentyűzettel vezérlik. Renderelt kép átnézve. Valódi billentyűzettel az Editorban még nem ellenőrzött.

Ismert hibák: nincs. A billentyűk felirata a képernyőn rögzített szöveg, a kiosztás módosítását nem követi. A kurzor lenyomásonként egy mezőt lép, nyomva tartásra nem ismétel.

### S05 – Cooldown és gyors építés

**DONE, 2026-12-26**

Változtatások:
- `Cooldown` (Core): egy alkatrész visszatöltési időzítője.
- `BuildController`: mind a 7 alkatrésznek külön időzítője van, a kis és nagy változatnak is. Csak a sikeres beépítés indítja el; közös várakozás nincs.
- `PartSlotView`, `PartPalette`: a töltődő alkatrészt lefelé fogyó árnyék takarja, rajta a hátralévő másodpercek felfelé kerekítve.
- `CursorView`: új, sárga állapot, ha a mező jó, de a kiválasztott alkatrész még töltődik.

Tesztek: EditMode 40/40, PlayMode 6/6 sikeres. Renderelt kép átnézve. Valódi billentyűzettel az Editorban még nem ellenőrzött.

Ismert hibák: nincs.

### Módosítás az S05 után – választósáv és irányítás

**DONE, 2026-12-26**, a felhasználó kérésére. Az S02, S04 és S05 bejegyzéseiben szereplő 6 oszlopos rácsot, oldalsó választósávot és 1–4/Q billentyűket ez váltja fel.

Változtatások:
- `GameRules.BuildColumns`: 7. `ScreenLayout`: új `Palette` terület az építőrács fölött; a térközök igazítva, a teljes nézet továbbra is 16:9.
- `PartPalette`, `PartSlotView`: mezőnyi méretű alkatrészek az oszlopok fölött, alattuk nyíl; a kiválasztott neve a sáv mellett olvasható.
- `PartSelector`, `BuildController`, `SkyforgeControls.inputactions`: váltás bal/jobb nyíllal, a sor végén körbefordul.
- A kurzor kezdőmezője a középső oszlop, (3, 0).

Tesztek: EditMode 43/43, PlayMode 7/7 sikeres. Renderelt kép átnézve 16:9 és 4:3 képarányon.

Ismert hibák: nincs.

### S06 – Szerkezetmodell és komponensek

**DONE, 2026-12-26**

Változtatások:
- `Structure` (Core): alkatrészek gráfja négyirányú szomszédsággal; alkatrész eltávolítása és az összefüggő részek (`FindComponents`) külön szerkezetként.
- `StructurePart` (Core): egy alkatrész helye és értékei. Széteséskor ugyanaz a példány kerül át az új részbe, így az állapota és a megjelenítése követhető marad.
- `BuildGrid.CreateStructure`: az építőrács tartalma szerkezetként, a rács módosítása nélkül. A bevetés (S10) fogja használni.
- Az alkatrészek sorrendje mindig alulról fölfelé, balról jobbra halad, az építés sorrendjétől függetlenül. Ez a T08 (azonos eredmény) előfeltétele.

Tesztek: EditMode 54/54, PlayMode 7/7 sikeres. A képernyőn nincs látható változás.

Ismert hibák: nincs.

### S07 – Súly és emelőerő (P1)

**DONE, 2026-12-26**

Változtatások:
- `Structure.TotalMass`: az össztömeg (Q).
- `Lift.TargetHeight` (Core): az összsúlyból (W) számolt célmagasság rakétára és csészealjra. A szerkezet teteje nem kerül a legfelső sor fölé.
- `VerticalMotion` (Core): simított, túllendülés nélküli függőleges mozgás; legfeljebb 4 mező/s mindkét irányban. Emelőerő nélkül zuhanás a talajig.
- `TestParts`: a specifikáció kezdőértékei a tesztekhez, a hangolható assetektől függetlenül.

Tesztek: EditMode 76/76, PlayMode 7/7 sikeres. A magasságra vonatkozó elfogadási feltétel teljesül: a magányos csészealj y = 5-re áll be, a rakéta emel, a nagyobb tömeg csökkenti a magasságot. A képernyőn nincs látható változás.

Ismert hibák: nincs.

### S08 – Sebesség és talajkontaktus (P2)

**DONE, 2026-12-26**

Változtatások:
- `Drive` (Core): a végsebesség képlete és a fokozatos gyorsulás (4 mező/s², hangolandó).
- `BattleUnit` (Core): egy önállóan mozgó szerkezet helye, magassága, sebessége és haladási iránya.
- `BattleSimulation` (Core): a harctér összes egysége fix időlépéssel; a kilépő egységek törlése és naplózása.
- `Structure`: befoglaló sorok és oszlopok. `VerticalMotion.IsOnGround`: talajkontaktus.

Tesztek: EditMode 95/95, PlayMode 7/7 sikeres. Köztük a T01 (a csészealj eléri az 5. szintet és halad) és a T02 (a magányos fúró nem indul el). A képernyőn nincs látható változás.

Ismert hibák: nincs. Az egységek még áthaladnak egymáson, az ütközés az S11-ben készül. A kilépések naplója a Unity Console-ban az S10-től jelenik meg, amikor a szimuláció bekerül a jelenetbe.

### S09 – Teherbírás (P3)

**DONE, 2026-12-26**

Változtatások:
- `StructuralLoad` (Core): az alkatrészekre jutó terhelés és a túlterhelt alkatrészek. A rakéta negatív súlya csökkenti az alatta lévők terhelését.
- `BattleUnit.BreakApart`: a megsemmisült alkatrészek eltávolítása; a megmaradt részek külön egységként, a helyükről és a sebességükkel folytatják.
- `BattleSimulation`: a talajon álló egységek ellenőrzése minden időlépésben, a törések naplózása.

Tesztek: EditMode 108/108, PlayMode 7/7 sikeres. Köztük a T03 (túl sok fúró: omlás), a T04 (rakétával túléli), a T05 zuhanás része és a T09 (a működő rész továbbhalad). A képernyőn nincs látható változás.

Ismert hibák: nincs. Korlát: a leváló részek egymáson áthaladva esnek a talajig, mert ütközés csak az S11-től van. Ugyancsak ott készül el a T05 kilövés és másodlagos törés része.

### S10 – Ledobás és landolás

**DONE, 2026-12-26**

Változtatások:
- `Landing` (Core): D_land = 0,15 · Q · v², elosztva a talajt érő alkatrészek között. `StructurePart.Durability`: aktuális tartósság.
- `BattleUnit.Drop`, `VerticalMotion`, `Lift.FallFactor`: fékezett, függőleges ledobás; a becsapódás sebessége.
- `BattleSimulation`: a becsapódás és a túlterhelés külön ellenőrzése, naplózással.
- `BattleRunner`: a szimuláció futtatása a jelenetben, az alkatrészek mozgatása és az elpusztultak eltüntetése. A napló a Unity Console-ban olvasható.
- `BuildController`: Enter bevetés; utána az építőrács kiürül, a cooldownok futnak tovább.

Tesztek: EditMode 120/120, PlayMode 8/8 sikeres. Mindhárom kimenet reprodukálható: ép (kis kerék + kis fúró), részleges (kerék + 2 fúró + kerék egy oszlopban), teljes pusztulás (kis kerék + 2 nagy fúró). A T04 landolással együtt is teljesül. Renderelt kép átnézve, még a függőleges ereszkedés javítása előtt.

Ismert hibák: nincs. Korlátok: a sérült alkatrész egyelőre nem különbözik az éptől (S17); az egységek áthaladnak egymáson (S11).

### Módosítás az S10 után – oszlopos építés és gyorsabb ledobás

**DONE, 2026-12-26**, a felhasználó kérésére. Az S04, S05 és S10 bejegyzéseiben szereplő WASD-kurzort, sárga kurzorállapotot és lassú ereszkedést ez váltja fel.

Változtatások:
- `BuildGrid`: az alkatrész oszlopba esik (`TryDrop`), mindig a legalsó szabad mezőbe.
- `BuildController`: választás és mozgatás két szakaszban; töltődő alkatrész nem ereszthető le. Az esés rövid animáció.
- `CursorView`: a keret a becsapódás helyét mutatja, csak leeresztett alkatrésznél látszik.
- `VerticalMotion.Descend`: gyors ereszkedés fékezéssel; a `ScreenLayout` helyet ad a leeresztett alkatrésznek.

Tesztek: EditMode 116/116, PlayMode 8/8 sikeres. Renderelt kép átnézve.

Ismert hibák: nincs.

### S11 – Ütközési harc (P4)

**DONE, 2026-12-26**

Változtatások:
- `Collision` (Core): az érintkező alkatrészpárok kölcsönös sebzése, D = (a + 0,2 · Q) · (1 + 0,1 · |V_rel|), és az egységek szétpattanása. Vízszintes és függőleges ütközés is van, így a ledobott szerkezet az alatta lévőt is sebzi.
- `BattleSimulation`: minden egységpár időlépésenként egyszer; a megsemmisült alkatrészek után a P1–P3 szabályok a megmaradt részekre újra érvényesülnek.
- `BattleUnit`, `VerticalMotion`: előjeles sebesség, alkatrészek helye, eltolás.

Tesztek: EditMode 126/126, PlayMode 8/8 sikeres. Köztük a T05 (kilőtt rakéta, zuhanás, másodlagos törés), a T06 (két saját jármű ütközése) és a T08 ütközésekkel is.

Ismert hibák: nincs. Korlátok: a jelenetben még nincs ellenfél (S12, S15), ütközés egyelőre saját egységek között látható. A sérülés mértéke a képernyőn nem látszik (S17), az ütközések és törések a Unity Console-ban követhetők. A talajon álló egység tetejére eső másik ismétlődően pattog és sebez, amíg valamelyik el nem törik vagy el nem mozdul.

### S12 – Saját és ellenséges építmények

**DONE, 2026-12-26**

Változtatások:
- `EnemyDesign`, `Data/Enemies`: három ellenfélterv a játékos alkatrészeiből (fúrós kocsi, szállító, légi támadó). Új terv: *Create → Skyforge → Enemy Design*; jobbra nézve kell megadni, a játék tükrözi.
- `EnemySpawner`, `BattleUnit.Arrive`: az ellenfelek a képernyő jobb szélén kívülről érkeznek, ugyanabban a szimulációban, ugyanazokkal a szabályokkal.
- `PartVisual`: az ellenfelek balra néznek, és vörös az alaplapjuk.
- `Mothership`, `BattleStatusView`: az anyahajó életereje, a játék vége és az újrakezdés (R).

Tesztek: EditMode 131/131, PlayMode 10/10 sikeres. A saját–saját ütközést (T06) az S11 tesztje fedi le. Renderelt kép átnézve.

Ismert hibák: nincs. Korlát: a hajtás nélkül maradt fúró roncsként a helyén marad és elzárja az utat, amíg össze nem törik; az ellenfelek egymással is ütközhetnek (a specifikáció P4 pontja szerint).

### Módosítás az S12 után – lassabb, gyorsuló csata és gyorsabb ledobás

**DONE, 2026-12-26**, a felhasználó kérésére.

Változtatások:
- `GamePace` (Core): a csata tempója az eltelt idő szerint; itt hangolható a kezdő és a végső sebesség és a gyorsulás hossza.
- `BattleRunner`: a csata lassítva, a ledobás valós időben fut (`StepBattle`, `StepDrops`). A fix időlépés és a sebzések nem változtak. A látvány az időlépések között simított, így a lassú mozgás sem akadozik.
- `EnemySpawner`: az ellenfelek érkezése is a csata tempóját követi.

### S13 – Automatikus bevetési előnézet

**DONE, 2026-12-26**

Változtatások:
- `LandingPreview` (Core): a harctér másolatán lefuttatja a valódi szimulációt, és alkatrészenként megadja a mozgást és a várható állapotot. `Clone` metódusok a szimulációs osztályokon.
- `LandingPreviewView`: ismétlődő, áttetsző előnézet; halványkék (ép, 40%), sárga (sérült, 50%), piros (elpusztul, 55%). Kb. 3 másodpercenként újraszámol a csata aktuális állásából.
- `BuildController`: az előnézet minden leeresztéskor, mozgatáskor, beépítéskor és bevetéskor frissül, a leeresztett alkatrészt is beleszámítva.

Tesztek (a tempómódosítással együtt): EditMode 137/137, PlayMode 12/12 sikeres. Köztük a T07: az előnézet nem módosítja a csatát, és nem fogyaszt cooldownt. Renderelt kép átnézve.

Ismert hibák: nincs. Az előnézet becslés: a közben érkező ellenfeleket nem látja előre.

### Módosítás az S13 után – mozgásképtelen egységek

**DONE, 2026-12-26**, a felhasználó kérésére. Az S12 korlátja (az útban maradó roncs) megszűnt.

- `BattleUnit.IsStranded`, `BattleSimulation`: a mozgásképtelen egység megsemmisül, és ez a naplóba kerül. Az előnézet is ezzel számol, az ilyen szerkezetet pirosan mutatja.

### S14 – Több párhuzamos építmény

**DONE, 2026-12-26**

Változtatások:
- `BuildSlot`: egy önállóan épülő szerkezet rácsa és látványa. `BuildController`: három hely, váltás, a szerkesztett hely bevetése a többi érintése nélkül.
- `BuildSlotsView`: a három hely kicsinyített képe az építőrács mellett; a szerkesztett hely kerete zöld, a tartalma a nagy rácson van.

Tesztek (a fenti módosítással együtt): EditMode 141/141, PlayMode 14/14 sikeres. Renderelt kép átnézve.

Ismert hibák: nincs.

### S15 – Ellenséges hullámok és kapitány

**DONE, 2026-12-26**

Változtatások:
- `WaveSchedule` (Core), `WavePlan`, `Data/WavePlan.asset`: az Inspectorban szerkeszthető hullámterv. Az `EnemySpawner` ezt követi, az ideiglenes ütem megszűnt.
- `WaveForecastView`: a következő hullám sorszáma és a hátralévő másodpercek; a harctér jobb szélén villogó nyilak az érkezés magasságában.
- `CaptainView`: a kapitány portréja és rövid üzenetei: melyik irányból, a talajon vagy a levegőben, milyen ellenfelek jönnek; áttörésnél és kritikus állapotnál is szól.
- A portré saját rajz, forrása a `Docs/Art/captain.svg`; külső licenc nem kell hozzá.
- Új ellenfélterv: ostromkocsi.

Tesztek: EditMode 145/145, PlayMode 16/16 sikeres. Renderelt kép átnézve.

Ismert hibák: nincs. Megfigyelés a hangoláshoz: védekezés nélkül az anyahajó a 4. hullám áttörésekor pusztul el.

### S16 – Perfect Build tervrajzok

**DONE, 2026-12-26**

Változtatások:
- `Blueprint` (Core): elrendezés és típusok egyeztetése, a bónusz alkalmazása.
- `BlueprintDefinition`, `BlueprintBook`, `Data/Blueprints`: négy szerkeszthető tervrajz. Új: *Create → Skyforge → Blueprint*, majd fel kell venni a `BlueprintBook` listájába.
- `BlueprintListView`: a rajzok kis ábrával, névvel és bónusszal mindig láthatók; a teljesülő rajz zöld kiemelést kap, már a leeresztett alkatrésszel is.
- `BuildController`: bevetéskor a bónusz alkalmazása, a kapitány jelzi. Az előnézet is a bónusszal számol.

Tesztek: EditMode 157/157, PlayMode 18/18 sikeres. Köztük: a helyes építés aktiválja a bónuszt, a rossz elrendezés nem; mind a négy rajz megépíthető, és kis alkatrészekből is épen landol. Renderelt kép átnézve.

Ismert hibák: nincs. A tervrajzok ábrái kicsik; az S17-ben nagyíthatók.

### S17 – Retrofuturisztikus megjelenés

**DONE, 2026-12-26**

Változtatások:
- Alkatrészek: a 7 prefab új, low-poly formát kapott; a nagy változatok nemcsak méretben, részletekben is eltérnek. Minden alkatrész körül sötét körvonal van (`Skyforge/Outline` árnyaló).
- `PartVisual`: a kerék és a fúró forog, a rakéta lángja a sebességgel nő; a sérült alkatrészen csík mutatja a megmaradt tartósságot.
- `BattleEffects`, `ShardBurst`, `CameraShake`: szikrák találatkor, robbanás megsemmisüléskor, gyenge kamerarázkódás. A harctérről kilépő egység nem robban.
- `ScrollingLayer`: lassan balra úszó csillagok, hegyek és város, a csata tempójában; ez érzékelteti az anyahajó haladását. A talaj áll, mert a járművek ahhoz képest mozognak.
- `SoundPlayer`: 10 rövid retro hangeffekt; M némít.
- Audiowide betűtípus (SIL OFL), nagyobb tervrajzábrák. Források: `CREDITS.md`.
- A modellek, háttérképek és hangok saját készítésűek; a betűtípuson kívül más nem lett letöltve.

Tesztek: EditMode 161/161, PlayMode 20/20 sikeres, köztük a T10 (sérülés és megsemmisülés láthatósága). Renderelt kép átnézve; a robbanás felvillanása utána lett kisebbre véve. A hangokat Claude nem tudta meghallgatni.

Ismert hibák: nincs. A hangerők, színek és effektméretek hangolandók.

### Módosítás az S17 után – zene, beszélő kapitány, szünetek, 20 hullám, mozgó pálya, anyahajó

**DONE, 2026-12-26**, a felhasználó kérésére. Az S15 ismétlődő, végtelen hullámtervét ez váltja fel.

Változtatások:
- `MusicPlayer`: négy saját szintetizált szám, a nyugodttól a feszültig, áttűnéssel. Mindegyik háromszor ismétlődik, kb. 1,5–2 percenként jön a következő; a kapitány beszéde alatt lehalkul.
- `CaptainView`: 14 kimondott magyar mondat robotikus, lágy női hangon; a hullámoknál a felirat az ellenfeleket is felsorolja. Forrás: `CREDITS.md`.
- `WaveSchedule`: véges terv, szünetek, győzelem. Új záró ellenfél: zászlóhajó.
- `BattleRunner.TravelledDistance`, `ScrollingLayer`, `ScrollingGrid`: mozgó talaj, rács és háttér. A saját kerekek a talajhoz képest forognak.
- `MothershipView`, `Prefabs/Mothership`: az anyahajó animált modellje az építőrács mellett: lebeg, villog, lángol, és áttöréskor megrázkódik. Az építési helyek kisebbek lettek.
- Az M minden hangot némít.

Tesztek: EditMode 164/164, PlayMode 23/23 sikeres. Renderelt kép átnézve a szünetről és a győzelemről. A zenét és a beszédet Claude nem tudta meghallgatni, és a 20 hullám nehézsége nincs végigjátszva.

Ismert hibák: nincs.

### Módosítás az S17 után – menü, három pálya, többszintes ellenfelek, jutalmak

**DONE, 2026-12-26**, a felhasználó kérésére. A korábbi egyetlen, 20 hullámos tervet ez váltja fel.

Változtatások:
- `Menu` jelenet (a játék ezzel indul), `MenuView`, `MainMenu`: pályaválasztás, beállítások, kilépés; billentyűzettel és egérrel.
- `PauseMenu`: Escape megállítja a csatát; onnan is elérhetők a beállítások, az újrakezdés és a főmenü.
- `AudioLevels`, `SettingsPage`: külön hangerő a teljes hangnak, a zenének, az effekteknek és a kapitánynak; mentve maradnak.
- `LevelDefinition`, `LevelList`, `Data/Levels`, `LevelLook`: három pálya saját hullámokkal, tempóval és színekkel. A teljesített pályák mentve maradnak.
- Új, többszintes ellenfelek: harci torony (3 szint), légi erőd, bombázó, ostromtorony (4 szint), kolosszus (5 szint).
- `Pickup` (Core), `SupplyController`: javítókészlet és gyors gyártás. Öt új vagy újra felvett kapitánymondat.

Tesztek: EditMode 171/171, PlayMode 30/30 sikeres. Renderelt kép átnézve.

Nehézségpróba egyszerű, mindig ugyanazt a két járművet bevető szimulált játékossal (egyszeri, nem része a teszteknek), az anyahajó végső életereje:

| Bevetés | 1. pálya | 2. pálya | 3. pálya |
|---|---|---|---|
| 6,5 másodpercenként | 100 | 87 | 17 |
| 10 másodpercenként | 100 | 80 | vereség |
| 15 másodpercenként | 66 | vereség | vereség |

Ismert hibák: nincs. Ember még nem játszotta végig a pályákat.

### Javítások a menü után

**DONE, 2026-12-26**, a felhasználó visszajelzésére.

- Hiba: a beállításokban egérrel csak a zene volt állítható. A kattintás a teljes sor közepéhez képest döntött, ezért a hosszabb feliratoknál a „−” is hangosított. Most az érték külön oszlopban van, és csak az számít. Új teszt mind a négy hangerőt egérrel ellenőrzi.
- A kapitány hangerejének állításakor egy próbamondat szól.
- Nagyobb menübetűk.
- A hullám-előrejelzés minden szintet jelez, amelyet valamelyik érkező ellenfél elfoglal.
- Az anyahajó életereje 50. Emiatt a 3. pálya 4. hulláma javítókészletet hoz.

Tesztek: EditMode 171/171, PlayMode 32/32 sikeres. Renderelt kép átnézve.

Nehézségpróba 50 életerővel, egyszeri szimulált játékosokkal (az anyahajó végső életereje; az idő egy jármű megépítésére értendő):

| Játékos | 1. pálya | 2. pálya | 3. pálya |
|---|---|---|---|
| Egyszerű, 6,5 mp | 50 | 37 | vereség a 8. hullámban |
| Egyszerű, 10 mp | 50 | 30 | vereség |
| Ügyes (kétszintes légi járművel is), 5 mp | 50 | 50 | 33 |
| Ügyes, 6 mp | 50 | 50 | vereség a 8. hullámban |

Ismert hibák: nincs.

### Módosítás – új alkatrészek, öt pálya, pályánkénti készlet

**DONE, 2026-12-26**, a felhasználó kérésére. A korábbi 3. pálya (Acélbolygó) az 5. lett.

Új alkatrészek (a betűk a specifikáció jelölései):

| Alkatrész | Típus | m | q | v | a | c | d | Cooldown |
|---|---|---|---|---|---|---|---|---|
| Lánctalp | kerék | 5 | 6 | 5 | 3 | 30 | 24 | 4 s |
| Turbókerék | kerék | 3 | 3 | 9 | 1 | 8 | 8 | 4 s |
| Ballon | rakéta | -6 | 2 | 1 | 0 | 3 | 4 | 3 s |
| Ionhajtómű | rakéta | -3 | 3 | 12 | 2 | 4 | 6 | 5 s |
| Páncéllemez | páncél | 4 | 4 | 0 | 2 | 25 | 30 | 3 s |
| Energiapajzs | páncél | 1 | 1 | 0 | 1 | 12 | 17 | 4 s |
| Körfűrész | fúró | 3 | 3 | 0 | 14 | 5 | 9 | 3 s |
| Faltörő kos | fúró | 12 | 12 | 0 | 26 | 16 | 28 | 7 s |
| Csatakorong | csészealj | 5 | 5 | 8 | 4 | 18 | 22 | 9 s |

Változtatások:
- `LevelDefinition.Parts`: a pálya hét alkatrésze; a `PartCatalog` megszűnt.
- `PartPalette`: a kiválasztott alkatrész értékei a neve alatt olvashatók.
- `BlueprintBook.BuildableFrom`: csak a pályán megépíthető tervrajzok jelennek meg. Két új rajz: Bástya, Rohampajzs.
- Öt új ellenfél az új alkatrészekből: páncélos, léghajó, száguldó, faltörő, csatakorong.

Tesztek: EditMode 174/174, PlayMode 34/34 sikeres. Renderelt kép átnézve.

Nehézségpróba egyszeri szimulált játékossal, amely a pálya készletéből épít (az anyahajó végső életereje; az idő egy jármű megépítésére értendő):

| Építési idő | 1. | 2. | 3. | 4. | 5. |
|---|---|---|---|---|---|
| 5 mp | 50 | 37 | 26 | 27 | 33 |
| 7 mp | 50 | 37 | 21 | 14 | vereség |
| 9 mp | 50 | 37 | vereség | vereség | vereség |

Ismert hibák: nincs.

### Javítás – a pályáról kilökött ellenfél

**DONE, 2026-12-26**, a felhasználó hibajelzése alapján.

- Hiba: ha egy saját jármű a jobb szélen kilökte az ellenfelet, majd maga is kihajtott, az ellenfél a pályán kívül megmaradt, és visszatért.
- Javítás: az az ellenfél, amely saját járművel ütközött, és ettől teljesen kirepül a jobb szélen, megsemmisül és felrobban. A még csak érkező, a társaival összekoccanó, vagy a lökés ellenére is előre haladó nehéz ellenfél megmarad.

Tesztek: EditMode 177/177, PlayMode 35/35 sikeres; a hibát előidéző teszt a javítás előtt megbukott.

### Módosítás – sértetlen érkezés kerekeken, egyszerűbb magasság

**DONE, 2026-12-28**, a felhasználó tesztelése alapján.

- Kerékre érkezve a bevetett szerkezet sértetlen. A talajt érő kerekek rugózása 3 mező/s sebességet nyel el, és az egész szerkezetet védi. Kerék nélkül a földet érés továbbra is sebez.
- A kerekek teherbírása nőtt: kis kerék 10 → 16, turbókerék 8 → 14, nagy kerék 20 → 28, lánctalp 30 → 42.
- Két egység súly jelent egy szintet (eddig egy), és a magasság mindig egész szintre kerekül. Egy rakéta már elbír egy kis fúrót.
- Könnyebb nehéz alkatrészek: nagy fúró 8 → 6, faltörő kos 12 → 8 súly.
- Építés közben felirat jelzi a várható szintet, a súlyt és azt, hogy épen érkezik-e a szerkezet. A harctér szintjei számozottak.
- Az ellenfelekre ugyanezek a szabályok érvényesek, ezért a légi ellenfelek alacsonyabban jönnek.

Tesztek: EditMode 184/184, PlayMode 36/36 sikeres. Renderelt kép átnézve.

### Módosítás – lassabb csata, szünetenként gyorsuló tempó, nehézségi sorrend

**DONE, 2026-12-28**, a felhasználó tesztelése alapján.

- A tempó két szünet között állandó, és csak a szünet után nő. Ekkor nagy felirat és hang jelzi; a jelenlegi fokozat a hullámszámláló alatt olvasható.
- A csata minden pályán lassabb:

| Pálya | Nehézség | Tempó eddig (folyamatosan nőtt) | Tempó most (három fokozat) |
|---|---|---|---|
| 1. Peremváros | könnyű | 0,40 → 0,65 | 0,30 / 0,36 / 0,42 |
| 2. Vörös sivatag | közepes | 0,43 → 0,75 | 0,32 / 0,39 / 0,46 |
| 3. Acélbolygó (eddig 5.) | közepes | 0,48 → 0,90 | 0,33 / 0,41 / 0,48 |
| 4. Jéghold (eddig 3.) | nehéz | 0,45 → 0,80 | 0,35 / 0,44 / 0,52 |
| 5. Viharöv (eddig 4.) | nagyon nehéz | 0,46 → 0,85 | 0,36 / 0,46 / 0,55 |

- A Kolosszus az új utolsó pálya, a Viharöv végén jön; az Acélbolygót ostromtorony zárja.
- A menü a pálya nehézségét is kiírja. A teljesített pályák jelölése az új sorrendben is megmarad.

Tesztek: EditMode 186/186, PlayMode 37/37 sikeres. Renderelt kép átnézve.

### Módosítás – nagyobb tervrajzok, pályánként kettő

**DONE, 2026-12-28**, a felhasználó tesztelése alapján.

- Minden pályának két saját tervrajza van: egy földi és egy légi, a pálya ellenfelei ellen hangolva.

| Pálya | Földi | Légi |
|---|---|---|
| 1. Peremváros | Kosfej | Légi lándzsa |
| 2. Vörös sivatag | Bástya | Sivatagi sólyom |
| 3. Acélbolygó | Falbontó | Égi pöröly |
| 4. Jéghold | Jégtörő | Üstökös |
| 5. Viharöv | Viharszekér | Viharkorona |

- Az ábrák közel kétszer akkorák, és az ajánlott alkatrészeket mutatják. Mellettük a név, a várható szintek és a bónusz olvasható. Az ajánlott helyett bármelyik azonos típusú alkatrész megfelel.
- A bónuszok nagyobbak (20–80%, az 1. pályán a légi lándzsa támadása +100%).
- `LevelDefinition.Blueprints` váltja a `BlueprintBook`-ot. A Páncélkocsi és a Rohampajzs kikerült, a többi régi rajz átalakult.

Tesztek: EditMode 187/187, PlayMode 37/37 sikeres. Párbajteszt: a két rajz valamelyike a pálya ellenfeltípusainak legalább háromnegyedét feltartóztatja; feltartóztatott az, akinek a tömegéből legfeljebb a negyede jut át. Renderelt kép átnézve.

### Módosítás – angol nyelv, új kapitányszövegek

**DONE, 2026-12-28**, a felhasználó tesztelése alapján.

- A játék angolul indul; a beállításokban magyarra váltható, és a választás megmarad. Minden felirat, név és leírás kétnyelvű (`Localization`, `LocalizedText`, `LocalizedLabel`).
- A kapitány mind a 21 mondata új, könnyedebb hangvételű. A gyakori helyzetekhez két mondat tartozik, ezek váltakoznak. Az érkező ellenfelek neve külön sorban olvasható.
- A kapitány angolul és magyarul is beszél, mindkét nyelven női hanggal és robotikus effekttel. Forrás: `CREDITS.md`.

Tesztek: EditMode 191/191, PlayMode 39/39 sikeres. Renderelt kép mindkét nyelven átnézve. A beszédet Claude nem tudta meghallgatni.

Nehézségpróba a 2026-12-28-i módosítások után, egyszeri szimulált játékossal, amely a tervrajzokat építi (az anyahajó végső életereje; „bónusz nélkül”: ugyanazok a járművek a tervrajz bónusza nélkül):

| Építési idő | 1. | 2. | 3. | 4. | 5. |
|---|---|---|---|---|---|
| 8 mp | 50 | 50 | 50 | 50 | 50 |
| 11 mp | 50 | 50 | 50 | 26 | 50 |
| 14 mp | 50 | 50 | 50 | 37 | 37 |
| 14 mp, bónusz nélkül | 50 | 29 | 37 | 21 | 42 |

Ismert hibák: nincs. Ember még nem játszotta végig az új beállításokkal.

### Módosítás – látható áttörési sebzés, pörgősebb kezdés, visszarakás

**DONE, 2026-12-28**, a felhasználó tesztelése alapján.

- Minden ellenfél fölött olvasható, mennyi életerőt vesz el, ha átér; az érték csökken, ahogy alkatrészeket veszít. Áttöréskor a levont érték a bal szélen és a kapitány üzenetében is megjelenik.
- Egy szerkezet tömege legfeljebb 25 életerőt vehet el (eddig nem volt felső határ, a Kolosszus 73-at vitt volna).
- Ha a pálya üres, legfeljebb 10 valós másodperc múlva jön a következő hullám, az első is. A szünet 30 helyett 15 másodperc. Az első szakasz hullámai 30%-kal sűrűbben jönnek, és az 1. pálya első hullámában egy gyorsabb ellenfél is van.
- Kezdő és záró tempó: 0,36–0,45 / 0,37–0,48 / 0,38–0,50 / 0,39–0,53 / 0,40–0,55. A tempó továbbra is csak a szünetek után nő.
- A leeresztett alkatrész a fel nyíl mellett Backspace-szel is visszatehető, cooldown nélkül. Amíg alkatrész van a kézben, felirat jelzi a lehetőséget.

Tesztek: EditMode 193/193, PlayMode 40/40 sikeres.

### Módosítás – csomagok az ellenfeleken, védett érkezés

**DONE, 2026-12-28**, a felhasználó kérésére.

Egy ellenfél egyik alkatrésze csomagot vihet; láda jelzi rajta, a neve az ellenfél fölött és a kapitány felsorolásában olvasható. Ha az alkatrész elpusztul, a jutalom kiszabadul, és járművel felszedhető; az ártó csomag ilyenkor hatástalan.

| Csomag | Mikor hat | Hatás (hangolandó) |
|---|---|---|
| Javítókészlet | felszedve | +25 életerő |
| Gyors gyártás | felszedve | 15 mp-ig 2,5× gyorsabb cooldown |
| Védett érkezés (új) | felszedve | 20 mp-ig a ledobott szerkezet nem sérül, és a saját súlya alatt sem törik el |
| Bomba | ha átér | +10 sebzés az anyahajón |
| Rácszár | ha átér | 20 mp-ig nem lehet az alsó 2 sorba építeni; minden további zár még 2 sor, legfeljebb 6 |
| Töltéslassító | ha átér | 20 mp-ig fele olyan gyors cooldown |

- A zárolt sorokban már álló alkatrészek megmaradnak, és az építmény bevethető.
- A csomagokat a hullámtervek `cargo` mezője adja meg, ellenfelenként.
- Három új kapitánymondat mindkét nyelven.

Tesztek: EditMode 208/208, PlayMode 42/42 sikeres. Renderelt kép átnézve. A beszédet Claude nem tudta meghallgatni.

Nehézségpróba egyszeri szimulált játékossal, amely a tervrajzokat építi (az anyahajó végső életereje; a szimuláció a rácszárat nem veszi figyelembe):

| Építési idő | 1. | 2. | 3. | 4. | 5. |
|---|---|---|---|---|---|
| 8 mp | 50 | 50 | 50 | 50 | 50 |
| 11 mp | 50 | 50 | 37 | 50 | 26 |
| 14 mp | 50 | 37 | 50 | 37 | 25 |
| 14 mp, a tervrajzok bónusza nélkül | 50 | 37 | 50 | 25 | vereség |

Ismert hibák: nincs.

### Módosítás – az anyahajó animációi, több zene

**DONE, 2026-12-28**, a felhasználó kérésére.

- Áttöréskor az anyahajó találatot kap: robbanások a hajótesten, vörös felvillanás, hátralökődés, a sebzéssel arányosan. 40% életerő alatt időnként szikrázik.
- Vereségkor robbanássorozat után darabokra törik; győzelemkor hátrahúzódik, majd kirepül a képernyőről.
- Hat új, saját szintetizált szám, így összesen tíz van. Minden pálya saját nyitószámmal indul (`LevelDefinition.Music`), a menüben két szám váltakozik.

Tesztek: EditMode 209/209, PlayMode 44/44 sikeres. Renderelt kép átnézve. A zenét Claude nem tudta meghallgatni.

### Módosítás – eszközválasztó a pálya előtt

**DONE, 2026-12-28**, a felhasználó kérésére.

- A pálya kiválasztása után hét eszköz állítható össze a játék összes alkatrészéből (`LoadoutPage`, `Loadout`, `Data/AllParts`). Alapból a pályára ajánlott készlet van kiválasztva, jelöléssel és rövid tanáccsal.
- A pálya csak teli készlettel indul, amelyben van legalább egy hajtó alkatrész. A választás pályánként megmarad. A győzelem után a következő pálya eszközválasztója nyílik meg.
- Amelyik tervrajzhoz hiányzik egy típus a készletből, az a csatában halványan látszik.

Tesztek: EditMode 213/213, PlayMode 45/45 sikeres. Renderelt kép átnézve.

### Módosítás – nyolc új alkatrész, három új pálya, főellenség

**DONE, 2026-12-28**, a felhasználó kérésére. Így 24 alkatrész és nyolc pálya van.

| Alkatrész | Típus | m | q | v | a | c | d | Cooldown |
|---|---|---|---|---|---|---|---|---|
| Lépegető | kerék | 4 | 5 | 5 | 6 | 50 | 28 | 4 s |
| Légpárna | kerék | 1 | 2 | 7 | 1 | 18 | 10 | 3 s |
| Gyorsítórakéta | rakéta | -5 | 5 | 16 | 8 | 5 | 7 | 6 s |
| Légcsavar | rakéta | -5 | 3 | 5 | 4 | 10 | 12 | 4 s |
| Lézerlándzsa | fúró | 4 | 4 | 0 | 22 | 5 | 7 | 5 s |
| Őrlőhenger | fúró | 5 | 5 | 0 | 16 | 14 | 22 | 4 s |
| Erődfal | páncél | 8 | 9 | 0 | 3 | 45 | 55 | 6 s |
| Drón | csészealj | 1 | 2 | 9 | 3 | 8 | 8 | 5 s |

- Új pályák: 6. Mérgező mocsár, 7. Aszteroidaöv, 8. Az üldözés; pályánként két tervrajzzal, saját készlettel, színekkel és zenével. Öt új ellenfél: lépkedő, ágyúnaszád, dárda, vadászdrón, erőd.
- Főellenség (`BossController`, `IonCannon`, `EnemyDesign.isBoss`): a kalóz zászlóhajó a 8. pályán végig előttünk menekül, és ionágyúval lő. A lövés előtt a célzott sorban jel villog. A lövedék az ellenfelekhez hasonlóan jön, és járművel felfogható; ha átér, 4 életerőt vesz el.
- Az utolsó hullámban a hajó a harctérre ér, és a jobb oldalon megáll. A külső részei letörhetők, de csak a magja elpusztításával győzhető le. Külön zene és kapitánymondat kíséri.
- A lövedékek és a főellenség áthaladnak a saját oldaluk egységein.

Tesztek: EditMode 220/220, PlayMode 51/51 sikeres. Renderelt kép átnézve. A beszédet és a zenét Claude nem tudta meghallgatni.

Nehézségpróba egyszeri szimulált játékossal, amely csak a pálya két tervrajzát építi (az anyahajó végső életereje):

| Építési idő | 6. | 7. | 8. |
|---|---|---|---|
| 8 mp | 50 | 50 | 46 |
| 11 mp | 50 | 50 | 37 |
| 14 mp | 50 | 25 | 29 |
| 14 mp, a tervrajzok bónusza nélkül | 16 | vereség | 30 |

A főellenség elleni harc ebben a próbában 1,5–3 percig tartott.

Ismert hibák: nincs. Ember még nem játszotta végig az új pályákat.

### Javítás – a rácszár után a levegőben maradó építmény

**DONE, 2026-12-28**, a felhasználó hibajelzése alapján.

- Hiba: a zárolt sorok fölött elkezdett építmény a zár lejárta után is fent maradt, és nem lehetett alá építeni.
- Javítás: amint a zár lejár, az építmény egyben leesik a legalsó szabad sorra, mindhárom építési helyen. Ha még él másik zár, addig csak a fölé. Az egymáshoz kapcsolódó alkatrészek elrendezése nem változik.

### Módosítás – profilok, sorban feloldódó pályák

**DONE, 2026-12-28**, a felhasználó kérésére.

- Legfeljebb három profil (`Profiles`), saját haladással és eszközkészletekkel; a hangerő és a nyelv közös. A profiloknál látszik, hány és melyik pálya van teljesítve. Profil csak megerősítés után törölhető.
- Egy pálya csak az előző teljesítése után indítható; a zárolt pálya halvány, és a leírása megmondja, mi kell hozzá. A már teljesített pályák bármikor újrajátszhatók.
- A korábbi haladás az 1. profilba került.
- A tesztek külön mentést használnak, így az igazi profilokat nem érintik.

Tesztek (a rácszár javításával együtt): EditMode 221/221, PlayMode 53/53 sikeres. Renderelt kép átnézve.

### Módosítás – erősebb főellenség

**DONE, 2026-12-28**, a felhasználó tesztelése alapján.

- A harctéren a zászlóhajó kisebb építményeket is készít (`EscortYard`): vadászdrónt, fúrós kocsit, dárdát, száguldót és szállítót, egyszerre legfeljebb kettőt. Némelyik jutalmat visz.
- Szembefordulás után nehéz ionlövedékkel lő: 4 helyett 7 életerőt visz el, nagyobbat üt, többet bír, és valamivel sűrűbben jön.
- A lövedékek eddig is áthaladtak a saját oldaluk egységein. Mostantól az ágyú olyan sorra nem is céloz, amelyben saját építménye van, amíg van másik sor.
- A mag elvesztésekor a kíséret és a lövedékek is megsemmisülnek, a pálya azonnal teljesül.
- A burkolat és a mag tartóssága csökkent (mag 70 → 45), hogy a harc a kísérettel együtt se nyúljon el.

Tesztek: EditMode 225/225, PlayMode 53/53 sikeres. Renderelt kép átnézve.

Nehézségpróba a 8. pályán egyszeri szimulált játékossal, amely csak a pálya két tervrajzát építi:

| Építési idő | Anyahajó végső életereje | A főellenség elleni harc | Bónusz nélkül |
|---|---|---|---|
| 8 mp | 50 | 73 mp | 38 |
| 11 mp | 50 | 106 mp | 31 |
| 14 mp | 50 | 273 mp | vereség |

Ismert hibák: nincs. Ember még nem játszotta végig így.

### Javítás – az építési hely képe; új modell a kalóz zászlóhajónak

**DONE, 2026-12-28**, a felhasználó tesztelése alapján.

- Hiba: az éppen szerkesztett építési hely kis képe üres volt, mert az alkatrészek csak a nagy rácson látszottak. Most a kis képen is ott a másuk, és minden változást követ.
- Az üldözött hajó eddig az anyahajó átszínezett modellje volt. Saját, vöröses modellt kapott: két előrenyúló kar, köztük az ionágyú, középen az izzó mag.

### Módosítás – tervrajzok az eszközválasztóban

**DONE, 2026-12-28**, a felhasználó kérésére.

- Az eszközválasztóban a pálya mindkét tervrajza látszik, ábrával, szintekkel és bónusszal. Kék négyzet jelöli a rácson, melyik alkatrész kell hozzájuk; a sárga jel továbbra is az ajánlottakat mutatja.
- Ha a készletből hiányzik egy szükséges típus, a rajz elhalványul, és a felirata is jelzi.

Tesztek (az építési hely javításával együtt): EditMode 225/225, PlayMode 54/54 sikeres. Renderelt kép átnézve.

### Módosítás – két féreglyuk-pálya talaj nélkül, a Leviatánnal

**DONE, 2026-12-28**, a felhasználó kérésére.

- Talaj nélküli pálya (`LevelDefinition.HasGround`, `BattleSimulation.HasGround`): ami nem tud lebegni, a mélybe zuhan, a saját jármű és az ellenfél is. A lezuhanó ellenfél nem sebez, a jutalma elérhető magasságban marad. Az előnézet kiírja, ha a szerkezet túl nehéz.
- Ezeken a pályákon semmilyen kerék típusú eszköz nem választható (kerekek, lánctalp, lépegető, légpárna); az eszközválasztóban meg sem jelennek.
- 9. pálya: A féreglyuk. 10. pálya: Eseményhorizont, a végén a Leviatánnal. Három új ellenfél (ürrája, ürlándzsa, hasadékerőd), négy új tervrajz, két zene, négy új kapitánymondat két nyelven, saját háttér.
- A Leviatán képességei: hasadékokon át lő; gravitációs hulláma (`GravityPulse`) két szinttel húzza lejjebb a saját járműveket; minden hullám után magasságot vált.
- Javítás: a csata pályája az induláskor rögzül (`BattleRunner.Level`). Eddig pályaváltáskor a régi jelenet egy képkockára már az új pálya adatait olvashatta.

Tesztek: EditMode 239/239, PlayMode 61/61 sikeres. Renderelt képek átnézve.

Nehézségpróba egyszeri szimulált játékossal, amely csak a pálya két tervrajzát építi (az anyahajó végső életereje az 50-ből):

| Építési idő | 9. pálya | 9., bónusz nélkül | 10. pálya | 10., bónusz nélkül | Harc a Leviatánnal |
|---|---|---|---|---|---|
| 8 mp | 50 | 50 | 50 | 40 | 21 mp |
| 11 mp | 50 | 50 | 50 | 38 | 33 mp |
| 14 mp | 50 | 22 | 25 | 19 | 59 mp |

Ismert hibák: nincs. Ember még nem játszotta végig az új pályákat; a hangokat és a zenét füllel senki sem ellenőrizte.

### Módosítás – két fejezet, hat új féreglyuk-pálya, feloldható eszközök

**DONE, 2026-12-29**, a felhasználó kérésére.

- Két fejezet (`LevelList.Chapters`): „Szilárd talajon” (1–8.) és „A féreglyukban” (9–16.). A menüben előbb fejezetet kell választani; a második az első végigvitele után nyílik meg.
- Hat új pálya: Gravitációs dagály, Hasadékvihar, Az elveszett flotta, Feláramlás, A nagy örvény, A fészek. A Leviatán pályája az utolsó, a 16. lett; a korábbi mentés ezt követi.
- A gravitációs hullám és a hasadékok főellenség nélküli pályán is működnek; a negatív húzás feláramlás.
- Hat új eszköz (`PartDefinition.RequiredChapters`), amely az első fejezet után választható. Tizenkét új tervrajz készült velük, és a 16. pálya két tervrajza is ezeket használja.
- Hét új ellenfél, négy zene, kilenc kapitánymondat két nyelven. A Leviatán szívósabb lett az új eszközök miatt.

Tesztek: EditMode 245/245, PlayMode 72/72 sikeres. Renderelt képek átnézve.

Nehézségpróba egyszeri szimulált játékossal, amely csak a pálya két tervrajzát építi (az anyahajó végső életereje az 50-ből):

| Építési idő | 10. | 11. | 12. | 13. | 14. | 15. | 16. |
|---|---|---|---|---|---|---|---|
| 8 mp | 50 | 46 | 50 | 25 | 50 | 28 | 50 |
| 11 mp | 50 | 46 | 37 | 25 | 50 | 46 | 50 |
| 14 mp | 36 | 50 | 33 | 36 | 32 | 32 | 29 |

Ismert hibák: nincs. Ember még nem játszotta végig az új pályákat; a hangokat és a zenét füllel senki sem ellenőrizte.

### Módosítás – képes fejezet- és pályaválasztó

**DONE, 2026-12-29**, a felhasználó kérésére.

- Fejezetválasztó (`ChapterPage`): az űrben forgó bolygó és örvénylő féreglyuk, kattintható képként. A zárolt fejezet sötét.
- Pályaválasztó (`LevelPage`): vízszintesen egymás után a pályák képei, alattuk név, nehézség, leírás, veszélyek és ellenfelek. Alul útvonal, amelyen minden pálya saját bolygó vagy örvény; pipa jelzi a teljesítettet.
- A 16 pályakép a játék harcteréről készült (`Art/Pictures`), a pálya színeivel, ellenfeleivel és a hozzá tartozó tervrajzokkal.
- Billentyűzettel és egérrel is kezelhető; a közös kezelés a `MapPage` osztályban van.

Tesztek: EditMode 246/246, PlayMode 74/74 sikeres. Renderelt képek átnézve.

Ismert hibák: nincs.

### Módosítás – űrállomásos fejezet

**DONE, 2026-12-29**, a felhasználó kérésére.

- Új második fejezet, „A blokád” (9–16. pálya); a féreglyuk a harmadik lett (17–24.). A mentett haladás a pályákkal együtt költözik.
- Pályák: Külső dokk, Hangársor, Két állomás között, Mágneses burkolat, Lézerfolyosó, Napelemmező, Reaktorfedélzet, A Kapuőr. A 11. és a 14. pályának nincs talaja.
- Új szabályok: lézerkapu (`LaserGate`), mágneses padló (a gravitációs hullám talajjal), pajzsgenerátor, valamint az alkatrészek képessége (`PartTrait`): tükör és stabilizátor.
- Hét új állomási eszköz az 1. fejezet után; a hat hasadékeszköz mostantól a 2. fejezet után nyílik meg. Tizenhat új tervrajz, nyolc új ellenfél.
- A Kapuőr magja addig sebezhetetlen, amíg van generátora.
- Saját látványvilág (`Scenery`): fedélzet, felépítmények, óriáshajók és a távoli féreglyuk. Négy új zene, tizenegy új kapitánymondat két nyelven, nyolc új pályakép.

Tesztek: EditMode 255/255, PlayMode 88/88 sikeres. Renderelt képek átnézve.

Nehézségpróba egyszeri szimulált játékossal, amely csak a pálya két tervrajzát építi (az anyahajó végső életereje az 50-ből):

| Építési idő | 9. | 10. | 11. | 12. | 13. | 14. | 15. | 16. |
|---|---|---|---|---|---|---|---|---|
| 8 mp | 25 | 29 | 32 | 50 | 45 | 50 | 32 | 50 |
| 11 mp | 50 | 21 | 20 | 50 | 45 | 50 | 46 | 50 |
| 14 mp | 50 | 21 | 20 | 50 | 45 | 50 | 46 | 43 |

A harc a Kapuőrrel ebben a próbában 25–38 másodpercig tartott, tervrajzbónusz nélkül közel öt percig.

Ismert hibák: nincs. Ember még nem játszotta végig az új pályákat; a hangokat és a zenét füllel senki sem ellenőrizte.

### Módosítás – fejlődési vonalak

**DONE, 2026-12-29**, a felhasználó kérésére.

- A 40 alkatrész 14 fejlődési vonalba került (`PartDefinition.Upgrade`, `UnlockLevel`). Egy pályán vonalanként csak az akkor elérhető legjobb változat választható.
- A 2. pályától minden pálya 1–3 új vagy továbbfejlesztett eszközt hoz, és legalább az egyik szerepel a pálya tervrajzaiban. A tükör az első lézeres, a giroszkóp az első mágneses pályán jelenik meg.
- A készlet a pályához igazodik, nem a haladáshoz; a fejezet végéhez kötött feloldás megszűnt.
- Három új záró változat: utánégető, fázispajzs, citadellafal. Néhány érték módosult, hogy a továbbfejlesztett változat sehol se legyen gyengébb.
- Minden pálya ajánlott készlete és a tervrajzok többsége átdolgozva; a pályaképek újra elkészültek.

Tesztek: EditMode 259/259, PlayMode 88/88 sikeres. Renderelt képek átnézve.

Nehézségpróba egyszeri szimulált játékossal, amely csak a pálya két tervrajzát építi: 8, 11 és 14 mp-es építési idővel is teljesíti mind a 24 pályát.

Ismert hibák: nincs. Ember még nem játszotta végig az új készletekkel.

### Módosítás – varázsvilág fejezet

**DONE, 2026-12-29**, a felhasználó kérésére.

- Negyedik fejezet (25–32. pálya): Felhőkikötő, A lovagi torna, Mennydörgő csúcsok, Az elvarázsolt erdő, Az égi vár ostroma, A sárkányfészek, A boszorkányláp, A Boszorkány.
- Külön eszközkészlet (`Toolkit`): 26 varázseszköz 11 fejlődési vonalban. A két készlet sosem keveredik.
- Új szabályok: altató bűbáj, ébren tartó képesség, köddé váló főellenség (`SpellController`). A lézerkapu szabálya itt villámként jelenik meg.
- Saját látványvilág, felhőgálya anyahajó, felhő a járművek alatt, tíz ellenfél, tizenhat tervrajz, négy zene, tizenegy kapitánymondat két nyelven, nyolc pályakép.
- A Boszorkány legyőzése után megnyíló ötödik fejezet még nem készült el; a pályalista bővítésével magától megnyílik majd.

Tesztek: EditMode 264/264, PlayMode 99/99 sikeres. Renderelt képek átnézve.

Nehézségpróba egyszeri szimulált játékossal, amely csak a pálya két tervrajzát építi: 8, 11 és 14 mp-es építési idővel is teljesíti mind a nyolcat. A harc a Boszorkánnyal 31–81 másodpercig tartott.

Ismert hibák: nincs. Ember még nem játszotta végig az új pályákat; a hangokat és a zenét füllel senki sem ellenőrizte.

### Módosítás – hazatérés a Boszorkánnyal, a nagyváros fejezet

**DONE, 2026-12-30**, a felhasználó kérésére.

- A varázsvilág küldetése: megkeresni a Boszorkányt, mert csak ő tud hazavinni. Átírt fejezet- és pályaleírások, négy újra felvett kapitánymondat.
- A 32. pálya vége: a Boszorkány kegyelmet kap, kaput nyit, és az anyahajó azon át távozik (`HomewardView`, `LevelDefinition.OpensPortalHome`, `Epilogue`, `VictoryLine`).
- Ötödik fejezet, „A nagyváros” (33–40. pálya): Az égi kikötő, Csúcsforgalom, Az alsó szintek, Rendőrségi zárlat, A neonpiac, Toronyházak szurdoka, A rejtekhely, A körözött. Saját tervezésű, filmhez nem kötött szereplők és járművek.
- Új szabály: gyorsforgalmi sáv (`TrafficLane`, `TrafficController`). Az impulzus az altató bűbáj, a hologram a köddé válás szabályát használja, városi látvánnyal.
- Tíz új eszköz a meglévő fejlődési vonalak végén, tizenkét ellenfél, Króm báró, tizenhat tervrajz, négy zene, tizenhárom új kapitánymondat két nyelven, nyolc pályakép.

Tesztek: EditMode 269/269, PlayMode 106/106 sikeres. Renderelt képek átnézve.

Nehézségpróba egyszeri szimulált játékossal, amely csak a pálya két tervrajzát építi: 8, 11 és 14 mp-es építési idővel is teljesíti mind a nyolc új pályát. A harc a Báróval 50–147 másodpercig tartott.

Ismert hibák: nincs. Ember még nem játszotta végig az új pályákat; a hangokat és a zenét füllel senki sem ellenőrizte.

### Módosítás – prológus bevezető filmmel

**DONE, 2026-12-30**, a felhasználó kérésére.

- Új jelenet (`Intro`): nyelvválasztás az első indításkor, majd öt elmesélt, animált jelenet (`IntroPlayer`, `IntroMotion`) két nyelven, saját zenével. A film a játék motorjában fut, nem videófájl. Esc átugorja.
- Gyakorlópálya (`PrologueController`, `TutorialPanel`): tizenhárom lépés, mindegyik valódi művelettel teljesíthető; feladattábla billentyűrajzokkal, lüktető kiemelés, kapitányi magyarázat, segítség elakadáskor.
- Amíg nincs végigjátszva, a menü mindig a prológusra ugrik, és a szünet menüjéből csak a játékból lehet kilépni. Utána a fejezetválasztóból érhető el.
- Győzelem után fél másodpercig az Enter nem lép tovább, hogy a felirat ne maradjon el.
- A tesztek a nyelvet és a hangerőt is elkülönített mentésbe írják.

Tesztek: EditMode 272/272, PlayMode 112/112 sikeres. Az egyik teszt billentyűkkel végigjátssza a teljes gyakorlópályát. Renderelt képek átnézve.

Ismert hibák: nincs. Ember még nem játszotta végig; a hangokat és a zenét füllel senki sem ellenőrizte.

**Javítás, 2026-12-30:** a bevezető filmben az alkatrészek pontosan a rács mezőibe esnek, a Skyforge-ot kis fosztogatóhajók üldözik, a kész gép lefelé távozik a műhelyből, és a gépek alkatrészeit váz köti össze. A prológus tesztjei (6/6) sikeresek.

**Módosítás, 2026-12-30:** új kapitányportré a felhasználó vázlata alapján (hosszú, kék haj, bekötött szem, zárt, komoly száj, oldalra néző arc; forrása `Docs/Art/captain.svg`). A nyelvválasztó díszes hátteret és a kiválasztott nyelvet jelző keretet kapott. A prológus tesztjei (6/6) sikeresek.

### Módosítás – a zsoldos kapitány története, több mondat, új portré

**DONE, 2026-12-30**, a felhasználó kérésére.

- Történet: a zsoldos kapitány Króm bárót üldözi. Az első fejezet („A szabad bolygók”) több bolygón játszódik, a végén csak a Báró társa kerül elő; a másodikban a kapitányt is körözik; az ötödikben elkapja a Bárót. A prológus szövege is ehhez igazodik.
- Az első fejezet minden pályája saját nyitómondatot kapott; az első és a második fejezet végének saját győzelmi mondata és felirata van.
- Harminckilenc új harci mondat két nyelven, köztük egy új helyzet: a pályáról elfogyott ellenfelek (`WaveCleared`). Egy mondat nem ismétlődik, amíg a helyzet többi mondata el nem hangzott, pályák között sem.
- Új kapitányportré: természetesebb arc, szövetkötés, hosszú, kék haj (`Docs/Art/captain.svg`).

Tesztek: EditMode 282/282, PlayMode 114/114 sikeres. Renderelt képek átnézve.

Ismert hibák: nincs. Az új hangokat füllel senki sem ellenőrizte.

**Módosítás, 2026-12-30:** a kapitány portréja futurisztikusabb lett: neonfényű vizor, fülegység, áramköri vonalak az arcon, neon tincsek és nagyvárosi háttér; az arca teltebb és barátságosabb. Csak a kép változott, a felhasználó kérésére tesztek nem futottak.
