namespace SurveyBasket.BLL.Interfaces;

public interface INotificationRepository
{
    Task SendNewPollsNotification(int? pollId = null);
}