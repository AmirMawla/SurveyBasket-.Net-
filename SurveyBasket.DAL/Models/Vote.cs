using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SurveyBasket.DAL.Models;

public class Vote
{
    public int Id { get; set; }
    public DateTime SubmittedOn { get; set; }
    public int PollId { get; set; }
    public string UserId { get; set; }
    public virtual Poll Poll { get; set; } = default!;
    public virtual ApplicationUser User { get; set; } = default!;
    public virtual ICollection<VoteAnswer> VoteAnswers { get; set; } = [];
}
