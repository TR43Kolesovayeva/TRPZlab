using NPPAccessControl.DataAccess.EF;
using NPPAccessControl.DataAccess.UnitOfWork;
using NPPAccessControl.Models;

namespace NPPAccessControl.DataAccess.Tests;

public static class RepositoryTest
{
    public static string Run()
    {
        using var context = new NPPAccessControlContext(
            DatabaseConfiguration.CreateOptions());

        using IUnitOfWork unitOfWork = new UnitOfWork.UnitOfWork(context);

        using var transaction = context.Database.BeginTransaction();

        var results = new List<string>();

        var person = new Person
        {
            FullName = "Repository Test Person",
            PersonType = "Visitor"
        };

        unitOfWork.Persons.Create(person);
        unitOfWork.Save();

        results.Add("Repository CREATE: PASS");

        context.ChangeTracker.Clear();

        var savedPerson = unitOfWork.Persons.Get(person.PersonId);

        if (savedPerson == null)
            throw new Exception("Repository READ: FAILED");

        results.Add("Repository READ: PASS");

        savedPerson.FullName = "Updated Repository Person";

        unitOfWork.Persons.Update(savedPerson);
        unitOfWork.Save();

        context.ChangeTracker.Clear();

        var updatedPerson = unitOfWork.Persons.Get(person.PersonId);

        if (updatedPerson?.FullName != "Updated Repository Person")
            throw new Exception("Repository UPDATE: FAILED");

        results.Add("Repository UPDATE: PASS");

        unitOfWork.Persons.Delete(person.PersonId);
        unitOfWork.Save();

        context.ChangeTracker.Clear();

        if (unitOfWork.Persons.Get(person.PersonId) != null)
            throw new Exception("Repository DELETE: FAILED");

        results.Add("Repository DELETE: PASS");
        results.Add("Unit of Work Save: PASS");

        transaction.Rollback();

        results.Add("All repository tests passed successfully.");

        return string.Join(Environment.NewLine, results);
    }
}