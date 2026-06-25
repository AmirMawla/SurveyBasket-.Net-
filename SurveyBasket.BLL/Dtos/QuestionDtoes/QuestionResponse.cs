using SurveyBasket.BLL.Dtos.AnswerDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SurveyBasket.BLL.Dtos.QuestionDtoes;

public record QuestionResponse
(
    int Id,
    string Content,
    IEnumerable<AnswerResponse> Answers
);