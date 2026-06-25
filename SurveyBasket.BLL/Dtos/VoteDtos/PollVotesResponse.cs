using System;
using System.Collections.Generic;
using System.Text;

namespace SurveyBasket.BLL.Dtos.VoteDtos;

public record PollVotesResponse
(
    string Title ,
    IEnumerable<UserVote> UsersVote
    
);
