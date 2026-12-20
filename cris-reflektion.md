# Reflektion: Labb 1

**Förnamn:** Christopher
**Par/repo:** Björn och Christopher, https://github.com/bjornpetersson1/bjorn-och-christopher-iths-cleancode-assignment1
**Datum:**

_Spara filen som `<förnamn>-reflektion.md` (gemener, utan å/ä/ö). Lämna in den privat tillsammans med din zip. Lägg den inte i det delade repot. Skriv med egna ord. Korta, konkreta svar med exempel ur er kod är bättre än långa allmänna._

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

    Email_with_only_at_sign_is_accepted låser att enbart ett "@" räcker. Upptäckte det genom att också ha testat att skapa en customer med enbart ett "@".

- Vilka tester skrev ni själva, och vad låste de?

    Unknown_types_pays_as_standard_types låser att alla okända typer är standardtyper. Såg i Pricing.Calc att en else var otestad, så ville testa detta.

    Lowercase_vip_pays_as_standard_type låser att storleken på bokstäver spelar roll genom att testa "vip" istället för "VIP". Upptäcktes när jag lade till en customer.

    Standard_customer_returning_minus_125_for_the_price_of_minus_100 låser att minusvärden är giltiga. Upptäcktes när jag lade till en customer.

    Standard_customer_pays_0_for_the_price_of_0 låser att det är ok att använda 0. Upptäcktes pga att jag testade minus och ville då också testa med 0.

    VIP_price_with_decimals_has_rounding_error låser att det blir fel när priset har decimaler, alltså att double används och inte decimal, vilket är standard för valuta. Upptäcktes när jag såg att double användes i kod och inte med decimal. Så testade priset 19.99 för att se vad som returnerades.

    At_is_always_an_accepted_email låser att oavsett andra typiska ogiltiga tecken i en email, så som whitespace eller dubbla "@" fortfarande är giltigt. Upptäcktes också när jag skapade en customer samt i det äldre testet Email_without_domain_is_invalid

    Money_does_not_get_rounded låser att avrundningen inte fungerar. Valuta har standard att ha .00 inte .0. Men det viktigaste som upptäcktes och som jag kunde låsa var att svensk region behövdes. Detta var grönt av en slump men hade inte varit det om jag hade en annan region på min datorsettings.

    Lower_or_upper_case_type_matters låser att det är skillnad på "VIP" och "vip" samt "Premium" och "premium". Upptäcktes tidigare på "VIP" men ville se om det även stämde på "Premium".

## 2. Buggarna

- Lista de buggar ni hittade. För varje: vad var det, hur hittade ni den (test, läsning, klickande) och hur rättade ni den?

1. Notes.Razor visar Customer.Name men om namn eller kund saknas krashar sidan. Behöver lägga till ett "?" innan ".name".

- Vilken bugg var svårast att se i den gamla koden, och varför? Hjälpte refaktoreringen?
- Tror du att ni hittade alla? Hur skulle du kunna veta det?

## 3. SOLID, princip för princip

För **varje** princip ni arbetat med (SRP, OCP, LSP, ISP, DIP):

- Vilket brott fanns i koden (visa en konkret plats)?
- Vad gjorde ni?
- Vad vann ni, och vad kostade det (mer kod, fler filer, svårare att följa)?

SRP: CrmService blandade logik och lagring. CrmService fick behålla logiken (dubblerad email, ogiltig epost, tomt namn) medan repositories fick ta hand om lagringen (Id-tilldelning, listhantering (Add, Delete, GetAll, GetById)).

DIP:

- CrmService använde Store.Customers och Store.Notes på 14 ställen. Notes.razor använde Store.Customers på rad 14.
- Sidorna skapade new CrmService().
- Skapade istället ICustomerRepository + CustomerRepository, INoteRepository + NoteRepository i Data/. Nu får CrmService repositories genom konstruktorn.
- AddScoped finns i Program.cs, sidorna använder @inject ICrmService.
- Nu känner bara Data/ till Store
- Testerna visar fortfarande samma tre 3 (röda) fel av 81 tester.
- 4 nya filer skapades, men för att byta till t.ex en databas räcker det nu med en ny klass i Data/ och en rad i Program.cs.

OCP:

En if-kedja i Pricing.Calc i Helpers.cs hade c.Type "Standard", "Premium", och "VIP". Skulle jag vilja lägga till ytterliggare en typ hade jag behövs lägga in en till else if i en metod som redan fungerar.
Skapade därför en ICustomerType med logiken CalculatePrice(double price), och en klass per typ i CustomerTypes. Nu slår Calc upp typen med en Dictionary samt den faller tillbaka på en TryGetValue.
Detta gav 4 nya filer.

LSP:

PremiumCustomer.Archive() kastade NotSupportedException. Arkivera-knappen kunde krasha appen, tex på "Bo Testsson".
Löste genom att lägga till CanArchive på Customer med 'true' och på PremiumCustomer 'false'. Arkivera-knappen gör nu ingenting om CanArchive är false.

Behövde sedan ändra två karakteriseringstester: Archiving_a_premium_customer_does_not_throw och Archive_premium_customer_keeps_status_without_throwing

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

- Vad gjorde _du_ konkret, och vad gjorde din parkollega? Hur delade ni upp arbetet?
- Vad lärde du dig som du inte kunde innan?
- Vad skulle du göra annorlunda nästa gång?

## 10. AI-deklaration

Jag har använt AI-stöd: Claude Code (Anthropic, modellen Claude Opus 5.5) i terminalen.

**Kod, tester och reflektion:**

- Var längesedan jag använde C# så jag ville bli påmind om vad "static" gör.
- Jag bad Claude att vara min handledare och att den inte skulle ge mig svaren. Jag ställde frågor som "Vad är skillnaden på [Fact] och [Theory] förutom att jag kan skicka in olika värden?". Claude fick mig också att inse nya saker, när jag skrev in testpris-resultat använde jag komma-tecken, Claude frågade varför expected var med komma och inte punkt som double var skrivet som och bad mig att googla på CultureInfo xunit.
- Bad den också att guidea mig med testnamnen när jag inte riktigt kunde få till dem.
- Bad Claude att granska min reflektion, den kom med synpunkter om saker jag glömt nämna, tex exaktare kodrader eller ha bättre förklaringar.
- Ber ofta Claude att ta ner Björns senaste push, lösa eventuella konflikter och sedan pusha mitt för att spara tid.
- Frågade Claude varför den skrev med sig som Co-Author i vissa commits. Fick veta att det är standard om man ber den commita. Från och med nu commitar bara jag. Koden i 70a4a7b, a7d6df6, och 844f723 har jag skrivit.
- Pga tidsbrist: Efter att jag skapat StandardCustomerType och dess Interface bad jag Claude göra liknande på Premium och VIP för att spara tid.
- Jag bad Claude refaktorisera Pricing.Calc genom att använda Dictionary och TryGetValue.
- Sa till Claude att lägga till en boolean CanArchive och sedan dölja knappen Arkivera.

**Kodkontroll inför inlämning:**

- [Fyll i om KODKONTROLL_PROMPT.md körs. Det räknas som AI-stöd.]

**Vad jag gjorde själv:**

- [Fyll i.]
