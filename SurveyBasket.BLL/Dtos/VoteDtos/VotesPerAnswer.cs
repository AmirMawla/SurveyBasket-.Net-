using System;
using System.Collections.Generic;
using System.Text;

namespace SurveyBasket.BLL.Dtos.VoteDtos;

public record VotesPerAnswer
(
    string Answer ,
    int NumberOfVotes
);
