pwgen – Password generator (Windows)
Scritto in C# / .NET da Francesco Nole.
Progetto realizzato con supporto di Intelligenza Artificiale (AI-assisted development): l’AI è stata usata per accelerare la stesura iniziale e la documentazione; scelte di sicurezza, revisione e test manuali sono stati effettuati da me.

pwgen: un generatore di password da terminale per Windows.

Dopo averlo compilato, questi sono i comandi

.\pwgen.exe
Genera una password da 16 caratteri (default).

Lunghezza
.\pwgen.exe 24
oppure:

.\pwgen.exe --length 24
Più password
.\pwgen.exe --count 5
Senza simboli
.\pwgen.exe --no-symbols
Help
.\pwgen.exe --help
Output
Il programma stampa una password per riga su standard output.
Puoi reindirizzare l’output su file:
.\pwgen.exe --count 20 > passwords.txt
Limiti / regole
--length deve essere tra 4 e 128
--count deve essere tra 1 e 100
Se passi argomenti non validi, il programma termina con codice di uscita 2.
Sicurezza (nota breve)
La generazione usa un generatore casuale crittograficamente sicuro (RNG).
Le password non vengono salvate automaticamente: vengono solo stampate a schermo.
(Opzionale) Aggiungerlo al PATH (per usarlo ovunque)
Se vuoi eseguire pwgen da qualsiasi cartella:

Metti pwgen.exe in una cartella stabile (es. C:\Tools\pwgen\).
Aggiungi quella cartella alle variabili d’ambiente PATH di Windows.
Apri un nuovo terminale e prova:
pwgen