namespace Haversack.Application.Core.Common.Ports;

public interface IBackgroundEmailSender
{
    void Enqueue(string recipient, EmailMessage message);
}
