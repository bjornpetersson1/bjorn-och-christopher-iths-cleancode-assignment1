# Reflektion: Labb 1

**Förnamn:** Björn
**Par/repo:** Björn och Christopher, https://github.com/bjornpetersson1/bjorn-och-christopher-iths-cleancode-assignment1
**Datum:** 

*Spara filen som `<förnamn>-reflektion.md` (gemener, utan å/ä/ö). Lämna in den privat tillsammans med din zip. Lägg den inte i det delade repot. Skriv med egna ord. Korta, konkreta svar med exempel ur er kod är bättre än långa allmänna.*

## Uppgifter
### 1. Lär känna appen
Några saker som är fel:
- Stora och små bokstäver spelar roll när man söker
- Ingen standardiserad öresavrundning
- Accepterar Bjorn@bjorn@Bjorn som giltig epost
- Kan mata in ett minusvärde som pris
- Både Namn och Företag kan vara tomma fält när en ny kund skapas

### 2. Säkerhetsnät
Tre test failar:
    Email_without_domain_is_invalid
    Search_finds_customer_by_name_in_any_case
    Add_gives_every_customer_a_unique_id


Det finns redan några tester. **Lita inte blint på dem.** Läs dem, kör dem och bedöm dem. Skriv sedan **karakteriseringstester** som låser appens nuvarande beteende på de delar ni tänker ändra. Ändra inte produktionskoden i det här steget.

Vilka tester är bra, vilka är fel och vilka saknas? Det ska stå i reflektionen.

## Reflektion

### 1. Säkerhetsnätet
- Vilka av de befintliga testerna litade du på, och vilka gjorde du inte? Varför?  
-- Litade inte på Normal_email_is_valid() då assertchecken bara kollade om inmatningen innehöll @  
-- Email_with_only_at_sign_is_accepted() testar fel, den godkänner "@" som en giltig epostadress  
-- Email_without_domain_is_invalid() förväntar sig att metoden den anropar ska returnera false, vilket den inte gör  
-- Total_value_is_the_sum_of_all_deals() Den kollar bara värdet exakt nu, om det skulle tillkomma en deal så failar testet  
-- Archiving_a_premium_customer_is_not_supported() Låser testet till en riktig kund, skulle det förändras failer testet  
-- Add_gives_every_customer_a_unique_id() Litar jag någorlunda på, den hittade en bugg i hur unika id:n sätts på nya customers  
- Fanns det tester som var gröna men som egentligen låste ett fel? Ge exempel och förklara hur du upptäckte det.  
-- Email_with_only_at_sign_is_accepted() den ger grönt ljus för något som borde vara rött  
-- Total_value_is_the_sum_of_all_deals() låser totalsumman av deals till hur det såg ut när testet skrevs  
- Vilka tester skrev ni själva, och vad låste de?

### 2. Buggarna
- Lista de buggar ni hittade. För varje: vad var det, hur hittade ni den (test, läsning, klickande) och hur rättade ni den?
- Vilken bugg var svårast att se i den gamla koden, och varför? Hjälpte refaktoreringen?
- Tror du att ni hittade alla? Hur skulle du kunna veta det?

### 3. SOLID, princip för princip
För **varje** princip ni arbetat med (SRP, OCP, LSP, ISP, DIP):
- Vilket brott fanns i koden (visa en konkret plats)?
- Vad gjorde ni?
- Vad vann ni, och vad kostade det (mer kod, fler filer, svårare att följa)?

### 4. Avvägningar
- Var valde ni att **inte** följa en princip fullt ut, eller stannade ni tidigare än ni kunde? Varför?
- Vart hade det blivit överdesign? Hur kände ni igen gränsen?

- Hur förberedde ni koden för att datan en dag ska ligga i en riktig databas? Vad skulle ni behöva ändra, och vad slipper ni ändra?

### 5. TDD
- Beskriv en red-green-refactor-runda ur er historik (ange commit). Vad skrev ni först och varför?
- När bröt ni mot cykeln, och vad hände då?

### 6. Utökningen
- Vad lade ni till i steg 4? Vad behövde ni **inte** ändra i den gamla koden? Vad visar det?

### 7. Designmönstret
- Vilket mönster valde ni, och vilket problem löste det?
- Vilka alternativ övervägde ni, och varför valde ni bort dem?
- Hade ni klarat er utan?

### 8. Anti-patterns
- Vilka (minst tre) hittade ni, var i koden, och hur löste ni dem?

### 9. Din insats
- Vad gjorde *du* konkret, och vad gjorde din parkollega? Hur delade ni upp arbetet?
- Vad lärde du dig som du inte kunde innan?
- Vad skulle du göra annorlunda nästa gång?

### 10. AI-deklaration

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
