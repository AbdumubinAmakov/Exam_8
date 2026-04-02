
var persons = new List<Person>{
    new Person{Id=1, Name="Abdumubin", Age=20, CityId=1},
    new Person{Id=2, Name="Muhammad", Age=21, CityId=2},
    new Person{Id=3, Name="Salom", Age=22, CityId=3},
    new Person{Id=4, Name="Salim", Age=25, CityId=4},
    new Person{Id=5, Name="Hakim", Age=18, CityId=5}
};

var cities = new List<City>{
    new City{Id=1, Name="Dushanbe",Population=2000000,CountryId=1},
    new City{Id=2, Name="Isfara",Population=3100000, CountryId=2},
    new City{Id=3, Name="Isfara", Population=12000000,CountryId=3},
    new City{Id=4, Name="Dushanbe",Population=2200000,CountryId=4},
    new City{Id=5, Name="Dushanbe", Population=5400000,CountryId=5}
};

var countries = new List<Country>{
    new Country{Id=1, Name="Tojikiston"},
    new Country{Id=2, Name="Tojikiston"},
    new Country{Id=3, Name="Tojikiston"},
    new Country{Id=4, Name="Tojikiston"},
    new Country{Id=5, Name="Tojikiston"}
};

// task1
System.Console.WriteLine("----------Task1----------");
var task1 = from p in persons
            join c in cities on p.CityId equals c.Id
            where c.Population > 3000000
            select new
            {
                Name = p.Name,
                population = c.Population
            };
foreach (var item in task1)
{
    Console.WriteLine($"{item.Name}-{item.population}");
}


//Task2
var task2 = cities
    .GroupBy(c => c.Population)
    .SelectMany(g =>
    {
        var avg = g.Average(c => c.Population);
        return g.Where(c => c.Population > avg);
    });



//task3
System.Console.WriteLine("----------Task3----------");
var task3 = cities
    .GroupBy(c => c.CountryId)
    .Select(g => g.OrderByDescending(c => c.Population).First());
foreach (var item in task3)
{
    System.Console.WriteLine($"{item.Name}-{item.Population}");
}

//task4
System.Console.WriteLine("----------Task4----------");
var task4 = from p in persons
            join c in cities on p.CityId equals c.Id
            join co in countries on c.CountryId equals co.Id
            select new
            {
                p.Name,
                City = c.Name,
                Country = co.Name
            };
foreach (var item in task4)
{
    System.Console.WriteLine($"{item.Name}-{item.City}-{item.Country}");
}

//task5
System.Console.WriteLine("----------Task5----------");
var task5 = from c in cities
            join p in persons on  c.Id  equals p.CityId
            where p.Name.ToLower() == "alice"
            select new
            {
                name = c.Name
            };


//task9
System.Console.WriteLine("----------Task9----------");
var task9 = from p in persons
            join c in cities on p.CityId equals c.Id
            group p by c.CountryId into g
            select g.OrderBy(x => x.Age).First();

foreach (var item in task9)
{
    System.Console.WriteLine($"{item.Name}");
}
//task14
System.Console.WriteLine("----------Task14----------");
var task14 = from c in cities
             where !persons.Any(p => p.CityId == c.Id)
             select c.Name;



// task15
System.Console.WriteLine("----------Task15----------");
var task15 = from d in countries
             join c in cities on d.Id equals c.CountryId
             join p in persons on c.Id equals p.CityId
             group d by d.Name into g
             select new
             {
                 Name = g.Key,
                 Count = persons.Count()
             };
foreach (var item in task15)
{
    System.Console.WriteLine($"{item.Name}-{item.Count}");
}
public class Person
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Age { get; set; }

    public int CityId { get; set; }
}

public class City
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Population { get; set; }

    public int CountryId { get; set; }
}

public class Country
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}