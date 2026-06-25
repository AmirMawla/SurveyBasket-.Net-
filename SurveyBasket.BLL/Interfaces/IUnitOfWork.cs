using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SurveyBasket.BLL.Interfaces;
public interface IUnitOfWork : IDisposable
{
    IUserRepository Users { get; }
    IPollRepository Polls { get; }
    IQuestionRepository Questions { get; }
    IVoteRepository Votes { get; }

    INotificationRepository Notifications { get; }
    IRoleRepository Roles { get; }
}
