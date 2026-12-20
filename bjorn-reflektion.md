# Reflektion: Labb 1

**Förnamn:** Björn
**Par/repo:** Björn och Christopher, https://github.com/bjornpetersson1/bjorn-och-christopher-iths-cleancode-assignment1
**Datum:** 

*Spara filen som `<förnamn>-reflektion.md` (gemener, utan å/ä/ö). Lämna in den privat tillsammans med din zip. Lägg den inte i det delade repot. Skriv med egna ord. Korta, konkreta svar med exempel ur er kod är bättre än långa allmänna.*

## 1. Säkerhetsnätet
Innan jag öppnade koden (steg 1) klickade jag runt i appen och noterade det här som verkade fel:
- Stora och små bokstäver spelar roll när man söker
- Ingen standardiserad öresavrundning
- Accepterar Bjorn@bjorn@Bjorn som giltig epost
- Kan mata in ett minusvärde som pris
- Både Namn och Företag kan vara tomma fält när en ny kund skapas

- Vilka av de befintliga testerna litade du på och vilka gjorde du inte? Varför?  
Så gick jag till väga: jag körde `dotnet test` och undersökte varför de tre röda testerna (Email_without_domain_is_invalid, Search_finds_customer_by_name_in_any_case och Add_gives_every_customer_a_unique_id) var röda. Sedan läste jag varje test och jämförde vad namnet lovar med vad assert faktiskt kollar, följde testet in i produktionskoden det anropar (t.ex. Add, Search och IsValidEmail) och jämförde med det jag såg när jag klickade runt i appen i steg 1.  
-- Normal_email_is_valid() ok men otillräckligt. Testet i sig är rätt, en vanlig adress ska vara giltig. Men ett enda positivt fall säger väldigt lite och det är funktionen IsValidEmail som fel och bara kollar efter @, inte testet. Det behövs fler testfall.  
-- Email_with_only_at_sign_is_accepted() dåligt, testar fel, den godkänner "@" som en giltig epostadress  
-- Email_without_domain_is_invalid() bra, testet uttrycker rätt regel: en adress utan domän ska vara ogiltig. Det är rött för att IsValidEmail returnerar true, så det är koden som är fel, inte testet.  
-- Total_value_is_the_sum_of_all_deals() ok men svagt. Det är rätt i sig, men det är ett enda exempel med två kunder, vilket säger lite om regeln "summan av alla deals".  
-- Archiving_a_premium_customer_is_not_supported() ok. Testet låser att Archive på en PremiumCustomer kastar NotSupportedException och att CrmService.Archive släpper igenom undantaget. Det ser avsiktligt ut att premiumkunder inte ska gå att arkivera, men det framgår inte varför man skulle vilja ha den regeln och testnamnet förklarar det inte heller.  
-- Add_gives_every_customer_a_unique_id() delvis bra. Regeln (unika id) är rätt och testet är rött för att Add ger dubbletter, så det hittade en bugg i hur id:n sätts på nya customers. Men testet är också svagt: namnet är missvisande eftersom det testar add efter delete och om Add skulle vara trasigt och inte lägga till några kunder alls går testet igenom ändå.  
-- Standard_customer_pays_price_plus_vat() dåligt, Hårdkodat pris och momssats, funkar men låser momssatsen.  
-- Premium_customer_gets_ten_percent_off_before_vat() dåligt, Missvisande namn, den testar vad priset är efter moms är pålagt och inte att rabatten ges innan moms  
-- Vip_customer_pays_105_for_a_price_of_100() dåligt, Märkligt test, namnet säger inte vad den testar, eller är det ett karaktärstest? Då känns det mer rätt.  
-- Search_finds_customer_by_company() dåligt, Missvisande namn, testet kollar om resultatet innehåller en customer och inte vilken.
-- Search_finds_customer_by_name_in_any_case() dåligt, testet räknar bara träffar (ett objekt vid sök på "anna") och kollar inte vilken kund som hittas. Search söker både i namn och företag, så en träff ger ett missvisande svar: den säger inte att det var namnet som matchade. Att testet är rött beror på koden, inte testet: regeln (sökning oberoende av skiftläge) är rätt men Search följer den inte. Samma sak som jag såg när jag klickade runt i steg 1.
-- Add_after_delete_gives_the_new_customer_id_3() Dåligt test och dåligt namn, den visar grönt vid en bugg. Både Cecilia och David kommer få id 3 och id ska vara unikt

- Fanns det tester som var gröna men som egentligen låste ett fel? Ge exempel och förklara hur du upptäckte det.  
-- Email_with_only_at_sign_is_accepted() den ger grönt ljus för något som borde vara rött  
-- Add_after_delete_gives_the_new_customer_id_3() bekräftar en bugg, hittade genom att läsa funktionen Add
- Vilka tester saknas? (UPPGIFT steg 2)  
Jag körde en täckningsrapport (`dotnet test --collect:"XPlat Code Coverage"`). Före steg 3 täckte testerna 24 % av raderna och 10 % av grenarna. Alla delar vi tänker ändra i steg 3 saknar tester helt eller delvis:  
-- Kundtjänsten: Update, Stats, ExportCsv och SendWelcomeMail körs aldrig av något test.  
-- Anteckningar: GetNotes, AddNote och DeleteNote har inga tester alls.  
-- Pris och hjälpklasser: en gren i Pricing.Calc körs aldrig och Money och Fmt saknar tester. OldCalc körs inte heller, men om den inte används längre ska koden bort i stället för att testas.  
-- Razor-sidorna: logiken i Customers.razor och Notes.razor (sidindelning, sortering, spara) går inte att enhetstesta så länge den ligger i sidorna. Vi valde bort bUnit, eftersom det kändes som out of scope att dra in ett nytt paket för logik som ändå ska flyttas ut. I stället klickar vi igenom sidan och skriver ner vad den gör i dag, flyttar ut logiken test först och jämför med anteckningarna.  
-- Hög täckning betyder inte bra tester: Search och IsValidEmail har 100 % täckning men bara ett eller två fall var och kantfall saknas.  
- Vilka tester skrev ni själva och vad låste de?  
-- Testisolering (StoreCollection.cs): innan jag skrev nya tester för kundtjänsten kollade jag hur testerna isoleras från varandra. `Store.Customers` och `Store.Notes` är static så det finns en enda lista som alla tester delar. Inom `CrmServiceTests` är det inget problem eftersom xUnit skapar en ny instans per test och konstruktorn nollställer Store före varje test. Men olika testklasser körs parallellt så om en ny testklass (t.ex. för anteckningar) också rör Store kan två tester ändra i listan samtidigt. Då blir testerna ibland röda och ibland gröna (flaky). `[Collection("Store")]` fanns redan på `CrmServiceTests`, men collectionen var inte definierad och kunde därför köras samtidigt som andra. Jag lade till en `[CollectionDefinition("Store", DisableParallelization = true)]` så att alla klasser som rör Store körs en i taget medan övriga tester fortfarande körs parallellt. `dotnet test` gav samma resultat före och efter (24 gröna, samma 3 röda som från start). Nackdelen är att man måste komma ihåg attributet på varje ny testklass som rör Store.  
-- Karakteriseringstester för Update (CrmServiceCharacterizationTests.cs): jag lade dem i en egen fil och klass, dels för att slippa merge-konflikter med Christopher i UnitTest1.cs, dels för att testerna som låser nuvarande beteende ska vara lätta att hitta när vi rättar buggar i steg 5. Jag läste Update och hittade fyra vägar genom metoden och skrev minst ett test per väg:  
--- Okänt id: Update gör ingenting och säger inget. Testet kontrollerar att det fortfarande finns 2 kunder och att ingen fick det nya namnet. Misstänkt, eftersom den som anropar aldrig får veta att uppdateringen misslyckades.  
--- E-post utan @: Update kastar InvalidOperationException("Ogiltig e-post") och Annas e-post är oförändrad.  
--- Tomt namn: "" kastar InvalidOperationException("Namn saknas") och Annas namn är oförändrat. Men "     " och null sparas som namn (en Theory med två fall). Misstänkt. Jag trodde först att null skulle ge NullReferenceException, men == på strängar klarar null, så null == "" blir bara false.  
--- Lyckad uppdatering: Name, Email, Company och DealValue sparas, men Type och Status ignoreras tyst. Misstänkt, eftersom en ändring i appen bara försvinner. Jag noterade också att kundtypen finns både som klassen PremiumCustomer och som strängen Type, vilket vi tar med till steg 3.  
-- Karakteriseringstester för Search: Search söker i både namn och företag men på olika sätt så jag delade upp testerna efter beteende. Varje fall jämför exakt vilka kund-id som kommer tillbaka och inte bara hur många eftersom ett test som bara räknar träffar blir grönt även om fel kund returneras.  
--- Namn: skiftlägeskänsligt. "Anna" hittar Anna men "anna" och "ANNA" hittar ingen. Eftersom det gamla testet visar att sökningen var tänkt att fungera oavsett skiftläge och det var det första jag märkte när jag klickade runt i steg 1.  
--- Företag: skiftlägesokänsligt, "testbolaget" och "TESTBOLAGET" hittar båda Bo.  
--- En kund som matchar både på namn och företag kommer bara med en gång.  
--- Tom sökning returnerar alla kunder. Jag gissade först att den inte skulle hitta något men testet blev rött eftersom alla strängar innehåller "". Jag ändrade facit till det koden faktiskt gör.  
--- null kastar ArgumentNullException. Konstigt eftersom Search inte kontrollerar indata själv. Jag trodde att det skulle bli NullReferenceException från ToLower() men Name.Contains(null) körs först och kastar.  
-- Karakteriseringstester för Add:  
--- En e-post som redan finns kastar InvalidOperationException("E-post finns redan") och ingen kund sparas.  
--- Id sätts alltid till Count + 1 oavsett vilket id man skickar in.  
--- Delete följt av Add kan ge två kunder med samma id. Det är samma bugg som gör det gamla testet add_gives_every_customer_a_unique_id rött.  
--- Dubblettkontrollen är skiftlägeskänslig, så "ANNA@example.test" släpps igenom fast "anna@example.test" redan finns.  
--- Add validerar varken namn eller e-post till skillnad från Update. Tomt namn och e-post utan @ sparas.  
-- Karakteriseringstester för Delete:  
--- Delete tar bort kunden med givet id och låter de andra vara.  
--- Okänt id gör ingenting och kastar inget. Misstänkt, eftersom den som anropar aldrig får veta att inget togs bort.  
--- Finns två kunder med samma id (vilket Add kan ge, se ovan) tas båda bort. Misstänkt.  
-- Karakteriseringstester för GetById:  
--- Okänt id ger null.  
--- Med dubbla id returneras den första kunden. Misstänkt, eftersom den andra kunden då inte går att nå via id.  
-- Karakteriseringstester för Archive:  
--- En vanlig kund får status "Arkiverad" och andra kunder påverkas inte.  
--- En premiumkund kastar NotSupportedException och behåller sin status. Misstänkt, det är ett LSP-brott (se avsnitt 3).  
--- Okänt id gör ingenting och kastar inget. Misstänkt.  
-- Karakteriseringstester för anteckningarna (AddNote, DeleteNote, GetNotes):  
--- AddNote sätter id till antal + 1 och ignorerar id:t som skickas in, samma sätt som Add.  
--- AddNote efter DeleteNote kan därför ge två anteckningar med samma id. Misstänkt, samma bugg som i Add.  
--- AddNote kontrollerar inte att kunden finns, så en anteckning till kund 99 sparas. Misstänkt.  
--- DeleteNote tar bort bara anteckningen med givet id. Okänt id gör ingenting och kastar inget och finns två med samma id tas båda bort. Båda misstänkta, samma beteende som Delete.  
--- GetNotes returnerar själva listan i Store och inte en kopia så den som lägger till i listan ändrar lagret utan att gå via tjänsten. Misstänkt.  
-- Karakteriseringstester för Stats:  
--- Stats ger antal och snitt per status, t.ex. "Active: 1 st, snitt 100\n".  
--- Kunder med status "Arkiverad" räknas inte alls, eftersom Stats bara känner till Active, Lead och Lost. Misstänkt.  
--- Utan kunder ger Stats en tom sträng.  
--- Snittet skrivs med datorns kulturinställning, 12,5 i sv-SE och 12.5 i en-US. Misstänkt, eftersom samma data ger olika resultat på olika datorer. Testet sätter kulturen och återställer den i `finally`, annars kan andra tester på samma tråd få fel kultur.  
-- Karakteriseringstester för ExportCsv:  
--- Rubrikraden plus id, namn och e-post per kund. Företag och affärsvärde kommer inte med.  
--- Semikolon i namnet escapas inte, så "Anna; VD" ger en extra kolumn och raden går sönder. Misstänkt.  
--- Utan kunder ger ExportCsv bara rubrikraden.  
-- Karakteriseringstester för SendWelcomeMail:  
--- Metoden skickar inget mejl utan skriver en rad till konsolen. Testet fångar utskriften med `Console.SetOut` och jämför hela texten.  
--- E-posten kontrolleras inte, så "inte-en-adress" får också ett "mejl". Misstänkt.  
--- En null-kund ger NullReferenceException. Misstänkt, eftersom undantaget inte kastas med flit utan uppstår när `c.Email` läses. Ett avsiktligt fel hade varit ArgumentNullException.  
-- Efter alla metoder i kundtjänsten ger `dotnet test` 81 tester: 78 gröna och samma 3 röda som från start.  
- Siffror före steg 3 (19 december, commit f1278c7), att jämföra med efter refaktoreringen:  
-- Produktionskod (src/CrmApp, .cs och .razor): 15 filer, 647 rader. CrmService.cs 111, Helpers.cs 57, Models.cs 34, Store.cs 27, Program.cs 23, Customers.razor 182, Notes.razor 59, övriga sidor och layout 154.  
-- Testkod: 3 filer, 790 rader. 81 tester: 78 gröna och 3 röda.  
-- Täckning: 45 % av raderna (132 av 296) och 44 % av grenarna (36 av 82). Säkerhetsnätet ökade från 24 % till 45 % av raderna tack vare karakteriseringstesterna. CrmService och Pricing har 100 % radtäckning, Helpers 71 %. Razor-sidorna och Program.cs har 0 %, så den logik som ligger i Customers.razor och Notes.razor är fortfarande otestad.  

## 2. Buggarna
- Lista de buggar ni hittade. För varje: vad var det, hur hittade ni den (test, läsning, klickande) och hur rättade ni den?
- Vilken bugg var svårast att se i den gamla koden och varför? Hjälpte refaktoreringen?
- Tror du att ni hittade alla? Hur skulle du kunna veta det?

De flesta buggarna hittade jag genom att läsa metoderna när jag skrev karakteriseringstester i steg 2 och gick igenom koden för SMELLS.md. Testerna låste sedan beteendet så att det gick att bevisa. I styckena nedan står därför vad i koden som avslöjade varje bugg och bara när den hittades på något annat sätt (ett test som var rött från start eller klickande i appen) skriver jag det.

- **`IsValidEmail` godkände allt som innehöll @** (`Helpers.cs`). `anna@`, `@`, `@@` och `anna@localhost` räknades som giltiga. Jag hittade den genom testerna: `Email_without_domain_is_invalid` var rött från start och när jag skrev karakteriseringstester låste jag beteendet i `At_is_always_an_accepted_email`. Jag bestämde regeln först (exakt ett @, text före, en punkt i domänen som varken står först eller sist, inga mellanslag) och skrev den som ett rött test med 11 fall i `IsValidEmailTests` (c083c3c). Fixen (62c6e83) är vanlig strängkod i stället för regex så att varje rad motsvarar en del av regeln. De två karakteriseringstesterna som låste felet tog jag bort i samma commit eftersom det nya testet täcker alla deras fall.

- **Tre buggar från steg 1 som nästan föll bort.** Listan med buggkandidater i #37 byggde jag på karakteriseringstesterna och genomgången för SMELLS.md. När alla tio kandidaterna hade röda tester jämfördes listan med vad jag hade antecknat när jag klickade runt i appen i steg 1 (avsnitt 1). Det var Claude som påpekade att tre av mina anteckningar saknades i listan, se avsnitt 10. Jag bedömde att de var buggar och de fick röda tester i 71ec2fa:  
-- Negativt dealvärde godkänns både när en kund skapas och vid `Update` och då räknar `Pricing.Calc` fram ett negativt pris (-100 ger -125). Christophers karakteriseringstest låser det beteendet.  
-- En ny kund kan sparas med ett namn som bara är mellanslag och med tomt företag. `SaveNewCustomer` stoppar bara `""` för namnet och kontrollerar inte företaget alls.  
-- `Pricing.Calc` avrundar inte till hela ören, så VIP med 19,99 ger 20,989499999999996.  
Det visar att ingen enskild källa räckte. Karakteriseringstesterna låser bara det jag tänkte på att testa och anteckningarna från appen glömdes bort när arbetet flyttade in i koden.

- **`Search` hittade inte namn med andra stora eller små bokstäver** (`CrmService.Search`). "anna" gav ingen träff på "Anna Exempel" men sökning på företag fungerade oavsett bokstäver. Jag hittade den genom testerna: `Search_finds_customer_by_name_in_any_case` var rött från start och i steg 2 låste jag beteendet i karakteriseringstestet `Search_is_case_sensitive_for_name`. Det röda buggtestet `Search_finds_name_regardless_of_case` skrevs i bcf8ce0. Det förvirrande med metoden var att company gjorde `ToLower()` på samma rad men inte på customer så kunde lätt missats. Fixen (b795eaf) jämför namnet på samma sätt. `ToLower()` på `q` gjorde att `Search(null)` kastade `NullReferenceException` i stället för `ArgumentNullException` som ett annat karakteriseringstest låste, så jag lade till `ArgumentNullException.ThrowIfNull(q)` för att inte ändra mer än buggen. Karakteriseringstestet som låste buggen tog jag bort i samma commit eftersom buggtestet täcker samma fall.
- **Dubblettkontrollen för e-post i `Add` brydde sig om stora och små bokstäver** (`CrmService.Add`). `ANNA@example.test` kunde läggas till fast `anna@example.test` redan fanns. Jag hittade den i steg 2 när jag skrev karakteriseringstester för Add och låste beteendet i `Add_duplicate_email_check_is_case_sensitive`. Det röda buggtestet `Add_rejects_existing_email_regardless_of_case` skrevs i bcf8ce0. Kontrollen fungerar så länge man skriver sin e-post på samma sätt varje gång och en dubblettkontroll ser klar ut bara den finns vilket gjorde att den kunde slunkit igenom. Fixen (6ca3090) jämför e-posten med `ToLower()` på samma sätt som i Search. `Validate` körs innan, så tom e-post når aldrig jämförelsen. Karakteriseringstestet som låste buggen tog jag bort i samma commit.
- **"Sparat!" visades fast kunden inte sparades** (`CrmService.SaveNewCustomer`). Om e-posten redan fanns kastade `Add` "E-post finns redan" men `catch { }` svalde felet och metoden returnerade ändå "Sparat!" så sidan tömde formuläret. Jag hittade den när jag läste `Save` i `Customers.razor` och såg den tomma `catch`. Testet gick inte att skriva förrän logiken flyttats till `CrmService` så det röda testet `SaveNewCustomer_reports_failure_when_email_already_exists` skrevs efter flytten (157c822). Den var svår att se eftersom formuläret beter sig som vid ett lyckat sparande, och en `catch` ser ut som felhantering fast den gömmer felet. Fixen (d5a589d) låter `SaveNewCustomer` anropa `Add` och fånga bara `InvalidOperationException` så meddelandet från `Validate` eller dubblettkontrollen visas. Välkomstmejlet skickas nu bara när kunden faktiskt sparats. I testet bytte jag företag från "" till "Exempel AB" eftersom regeln om företag (nästa bugg) annars hade gett fel meddelande.
- **`Update` godkände `anna@`** (`CrmService.Update`). `Update` hade en egen `Contains("@")` och anropade inte `IsValidEmail` så Add och Update hade olika regler för samma sak. Ledtråden i koden var att `Add` och `Update` kontrollerade e-posten på olika sätt. Efter att `IsValidEmail` skärptes (62c6e83) gällde den strängare regeln bara nya kunder. Det röda testet `Update_rejects_email_that_IsValidEmail_rejects` skrevs i bcf8ce0. Den var svår att se eftersom `Update` kastar "Ogiltig e-post" och alltså ser ut att validera och vanliga adresser går igenom båda kontrollerna. Fixen (387d07b) låter `Update` anropa `Validate` i stället för egna kontroller så reglerna bara finns på ett ställe. En okänd kund ignoreras fortfarande. En bieffekt är att namnet nu kontrolleras före e-posten så om båda är fel blir meddelandet "Namn saknas".
- **Namn som var `null` eller bara blanksteg sparades** (`CrmService.Validate`). Kontrollen var `c.Name == ""`, så `"   "` och `null` gick igenom både i `Update` och när en ny kund skapades. Ledtråden var just `== ""` som bara stoppar den tomma strängen. Blanksteg i namnet såg jag också när jag klickade runt i appen i steg 1. Röda tester: `Update_rejects_missing_name` (bcf8ce0) och `SaveNewCustomer_rejects_whitespace_name` (71ec2fa). Fixen (7fd39b3) byter till `string.IsNullOrWhiteSpace` i `Validate`. Eftersom `Add`, `Update` och `SaveNewCustomer` nu går via `Validate` räckte en rad. Karakteriseringstestet `Update_saves_null_or_whitespace_name` som låste buggen tog jag bort i samma commit.
- **Negativt dealvärde godkändes** (`CrmService.Validate`). En kund kunde sparas med dealvärde -100 både när den skapades och vid `Update` och `Pricing.Calc` räknade då fram ett negativt pris (-125). Den här hittade jag när jag klickade runt i appen i steg 1 och inte genom att läsa koden eftersom det inte fanns någon kontroll att läsa. Röda tester: `SaveNewCustomer_rejects_negative_deal_value` och `Update_rejects_negative_deal_value` (71ec2fa). Fixen (50a855a) lägger till `DealValue < 0` sist i `Validate`, så alla vägar in stoppas. `Pricing.Calc` är oförändrad och karakteriseringstestet `Standard_customer_returning_minus_125_for_the_price_of_minus_100` är kvar och grönt eftersom ett negativt värde inte längre kan nå prisberäkningen via tjänsten (se avsnitt 4).
- **En ny kund kunde sparas utan företag** (`CrmService.SaveNewCustomer`). Formuläret har ett fält för företag men `SaveNewCustomer` kontrollerade det inte allsvilket gjorde att både tomt och bara blanksteg gick igenom. Den hittade jag också när jag klickade runt i appen i steg 1 av samma skäl som dealvärdet: det fanns ingen kontroll att läsa. Rött test: `SaveNewCustomer_rejects_missing_company` ("" och blanksteg, 71ec2fa). Fixen (cabdf56) är en guard clause först i `SaveNewCustomer` som returnerar `SaveResult(false, "Företag saknas")`. Regeln ligger inte i `Validate`, eftersom `Add` och `Update` används med kunder utan företag och en privatperson ska kunna finnas i systemet (se avsnitt 4). En följd är att företaget kontrolleras före namn och e-post så ett helt tomt formulär ger "Företag saknas". Jag valde det framför att anropa `Validate` två gånger för att få meddelandena i formulärets ordning.
- **Var tionde kund visades aldrig vid bläddring** (`CrmService.GetPage`, tidigare `Customers.razor`). Sidan hämtade `Skip(page * 10).Take(9)` så kund 10, 20 och så vidare hoppades över. Ledtråden var två olika tal för samma sak; `Take(9)` och `* 10` (Magic Number, smell 7). Den var svår att se eftersom de första nio kunderna visas som de ska och om man inte har koll på alla kunder och deras id kan det vara svårt att notera att var 10:e kund saknas. Testet gick inte att skriva förrän logiken flyttats till `CrmService` och sidstorleken blivit en parameter så det röda testet `GetPage_shows_every_customer_on_some_page` skrevs efter flytten (157c822). Testet bläddrar igenom sju kunder med sidstorlek 3 och kontrollerar att alla id kommer med. Fixen (a023d00) är `Take(pageSize)` i stället för `Take(pageSize - 1)`.
- **Sidan Anteckningar kraschade när en antecknings kund hade raderats** (`CrmService.GetCustomerName`, tidigare `Notes.razor:14`). `GetById(...).Name` gav `NullReferenceException` när kunden inte fanns. Ledtråden var byggvarningen CS8602 på raden och kraschen bekräftade jag manuellt i appen 19/12. Den var svår att se eftersom sidan fungerar så länge ingen kund med anteckningar raderas och varningen drunknar bland andra byggvarningar. Det röda testet `GetCustomerName_for_deleted_customer_gives_placeholder` skrevs efter att logiken flyttats till `CrmService` (157c822). Fixen (ef93c56) är `GetById(customerId)?.Name ?? "(raderad kund)"` och varningen försvann samtidigt. Varför anteckningarna visas med en platshållare i stället för att raderas med kunden står i avsnitt 4.
- **Statistiken räknade inte arkiverade kunder** (`CrmService.Stats`). Loopen hade grenar för Active, Lead och Lost men ingen för "Arkiverad" så arkiverade kunder hoppades över utan att något sades. Ledtråden var just att det fanns en status i appen som inte fanns bland grenarna. Karakteriseringstestet `Stats_ignores_archived_customers` låste beteendet och togs bort i fixen. Fixen (0f157b9) lägger till en gren för "Arkiverad" i samma stil som de andra sist i resultatet så att de befintliga raderna inte ändras. Variabelnamnen `e` och `se` följer de gamla `a`, `b` och `d` så smell 1 (Mysterious Name) står kvar som listad.
- **CSV-exporten gick sönder när ett fält innehöll semikolon** (`CrmService.ExportCsv`). Fälten skrevs rakt in med `;` mellan, så namnet `Anna; VD` gav fyra kolumner i stället för tre och resten av raden hamnade i fel kolumn. Ledtråden var att strängarna sattes ihop med `+ ";" +` utan någon hantering av vad fälten innehöll. Det var klurigt att hitta eftersom exporten fungerar för alla kunder i testdatan och felet syns först när filen öppnas i Excel. Karakteriseringstestet `ExportCsv_does_not_escape_semicolon_in_name` låste beteendet och togs bort i fixen. Fixen (87dad0f) lägger till hjälpmetoden `CsvField` som följer hela CSV-regeln (RFC 4180): fält med `;`, `"` eller radbrytning omges av citattecken och `"` inuti dubbleras. Jag valde hela regeln i stället för bara semikolon eftersom ett namn med citattecken annars hade gett samma sorts trasiga fil. Bara semikolonfallet har ett test. Fallen med `"` och radbrytning är otestade.

**Hittade vi alla?** Nej, det kan jag inte veta säkert men jag kan mäta hur mycket av koden testerna kör. En täckningsrapport (coverlet och reportgenerator, `dotnet test --collect:"XPlat Code Coverage"`) efter att alla buggar var fixade gav 96,2 % radtäckning och 90,4 % grentäckning i `CrmService`. Rapporten pekade ut fem luckor: tom e-post, status "Lost" i `Stats`, typen "Premium" i `SaveNewCustomer`, `GetCustomerName` för en kund som finns och mest intressant; lyckad sparning i `SaveNewCustomer`. Ingen test kontrollerade att "Sparat!" faktiskt visas när sparningen lyckas trots att just det meddelandet var en av buggarna. Jag skrev fem karakteriseringstester för luckorna (5dd6185). De blev gröna direkt, så det fanns inga fler buggar där och nu är täckningen 100 % för både rader och grenar i `CrmService`. Det som fortfarande inte täcks är Razor-sidorna och `Program` (0 %) och `OldCalc` i `Helpers` som är död kod (smell 4) och medvetet otestad. Totalt för hela projektet är det 59,9 % rader och 64,8 % grenar.

Täckning visar bara att koden körs och inte att testerna kontrollerar rätt sak. Därför körde jag också mutationstestning med Stryker.NET på `CrmService.cs` (`dotnet-stryker --mutate "**/CrmService.cs"`). Stryker gör små ändringar i koden, till exempel `/` till `*` eller en sträng till `""`, och kollar om något test blir rött. Första körningen gav **93,65 %**: 118 av 126 mutanter dödades och 8 överlevde. Tre av de överlevande visade riktiga svagheter trots 100 % täckning:

- Snittet i `Stats` testades bara med en kund per status och då ger `summa / 1` och `summa * 1` samma svar (`CrmService.cs:126–128`).
- Testet för typen "Standard" i `SaveNewCustomer` kontrollerade inte att kunden *inte* blev en `PremiumCustomer` (`:157`).
- Dubbleringen av `"` i `CsvField` var otestad (`:144`), vilket jag redan hade skrivit om i stycket om CSV-buggen.

Jag skärpte tre tester (af39ed2): två kunder per status i `Stats`, `Assert.IsType<Customer>` för Standard och ett namn med citattecken i CSV-exporten. Andra körningen gav **97,62 %**: 123 dödade och 3 överlevande. De tre som är kvar lät jag vara medvetet:

- `Contains("@")` → `Contains("")` (`:59`) är en ekvivalent mutant. `IsValidEmail` kollar redan `@` så kontrollen gör ingenting. Det är dubbletten i smell 6 och Stryker bekräftar den.
- Att ta bort `return;` i `Update` (`:68`) syns bara om en ogiltig kund har ett okänt id.
- Att ta bort `Console.WriteLine` i `Stats` (`:129`) är en sidoeffekt som inte är värd att testa.

Så jag vet fortfarande inte säkert att vi hittat alla buggar men i `CrmService` körs nu varje rad och gren av något test, och nästan varje ändring av logiken fångas. Det som inte mäts är Razor-sidorna och där kan buggar finnas kvar. Kostnaden: täckningsrapporten tar några sekunder, en Stryker-körning tar ungefär en till två minuter och testerna för luckorna och mutanterna tog sammanlagt ungefär 35 minuter.

## 3. SOLID, princip för princip
För **varje** princip ni arbetat med (SRP, OCP, LSP, ISP, DIP):
- Vilket brott fanns i koden (visa en konkret plats)?
- Vad gjorde ni?
- Vad vann ni och vad kostade det (mer kod, fler filer, svårare att följa)?

-- LSP, brottet: `PremiumCustomer.Archive()` (Models.cs) kastar NotSupportedException medan `Customer.Archive()` sätter Status till "Arkiverad". `CrmService.Archive` anropar `GetById(id)?.Archive()` utan att veta vilken subtyp det är så en PremiumCustomer kan inte användas överallt där en Customer förväntas. Jag hittade det när jag skrev karakteriseringstester för Archive i steg 2b. Vad vi gjorde: Christopher löste det i #35 (5fde244). `Customer` fick egenskapen `CanArchive` (`true`), `PremiumCustomer` sätter den till `false` och `Archive()` gör ingenting när den är `false`. I `Customers.razor` visas knappen Arkivera bara när `CanArchive` är sann. Två karakteriseringstester som låste kraschen ändrades till att Premium behåller sin status utan att kasta. Vad vi vann: en `PremiumCustomer` kan nu användas överallt där en `Customer` förväntas och sidan kraschar inte längre när man arkiverar "Bo Testsson". Vad det kostade: `Archive()` på en Premium gör nu ingenting utan att säga det så den som anropar måste fråga `CanArchive` först för att veta om något hände. Sidan gör det, men `CrmService.Archive` gör det inte och regeln finns därför på två ställen. Ett alternativ hade varit att bara de kunder som går att arkivera har en `Archive`-metod via ett eget interface men det hade krävt fler typer för en enda regel.  
-- SRP, brottet: `Customers.razor` hade en TODO som själv sa att logiken inte hörde hemma där. `Save` validerade, valde kundklass, satte startstatus, sparade och bestämde meddelandet, så sidan hade fler skäl att ändras än hur den ser ut (anti-pattern 4, Smart UI). Vad jag gjorde: logiken flyttades till `CrmService` under #37 (75645c7) och i #34 lade jag valideringen i `Add` via en privat `Validate` (f2a5ded). Innan dess validerade bara `SaveNewCustomer` så den som anropade `Add` direkt kunde spara en kund utan namn. Nu går alla vägar in via `Add` igenom samma regler. Vad det kostade: under en period hade `Validate` och `SaveNewCustomer` samma kontroller två gånger tills `SaveNewCustomer` började anropa `Add` i d5a589d (#37). Nu finns reglerna bara i `Validate` förutom kravet på företag som bara gäller formuläret. `CrmService` har fortfarande flera ansvar (kunder, anteckningar, statistik, export, mejl).  
-- ISP, brottet: `ICrmService` har 17 metoder. `Notes.razor` använder 5 och `Customers.razor` 8 och 5 metoder används inte av någon sida. Notes-sidan är alltså beroende av t.ex. `SaveNewCustomer` och `Stats` som den aldrig anropar. Vad jag gjorde: ingenting, medvetet (se avsnitt 4). På datanivån har vi däremot delat: `ICustomerRepository` och `INoteRepository` är separata från #33, så `NoteRepository` behöver inte känna till kunder.

## 4. Avvägningar
- Var valde ni att **inte** följa en princip fullt ut, eller stannade ni tidigare än ni kunde? Varför?
- Vart hade det blivit överdesign? Hur kände ni igen gränsen?  
-- Testisoleringen i steg 2 är ett medvetet plåster. Den riktiga lösningen är att varje test får sin egen Store, men det kräver att Store görs om och skickas in i CrmService (DIP) och i steg 2 fick vi inte ändra produktionskoden. Jag valde en definierad collection i stället för att stänga av parallell körning i hela testprojektet eftersom bara dom tester som rör Store behöver köras en i taget. En gemensam basklass för testerna valde jag bort eftersom det hade varit överdesign för två eller tre testklasser.  
-- För att kunna testa buggarna i razor-sidorna (steg 5) flyttade jag ut logiken till `CrmService` och gjorde bara så mycket som behövdes för att testa dem:  
--- `GetPage(customers, page, pageSize)` tar in listan i stället för att hämta den själv. Sidan bläddrar i den lista den visar, som kan vara ett sökresultat eller en sorterad lista. Om metoden hämtade alla kunder själv skulle sökning och sortering försvinna när man bläddrar och då hade flytten ändrat beteendet. Sidstorleken skickas in som parameter från en konstant `PageSize` i sidan, så att testet kan använda en liten sida och talet 10 bara står på ett ställe.  
--- `Save` gör för mycket: validerar, väljer kundklass, sparar, skickar mejl och bestämmer meddelandet. Ändå flyttade jag den oförändrad till `SaveNewCustomer` och delade inte upp den. Buggen ("Sparat!" fast inget sparades) kommer av två rader tillsammans: `catch { }` sväljer felet och raden efter sätter "Sparat!" oavsett vad som hände. Om jag bara hade flyttat `try`/`catch` hade "Sparat!" blivit kvar i sidan och buggen hade inte gått att testa. Därför flyttade jag även den del som avgör om sparandet lyckades och vilket meddelande som visas. Att dela upp metoden hade varit att fixa smells och de ska bara listas (Long Method och Arrow Code i SMELLS.md). Metoden returnerar en liten `SaveResult(Success, Message)` så att sidan vet om formuläret ska tömmas utan att jämföra med texten "Sparat!". När jag sedan fixade buggen (d5a589d) försvann pyramiden ändå: `SaveNewCustomer` anropar `Add` och fångar felet, så den behöver inga egna kontroller. Att behålla pyramiden hade betytt att varje ny regel i steg 3 (blanksteg, företag, dealvärde) skulle skrivas på två ställen. Jag lät därför Arrow Code och Error hiding försvinna som en följd av fixen och markerade dem som åtgärdade i SMELLS.md, i stället för att medvetet behålla dåligt formad kod.  
--- För anteckningar till en raderad kund valde jag att visa "(raderad kund)" i stället för att radera anteckningarna tillsammans med kunden. Att radera dem är ett affärsbeslut som kunden borde ta och en ersättningstext är den minsta ändringen som stoppar kraschen.  
-- För de tre buggarna från steg 1 valde jag var reglerna ska ligga:  
--- Negativt dealvärde stoppas när kunden sparas, både i `SaveNewCustomer` och i `Update` och inte i `Pricing.Calc`. Då kommer ett negativt värde aldrig in i systemet och `Pricing` kan lita på sina indata. Om `Calc` kastade ett undantag skulle värdet ändå sparas och kundsidan skulle krascha när den visar raden.  
--- Både namn och företag krävs när en kund skapas. Nackdelen är att en privatperson utan företag inte kan läggas in. `Update` kontrollerar fortfarande inte företaget och det är en lucka som vi känner till.  
--- Avrundningen till ören görs i `Pricing.Calc` och inte bara när priset visas. Då blir beloppet rätt där det räknas ut och alla som anropar får samma pris. `Helpers.Money` visar fortfarande inte alltid två decimaler, men den används inte på någon sida, så det felet syns inte för användaren.  
-- Valideringen i `Add` (#34):  
--- `Validate` är en privat metod i `CrmService` och inte en egen `CustomerValidator`-klass. En klass hade gett ett tydligare SRP-exempel men den har bara en användare och en ny fil hade inte gjort något lättare att testa eftersom reglerna redan testas genom `Add`. Om reglerna växer eller behövs på fler ställen är det lätt att bryta ut den senare.  
--- Jag flyttade bara de regler som redan fanns (namn tomt, e-post tom, saknar @, `IsValidEmail`) och kopplade inte `Update` och `SaveNewCustomer` till `Validate` ännu. Det hade gjort flera buggtester gröna i samma commit och då hade refaktoreringen och buggfixarna blandats ihop. Kostnaden är dubbla kontroller en tid. Även dubbelkontrollen `Contains("@")` plus `IsValidEmail` (smell 6) följde med in i `Validate`.  
--- När regeln om dealvärde kom in (#37) hade `Validate` fyra `if` och jag funderade på att göra om dem till en `switch`. Jag valde bort det eftersom en `switch` väljer mellan värden på en sak men de här villkoren gäller olika fält (namn, e-post två gånger och dealvärde). Det hade blivit `switch (true)` med `when` alltså samma villkor i en krångligare form. De fyra `if`-satserna är guard clauses som SMELLS.md föreslår mot Arrow Code. De ligger platt och varje villkor står bredvid sitt felmeddelande. Problemet i den gamla `SaveNewCustomer` var att de var nästlade, inte att de var många. Om reglerna blir betydligt fler är nästa steg en lista med regler eller en egen validator-klass och inte en `switch`.  
-- ISP: jag delade inte `ICrmService`. Det finns en enda implementation, inga fejkar av gränssnittet och inga tester av sidorna, så ett smalare gränssnitt hade inte gjort något billigare i dag. Det hade kostat nya filer och ny DI-registrering i `Program.cs` som Christopher också ändrar. Gränsen till överdesign kände jag igen genom att fråga vem som skulle ha nytta av uppdelningen just nu och svaret var ingen. Ett gränssnitt per sida eller per metod hade följt ISP till punkt och pricka men gjort koden svårare att följa. Om vi börjar testa sidorna med fejkade tjänster är `INoteService` den första jag skulle bryta ut, eftersom Notes-sidan bara använder 5 av 17 metoder.  
-- Tre saker ligger kvar i sidorna: sorteringen i `DoSort`, gränskontrollen för ytterliggare en sida i `Next` och regeln för "FÖRSENAD" i `Notes.razor`. Jag flyttade bara logik när en bugg krävde det för att kunna testas, och ingen av dessa har en känd bugg. De står under anti-pattern 4 i SMELLS.md.  

- Hur förberedde ni koden för att datan en dag ska ligga i en riktig databas? Vad skulle ni behöva ändra och vad slipper ni ändra?

## 5. TDD
- Beskriv en red-green-refactor-runda ur er historik (ange commit). Vad skrev ni först och varför?
- När bröt ni mot cykeln och vad hände då?

- I steg 5 började jag med röd–grön per bugg (`IsValidEmail`: c083c3c och sedan 62c6e83) men efter första buggen bytte vi till att skriva alla röda tester först (bcf8ce0, sju buggar i `CrmServiceBugTests`). Vi ville få en överblick innan vi ändrade något för att se vilka buggar som hänger ihop. Ett exempel är att `Update` har en egen `Contains("@")` och därför inte följer den nya regeln i `IsValidEmail`. Det andra skälet var att fixarna rör `CrmService.cs` och `Data/`, där Christopher refaktorerade samtidigt. Testerna kunde jag skriva utan att störa honom. Kostnaden är att många tester är röda samtidigt och att varje test:-commit hamnar långt ifrån sin fix:-commit i historiken.  
- Buggarna i razor-sidorna gick inte att testa där de låg. Där blev ordningen refactor, rött test och sedan fix. Först flyttade jag logiken till `CrmService` med buggarna kvar (t.ex. `Take(pageSize - 1)` och den tomma `catch`) och `dotnet test` gav samma 13 röda tester före och efter flytten. Sedan skrev jag tre röda tester mot de nya metoderna. Om jag hade flyttat och fixat samtidigt hade det aldrig funnits något rött test som visade buggen. Om jag hade skrivit testet mot en tom metod först hade det varit rött av fel anledning. Kraschen på sidan Anteckningar bekräftade jag också manuellt i appen, eftersom testet bara visar att metoden kastar, inte hur sidan beter sig.  
- En hel runda i #34: först `test:` (7a6e6bd), där jag ersatte karakteriseringstestet `Add_does_not_validate_name_or_email` med `Add_rejects_invalid_name_or_email`. Det var rött i alla tre fallen (27 röda totalt). Sedan `refactor:` (f2a5ded), där `Add` började anropa `Validate`. Det blev 24 röda, samma buggtester som innan jag började så inget annat påverkades. Sist uppdaterade jag SMELLS.md (75cc802). Karakteriseringstestet låste att `Add` *inte* validerade så commiten ändrar beteende trots att den heter `refactor:`. Jag lät det röda testet visa ändringen i historiken i stället för att bara ta bort det gamla testet.

## 6. Utökningen
- Vad lade ni till i steg 4? Vad behövde ni **inte** ändra i den gamla koden? Vad visar det?

## 7. Designmönstret
- Vilket mönster valde ni och vilket problem löste det?
- Vilka alternativ övervägde ni och varför valde ni bort dem?
- Hade ni klarat er utan?

## 8. Anti-patterns
- Vilka (minst tre) hittade ni, var i koden och hur löste ni dem?  
Hela listan finns i [SMELLS.md](SMELLS.md), med plats, varför det är ett problem, föreslagen åtgärd och status för varje punkt. Efter Markus besked rättar vi bara riktiga buggar (steg 5) medans smells och anti-patterns listas i stället för att fixas, om de inte försvinner av sig själva i steg 3.  
-- Anti-patterns: Global state (`Store` med statiska listor), Error hiding (tom `catch` i `Customers.razor`), Arrow Code (fyra nästlade `if` i `Save`) och Smart UI (validering och skapande av kunder i sidan i stället för i tjänsten).  
-- Smells: Mysterious Name (`a`, `sa` i `Stats`), Primitive Obsession (status som lösa strängar), Duplicate Code (id-tilldelningen i `Add` och `AddNote`, dubbel e-postkontroll i `Save`), Dead Code (`OldCalc`), bortkommenterad kod (`Money2`) och Magic Number (sidstorleken 10 och 9).  
-- Det svåraste var att skilja smell från bugg. Frågan jag ställde var: blir resultatet fel för användaren (bugg) eller blir koden bara svår att läsa och ändra (smell)? Ofta var det både och. Den tomma `catch` är ett anti-pattern men den orsakar också en bugg: "Sparat!" visas fast kunden inte sparades. Magic Number-smellen gjorde det möjligt att skriva `Take(9)` på ett ställe och `* 10` på ett annat, så att var tionde kund aldrig visas. I sådana fall listade jag smellen i SMELLS.md och buggen som kandidat i #37.  
-- Global state är planerad att försvinna med repositoryt i steg 3a. Det räcker inte att lägga ett gränssnitt framför `Store`. Repositoryt måste äga sin egen lista annars är datan fortfarande delad. [Fyll i efter steg 3: vilken commit som tog bort det, eller varför det blev kvar.]

## 9. Din insats
- Vad gjorde *du* konkret och vad gjorde din parkollega? Hur delade ni upp arbetet?
- Vad lärde du dig som du inte kunde innan?  
-- Arrange måste vara komplett för den väg man vill testa. När jag skrev karakteriseringstesterna för Update blev mitt test flera gånger rött på fel ställe eftersom jag inte satte Name eller Email och Customer har "" som standardvärde. Då fastnade anropet på e-post- eller namnkontrollen och kom aldrig fram till vägen jag ville testa. Felmeddelandet och radnumret i stack trace visade direkt var det stoppade.  
-- Ett grönt test bevisar inte alltid något. I testet för ogiltig e-post hämtade jag först Anna före och efter anropet och jämförde dem men båda variablerna pekade på samma objekt i listan, så jämförelsen kunde aldrig bli röd. Jag ändrade till att jämföra med ett fast värde ("anna@example.test").  
-- Två asserts i samma test är okej när de kontrollerar samma beteende, t.ex. att Update kastar ett fel och inte hann ändra något. Olika beteenden (som att fyra fält sparas och att Type och Status ignoreras) blev separata tester.  
-- `Select` omvandlar och `Where` filtrerar. Mitt test för dubbla id efter Delete och Add använde `Select(c => c.Id == 2)`, som ger en bool per kund. Count blev därför alltid lika med antalet kunder och testet var grönt oavsett om buggen fanns. Med `Where` räknas bara kunderna som faktiskt har id 2.  
-- Fällan med referenser kom tillbaka i Add, eftersom Add ändrar id:t på samma objekt som jag skickade in. Att jämföra det objektet med det som GetById returnerar jämför ett värde med sig självt. Jag ändrade till att jämföra med ett fast värde (3).  
-- I ett karakteriseringstest är det koden som har rätt och inte min gissning. För tom sökning och null gissade jag fel och det röda testet visade vad koden faktiskt gör.
- Vad skulle du göra annorlunda nästa gång?

## 10. AI-deklaration

<!-- UTKAST: fakta om AI-användningen hittills. Skriv om med egna ord innan inlämning och fyll på löpande. -->

Jag har använt AI-stöd: Claude Code (Anthropic, modellen Claude Opus 5.5) i terminalen.

**Planering (14 december):**
- Claude läste igenom repot (UPPGIFT.md, GATES.md, README.md, REFLEKTION.md, KODKONTROLL_PROMPT.md och källkoden) och tog fram en arbetsplan med numrerade uppgifter för G och VG.
- Jag valde själv att planen bara skulle beskriva *var och hur* vi skulle leta. Den pekar inte ut buggar, code smells eller felaktiga tester, eftersom uppgiften kräver att vi hittar dem själva och kan berätta hur.
- Jag bestämde hur arbetet skulle delas upp mellan Christopher och mig och att planen skulle ligga som GitHub-issues.

**Repo och git (14 december), efter mitt godkännande:**
- Claude döpte om forken till `bjorn-och-christopher-iths-cleancode-assignment1`, slog på Issues, bjöd in Christopher och marcusjobb som collaborators och skapade etiketter och 29 issues (G-1 till G-22, VG-1 till VG-7).
- Claude satte min git-e-post i repot till GitHubs noreply-adress.
- Claude skapade den här reflektionsfilen från mallen och skrev det här utkastet till AI-deklarationen.

**Ny struktur på issues (17 december), efter mitt godkännande:**
- Jag tyckte att de gamla issuerna var röriga och att numren krockade med stegen i UPPGIFT.md. Jag bad Claude göra om planen så att den följer UPPGIFT.md: Claude skapade issues #30–#40, en per steg och i samma ordning (steg 1, 2a, 2b, 3a–3c, 4–8) och stängde de gamla #1–#29 med en hänvisning till vilken ny issue som ersätter dem.

**Kod, tester och reflektion:**
- Steg 2a, bedömning av befintliga tester (#31): jag bedömde testerna och körde täckningsrapporten själv. Claude granskade mina bedömningar i reflektionen.
- Steg 2b, karakteriseringstester (#32, 18 december): Claude jämförde Christophers commits med issue #32 och listade vad som var kvar. Sedan höll Claude koll på vad som var nästa steg i arbetet. Jag skrev testerna själv och Claude granskade dom och körde `dotnet test`.
- För Search och Add (#32, 18 december) gav Claude förslag på testfall som InlineData-rader till Search-testerna och skrev förslag på commitmeddelanden. Claude granskade testerna och pekade på fel, t.ex. att `Select` i stället för `Where` gjorde ett test grönt av fel anledning och jag rättade dem.
- För Delete, GetById och Archive (#32, 19 december) kontrollerade Claude testerna och körde `dotnet test`.
- LSP-brottet i Archive (19 december): jag hittade det när vi läste Archive inför testerna. På min begäran skrev Claude en kommentar om det på issue #35 och en punkt om det i avsnitt 3 i den här reflektionen.
- För anteckningarna (AddNote, DeleteNote och GetNotes) samt Stats, ExportCsv och SendWelcomeMail (#32, 19 december) valde jag vilka fall testerna skulle låsa och Claude formulerade testerna.
- Razorbuggarna (#37, 19 december): Claude ställde designfrågorna med svarsalternativ och jag valde: logiken till `CrmService`, refactor före rött test, listan och sidstorleken som parametrar till `GetPage` och en ersättningstext för raderade kunder. För `Save` visste jag inte hur mycket som skulle flyttas, så jag frågade Claude. Jag gick på Claudes förslag att flytta metoden oförändrad och returnera `SaveResult`. Claude skrev refactorn, de tre röda testerna och uppdateringarna i SMELLS.md och issue #37. Jag kontrollerade kraschen på sidan Anteckningar manuellt i appen.
- De tre buggarna från steg 1 (#37, 19 december): Claude påpekade att tre av mina observationer från steg 1 saknades i listan med buggkandidater. Jag beslutade att de var buggar. Jag definierade vad som är rätt beteende: negativt dealvärde stoppas när kunden sparas, namn och företag krävs och priset avrundas i `Pricing.Calc`. Claude skrev de röda testerna och raderna i issue #37 och jag gjorde commiten (71ec2fa).
- [Fyll på löpande: har AI använts till att förklara, granska eller generera kod eller tester? Vad ändrade jag själv?]

**Kodkontroll inför inlämning:**
- [Fyll i om KODKONTROLL_PROMPT.md körs. Det räknas som AI-stöd.]

**Vad jag gjorde själv:**
- [Fyll i.]
