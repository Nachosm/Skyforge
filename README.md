# Skyforge

Oldalnézetes, 2.5D retrofuturisztikus játék: a játékos moduláris járműveket épít egy rácson, majd csata közben ledobja őket a harctérre.

- **Specifikáció:** [Docs/SKYFORGE_SPEC.md](Docs/SKYFORGE_SPEC.md)
- **Haladás és eldöntött kérdések:** [SKYFORGE_PROGRESS.md](SKYFORGE_PROGRESS.md)

## Megnyitás

1. Telepítsd a Unity **6000.3.2f1** verziót a Unity Hubból.
2. A Hubban: *Add → Add project from disk*, majd válaszd ki ezt a mappát.

A projekt az Universal Render Pipeline-t (URP) és az új Input Systemet használja.

## Mappaszerkezet

A játék minden saját fájlja az `Assets/Skyforge` alatt van. A többi `Assets` mappa a Unity URP-sablonjából származik.

| Mappa | Tartalom | Állapot |
|---|---|---|
| `Scripts/Core` | Szimuláció és játékszabályok, Unity-függőség nélkül | megvan |
| `Tests/EditMode` | Automatikus tesztek | megvan |
| `Scripts/Game` | Megjelenítés, bemenet, felület | megvan |
| `Scenes` | Játékjelenetek; a fő jelenet a `Battle` | megvan |
| `Data` | Alkatrészadatok (ScriptableObject) | S03-tól |
| `Art`, `Audio` | Modellek, anyagok, hangok | anyagok megvannak, a többi szükség szerint |

A `Core` szándékosan nem hivatkozik a Unity motorra. Így a szimuláció determinisztikus marad, és az előnézet ugyanazt a kódot futtathatja.

## Tesztek

Unityben: *Window → General → Test Runner → EditMode → Run All*.

Parancssorból (a projekt közben ne legyen nyitva a Unityben):

```powershell
& "C:\Program Files\Unity\Hub\Editor\6000.3.2f1\Editor\Unity.exe" -batchmode -nographics -projectPath . -runTests -testPlatform EditMode -testResults Logs\test-results.xml -logFile Logs\test.log | Out-Null
```
