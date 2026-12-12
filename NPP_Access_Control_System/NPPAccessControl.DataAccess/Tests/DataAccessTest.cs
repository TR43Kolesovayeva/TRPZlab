using NPPAccessControl.DataAccess.EF;
using NPPAccessControl.Models;

namespace NPPAccessControl.DataAccess.Tests;

public static class DataAccessTest
{
    public static string Run()
    {
        using var context = new NPPAccessControlContext(
            DatabaseConfiguration.CreateOptions());

        if (!context.Database.CanConnect())
            return "Database connection: FAILED";

        var results = new List<string>();

        results.Add("Database connection: PASS");

        using var transaction = context.Database.BeginTransaction();

        var person = new Person
        {
            FullName = "Test Person",
            PersonType = "Visitor"
        };

        context.Persons.Add(person);
        context.SaveChanges();

        results.Add("CREATE: PASS");

        context.ChangeTracker.Clear();

        var savedPerson = context.Persons.Find(person.PersonId);

        if (savedPerson == null)
            throw new Exception("READ: FAILED");

        results.Add("READ: PASS");

        savedPerson.FullName = "Updated Test Person";
        context.SaveChanges();
        context.ChangeTracker.Clear();

        var updatedPerson = context.Persons.Find(person.PersonId);

        if (updatedPerson?.FullName != "Updated Test Person")
            throw new Exception("UPDATE: FAILED");

        results.Add("UPDATE: PASS");

        context.Persons.Remove(updatedPerson);
        context.SaveChanges();
        context.ChangeTracker.Clear();

        if (context.Persons.Find(person.PersonId) != null)
            throw new Exception("DELETE: FAILED");

        results.Add("DELETE: PASS");

        transaction.Rollback();

        results.Add("All CRUD operations completed successfully.");

        return string.Join(Environment.NewLine, results);
    }
}