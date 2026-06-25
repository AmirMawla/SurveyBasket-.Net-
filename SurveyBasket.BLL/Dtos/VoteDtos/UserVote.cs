using System;
using System.Collections.Generic;
using System.Text;

namespace SurveyBasket.BLL.Dtos.VoteDtos;

public record UserVote
(
    string VoterName ,
    DateTime VoteDate ,
    IEnumerable<QuestionAnswerResponse> QuestionAnswers
);
