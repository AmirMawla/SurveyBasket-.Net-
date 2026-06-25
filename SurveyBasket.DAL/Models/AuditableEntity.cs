using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SurveyBasket.DAL.Models;
public class AuditableEntity
{
    public string CreatorId { get; set; } =string.Empty;
    public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
    public string? UpdatorId { get; set; }
    public DateTime? UpdatedOn { get; set; }
    public virtual ApplicationUser Creator { get; set; } = default!;
    public virtual ApplicationUser? Updator { get; set; }

}
