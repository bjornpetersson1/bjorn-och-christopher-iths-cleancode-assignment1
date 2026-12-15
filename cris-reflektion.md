# Reflektion: Labb 1

**Förnamn:** Björn
**Par/repo:** Björn och Christopher, https://github.com/bjornpetersson1/bjorn-och-christopher-iths-cleancode-assignment1
**Datum:**

*Spara filen som `<förnamn>-reflektion.md` (gemener, utan å/ä/ö). Lämna in den privat tillsammans med din zip. Lägg den inte i det delade repot. Skriv med egna ord. Korta, konkreta svar med exempel ur er kod är bättre än långa allmänna.*

## Uppgifter
### 1. Lär känna appen
Några saker som är fel:
- Stora och små bokstäver spelar roll när man söker
- Ingen avrundning av öre
- Kollar inte korrekt email
- Kan skriva minus i värde
- Whitespace i namn och företag fungerar

## 1. Säkerhetsnätet
- Vilka av de befintliga testerna litade du på, och vilka gjorde du inte? Varför?
    PricingTests 1-3
        Bra: Beskrivande namn
        Dåligt: Hårdkodat pris. Bara ett värde per typ. VIP förklarar inte varför VIP betalar 105. Bode använda decimal när det handlar om pengar.
    CrmServiceTests 1: Dåligt: Kontrollerar bara om svaret är en single, inte om single stämmer.
    CrmServiceTests 2: Dåligt: Resultatet anna kan komma från namn eller email. Vad händer om någon heter Johanna?
    CrmServiceTests 2: Dåligt: Cecilia är ID 3 om varje ny Customer är id++. Namnet på testet beskriver resultatet och inte regeln.

- Fanns det tester som var gröna men som egentligen låste ett fel? Ge exempel och förklara hur du upptäckte det.
- Vilka tester skrev ni själva, och vad låste de?

## 2. Buggarna
- Lista de buggar ni hittade. För varje: vad var det, hur hittade ni den (test, läsning, klickande) och hur rättade ni den?
- Vilken bugg var svårast att se i den gamla koden, och varför? Hjälpte refaktoreringen?
- Tror du att ni hittade alla? Hur skulle du kunna veta det?

## 3. SOLID, princip för princip
För **varje** princip ni arbetat med (SRP, OCP, LSP, ISP, DIP):
- Vilket brott fanns i koden (visa en konkret plats)?
- Vad gjorde ni?
- Vad vann ni, och vad kostade det (mer kod, fler filer, svårare att följa)?

## 4. Avvägningar
- Var valde ni att **inte** följa en princip fullt ut, eller stannade ni tidigare än ni kunde? Varför?
- Vart hade det blivit överdesign? Hur kände ni igen gränsen?

- Hur förberedde ni koden för att datan en dag ska ligga i en riktig databas? Vad skulle ni behöva ändra, och vad slipper ni ändra?

## 5. TDD
- Beskriv en red-green-refactor-runda ur er historik (ange commit). Vad skrev ni först och varför?
- När bröt ni mot cykeln, och vad hände då?

## 6. Utökningen
- Vad lade ni till i steg 4? Vad behövde ni **inte** ändra i den gamla koden? Vad visar det?

## 7. Designmönstret
- Vilket mönster valde ni, och vilket problem löste det?
- Vilka alternativ övervägde ni, och varför valde ni bort dem?
- Hade ni klarat er utan?

## 8. Anti-patterns
- Vilka (minst tre) hittade ni, var i koden, och hur löste ni dem?

## 9. Din insats
- Vad gjorde *du* konkret, och vad gjorde din parkollega? Hur delade ni upp arbetet?
- Vad lärde du dig som du inte kunde innan?
- Vad skulle du göra annorlunda nästa gång?

## 10. AI-deklaration

<!-- UTKAST: fakta om AI-användningen hittills. Skriv om med egna ord innan inlämning och fyll på löpande. -->

Jag har använt AI-stöd: Claude Code (Anthropic, modellen Claude Opus 5.5) i terminalen.

**Planering (14 december):**
- Claude läste igenom repot (UPPGIFT.md, GATES.md, README.md, REFLEKTION.md, KODKONTROLL_PROMPT.md och källkoden) och tog fram en arbetsplan med numrerade uppgifter för G och VG.
- Jag valde själv att planen bara skulle beskriva *var och hur* vi skulle leta. Den pekar inte ut buggar, code smells eller felaktiga tester, eftersom uppgiften kräver att vi hittar dem själva och kan berätta hur.
- Jag bestämde hur arbetet skulle delas upp mellan Christopher och mig, och att planen skulle ligga som GitHub-issues.

**Repo och git (14 december), efter mitt godkännande:**
- Claude döpte om forken till `bjorn-och-christopher-iths-cleancode-assignment1`, slog på Issues, bjöd in Christopher och marcusjobb som collaborators och skapade etiketter och 29 issues (G-1 till G-22, VG-1 till VG-7).
- Claude satte min git-e-post i repot till GitHubs noreply-adress.
- Claude skapade den här reflektionsfilen från mallen och skrev det här utkastet till AI-deklarationen.

**Kod, tester och reflektion:**
- [Fyll på löpande: har AI använts till att förklara, granska eller generera kod eller tester? Vad ändrade jag själv?]

**Kodkontroll inför inlämning:**
- [Fyll i om KODKONTROLL_PROMPT.md körs. Det räknas som AI-stöd.]

**Vad jag gjorde själv:**
- [Fyll i.]
