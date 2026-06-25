using SurveyBasket.BLL.Abstractions;
using SurveyBasket.BLL.Dtos.QuestionDtoes;
using SurveyBasket.DAL.Models;
using SurveyBasket.PL.Dtos.PollDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SurveyBasket.BLL.Interfaces;
public interface IQuestionRepository : IBaseRepository<Question>
{
    Task<Result<IEnumerable<QuestionResponse>>> GetAllQuestionsAsync( int PollId , CancellationToken cancellationToken = default);
    Task<Result<IEnumerable<QuestionResponse>>> GetAvailableQuestionsAsync(int PollId, string UserId, CancellationToken cancellationToken = default);
    Task<Result<QuestionResponse>> GetQuestionAsync( int PollId, int id ,CancellationToken cancellationToken = default);
    Task<Result<QuestionResponse>> AddQuestionAsync(int PollId, QuestionRequest QuestionRequest, CancellationToken cancellationToken = default);
    Task<Result> UpdateQuestionAsync(int PollId, int id, QuestionRequest QuestionRequest, CancellationToken cancellationToken = default);
    //Task<Result> DeleteQuestionAsync(int id, CancellationToken cancellationToken = default);
    Task<Result> UpdateStatusAsync(int PollId, int id, CancellationToken cancellationToken = default);
}
