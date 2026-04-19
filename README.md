# PwGen

Generatore di password da riga di comando.

Progetto realizzato con supporto di Intelligenza Artificiale (AI-assisted development): l’AI è stata usata per accelerare la stesura iniziale e la documentazione; scelte di sicurezza, revisione e test manuali sono stati effettuati da me.

## FAtto con l'aiuto dell'intelligenza artificiale

## Requisiti
- .NET SDK (se vuoi compilare da sorgente)

## Build
```powershell
dotnet build -c Release
```

## Esecuzione (da sorgente)
```powershell
dotnet run --project .\PwGen\PwGen.csproj -- --help
```

## Uso (con l’eseguibile)
Dopo aver compilato (o scaricato la release), puoi usare:

Genera una password da 16 caratteri (default):
```powershell
.\pwgen.exe
```

### Lunghezza
```powershell
.\pwgen.exe 24
# oppure:
.\pwgen.exe --length 24
```

### Più password
```powershell
.\pwgen.exe --count 5
```

### Senza simboli
```powershell
.\pwgen.exe --no-symbols
```

### Help
```powershell
.\pwgen.exe --help
```

## Output
Il programma stampa una password per riga su standard output.
Puoi reindirizzare l’output su file:
```powershell
.\pwgen.exe --count 20 > passwords.txt
```

## Limiti / regole
- `--length` deve essere tra 4 e 128
- `--count` deve essere tra 1 e 100
- Se passi argomenti non validi, il programma termina con codice di uscita `2`.

## Sicurezza
La generazione usa un generatore casuale crittograficamente sicuro (RNG).
Le password non vengono salvate automaticamente: vengono solo stampate a schermo.

## (Opzionale) Aggiungerlo al PATH
1. Metti `pwgen.exe` in una cartella stabile (es. `C:\Tools\pwgen\`)
2. Aggiungi quella cartella al `PATH` di Windows
3. Apri un nuovo terminale e prova:
```powershell
pwgen
```