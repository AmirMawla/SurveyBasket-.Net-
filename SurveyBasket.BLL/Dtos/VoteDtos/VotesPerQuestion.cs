using System;
using System.Collections.Generic;
using System.Text;

namespace SurveyBasket.BLL.Dtos.VoteDtos;

public record VotesPerQuestion
(
 string Quesion ,
 IEnumerable<VotesPerAnswer> VotesPerAnswers
 );