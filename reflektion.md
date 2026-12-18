# Reflektion - Labb 2

I den här laborationen använde vi en array för att lagra
temperaturerna för maj månad. Vi valde en array eftersom
maj har 31 dagar och vi redan vet hur många temperaturer
som behöver lagras.

En begränsning med en array är att den har en fast storlek.
Om Disa vill analysera flera månader eller lägga till fler
dagar räcker inte vår nuvarande array. Då behöver vi skapa
en större array och kopiera över den gamla datan.

En annan lösning skulle kunna vara att använda en List.
Till skillnad från en array kan en List ändra sin storlek
under programmets gång. Det skulle göra programmet mer
flexibelt om Disa vill lägga till eller ta bort temperaturer.

Under laborationen har vi också förstått varför det är
viktigt att kopiera en array innan vi sorterar den.
På så sätt behåller vi kopplingen mellan datum och
temperatur i originalarrayen.

Vi tycker att en array fungerar bra för den här uppgiften
eftersom antalet dagar är bestämt. För ett större och mer
flexibelt program skulle en List kunna vara ett bättre
alternativ.
