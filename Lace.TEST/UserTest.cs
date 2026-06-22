using Lace.BLL;
using Lace.Domain.Users;

namespace Lace.TEST;

[TestClass]
public sealed class UserTest
{
    private FakeUserRepo _fakeRepo;
    private UserService _service;

    [TestInitialize]
    public void Setup()
    {
        _fakeRepo = new FakeUserRepo();
        _service = new UserService(_fakeRepo);
    }

    [TestMethod]
    public async Task InsertUser_CanBeReadBack()
    {
        // Arrange
        var dto = new RegisterDTO { Email = "test@test.com", Password = "Password123" };

        // Act
        await _service.Insert(dto);
        var user = await _service.Read(1);

        // Assert
        Assert.IsNotNull(user);
        Assert.AreEqual("test@test.com", user.Email);
    }

    [TestMethod]
    public async Task CheckEmail_ReturnsFalse_WhenTaken()
    {
        // Arrange
        await _service.Insert(new RegisterDTO { Email = "taken@test.com", Password = "Password123" });

        // Act
        var available = await _service.CheckEmail("taken@test.com");

        // Assert
        Assert.IsFalse(available);
    }

    [TestMethod]
    public async Task CheckEmail_ReturnsTrue_WhenAvailable()
    {
        // Act
        var available = await _service.CheckEmail("new@test.com");

        // Assert
        Assert.IsTrue(available);
    }

    [TestMethod]
    public async Task CheckLoginCredentials_WithCorrectPassword_ReturnsUserId()
    {
        // Arrange
        await _service.Insert(new RegisterDTO { Email = "user@test.com", Password = "Correct123" });

        // Act
        var result = await _service.CheckLoginCredentials(new LoginDTO { Email = "user@test.com", Password = "Correct123" });

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual("1", result);
    }

    [TestMethod]
    public async Task CheckLoginCredentials_WithWrongPassword_ReturnsNull()
    {
        // Arrange
        await _service.Insert(new RegisterDTO { Email = "user@test.com", Password = "Correct123" });

        // Act
        var result = await _service.CheckLoginCredentials(new LoginDTO { Email = "user@test.com", Password = "Wrong456" });

        // Assert
        Assert.IsNull(result);
    }

    [TestMethod]
    public async Task CheckLoginCredentials_WithNonExistentEmail_ReturnsNull()
    {
        // Act
        var result = await _service.CheckLoginCredentials(new LoginDTO { Email = "nobody@test.com", Password = "Whatever" });

        // Assert
        Assert.IsNull(result);
    }
}
