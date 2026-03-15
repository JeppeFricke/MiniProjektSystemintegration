# Feedback til Jeppe - Airport Information System

Godt arbejde med dit mini-projekt! Du har fået de grundlæggende komponenter på plads og bruger moderne C# features som `record` og Dependency Injection.

## ASP.NET Core Web API
- **Endpoints:** Flot implementering af CRUD-operationerne i `FlightController`. Det er korrekt at bruge `CreatedAtAction` i POST og `NoContent` i PUT/DELETE.
- **Modeller:** Din `Flyafgang` model indeholder de nødvendige felter og er godt struktureret med en enum til `Status`.

## RabbitMQ Integration
- **Connection Handling:** I din `RabbitPublisher` opretter du en ny forbindelse og kanal hver gang du sender en besked. Dette kan blive en flaskehals i et rigtigt system, da det er "dyrt" i ressourcer at etablere forbindelser. Jeg har foreslået en rettelse, hvor forbindelsen genbruges.
- **Exchanges:** Brugen af `Fanout` exchange er et godt valg til at "broadcaste" flyopdateringer.

## Generel Kodekvalitet
- **Sprog:** Jeg lagde mærke til en blanding af dansk (`Flyafgang`, `Flyafgange`) og engelsk (`FlightController`, `FlightNumber`, `Status`). For at gøre koden mere professionel og læsbar for andre, anbefaler jeg at bruge engelsk konsekvent.
- **Dependency Injection:** Det er rigtig godt se, at du bruger `IRabbitPublisher` via DI i din controller.

## Forslag til næste skridt
- Prøv at implementere `FlightScreen` konsol-applikationen (den mangler i projektet lige nu).
- Overvej at bruge en `Topic` exchange, hvis du vil understøtte forskellige terminaler (bonusopgaven).

Hold fast i det gode arbejde!
