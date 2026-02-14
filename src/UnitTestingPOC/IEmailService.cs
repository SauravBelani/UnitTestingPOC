namespace UnitTestingPOC;

public interface IEmailService
{
    Task SendConfirmationAsync(string to, string message);
}
