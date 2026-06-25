using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SurveyBasket.BLL.Dtos.QuestionDtoes;

public record QuestionRequest
(
  string Content,
  List<string> Answers
);
