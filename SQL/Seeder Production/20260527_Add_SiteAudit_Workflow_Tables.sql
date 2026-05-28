/*
    SiteAudit Workflow Configuration Tables (2026-05-27)
    Purpose:
    1) Define wizard steps from data (not hardcoded JS).
    2) Define hierarchy levels and transition rules from data.
    3) Track per-SiteAudit step state for server-side workflow engine.

    Script is idempotent and safe to run multiple times.
*/

SET NOCOUNT ON;
SET XACT_ABORT ON;

PRINT '--- START: Add SiteAudit workflow tables ---';

BEGIN TRY
    BEGIN TRAN;

    IF OBJECT_ID('dbo.SiteAuditWorkflowDefinition', 'U') IS NULL
    BEGIN
        CREATE TABLE dbo.SiteAuditWorkflowDefinition
        (
            WorkflowDefinitionID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_SiteAuditWorkflowDefinition PRIMARY KEY,
            SystemName NVARCHAR(64) NOT NULL,
            DisplayName NVARCHAR(128) NOT NULL,
            VersionNo INT NOT NULL CONSTRAINT DF_SiteAuditWorkflowDefinition_VersionNo DEFAULT(1),
            IsActive BIT NOT NULL CONSTRAINT DF_SiteAuditWorkflowDefinition_IsActive DEFAULT(1),
            LastUpdatedUtc DATETIME2(0) NOT NULL CONSTRAINT DF_SiteAuditWorkflowDefinition_LastUpdatedUtc DEFAULT(SYSUTCDATETIME()),
            UpdatedBy NVARCHAR(100) NULL
        );

        CREATE UNIQUE INDEX UX_SiteAuditWorkflowDefinition_SystemName
            ON dbo.SiteAuditWorkflowDefinition (SystemName);

        PRINT 'Created dbo.SiteAuditWorkflowDefinition';
    END
    ELSE
    BEGIN
        PRINT 'Table dbo.SiteAuditWorkflowDefinition already exists';
    END;

    IF OBJECT_ID('dbo.SiteAuditWorkflowStepDefinition', 'U') IS NULL
    BEGIN
        CREATE TABLE dbo.SiteAuditWorkflowStepDefinition
        (
            WorkflowStepDefinitionID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_SiteAuditWorkflowStepDefinition PRIMARY KEY,
            WorkflowDefinitionID INT NOT NULL,
            StepKey NVARCHAR(50) NOT NULL,
            StepName NVARCHAR(100) NOT NULL,
            StepOrder INT NOT NULL,
            RequiredPhaseKey NVARCHAR(50) NULL,
            NodeType NVARCHAR(50) NULL,
            IsFinalStep BIT NOT NULL CONSTRAINT DF_SiteAuditWorkflowStepDefinition_IsFinalStep DEFAULT(0),
            IsActive BIT NOT NULL CONSTRAINT DF_SiteAuditWorkflowStepDefinition_IsActive DEFAULT(1)
        );

        ALTER TABLE dbo.SiteAuditWorkflowStepDefinition
            ADD CONSTRAINT FK_SiteAuditWorkflowStepDefinition_Definition
            FOREIGN KEY (WorkflowDefinitionID)
            REFERENCES dbo.SiteAuditWorkflowDefinition (WorkflowDefinitionID);

        CREATE UNIQUE INDEX UX_SiteAuditWorkflowStepDefinition_Definition_StepKey
            ON dbo.SiteAuditWorkflowStepDefinition (WorkflowDefinitionID, StepKey);

        CREATE UNIQUE INDEX UX_SiteAuditWorkflowStepDefinition_Definition_StepOrder
            ON dbo.SiteAuditWorkflowStepDefinition (WorkflowDefinitionID, StepOrder);

        PRINT 'Created dbo.SiteAuditWorkflowStepDefinition';
    END
    ELSE
    BEGIN
        PRINT 'Table dbo.SiteAuditWorkflowStepDefinition already exists';
    END;

    IF OBJECT_ID('dbo.SiteAuditWorkflowTransitionRule', 'U') IS NULL
    BEGIN
        CREATE TABLE dbo.SiteAuditWorkflowTransitionRule
        (
            WorkflowTransitionRuleID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_SiteAuditWorkflowTransitionRule PRIMARY KEY,
            WorkflowDefinitionID INT NOT NULL,
            FromStepKey NVARCHAR(50) NOT NULL,
            ToStepKey NVARCHAR(50) NOT NULL,
            RequiresPersistedPhaseKey NVARCHAR(50) NULL,
            IsEnabled BIT NOT NULL CONSTRAINT DF_SiteAuditWorkflowTransitionRule_IsEnabled DEFAULT(1)
        );

        ALTER TABLE dbo.SiteAuditWorkflowTransitionRule
            ADD CONSTRAINT FK_SiteAuditWorkflowTransitionRule_Definition
            FOREIGN KEY (WorkflowDefinitionID)
            REFERENCES dbo.SiteAuditWorkflowDefinition (WorkflowDefinitionID);

        CREATE UNIQUE INDEX UX_SiteAuditWorkflowTransitionRule_Definition_From_To
            ON dbo.SiteAuditWorkflowTransitionRule (WorkflowDefinitionID, FromStepKey, ToStepKey);

        PRINT 'Created dbo.SiteAuditWorkflowTransitionRule';
    END
    ELSE
    BEGIN
        PRINT 'Table dbo.SiteAuditWorkflowTransitionRule already exists';
    END;

    IF OBJECT_ID('dbo.SiteAuditWorkflowLevelDefinition', 'U') IS NULL
    BEGIN
        CREATE TABLE dbo.SiteAuditWorkflowLevelDefinition
        (
            WorkflowLevelDefinitionID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_SiteAuditWorkflowLevelDefinition PRIMARY KEY,
            WorkflowDefinitionID INT NOT NULL,
            LevelOrder INT NOT NULL,
            NodeType NVARCHAR(50) NOT NULL,
            ParentNodeType NVARCHAR(50) NULL,
            PhaseKey NVARCHAR(50) NULL,
            AfterCreateSelectionMode NVARCHAR(32) NOT NULL CONSTRAINT DF_SiteAuditWorkflowLevelDefinition_AfterCreateSelectionMode DEFAULT('SelectCreatedNode'),
            AllowBatchCreate BIT NOT NULL CONSTRAINT DF_SiteAuditWorkflowLevelDefinition_AllowBatchCreate DEFAULT(0),
            DefaultBatchCreateCount INT NOT NULL CONSTRAINT DF_SiteAuditWorkflowLevelDefinition_DefaultBatchCreateCount DEFAULT(1),
            AllowManualNumberOverride BIT NOT NULL CONSTRAINT DF_SiteAuditWorkflowLevelDefinition_AllowManualNumberOverride DEFAULT(1),
            AutoRenumberOnInsert BIT NOT NULL CONSTRAINT DF_SiteAuditWorkflowLevelDefinition_AutoRenumberOnInsert DEFAULT(0),
            IsLeaf BIT NOT NULL CONSTRAINT DF_SiteAuditWorkflowLevelDefinition_IsLeaf DEFAULT(0),
            IsEnabled BIT NOT NULL CONSTRAINT DF_SiteAuditWorkflowLevelDefinition_IsEnabled DEFAULT(1)
        );

        ALTER TABLE dbo.SiteAuditWorkflowLevelDefinition
            ADD CONSTRAINT FK_SiteAuditWorkflowLevelDefinition_Definition
            FOREIGN KEY (WorkflowDefinitionID)
            REFERENCES dbo.SiteAuditWorkflowDefinition (WorkflowDefinitionID);

        CREATE UNIQUE INDEX UX_SiteAuditWorkflowLevelDefinition_Definition_NodeType
            ON dbo.SiteAuditWorkflowLevelDefinition (WorkflowDefinitionID, NodeType);

        CREATE UNIQUE INDEX UX_SiteAuditWorkflowLevelDefinition_Definition_LevelOrder
            ON dbo.SiteAuditWorkflowLevelDefinition (WorkflowDefinitionID, LevelOrder);

        PRINT 'Created dbo.SiteAuditWorkflowLevelDefinition';
    END
    ELSE
    BEGIN
        PRINT 'Table dbo.SiteAuditWorkflowLevelDefinition already exists';
    END;

    IF OBJECT_ID('dbo.SiteAuditWorkflowLevelDefinition', 'U') IS NOT NULL
    BEGIN
        IF COL_LENGTH('dbo.SiteAuditWorkflowLevelDefinition', 'AfterCreateSelectionMode') IS NULL
        BEGIN
            ALTER TABLE dbo.SiteAuditWorkflowLevelDefinition
                ADD AfterCreateSelectionMode NVARCHAR(32) NOT NULL CONSTRAINT DF_SiteAuditWorkflowLevelDefinition_AfterCreateSelectionMode_Existing DEFAULT('SelectCreatedNode');
            PRINT 'Added SiteAuditWorkflowLevelDefinition.AfterCreateSelectionMode';
        END;

        IF COL_LENGTH('dbo.SiteAuditWorkflowLevelDefinition', 'AllowBatchCreate') IS NULL
        BEGIN
            ALTER TABLE dbo.SiteAuditWorkflowLevelDefinition
                ADD AllowBatchCreate BIT NOT NULL CONSTRAINT DF_SiteAuditWorkflowLevelDefinition_AllowBatchCreate_Existing DEFAULT(0);
            PRINT 'Added SiteAuditWorkflowLevelDefinition.AllowBatchCreate';
        END;

        IF COL_LENGTH('dbo.SiteAuditWorkflowLevelDefinition', 'DefaultBatchCreateCount') IS NULL
        BEGIN
            ALTER TABLE dbo.SiteAuditWorkflowLevelDefinition
                ADD DefaultBatchCreateCount INT NOT NULL CONSTRAINT DF_SiteAuditWorkflowLevelDefinition_DefaultBatchCreateCount_Existing DEFAULT(1);
            PRINT 'Added SiteAuditWorkflowLevelDefinition.DefaultBatchCreateCount';
        END;

        IF COL_LENGTH('dbo.SiteAuditWorkflowLevelDefinition', 'AllowManualNumberOverride') IS NULL
        BEGIN
            ALTER TABLE dbo.SiteAuditWorkflowLevelDefinition
                ADD AllowManualNumberOverride BIT NOT NULL CONSTRAINT DF_SiteAuditWorkflowLevelDefinition_AllowManualNumberOverride_Existing DEFAULT(1);
            PRINT 'Added SiteAuditWorkflowLevelDefinition.AllowManualNumberOverride';
        END;

        IF COL_LENGTH('dbo.SiteAuditWorkflowLevelDefinition', 'AutoRenumberOnInsert') IS NULL
        BEGIN
            ALTER TABLE dbo.SiteAuditWorkflowLevelDefinition
                ADD AutoRenumberOnInsert BIT NOT NULL CONSTRAINT DF_SiteAuditWorkflowLevelDefinition_AutoRenumberOnInsert_Existing DEFAULT(0);
            PRINT 'Added SiteAuditWorkflowLevelDefinition.AutoRenumberOnInsert';
        END;
    END;

    IF OBJECT_ID('dbo.SiteAuditWorkflowLevelNumberingRule', 'U') IS NULL
    BEGIN
        CREATE TABLE dbo.SiteAuditWorkflowLevelNumberingRule
        (
            WorkflowLevelNumberingRuleID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_SiteAuditWorkflowLevelNumberingRule PRIMARY KEY,
            WorkflowDefinitionID INT NOT NULL,
            NodeType NVARCHAR(50) NOT NULL,
            NumberPattern NVARCHAR(120) NULL,
            Separator NVARCHAR(8) NOT NULL CONSTRAINT DF_SiteAuditWorkflowLevelNumberingRule_Separator DEFAULT('.'),
            PadWidth INT NULL,
            ResetOnParentChange BIT NOT NULL CONSTRAINT DF_SiteAuditWorkflowLevelNumberingRule_ResetOnParentChange DEFAULT(1),
            AllowOverride BIT NOT NULL CONSTRAINT DF_SiteAuditWorkflowLevelNumberingRule_AllowOverride DEFAULT(1),
            IsEnabled BIT NOT NULL CONSTRAINT DF_SiteAuditWorkflowLevelNumberingRule_IsEnabled DEFAULT(1)
        );

        ALTER TABLE dbo.SiteAuditWorkflowLevelNumberingRule
            ADD CONSTRAINT FK_SiteAuditWorkflowLevelNumberingRule_Definition
            FOREIGN KEY (WorkflowDefinitionID)
            REFERENCES dbo.SiteAuditWorkflowDefinition (WorkflowDefinitionID);

        CREATE UNIQUE INDEX UX_SiteAuditWorkflowLevelNumberingRule_Definition_NodeType
            ON dbo.SiteAuditWorkflowLevelNumberingRule (WorkflowDefinitionID, NodeType);

        PRINT 'Created dbo.SiteAuditWorkflowLevelNumberingRule';
    END
    ELSE
    BEGIN
        PRINT 'Table dbo.SiteAuditWorkflowLevelNumberingRule already exists';
    END;

    IF OBJECT_ID('dbo.SiteAuditWorkflowStepState', 'U') IS NULL
    BEGIN
        CREATE TABLE dbo.SiteAuditWorkflowStepState
        (
            WorkflowStepStateID BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_SiteAuditWorkflowStepState PRIMARY KEY,
            SiteAuditID INT NOT NULL,
            WorkflowDefinitionID INT NOT NULL,
            StepKey NVARCHAR(50) NOT NULL,
            IsDirty BIT NOT NULL CONSTRAINT DF_SiteAuditWorkflowStepState_IsDirty DEFAULT(0),
            IsPersisted BIT NOT NULL CONSTRAINT DF_SiteAuditWorkflowStepState_IsPersisted DEFAULT(0),
            LastPersistedUtc DATETIME2(0) NULL,
            LastUpdatedUtc DATETIME2(0) NOT NULL CONSTRAINT DF_SiteAuditWorkflowStepState_LastUpdatedUtc DEFAULT(SYSUTCDATETIME()),
            UpdatedBy NVARCHAR(100) NULL
        );

        ALTER TABLE dbo.SiteAuditWorkflowStepState
            ADD CONSTRAINT FK_SiteAuditWorkflowStepState_SiteAudit
            FOREIGN KEY (SiteAuditID)
            REFERENCES dbo.SiteAudit (SiteAuditID);

        ALTER TABLE dbo.SiteAuditWorkflowStepState
            ADD CONSTRAINT FK_SiteAuditWorkflowStepState_Definition
            FOREIGN KEY (WorkflowDefinitionID)
            REFERENCES dbo.SiteAuditWorkflowDefinition (WorkflowDefinitionID);

        CREATE UNIQUE INDEX UX_SiteAuditWorkflowStepState_SiteAudit_Definition_Step
            ON dbo.SiteAuditWorkflowStepState (SiteAuditID, WorkflowDefinitionID, StepKey);

        CREATE INDEX IX_SiteAuditWorkflowStepState_Definition_Step
            ON dbo.SiteAuditWorkflowStepState (WorkflowDefinitionID, StepKey);

        PRINT 'Created dbo.SiteAuditWorkflowStepState';
    END
    ELSE
    BEGIN
        PRINT 'Table dbo.SiteAuditWorkflowStepState already exists';
    END;

    IF NOT EXISTS
    (
        SELECT 1
        FROM dbo.SiteAuditWorkflowDefinition
        WHERE SystemName = 'SiteAudit.Default'
    )
    BEGIN
        INSERT INTO dbo.SiteAuditWorkflowDefinition
        (
            SystemName,
            DisplayName,
            VersionNo,
            IsActive,
            LastUpdatedUtc,
            UpdatedBy
        )
        VALUES
        (
            'SiteAudit.Default',
            'Site Audit Default Workflow',
            1,
            1,
            SYSUTCDATETIME(),
            'bootstrap'
        );

        PRINT 'Inserted default workflow definition SiteAudit.Default';
    END;

    DECLARE @DefaultWorkflowDefinitionID INT;

    SELECT @DefaultWorkflowDefinitionID = WorkflowDefinitionID
    FROM dbo.SiteAuditWorkflowDefinition
    WHERE SystemName = 'SiteAudit.Default';

    IF @DefaultWorkflowDefinitionID IS NOT NULL
    BEGIN
        IF NOT EXISTS
        (
            SELECT 1
            FROM dbo.SiteAuditWorkflowStepDefinition
            WHERE WorkflowDefinitionID = @DefaultWorkflowDefinitionID
              AND StepKey = 'Parameters'
        )
        BEGIN
            INSERT INTO dbo.SiteAuditWorkflowStepDefinition
            (
                WorkflowDefinitionID,
                StepKey,
                StepName,
                StepOrder,
                RequiredPhaseKey,
                NodeType,
                IsFinalStep,
                IsActive
            )
            VALUES
            (@DefaultWorkflowDefinitionID, 'Parameters', 'Account Information', 0, NULL, NULL, 0, 1),
            (@DefaultWorkflowDefinitionID, 'SiteAudit', 'Site Audit Header', 1, 'Parameters', 'SiteAudit', 0, 1),
            (@DefaultWorkflowDefinitionID, 'Details', 'Site Audit Details', 2, 'SiteAudit', 'Section', 0, 1),
            (@DefaultWorkflowDefinitionID, 'FinalReview', 'Final Review', 3, 'Sections', NULL, 1, 1);

            PRINT 'Seeded default workflow step definitions';
        END;

        IF NOT EXISTS
        (
            SELECT 1
            FROM dbo.SiteAuditWorkflowLevelDefinition
            WHERE WorkflowDefinitionID = @DefaultWorkflowDefinitionID
              AND NodeType = 'SiteAudit'
        )
        BEGIN
            EXEC sp_executesql
                N'INSERT INTO dbo.SiteAuditWorkflowLevelDefinition
                (
                    WorkflowDefinitionID,
                    LevelOrder,
                    NodeType,
                    ParentNodeType,
                    PhaseKey,
                    AfterCreateSelectionMode,
                    AllowBatchCreate,
                    DefaultBatchCreateCount,
                    AllowManualNumberOverride,
                    AutoRenumberOnInsert,
                    IsLeaf,
                    IsEnabled
                )
                VALUES
                (@WorkflowDefinitionID, 0, ''SiteAudit'', NULL, ''SiteAudit'', ''StayOnParent'', 0, 1, 1, 0, 0, 1),
                (@WorkflowDefinitionID, 1, ''Section'', ''SiteAudit'', ''Sections'', ''StayOnParent'', 1, 1, 1, 0, 0, 1),
                (@WorkflowDefinitionID, 2, ''SubSection'', ''Section'', ''SubSections'', ''SelectCreatedNode'', 1, 1, 1, 0, 0, 1),
                (@WorkflowDefinitionID, 3, ''Paragraph'', ''SubSection'', ''Paragraphs'', ''SelectCreatedNode'', 1, 1, 1, 0, 0, 1),
                (@WorkflowDefinitionID, 4, ''Clause'', ''Paragraph'', ''Clauses'', ''SelectCreatedNode'', 1, 1, 1, 0, 0, 1),
                (@WorkflowDefinitionID, 5, ''Question'', ''Clause'', ''Questions'', ''SelectCreatedNode'', 1, 1, 1, 0, 1, 1);',
                N'@WorkflowDefinitionID INT',
                @WorkflowDefinitionID = @DefaultWorkflowDefinitionID;

            PRINT 'Seeded default workflow level definitions';
        END;

        EXEC sp_executesql
            N'UPDATE dbo.SiteAuditWorkflowLevelDefinition
                SET AfterCreateSelectionMode = CASE
                                WHEN NodeType IN (''SiteAudit'', ''Section'') THEN ''StayOnParent''
                                ELSE ''SelectCreatedNode''
                        END,
                        AllowBatchCreate = 1,
                        DefaultBatchCreateCount = 1,
                        AllowManualNumberOverride = 1,
                        AutoRenumberOnInsert = 0
                WHERE WorkflowDefinitionID = @WorkflowDefinitionID
                  AND NodeType IN (''SiteAudit'', ''Section'', ''SubSection'', ''Paragraph'', ''Clause'', ''Question'');',
            N'@WorkflowDefinitionID INT',
            @WorkflowDefinitionID = @DefaultWorkflowDefinitionID;

        IF NOT EXISTS
        (
            SELECT 1
            FROM dbo.SiteAuditWorkflowLevelNumberingRule
            WHERE WorkflowDefinitionID = @DefaultWorkflowDefinitionID
              AND NodeType = 'Section'
        )
        BEGIN
            INSERT INTO dbo.SiteAuditWorkflowLevelNumberingRule
            (
                WorkflowDefinitionID,
                NodeType,
                NumberPattern,
                Separator,
                PadWidth,
                ResetOnParentChange,
                AllowOverride,
                IsEnabled
            )
            VALUES
            (@DefaultWorkflowDefinitionID, 'Section', '{n}', '.', NULL, 1, 1, 1),
            (@DefaultWorkflowDefinitionID, 'SubSection', '{parent}{sep}{n}', '.', NULL, 1, 1, 1),
            (@DefaultWorkflowDefinitionID, 'Paragraph', '{parent}{sep}{n}', '.', NULL, 1, 1, 1),
            (@DefaultWorkflowDefinitionID, 'Clause', '{parent}{sep}{n}', '.', NULL, 1, 1, 1),
            (@DefaultWorkflowDefinitionID, 'Question', '{parent}{sep}{n}', '.', NULL, 1, 1, 1);

            PRINT 'Seeded default workflow numbering rules';
        END;

        IF NOT EXISTS
        (
            SELECT 1
            FROM dbo.SiteAuditWorkflowTransitionRule
            WHERE WorkflowDefinitionID = @DefaultWorkflowDefinitionID
              AND FromStepKey = 'Parameters'
              AND ToStepKey = 'SiteAudit'
        )
        BEGIN
            INSERT INTO dbo.SiteAuditWorkflowTransitionRule
            (
                WorkflowDefinitionID,
                FromStepKey,
                ToStepKey,
                RequiresPersistedPhaseKey,
                IsEnabled
            )
            VALUES
            (@DefaultWorkflowDefinitionID, 'Parameters', 'SiteAudit', 'Parameters', 1),
            (@DefaultWorkflowDefinitionID, 'SiteAudit', 'Details', 'SiteAudit', 1),
            (@DefaultWorkflowDefinitionID, 'Details', 'FinalReview', 'Sections', 1),
            (@DefaultWorkflowDefinitionID, 'SiteAudit', 'Parameters', NULL, 1),
            (@DefaultWorkflowDefinitionID, 'Details', 'SiteAudit', NULL, 1),
            (@DefaultWorkflowDefinitionID, 'FinalReview', 'Details', NULL, 1);

            PRINT 'Seeded default workflow transition rules';
        END;
    END;

    COMMIT;
    PRINT '--- SUCCESS: SiteAudit workflow tables ready ---';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK;

    DECLARE @ErrMsg NVARCHAR(4000) = ERROR_MESSAGE();
    DECLARE @ErrNo INT = ERROR_NUMBER();
    DECLARE @ErrState INT = ERROR_STATE();

    PRINT '--- FAILURE: Add SiteAudit workflow tables ---';
    THROW @ErrNo, @ErrMsg, @ErrState;
END CATCH;
