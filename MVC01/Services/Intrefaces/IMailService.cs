using MVC01.MailHelper;

namespace MVC01.Services.Intrefaces
{
    public interface IMailService
    {
       Task SendEmailAsync(Email email, CancellationToken ct = default);
    }
}
