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

Bírj ki 20 ellenséges hullámot úgy, hogy az anyahajó életereje ne fogyjon el. Négy hullámonként rövid szünet van.

## Irányítás

| Billentyű | Művelet |
|---|---|
| Bal / jobb nyíl | Alkatrész választása; leeresztés után az alkatrész mozgatása az oszlopok között |
| Space | A kiválasztott alkatrész leeresztése, majd ledobása az oszlop legalsó szabad mezőjébe |
| Fel nyíl | A leeresztett alkatrész visszatétele |
| Tab vagy le nyíl | Váltás a három építmény között |
| Enter | Bevetés: a szerkesztett, kész vagy félkész építmény ledobása |
| R | Új játék a győzelem vagy a vereség után |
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
| `Scenes` | Játékjelenetek; a fő jelenet a `Battle` | megvan |
| `Data` | Alkatrészadatok, katalógus, megjelenések, ellenféltervek, hullámterv, Perfect Build tervrajzok (ScriptableObject) | megvan |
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
