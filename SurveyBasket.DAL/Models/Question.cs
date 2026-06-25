using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SurveyBasket.DAL.Models;

public class Question : AuditableEntity
{
    public int Id { get; set; }
    public string   Content { get; set; } = string.Empty;
    
    public bool IsActive { get; set; } = true;
    public int PollId { get; set; }

    public virtual Poll Poll { get; set; } = default!;
    public virtual ICollection<Answer> Answers { get; set; } = [];

    public virtual ICollection<VoteAnswer> VoteAnswers { get; set; } = [];

}
