using Mapster;
using SurveyBasket.BLL.Dtos.QuestionDtoes;
using SurveyBasket.DAL.Models;

namespace SurveyBasket.PL.Mapping;

public class MappingConfigurations : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<QuestionRequest, Question>()
            .Map(dest => dest.Answers, src => src.Answers.Select(a => new Answer
            {
                Content = a
            }));
    }
}
