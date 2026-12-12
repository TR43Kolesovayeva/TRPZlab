using Microsoft.EntityFrameworkCore;
using Moq;
using Xunit;
using NPPAccessControl.Models;

namespace NPPAccessControl.DataAccess.Tests;

public class BaseRepositoryUnitTests
{
    [Fact]
    public void Create_InputPersonInstance_CalledAddMethodOfDbSetWithPersonInstance()
    {
        var options = new DbContextOptionsBuilder<DbContext>()
            .Options;

        var mockContext = new Mock<DbContext>(options);
        var mockDbSet = new Mock<DbSet<Person>>();

        mockContext
            .Setup(context => context.Set<Person>())
            .Returns(mockDbSet.Object);

        var repository = new TestPersonRepository(mockContext.Object);
        var expectedPerson = new Person { PersonId = 1 };

        repository.Create(expectedPerson);

        mockDbSet.Verify(
            dbSet => dbSet.Add(expectedPerson),
            Times.Once());
    }

    [Fact]
    public void Get_InputId_CalledFindMethodOfDbSetWithCorrectId()
    {
        var options = new DbContextOptionsBuilder<DbContext>()
            .Options;

        var mockContext = new Mock<DbContext>(options);
        var mockDbSet = new Mock<DbSet<Person>>();

        mockContext
            .Setup(context => context.Set<Person>())
            .Returns(mockDbSet.Object);

        var expectedPerson = new Person { PersonId = 1 };

        mockDbSet
            .Setup(dbSet => dbSet.Find(expectedPerson.PersonId))
            .Returns(expectedPerson);

        var repository = new TestPersonRepository(mockContext.Object);

        var actualPerson = repository.Get(expectedPerson.PersonId);

        mockDbSet.Verify(
            dbSet => dbSet.Find(expectedPerson.PersonId),
            Times.Once());

        Assert.Equal(expectedPerson, actualPerson);
    }

    [Fact]
    public void Delete_ExistingId_CalledRemoveMethodWithCorrectPerson()
    {
        var options = new DbContextOptionsBuilder<DbContext>()
            .Options;

        var mockContext = new Mock<DbContext>(options);
        var mockDbSet = new Mock<DbSet<Person>>();

        mockContext
            .Setup(context => context.Set<Person>())
            .Returns(mockDbSet.Object);

        var expectedPerson = new Person { PersonId = 1 };

        mockDbSet
            .Setup(dbSet => dbSet.Find(expectedPerson.PersonId))
            .Returns(expectedPerson);

        var repository = new TestPersonRepository(mockContext.Object);

        repository.Delete(expectedPerson.PersonId);

        mockDbSet.Verify(
            dbSet => dbSet.Find(expectedPerson.PersonId),
            Times.Once());

        mockDbSet.Verify(
            dbSet => dbSet.Remove(expectedPerson),
            Times.Once());
    }

    [Fact]
    public void Delete_NonExistingId_RemoveMethodNotCalled()
    {
        var options = new DbContextOptionsBuilder<DbContext>()
            .Options;

        var mockContext = new Mock<DbContext>(options);
        var mockDbSet = new Mock<DbSet<Person>>();

        mockContext
            .Setup(context => context.Set<Person>())
            .Returns(mockDbSet.Object);

        mockDbSet
            .Setup(dbSet => dbSet.Find(999))
            .Returns((Person?)null);

        var repository = new TestPersonRepository(mockContext.Object);

        repository.Delete(999);

        mockDbSet.Verify(
            dbSet => dbSet.Find(999),
            Times.Once());

        mockDbSet.Verify(
            dbSet => dbSet.Remove(It.IsAny<Person>()),
            Times.Never());
    }
}