using AuditNow.Core.Models;

using FluentMigrator.Builders.Create.Table;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuditNow.Data.Mapping.Builders;

public partial class AuditBuilder : AuditNowEntityBuilder<Audit>
{
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(Audit.AuditTitle)).AsString(75).NotNullable();
    }
}
