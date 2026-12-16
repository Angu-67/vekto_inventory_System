# Vekto reservedelslager – prototype

En lille Windows WPF-prototype i C# til Datamatiker Getting Real-projektet.

## Start programmet

Åbn `VektoInventory.slnx` i Visual Studio, eller kør fra projektmappen:

```powershell
dotnet run --project Presentation/Presentation.csproj
```

## Funktioner i denne første version

- Opret reservedel med varenummer, navn, startbeholdning, minimumslager og primær leverandør.
- Se lageroversigt og registrerede lagerændringer.
- Registrer modtagelse eller forbrug med dato og medarbejder. Forbrug kan ikke gøre lageret negativt.
- Se varer på eller under minimumslager med primær leverandør.
- Gem data i tekstfiler i `%LOCALAPPDATA%\VektoInventory` (`spareparts.json` og `stockchanges.json`). Der bruges ingen database.

## Opdeling

- `Presentation`: WPF-vindue og brugerinput.
- `Business`: lagerregler og validering.
- `Data`: indlæsning og lagring i JSON-tekstfiler.

Dette er en prototype til projektet. Den indeholder ikke login, kunder, reparationer, vagtplan, automatisk bestilling, web, mobil eller netværksfunktioner.
