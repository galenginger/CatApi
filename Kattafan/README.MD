Hur min CatController fungerar
I min controller använder jag Entity Framework för att prata med databasen. 
_context.Cats ger mig tillgång till katt-tabellen.

För att filtrera och söka data använder jag LINQ-metoder som Where(). 
Dessa metoder tar emot ett lambda-uttryck som bestämmer vilka katter som ska returneras. T.ex:

Här är c varje katt i databasen, och uttrycket efter => är villkoret, att kattens ras ska matcha det jag söker efter.
Lambda‑uttryck kompileras till delegater.
En delegat fungerar som en metodreferens, och uttrycket c => c.Breed == "Persian" motsvarar en Func<Cat, bool> som tar ett Cat‑objekt som in parameter och returnerar ett booleskt värde.

Entity Framework tar sedan mitt LINQ-uttryck och översätter det till en riktig SQL-fråga mot databasen, så jag slipper skriva SQL själv.

Kort sagt:
*Jag skriver ett lambda-uttryck
*LINQ använder det för att veta vad jag vill ha
*Entity Framework översätter det till SQL
*Databasen svarar och jag får tillbaka C#-objekt

[Exemplet kommer ifrån CatController.CS Rad 64-75]

public async Task<ActionResult<IEnumerable<Cat>>> GetCatsByBreed(string breed)
{
	var cats = await _context.Cats
    	    .Where(c => c.Breed.ToLower() == breed.ToLower())
    	    .ToListAsync();

	if (!cats.Any()) return NotFound($"Hittade ingen {breed}");

	return Ok(cats);
}
