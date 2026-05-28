using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuditNow.Core;
/// <summary>
/// Defines an entity with a timeline
/// (it can exist between two timelines / dates) with
/// 'Start' and 'End' Dates.
/// 
/// When an entity is created it only has a 'Start Date'. 
/// The 'End Date' is blank until the entity 'ends' then the 'End Date' is inserted.
/// 
/// We prefer using this method to 'Soft Delete' entities
/// as opposed to a 'Hard Delete' (i.e. completely removing them from the database).
/// </summary>
public class TimelineBaseEntity : BaseEntity
{
    public DateTime BeginDate { get; set; }
    public DateTime? EndDate { get; set; }
}
