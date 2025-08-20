namespace Producer.API.Events;

public interface ISend
{
    Task SendMessage();
}