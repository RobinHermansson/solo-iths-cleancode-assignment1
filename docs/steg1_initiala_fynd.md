**Skriv ner tre saker som ni tycker är konstiga innan ni öppnar koden**

*Större problem först:*
 * BUG: Tar man bort Kunder som hänvisas i Anteckningar så kraschar programmet när man försöker gå in i "Anteckningar".
 * Feature/UX: Får ingen "Confirmation" när man tar bort en Kund, så den bara tas bort, vilket kan ha förrödiska konsekvenser om det var av misstag.
 * BUG: Premium-kunder kan inte arkiveras, för då verkar appen gå sönder. De kan dock Raderas!
 * BUG: På tok för många nummer efter decimal-tecknet på t.ex. "1101,7250000000001" där kalkylatorn inte ens kan ta in nummer sekvensen. - troligen p.g.a. fel datatype. Borde vara Decimal för pengar
 * Logik/BUG: Söken verkar vara case sensitive på Förnamn men inte Efternamn?
 * UX: Snitt-uträkningen känns inte helt logisk eller uppenbar vad för snitt som beräknas. Det är också okonsekvent hur många decimaler som skrivs ut.
 * Logik/UX: "Status" är helt olika varianter, så om man lägger till en VIP användare så räknas den inte in under "Active", men den räknas in som "Lead"...? Varför finns då Lead som en räknare eller Status öht.?
 * UX: Det går inte att trycka på "Arkivera" igen för att återställa till föregående status, eller ändra status alls mer än till "Arkvierad" eller att Radera.