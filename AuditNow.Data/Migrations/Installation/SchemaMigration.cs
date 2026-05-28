using AuditNow.Data.Extensions;
using AuditNow.Data.Migrations;

using FluentMigrator;


namespace Nop.Data.Migrations.Installation;

[AxiosSchemaMigration("2025/06/13 13:41:16:2551771", "Nop.Data base schema", MigrationProcessType.Installation)]
public class SchemaMigration : ForwardOnlyMigration
{
    /// <summary>
    /// Collect the UP migration expressions
    /// <remarks>
    /// We use an explicit table creation order instead of an automatic one
    /// due to problems creating relationships between tables
    /// </remarks>
    /// </summary>
    public override void Up()
    {
        //Create.TableFor<Country>();
        //Create.TableFor<Province>();
        //Create.TableFor<Location>();
        //Create.TableFor<Municipality>();
        //Create.TableFor<Portfolio>();

        //Create.TableFor<AccountType>();
        //Create.TableFor<Account>();
        //Create.TableFor<AccountGroup>();
        //Create.TableFor<AccountGroupLink>();
        //Create.TableFor<AccountTree>();
        //Create.TableFor<AccountTreeNode>();
        //Create.TableFor<AccountTreeNodeLink>();
        //Create.TableFor<AccountCategory>();

        //Create.TableFor<AddressType>();
        //Create.TableFor<Address>();

        //Create.TableFor<LinkType>();
        //Create.TableFor<AddressLink>();

        //Create.TableFor<UoMType>();
        //Create.TableFor<UoM>();

        //Create.TableFor<AssetType>();
        //Create.TableFor<AssetCategory>();
        //Create.TableFor<Model>();
        //Create.TableFor<Organisation>();
        //Create.TableFor<EntityType>();
        //Create.TableFor<Status>();
        //Create.TableFor<User>();
        //Create.TableFor<ProcurementType>();
        //Create.TableFor<Procurement>();

        //Create.TableFor<Asset>();
        //Create.TableFor<AssetHierarchy>();
        //Create.TableFor<AssetLink>();
        //Create.TableFor<Attachment>();

        //Create.TableFor<ComplianceCategory>();
        //Create.TableFor<ComplianceDefinition>();
        //Create.TableFor<ComplianceAsset>();
        //Create.TableFor<ComplianceDocument>();

        //Create.TableFor<Site>();
        //Create.TableFor<Department>();

        //Create.TableFor<Salutation>();
        //Create.TableFor<Contact>();
        //Create.TableFor<ContactLink>();

        //Create.TableFor<DepreciationType>();
        //Create.TableFor<Depreciation>();

        //Create.TableFor<Email>();
        //Create.TableFor<EmailLink>();
        //Create.TableFor<EmailQueue>();

        //Create.TableFor<EmployeeDesignation>();
        //Create.TableFor<Employee>();

        //Create.TableFor<FinancialYear>();
        //Create.TableFor<Group>();
        //Create.TableFor<GroupUser>();
    }
}