namespace AuditNow.Data.Mapping;

public partial class AuditNowEntityDescriptor
{
    public AuditNowEntityDescriptor()
    {
        Fields = new List<AuditNowEntityFieldDescriptor>();
    }

    public string EntityName { get; set; }
    public string SchemaName { get; set; }
    public ICollection<AuditNowEntityFieldDescriptor> Fields { get; set; }
}