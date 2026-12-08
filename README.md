Radiocontrolled car simulator project - HiQ
Av Fredrik Holm - 3/12-26

================
C# / .NET 10 | Konsolapplikation | Visual Studio 2026 | Windows 11


1. ÖVERSIKT
-----------
Simulatorn ger användaren möjlighet att simulera körning utav en radiostyr bil genom att
skapa ett rektangulärt rum, välja positionering för bil och sedan definiera och utföra en serie kommandon för bilendär vi avgör om bilen kan slutföra sekvensen eller kollidera med en vägg.

-Standardläget för applikationen är en textbaserad konsolapplikation. 
-Ett valfritt animerat terminalläge visar samma simulering med en primitiv bil, rumskarta, riktning, besökta positioner och statistik över förloppet i en grafisk simulering för lättare förståelse av simulationen.


2. Övrig Information
-------------------------
Projektet utgick från instruktionerna från HiQs pdf "Simulator for radio controlled cars" uppgiften. 

Inget steg/alternativ för att välja typ utav bil har byggts för detta projekt då denna simulator är en MVP och ett extra steg eller separat input alternativ för att välja bil eventuellt kunde förstöra färdiga testskript testledare skapat för uppgiften. 

Eftersom projektet specifikt önskade en konsolapplikation valdes det att begränsa UX och användarvänlighet, men fortfarande göra applikationen förstålig

.NET 10 valdes framför .NET 11 eftersom detta fortfarande släptes för mindre än en månad sedan, och många användare ännu kanske inte har installerat .NET 11 

Projektet tog ca 4 timmar och 30 minuter från start till inlämning 

Ai har används som stöd till denna uppgiften (ChatGPT)


3. SYSTEMKRAV OCH BYGGNING
-------------------------
Installera .NET 10 SDK (10.0.100 eller en kompatibel senare .NET 10 SDK).
Nedladdning: https://dotnet.microsoft.com/download/dotnet/10.0

Visual Studio Community 2026 är den använda IDE,  .NET Desktop Development är det ända tillägget som är installerat.

Spara ner projektet, exempel projektplats:
    C:\Users\ANVÄNDARNAMN\Projects\RcCarSimulator

Öppna PowerShell eller liknande
    cd Projects/RcCarSimulator

Kör följande från projektets rotmapp:
    dotnet restore
    dotnet build
    dotnet test


4. KÖRA APPLIKATIONEN
---------------------
Skriv in något av följande i tex Powershell 

Standardläge, textbaserat (förvalt):
    dotnet run --project src/RcCarSimulator.ConsoleApp

Animerat visualiseringsläge:
    dotnet run --project src/RcCarSimulator.ConsoleApp -- --visual

Visualiseringsläge med egen fördröjning (millisekunder) (mellan 0-1000, standard är 400):
    dotnet run --project src/RcCarSimulator.ConsoleApp -- --visual --delay 600


___
Ange tre rader när programmet frågar efter inmatning:
    1. Rummets bredd och höjd: två positiva heltal.
    2. Startposition X, Y och riktning: två heltal och N, E, S eller W.
    3. Kommandosekvens: F, B, L och R, utan interna mellanslag.


__
Exempel på Lyckad simulering:
    8 6
    2 1 N
    FFRFFLBB

Förväntad utskrift (utan inmatningsfrågor och eventuell visualisering):
    Simulation successful.
    Final position: (4, 1)
    Final heading: N
__
Kollisionsexempel från uppgiftsbeskrivningen:
    8 6
    2 3 N
    FFFRFFLBB


Förväntad utskrift:
    Simulation unsuccessful.
    Collision at command 3 (F): attempted position (2, 6) is outside the room.
    Last valid position: (2, 5)
    Last valid heading: N

__
Kommandon:
    F  Kör framåt 1 meter
    B  Backa 1 meter 
    L  Rotera 90 grader moturs
    R  Rotera 90 grader medurs


Avslutningskoder (exit codes):
    0  Lyckad simulering (eller visad hjälp).
    1  Väggkollision.
    2  Avslutad input före simulering eller ogiltiga startargument.




5. VALFRITT VISUALISERINGSLÄGE
-----------------------------
Själva inputs och resultat för simuleringen mellan textbaserad och visuell är den samma, det är bara den visuella biten som läggs till. 

Visualiserar simuleringen på ett mer förståligt sätt mha en ASCII-karta.

Bilen och dess riktning symboliseras av (^, >, v, <), tidigare besökta rutor (*), tomma
rutor (.) och bilens senaste giltiga position vid en kollision (X).

Ljusblått används under uppspelning, grönt vid framgång och rött vid kollision.

För att den visuella simuleringen ska fungera optimalt skapades en del restriktioner där simulationen automatiskt går från visuellt läge till textbaserat läge. 
Detta kan hända om tex terminalfönstret är för litet för simulering, om kommandot är för långt eller rummet är för stort, detta för att optimera användarupplevelsen. 

Begränsningar för visualiseringen (inte begränsningar i simuleringen):
    Maximal rumsbredd:         30 rutor
    Maximal rumshöjd:          20 rutor
    Maximalt antal kommandon:  100
    Standardfördröjning:       200 millisekunder
    Tillåten fördröjning:      0–1000 millisekunder


Exempel på hur visuella kartan kan se ut: 


RC CAR SIMULATOR | MONSTER TRUCK | VISUAL MODE
Room: 8 x 6 m | North is up
Position: (4, 1) | Heading: North

   +------------------------+
 5 | .  .  .  .  .  .  .  . |
 4 | .  .  .  .  .  .  .  . |
 3 | .  .  *  *  *  .  .  . |
 2 | .  .  *  .  *  .  .  . |
 1 | .  .  *  .  ^  .  .  . |
 0 | .  .  .  .  .  .  .  . |
   +------------------------+
     0  1  2  3  4  5  6  7
^ > v < = truck | * = visited | X = collision

Current: #8 (B)
Queue: ... F L B [B]
Progress: [####################] 8/8
Completed: 8 | Moves: 6 | Turns: 2
Remaining: 0 | Distance: 6 m
SUCCESS: all commands completed.
Ready for the final result.





6. ARKITEKTUR OCH DESIGN
-----------------------

RcCarSimulator.ConsoleApp - 
    Program: tolkar startargument och startar rätt verision av applikationen
    InputParser: Ser till att validera inputs
    ConsoleApplication: hanterar simuleringens flöde inklusive frågor, nya försök, utskrift, exit codes etc etc.
    Visualization: all kod för rendering, regler, uppspelning etc för visualiserade vyn


RcCarSimulator.Core - huvudlogiken för simuleringsmotorn
    Position: X/Y-koordinater.
    Direction och Command: Definierar vilka riktningar och komandon som är tillgängliga
    Room: validerar rummens dimensioner och kontrollerar dess gränser
    MonsterTruck: Definierar logik för monster truck bilen, tex hur många meter den åker på ett Forward command etc, (skulle kunna göras mer dynamiskt och anpassat för flera bilar) 
    Simulator: utför kommandon gentemot den valda bilens logik och kontrollerar rummets gränser efter varje steg
    SimulationResult och Collision: strukturerar resultatet och simuleringens kollisionsdetaljer
    SimulationStep: steginformation för visualisering


RcCarSimulator.Tests
    Enhets- och integrationstester för de olika funktionerna kring koden

