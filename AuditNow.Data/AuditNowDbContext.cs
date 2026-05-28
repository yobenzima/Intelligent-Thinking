using AuditNow.Core.Models;
using AuditNow.Core.Models.ViewModels.Dropdowns;
using AuditNow.Core.Models.ViewModels.Miscellaneous;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure; // Add this using directive for extension methods
using Microsoft.EntityFrameworkCore.Query; // Add this using directive

namespace AuditNow.Data;

public partial class AuditNowDbContext : DbContext
{
    public virtual DbSet<Audit> Audit { get; set; }
    public virtual DbSet<SiteAudit> SiteAudit { get; set; }
    public virtual DbSet<Section> Section { get; set; }
    public virtual DbSet<SubSection> SubSection { get; set; }
    public virtual DbSet<Paragraph> Paragraph { get; set; }
    public virtual DbSet<Clause> Clause { get; set; }
    public virtual DbSet<QuestionType> QuestionType { get; set; }
    public virtual DbSet<Question> Question { get; set; }
    public virtual DbSet<AuditGroup> AuditGroup { get; set; }
    public virtual DbSet<AuditInfo> AuditInfo { get; set; }
    public virtual DbSet<AuditInfoOption> AuditInfoOption { get; set; }
    public virtual DbSet<AuditDeduction> AuditDeduction { get; set; }
    public virtual DbSet<AuditImage> AuditImage { get; set; }
    public virtual DbSet<AuditRefusal> AuditRefusal { get; set; }
    public virtual DbSet<SampleGroup> SampleGroup { get; set; }
    public virtual DbSet<Site> Site { get; set; }
    public virtual DbSet<Location> Location { get; set; }
    public virtual DbSet<GeoLocation> GeoLocation { get; set; }
    public virtual DbSet<NonConformanceType> NonConformanceType { get; set; }
    public virtual DbSet<Option> Option { get; set; }
    public virtual DbSet<RiskPriorityType> RiskPriorityType { get; set; }
    public virtual DbSet<Priority> Priority { get; set; }
    public virtual DbSet<Risk> Risk { get; set; }
    public virtual DbSet<ReportProfile> ReportProfile { get; set; }
    public virtual DbSet<ReportPermission> ReportPermission { get; set; }
    public virtual DbSet<User> User { get; set; }
    public virtual DbSet<Contact> Contact { get; set; }
    public virtual DbSet<UserProfile> UserProfile { get; set; }
    public virtual DbSet<CoverLetter> CoverLetter { get; set; }
    public virtual DbSet<AccountGroup> AccountGroup { get; set; }
    public virtual DbSet<Account> Account { get; set; }
    public virtual DbSet<AccountContact> AccountContact { get; set; }
    public virtual DbSet<ResponsiblePerson> ResponsiblePerson { get; set; }
    public virtual DbSet<QuestionCategory> QuestionCategory { get; set; }
    public virtual DbSet<DelayReason> DelayReason { get; set; }
    public virtual DbSet<Department> Department { get; set; }
    public virtual DbSet<DepartmentCategory> DepartmentCategory { get; set; }
    public virtual DbSet<Actions> Actions { get; set; }
    public virtual DbSet<ActionsQuestionCategory> ActionsQuestionCategory { get; set; }
    public virtual DbSet<AffectedParty> AffectedParty { get; set; }
    public virtual DbSet<BusinessType> BusinessType { get; set; }
    public virtual DbSet<IncidentSource> IncidentSource { get; set; }
    public virtual DbSet<IncidentTitle> IncidentTitle { get; set; }
    public virtual DbSet<IncidentActions> IncidentActions { get; set; }
    public virtual DbSet<IncidentType> IncidentType { get; set; }
    public virtual DbSet<Incident> Incident { get; set; }
    public virtual DbSet<ProductGroup> ProductGroup { get; set; }
    public virtual DbSet<Handheld> Handheld { get; set; }
    public virtual DbSet<HandheldProfile> HandheldProfile { get; set; }
    public virtual DbSet<MergeField> MergeField { get; set; }
    public virtual DbSet<TemplateType> TemplateType { get; set; }
    public virtual DbSet<EmailTemplate> EmailTemplate { get; set; }
    public virtual DbSet<RootCause> RootCause { get; set; }
    public virtual DbSet<Status> Status { get; set; }
    public virtual DbSet<DistributionList> DistributionList { get; set; }
    public virtual DbSet<DistributionListContact> DistributionListContact { get; set; }
    public virtual DbSet<Profile> Profile { get; set; }
    public virtual DbSet<UnitType> UnitType { get; set; }
    public virtual DbSet<SiteAuditWorkflowDefinition> SiteAuditWorkflowDefinition { get; set; }
    public virtual DbSet<SiteAuditWorkflowStepDefinition> SiteAuditWorkflowStepDefinition { get; set; }
    public virtual DbSet<SiteAuditWorkflowTransitionRule> SiteAuditWorkflowTransitionRule { get; set; }
    public virtual DbSet<SiteAuditWorkflowLevelDefinition> SiteAuditWorkflowLevelDefinition { get; set; }
    public virtual DbSet<SiteAuditWorkflowLevelNumberingRule> SiteAuditWorkflowLevelNumberingRule { get; set; }
    public virtual DbSet<SiteAuditWorkflowStepState> SiteAuditWorkflowStepState { get; set; }

    // Keyless entities
    public virtual DbSet<AccountSelectFieldTypesViewModel> AccountSelectFieldTypes { get; set; }
    public virtual DbSet<AuditorSelectFieldTypeViewModel> AuditorSelectFieldTypes { get; set; }
    public virtual DbSet<ContactSelectFieldTypeViewModel> ContactSelectFieldTypes { get; set; }
    public virtual DbSet<SiteAuditSelectFieldTypeViewModel> SiteAuditSelectFieldTypes { get; set; }
    public virtual DbSet<SiteSelectFieldTypeViewModel> SiteSelectFieldTypes { get; set; }
    public virtual DbSet<HandheldViewModel> HandheldViewModels { get; set; }
    public virtual DbSet<ResponsiblePersonViewModel> ResponsiblePersonViewModels { get; set; }
    public virtual DbSet<UserHandheldProfilesViewModel> UserHandheldProfilesViewModels { get; set; }
    public virtual DbSet<UserManagerViewModel> UserManagerViewModels { get; set; }


    #region Ctor
    public AuditNowDbContext(DbContextOptions<AuditNowDbContext> options) : base(options)
    {
    }
    #endregion

    #region Utilities

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        //var tTypeConfigurations = Assembly.GetExecutingAssembly().GetTypes().Where(type =>
        //    (type.BaseType?.IsGenericType ?? false)
        //    && (type.BaseType.GetGenericTypeDefinition() == typeof(AuditNowEntityTypeConfiguration<>)
        //    || type.BaseType.GetGenericTypeDefinition() == typeof(AuditNowQueryTypeConfiguration<>)));

        //foreach(var tTypeConfiguration in tTypeConfigurations)
        //{
        //    var tConfiguration = (IMappingConfiguration)Activator.CreateInstance(tTypeConfiguration);
        //    tConfiguration?.ApplyConfiguration(modelBuilder);
        //}

        //modelBuilder.Entity<Audit>().Property(e => e.AuditID).HasColumnName("Id");

        // Configure one-to-many relationship: Audit -> Section
        modelBuilder.Entity<Audit>()
            .HasMany(a => a.Sections)
            .WithOne() // Remove (s => s.Audit) since Section does not have an Audit navigation property
            .HasForeignKey(s => s.AuditID)
            .OnDelete(DeleteBehavior.Restrict);

        // Configure one-to-many relationship: Section -> SubSection
        modelBuilder.Entity<Section>()
            .HasMany(s => s.SubSections)
            .WithOne()
            .HasForeignKey(ss => ss.SectionID)
            .OnDelete(DeleteBehavior.Restrict);

        // Configure one-to-many relationship: SubSection -> Paragraph
        modelBuilder.Entity<SubSection>()
            .HasMany(ss => ss.Paragraphs)
            .WithOne()
            .HasForeignKey(p => p.SubSectionID)
            .OnDelete(DeleteBehavior.Restrict);

        // Configure one-to-many relationship: Paragraph -> Clause
        modelBuilder.Entity<Paragraph>()
            .HasMany(p => p.Clauses)
            .WithOne()
            .HasForeignKey(c => c.ParagraphID)
            .OnDelete(DeleteBehavior.Restrict);

        // Configure one-to-many relationship: Clause -> Question
        modelBuilder.Entity<Clause>()
            .HasMany(c => c.Questions)
            .WithOne()
            .HasForeignKey(q => q.ClauseID)
            .OnDelete(DeleteBehavior.Restrict);

        // Configure entities that have triggers
        modelBuilder.Entity<Contact>()
            .ToTable(tb => tb.HasTrigger("[Contact_insert_trigger]"))
            .ToTable(tb => tb.HasTrigger("[Contact_update_trigger]"))
            .ToTable(tb => tb.HasTrigger("[Contact_delete_trigger]"));

        modelBuilder.Entity<Handheld>()
            .ToTable(tb => tb.HasTrigger("[Handheld_insert_trigger]"))
            .ToTable(tb => tb.HasTrigger("[Handheld_update_trigger]"))
            .ToTable(tb => tb.HasTrigger("[Handheld_delete_trigger]"));

        modelBuilder.Entity<User>()
            .ToTable(tb => tb.HasTrigger("[tr_UpdateUser]"))
            .ToTable(tb => tb.HasTrigger("[User_insert_trigger]"))
            .ToTable(tb => tb.HasTrigger("[User_update_trigger]"))
            .ToTable(tb => tb.HasTrigger("[User_delete_trigger]"));

        modelBuilder.Entity<SiteAudit>()
            .ToTable(tb => tb.HasTrigger("[SiteAudit_insert_trigger]"))
            .ToTable(tb => tb.HasTrigger("[SiteAudit_update_trigger]"))
            .ToTable(tb => tb.HasTrigger("[SiteAudit_delete_trigger]"))
            .ToTable(tb => tb.HasTrigger("[tr_DeleteIsExpired]"))
            .ToTable(tb => tb.HasTrigger("[tr_InsertIsExpired]"))
            .ToTable(tb => tb.HasTrigger("[tr_UpdateIsExpired]"));

        modelBuilder.Entity<Section>()
            .ToTable(tb => tb.HasTrigger("[Section_insert_trigger]"))
            .ToTable(tb => tb.HasTrigger("[Section_update_trigger]"))
            .ToTable(tb => tb.HasTrigger("[Section_delete_trigger]"));

        modelBuilder.Entity<SubSection>()
            .ToTable(tb => tb.HasTrigger("[SubSection_insert_trigger]"))
            .ToTable(tb => tb.HasTrigger("[SubSection_update_trigger]"))
            .ToTable(tb => tb.HasTrigger("[SubSection_delete_trigger]"));

        modelBuilder.Entity<Question>()
            .ToTable(tb => tb.HasTrigger("[Question_insert_trigger]"))
            .ToTable(tb => tb.HasTrigger("[Question_update_trigger]"))
            .ToTable(tb => tb.HasTrigger("[Question_delete_trigger]"));

        // Configure keyless entities.
        modelBuilder
            .Entity<AccountSelectFieldTypesViewModel>()
            .HasNoKey();
        modelBuilder
            .Entity<AuditorSelectFieldTypeViewModel>()
            .HasNoKey();
        modelBuilder
            .Entity<ContactSelectFieldTypeViewModel>()
            .HasNoKey();
        modelBuilder
            .Entity<SiteAuditSelectFieldTypeViewModel>()
            .HasNoKey();
        modelBuilder
            .Entity<SiteSelectFieldTypeViewModel>()
            .HasNoKey();
        modelBuilder
            .Entity<HandheldViewModel>()
            .HasNoKey();
        modelBuilder
            .Entity<ResponsiblePersonViewModel>()
            .HasNoKey();
        modelBuilder
            .Entity<UserHandheldProfilesViewModel>()
            .HasNoKey();
        modelBuilder
            .Entity<UserManagerViewModel>()
            .HasNoKey();

        modelBuilder
            .Entity<SiteAuditWorkflowDefinition>()
            .HasIndex(x => x.SystemName)
            .IsUnique();

        modelBuilder
            .Entity<SiteAuditWorkflowStepDefinition>()
            .HasIndex(x => new {x.WorkflowDefinitionID, x.StepKey})
            .IsUnique();

        modelBuilder
            .Entity<SiteAuditWorkflowTransitionRule>()
            .HasIndex(x => new {x.WorkflowDefinitionID, x.FromStepKey, x.ToStepKey})
            .IsUnique();

        modelBuilder
            .Entity<SiteAuditWorkflowLevelDefinition>()
            .HasIndex(x => new {x.WorkflowDefinitionID, x.NodeType})
            .IsUnique();

        modelBuilder
            .Entity<SiteAuditWorkflowLevelNumberingRule>()
            .HasIndex(x => new {x.WorkflowDefinitionID, x.NodeType})
            .IsUnique();

        modelBuilder
            .Entity<SiteAuditWorkflowStepState>()
            .HasIndex(x => new {x.SiteAuditID, x.WorkflowDefinitionID, x.StepKey})
            .IsUnique();

        base.OnModelCreating(modelBuilder);
    }
    #endregion
}
