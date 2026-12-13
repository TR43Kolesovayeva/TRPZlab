using Microsoft.EntityFrameworkCore;
using NPPAccessControl.DataAccess.EF;
using NPPAccessControl.DataAccess.UnitOfWork;
using NPPAccessControl.BusinessLogic.DTO;
using NPPAccessControl.BusinessLogic.Services.Impl;
using NPPAccessControl.CCL.Security;
using NPPAccessControl.Models;
using System.Globalization;

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.InputEncoding = System.Text.Encoding.UTF8;

var options = new DbContextOptionsBuilder<NPPAccessControlContext>()
    .UseSqlServer(
        @"Server=localhost\SQLEXPRESS;Database=NPPAccessControlDB;Trusted_Connection=True;TrustServerCertificate=True;")
    .Options;

using (var context = new NPPAccessControlContext(options))
{
    if (!context.Database.CanConnect())
    {
        Console.WriteLine("Database connection: FAILED");
        return;
    }
}

while (true)
{
    Console.WriteLine();
    Console.WriteLine("========================================");
    Console.WriteLine("     NPP ACCESS CONTROL SYSTEM");
    Console.WriteLine("========================================");
    Console.WriteLine("Database connection: SUCCESS");
    Console.WriteLine();
    Console.WriteLine("1. Register person");
    Console.WriteLine("2. Show registered persons");
    Console.WriteLine("3. Show access zones");
    Console.WriteLine("4. Create pass");
    Console.WriteLine("5. Show all passes");
    Console.WriteLine("6. Check pass and access rights");
    Console.WriteLine("7. Show access records");
    Console.WriteLine("0. Exit");
    Console.WriteLine();
    Console.Write("Select an option: ");

    var choice = Console.ReadLine();

    if (choice == "0" || choice == null)
    {
        break;
    }

    using var database = new UnitOfWork(
        new NPPAccessControlContext(options));

    try
    {
        Console.WriteLine();

        switch (choice)
        {
            case "1":
                RegisterPerson(database);
                break;

            case "2":
                ShowPersons(database);
                break;

            case "3":
                ShowZones(database);
                break;

            case "4":
                CreatePass(database);
                break;

            case "5":
                ShowPasses(database);
                break;

            case "6":
                CheckAccess(database);
                break;

            case "7":
                ShowAccessRecords(database);
                break;

            default:
                Console.WriteLine("Invalid option.");
                break;
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error: {ex.Message}");
    }
    finally
    {
        SecurityContext.Clear();
    }

    Console.WriteLine();
    Console.WriteLine("Press Enter to continue...");
    Console.ReadLine();
}

static void SetRole(IUnitOfWork database, string role)
{
    var user = database.Users.GetAll()
        .FirstOrDefault(x => x.Role == role);

    if (user == null)
    {
        throw new InvalidOperationException(
            "Required system user not found.");
    }

    SecurityContext.SetCurrentUser(
        new Identity(user.UserId, user.Username, user.Role));

    Console.WriteLine($"Current user: {user.Username}");
    Console.WriteLine($"Role: {user.Role}");
}

static int ReadId(string prompt)
{
    Console.Write(prompt);

    if (!int.TryParse(Console.ReadLine(), out var id) || id <= 0)
    {
        throw new ArgumentException("Invalid ID.");
    }

    return id;
}

static DateTime ReadDate(string prompt)
{
    Console.Write(prompt);

    if (!DateTime.TryParseExact(
        Console.ReadLine(),
        "yyyy-MM-dd",
        CultureInfo.InvariantCulture,
        DateTimeStyles.None,
        out var date))
    {
        throw new ArgumentException(
            "Invalid date. Use YYYY-MM-DD.");
    }

    return date;
}

static void RegisterPerson(IUnitOfWork database)
{
    SetRole(database, UserRoles.PassOfficeEmployee);

    Console.WriteLine("REGISTER PERSON");

    Console.Write("Full name: ");
    var fullName = Console.ReadLine()?.Trim();

    if (string.IsNullOrWhiteSpace(fullName))
    {
        throw new ArgumentException("Full name is required.");
    }

    Console.WriteLine("1. Employee");
    Console.WriteLine("2. Visitor");
    Console.Write("Person type: ");

    var personType = Console.ReadLine() switch
    {
        "1" => "Employee",
        "2" => "Visitor",
        _ => throw new ArgumentException("Invalid person type.")
    };

    var person = new Person
    {
        FullName = fullName,
        PersonType = personType
    };

    database.Persons.Create(person);
    database.Save();

    Console.WriteLine(
        $"Person registered successfully. ID: {person.PersonId}");
}

static void ShowPersons(IUnitOfWork database)
{
    Console.WriteLine("REGISTERED PERSONS");
    Console.WriteLine("----------------------------------------");

    foreach (var person in database.Persons.GetAll())
    {
        Console.WriteLine(
            $"{person.PersonId} | {person.FullName} | {person.PersonType}");
    }
}

static void ShowZones(IUnitOfWork database)
{
    Console.WriteLine("ACCESS ZONES");
    Console.WriteLine("----------------------------------------");

    foreach (var zone in database.AccessZones.GetAll())
    {
        Console.WriteLine(
            $"{zone.ZoneId} | {zone.ZoneName}");
    }
}

static void CreatePass(IUnitOfWork database)
{
    SetRole(database, UserRoles.PassOfficeEmployee);

    Console.WriteLine();
    Console.WriteLine("CREATE PASS");

    ShowPersons(database);

    var personId = ReadId("Person ID: ");

    var validFrom = ReadDate("Valid from (YYYY-MM-DD): ");
    var validUntil = ReadDate("Valid until (YYYY-MM-DD): ")
        .AddDays(1)
        .AddTicks(-1);

    ShowZones(database);

    Console.Write("Zone IDs separated by commas: ");

    var input = Console.ReadLine() ?? string.Empty;

    var zoneIds = input
        .Split(',', StringSplitOptions.RemoveEmptyEntries)
        .Select(x => int.Parse(x.Trim()))
        .Distinct()
        .ToList();

    var request = new CreatePassDTO
    {
        PersonId = personId,
        ValidFrom = validFrom,
        ValidUntil = validUntil,
        ZoneIds = zoneIds
    };

    var service = new PassService(database);
    var pass = service.CreatePass(request);

    Console.WriteLine();
    Console.WriteLine("PASS CREATED SUCCESSFULLY");
    Console.WriteLine($"Pass ID: {pass.PassId}");
    Console.WriteLine($"Person ID: {pass.PersonId}");
    Console.WriteLine($"Status: {pass.Status}");
    Console.WriteLine($"Valid from: {pass.ValidFrom:yyyy-MM-dd}");
    Console.WriteLine($"Valid until: {pass.ValidUntil:yyyy-MM-dd}");
    Console.WriteLine($"Zones: {string.Join(", ", pass.ZoneIds)}");
}

static void ShowPasses(IUnitOfWork database)
{
    Console.WriteLine("ALL PASSES");
    Console.WriteLine("----------------------------------------");

    foreach (var item in database.Passes.GetAll().ToList())
    {
        var pass = database.Passes.GetWithAccessZones(item.PassId);

        if (pass == null)
        {
            continue;
        }

        Console.WriteLine($"Pass ID: {pass.PassId}");
        Console.WriteLine($"Person: {pass.Person.FullName}");
        Console.WriteLine($"Status: {pass.Status}");
        Console.WriteLine($"Valid from: {pass.ValidFrom:yyyy-MM-dd}");
        Console.WriteLine($"Valid until: {pass.ValidUntil:yyyy-MM-dd}");

        Console.WriteLine(
            $"Zones: {string.Join(", ", pass.PassAccessZones.Select(x => x.AccessZone.ZoneName))}");

        Console.WriteLine("----------------------------------------");
    }
}

static void CheckAccess(IUnitOfWork database)
{
    SetRole(database, UserRoles.CheckpointOperator);

    Console.WriteLine();
    Console.WriteLine("CHECK PASS AND ACCESS RIGHTS");

    var passId = ReadId("Pass ID: ");

    ShowZones(database);

    var zoneId = ReadId("Zone ID: ");

    var service = new AccessService(database);
    var result = service.CheckAccess(passId, zoneId);

    Console.WriteLine();

    Console.ForegroundColor = result.IsAllowed
        ? ConsoleColor.Green
        : ConsoleColor.Red;

    Console.WriteLine(result.IsAllowed
        ? "ACCESS GRANTED"
        : "ACCESS DENIED");

    Console.ResetColor();

    Console.WriteLine($"Reason: {result.Message}");
    Console.WriteLine($"Event time: {result.EventTime}");
}

static void ShowAccessRecords(IUnitOfWork database)
{
    SetRole(database, UserRoles.SecurityManager);

    Console.WriteLine();
    Console.WriteLine("ACCESS RECORDS");
    Console.WriteLine("----------------------------------------");

    var records = database.AccessRecords.GetAll()
        .OrderByDescending(x => x.EventTime)
        .ToList();

    if (records.Count == 0)
    {
        Console.WriteLine("No access records.");
        return;
    }

    foreach (var record in records)
    {
        Console.WriteLine($"Record ID: {record.RecordId}");
        Console.WriteLine($"Pass ID: {record.PassId}");
        Console.WriteLine($"Zone ID: {record.ZoneId}");
        Console.WriteLine($"Operator ID: {record.UserId}");
        Console.WriteLine($"Event time: {record.EventTime}");
        Console.WriteLine($"Event type: {record.EventType}");
        Console.WriteLine("----------------------------------------");
    }
}