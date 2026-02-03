# Hur min `CatController` fungerar

I min controller använder jag **Entity Framework** för att kommunicera med databasen.  
`_context.Cats` ger mig tillgång till tabellen som innehåller alla katter.

## Filtrering och sökning med LINQ

För att filtrera och söka data använder jag LINQ‑metoder som `Where()`.  
Dessa metoder tar emot ett **lambda‑uttryck** som bestämmer vilka objekt som ska returneras.

Exempel:

```csharp
.Where(c => c.Breed.ToLower() == breed.ToLower())
```

Här är "c" varje katt i databasen, och uttrycket efter "=>" är villkoret som avgör om katten ska tas med i resultatet.

## Lambda‑uttryck och delegater

Lambda‑uttryck kompileras till **delegater**.  
En delegat fungerar som en metodreferens.

Exempel:

```csharp
c => c.Breed == "Persian"
```

Detta motsvarar en:

```csharp
Func<Cat, bool>
```

…alltså en funktion som tar ett "Cat" objekt som inparameter och returnerar ett booleskt värde.

## Hur Entity Framework hanterar detta

Entity Framework tar mitt LINQ‑uttryck och översätter det till en riktig **SQL‑fråga** mot databasen.  
Det innebär att jag slipper skriva SQL själv och ändå får optimerade databasfrågor.

### Flödet kan sammanfattas så här:

1. Jag skriver ett lambda‑uttryck  
2. LINQ använder det för att förstå vad jag vill filtrera  
3. Entity Framework översätter det till SQL  
4. Databasen kör frågan och returnerar C#‑objekt  

---

# Kodexempel (från "CatController.cs", rad 64–75)

```csharp
public async Task<ActionResult<IEnumerable<Cat>>> GetCatsByBreed(string breed)
{
    var cats = await _context.Cats
        .Where(c => c.Breed.ToLower() == breed.ToLower())
        .ToListAsync();

    if (!cats.Any())
        return NotFound($"Hittade ingen {breed}");

    return Ok(cats);
}
```

