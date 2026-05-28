using AuditNow.Core.Events;
using AuditNow.CrossCutting.Identity.Infrastructure.Email;
using AuditNow.Services.Emails;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Moq;
using System;
using System.Threading.Tasks;
using Xunit;

namespace AuditNow.Services.Tests.Emails;

public class EmailServiceTests
{
    private readonly Mock<IConfiguration> _mockConfiguration;
    private readonly Mock<IEventPublisher> _mockEventPublisher;
    private readonly Mock<IOptions<EmailSettings>> _mockEmailSettingsOptions;
    private readonly EmailSettings _emailSettings;

    public EmailServiceTests()
    {
        _mockConfiguration = new Mock<IConfiguration>();
        _mockEventPublisher = new Mock<IEventPublisher>();
        _mockEmailSettingsOptions = new Mock<IOptions<EmailSettings>>();
        
        _emailSettings = new EmailSettings
        {
            SmtpServer = "smtp.test.com",
            SmtpPort = 587,
            Username = "test@example.com",
            Password = "testpassword"
        };
        
        _mockEmailSettingsOptions.Setup(x => x.Value).Returns(_emailSettings);
    }

    #region Constructor Tests

    [Fact]
    public void Constructor_WithValidParameters_InitializesSuccessfully()
    {
        // Act
        var service = new EmailService(_mockConfiguration.Object, _mockEventPublisher.Object, _mockEmailSettingsOptions.Object);

        // Assert
        Assert.NotNull(service);
    }

    [Fact]
    public void Constructor_WithNullConfiguration_ThrowsArgumentNullException()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => 
            new EmailService(null, _mockEventPublisher.Object, _mockEmailSettingsOptions.Object));
    }

    [Fact]
    public void Constructor_WithNullEventPublisher_ThrowsArgumentNullException()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => 
            new EmailService(_mockConfiguration.Object, null, _mockEmailSettingsOptions.Object));
    }

    [Fact]
    public void Constructor_WithNullEmailSettingsOptions_ThrowsArgumentNullException()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => 
            new EmailService(_mockConfiguration.Object, _mockEventPublisher.Object, null));
    }

    #endregion

    #region SendConfirmationEmailAsync Tests

    [Fact]
    public async Task SendConfirmationEmailAsync_WithNullEmailSettings_ThrowsInvalidOperationException()
    {
        // Arrange
        _mockEmailSettingsOptions.Setup(x => x.Value).Returns((EmailSettings)null);
        var service = new EmailService(_mockConfiguration.Object, _mockEventPublisher.Object, _mockEmailSettingsOptions.Object);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => 
            service.SendConfirmationEmailAsync("test@example.com", "ABC123"));
        Assert.Contains("Email settings service not configured", exception.Message);
    }

    [Fact]
    public async Task SendConfirmationEmailAsync_WithNullToEmail_ThrowsArgumentException()
    {
        // Arrange
        var service = new EmailService(_mockConfiguration.Object, _mockEventPublisher.Object, _mockEmailSettingsOptions.Object);

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => 
            service.SendConfirmationEmailAsync(null, "ABC123"));
    }

    [Fact]
    public async Task SendConfirmationEmailAsync_WithEmptyToEmail_ThrowsArgumentException()
    {
        // Arrange
        var service = new EmailService(_mockConfiguration.Object, _mockEventPublisher.Object, _mockEmailSettingsOptions.Object);

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => 
            service.SendConfirmationEmailAsync(string.Empty, "ABC123"));
    }

    [Fact]
    public async Task SendConfirmationEmailAsync_WithNullConfirmationCode_ThrowsArgumentException()
    {
        // Arrange
        var service = new EmailService(_mockConfiguration.Object, _mockEventPublisher.Object, _mockEmailSettingsOptions.Object);

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => 
            service.SendConfirmationEmailAsync("test@example.com", null));
    }

    #endregion

    #region SendPasswordResetEmailAsync Tests

    [Fact]
    public async Task SendPasswordResetEmailAsync_WithNullEmailSettings_ThrowsInvalidOperationException()
    {
        // Arrange
        _mockEmailSettingsOptions.Setup(x => x.Value).Returns((EmailSettings)null);
        var service = new EmailService(_mockConfiguration.Object, _mockEventPublisher.Object, _mockEmailSettingsOptions.Object);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => 
            service.SendPasswordResetEmailAsync("test@example.com", "https://reset.link"));
        Assert.Contains("Email settings service not configured", exception.Message);
    }

    [Fact]
    public async Task SendPasswordResetEmailAsync_WithNullToEmail_ThrowsArgumentException()
    {
        // Arrange
        var service = new EmailService(_mockConfiguration.Object, _mockEventPublisher.Object, _mockEmailSettingsOptions.Object);

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => 
            service.SendPasswordResetEmailAsync(null, "https://reset.link"));
    }

    [Fact]
    public async Task SendPasswordResetEmailAsync_WithEmptyToEmail_ThrowsArgumentException()
    {
        // Arrange
        var service = new EmailService(_mockConfiguration.Object, _mockEventPublisher.Object, _mockEmailSettingsOptions.Object);

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => 
            service.SendPasswordResetEmailAsync(string.Empty, "https://reset.link"));
    }

    [Fact]
    public async Task SendPasswordResetEmailAsync_WithNullResetLink_ThrowsArgumentException()
    {
        // Arrange
        var service = new EmailService(_mockConfiguration.Object, _mockEventPublisher.Object, _mockEmailSettingsOptions.Object);

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => 
            service.SendPasswordResetEmailAsync("test@example.com", null));
    }

    #endregion

    #region SendEmailAsync Tests (Indirect Testing)

    [Fact]
    public async Task SendEmailAsync_WithNullEmailSettings_ThrowsInvalidOperationException()
    {
        // Arrange
        _mockEmailSettingsOptions.Setup(x => x.Value).Returns((EmailSettings)null);
        var service = new EmailService(_mockConfiguration.Object, _mockEventPublisher.Object, _mockEmailSettingsOptions.Object);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => 
            service.SendConfirmationEmailAsync("test@example.com", "ABC123"));
        Assert.Contains("Email settings service not configured", exception.Message);
    }

    [Fact]
    public async Task SendEmailAsync_WithInvalidSmtpSettings_ThrowsException()
    {
        // Arrange
        var invalidSettings = new EmailSettings
        {
            SmtpServer = "invalid.smtp.server",
            SmtpPort = 587,
            Username = "test@example.com",
            Password = "testpassword"
        };
        _mockEmailSettingsOptions.Setup(x => x.Value).Returns(invalidSettings);
        var service = new EmailService(_mockConfiguration.Object, _mockEventPublisher.Object, _mockEmailSettingsOptions.Object);

        // Act & Assert
        // This will throw because it tries to connect to an invalid SMTP server
        await Assert.ThrowsAsync<Exception>(() => 
            service.SendConfirmationEmailAsync("test@example.com", "ABC123"));
    }

    #endregion
}