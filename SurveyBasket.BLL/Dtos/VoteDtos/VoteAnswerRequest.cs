using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SurveyBasket.BLL.Dtos.VoteDtos;

public record VoteAnswerRequest
(
    int QuestionId,
    int AnswerId
);
