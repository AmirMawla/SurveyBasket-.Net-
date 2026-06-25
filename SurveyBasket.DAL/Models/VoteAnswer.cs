using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SurveyBasket.DAL.Models;

public class VoteAnswer
{
    public int Id { get; set; }
    public int VoteId { get; set; }
    public int AnswerId { get; set; }

    public int QuestionId { get; set; }
    public virtual Vote Vote { get; set; } = default!;
    public virtual Answer Answer { get; set; } = default!;
    public virtual Question Question { get; set; } = default!;

}
