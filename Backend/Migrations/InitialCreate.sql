IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
CREATE TABLE [AcademicYears] (
    [AcademicYearID] int NOT NULL IDENTITY,
    [YearName] nvarchar(20) NOT NULL,
    [StartDate] date NOT NULL,
    [EndDate] date NOT NULL,
    [Status] nvarchar(20) NOT NULL,
    CONSTRAINT [PK_AcademicYears] PRIMARY KEY ([AcademicYearID]),
    CONSTRAINT [CK_AcademicYears_Dates] CHECK ([EndDate] > [StartDate]),
    CONSTRAINT [CK_AcademicYears_Status] CHECK ([Status] IN ('Planned','Active','Completed'))
);

CREATE TABLE [Roles] (
    [RoleID] int NOT NULL IDENTITY,
    [RoleName] nvarchar(50) NOT NULL,
    [Description] nvarchar(255) NULL,
    CONSTRAINT [PK_Roles] PRIMARY KEY ([RoleID])
);

CREATE TABLE [GradeScales] (
    [GradeScaleID] int NOT NULL IDENTITY,
    [AcademicYearID] int NULL,
    [ScaleName] nvarchar(100) NOT NULL,
    [Description] nvarchar(500) NULL,
    [IsActive] bit NOT NULL DEFAULT CAST(1 AS bit),
    [CreatedAt] datetime2 NOT NULL DEFAULT (SYSUTCDATETIME()),
    CONSTRAINT [PK_GradeScales] PRIMARY KEY ([GradeScaleID]),
    CONSTRAINT [FK_GradeScales_AcademicYears_AcademicYearID] FOREIGN KEY ([AcademicYearID]) REFERENCES [AcademicYears] ([AcademicYearID]) ON DELETE NO ACTION
);

CREATE TABLE [Semesters] (
    [SemesterID] int NOT NULL IDENTITY,
    [AcademicYearID] int NOT NULL,
    [SemesterName] nvarchar(30) NOT NULL,
    [StartDate] date NOT NULL,
    [EndDate] date NOT NULL,
    [RegistrationStartDate] date NOT NULL,
    [RegistrationEndDate] date NOT NULL,
    [Status] nvarchar(20) NOT NULL,
    CONSTRAINT [PK_Semesters] PRIMARY KEY ([SemesterID]),
    CONSTRAINT [CK_Semesters_Dates] CHECK ([EndDate] > [StartDate]),
    CONSTRAINT [CK_Semesters_RegistrationDates] CHECK ([RegistrationEndDate] >= [RegistrationStartDate]),
    CONSTRAINT [CK_Semesters_Status] CHECK ([Status] IN ('Planned','Open','Closed','Completed')),
    CONSTRAINT [FK_Semesters_AcademicYears_AcademicYearID] FOREIGN KEY ([AcademicYearID]) REFERENCES [AcademicYears] ([AcademicYearID]) ON DELETE NO ACTION
);

CREATE TABLE [Users] (
    [UserID] int NOT NULL IDENTITY,
    [RoleID] int NOT NULL,
    [Username] nvarchar(50) NOT NULL,
    [Email] nvarchar(150) NOT NULL,
    [PasswordHash] nvarchar(255) NOT NULL,
    [IsActive] bit NOT NULL DEFAULT CAST(1 AS bit),
    [CreatedAt] datetime2 NOT NULL DEFAULT (SYSUTCDATETIME()),
    [UpdatedAt] datetime2 NULL,
    CONSTRAINT [PK_Users] PRIMARY KEY ([UserID]),
    CONSTRAINT [FK_Users_Roles_RoleID] FOREIGN KEY ([RoleID]) REFERENCES [Roles] ([RoleID]) ON DELETE NO ACTION
);

CREATE TABLE [GradeScaleDetails] (
    [GradeScaleDetailID] int NOT NULL IDENTITY,
    [GradeScaleID] int NOT NULL,
    [LetterGrade] nvarchar(5) NOT NULL,
    [MinimumMark] decimal(5,2) NOT NULL,
    [MaximumMark] decimal(5,2) NOT NULL,
    [GradePoint] decimal(3,2) NOT NULL,
    [IsPassing] bit NOT NULL DEFAULT CAST(0 AS bit),
    CONSTRAINT [PK_GradeScaleDetails] PRIMARY KEY ([GradeScaleDetailID]),
    CONSTRAINT [CK_GradeScaleDetails_Max] CHECK ([MaximumMark] >= [MinimumMark] AND [MaximumMark] <= 100),
    CONSTRAINT [CK_GradeScaleDetails_Min] CHECK ([MinimumMark] >= 0 AND [MinimumMark] <= 100),
    CONSTRAINT [CK_GradeScaleDetails_Point] CHECK ([GradePoint] >= 0 AND [GradePoint] <= 4),
    CONSTRAINT [FK_GradeScaleDetails_GradeScales_GradeScaleID] FOREIGN KEY ([GradeScaleID]) REFERENCES [GradeScales] ([GradeScaleID]) ON DELETE NO ACTION
);

CREATE TABLE [AuditLogs] (
    [AuditLogID] bigint NOT NULL IDENTITY,
    [UserID] int NULL,
    [Action] nvarchar(100) NOT NULL,
    [EntityName] nvarchar(100) NOT NULL,
    [RecordID] nvarchar(50) NULL,
    [Description] nvarchar(1000) NULL,
    [IPAddress] nvarchar(45) NULL,
    [ActionDate] datetime2 NOT NULL DEFAULT (SYSUTCDATETIME()),
    CONSTRAINT [PK_AuditLogs] PRIMARY KEY ([AuditLogID]),
    CONSTRAINT [FK_AuditLogs_Users_UserID] FOREIGN KEY ([UserID]) REFERENCES [Users] ([UserID]) ON DELETE NO ACTION
);

CREATE TABLE [Departments] (
    [DepartmentID] int NOT NULL IDENTITY,
    [HeadUserID] int NULL,
    [DepartmentCode] nvarchar(20) NOT NULL,
    [DepartmentName] nvarchar(120) NOT NULL,
    [Description] nvarchar(500) NULL,
    [IsActive] bit NOT NULL DEFAULT CAST(1 AS bit),
    [CreatedAt] datetime2 NOT NULL DEFAULT (SYSUTCDATETIME()),
    CONSTRAINT [PK_Departments] PRIMARY KEY ([DepartmentID]),
    CONSTRAINT [FK_Departments_Users_HeadUserID] FOREIGN KEY ([HeadUserID]) REFERENCES [Users] ([UserID]) ON DELETE NO ACTION
);

CREATE TABLE [Courses] (
    [CourseID] int NOT NULL IDENTITY,
    [DepartmentID] int NOT NULL,
    [CourseCode] nvarchar(20) NOT NULL,
    [CourseTitle] nvarchar(150) NOT NULL,
    [Description] nvarchar(1000) NULL,
    [CreditHours] decimal(4,1) NOT NULL,
    [CourseLevel] tinyint NULL,
    [CourseCategory] nvarchar(max) NOT NULL,
    [IsActive] bit NOT NULL DEFAULT CAST(1 AS bit),
    [CreatedAt] datetime2 NOT NULL DEFAULT (SYSUTCDATETIME()),
    CONSTRAINT [PK_Courses] PRIMARY KEY ([CourseID]),
    CONSTRAINT [CK_Courses_Category] CHECK ([CourseCategory] IN ('Core','Elective')),
    CONSTRAINT [CK_Courses_CreditHours] CHECK ([CreditHours] > 0),
    CONSTRAINT [CK_Courses_Level] CHECK ([CourseLevel] IS NULL OR [CourseLevel] BETWEEN 1 AND 6),
    CONSTRAINT [FK_Courses_Departments_DepartmentID] FOREIGN KEY ([DepartmentID]) REFERENCES [Departments] ([DepartmentID]) ON DELETE NO ACTION
);

CREATE TABLE [Instructors] (
    [InstructorID] int NOT NULL IDENTITY,
    [UserID] int NOT NULL,
    [DepartmentID] int NOT NULL,
    [EmployeeNumber] nvarchar(30) NOT NULL,
    [FirstName] nvarchar(60) NOT NULL,
    [MiddleName] nvarchar(60) NULL,
    [LastName] nvarchar(60) NOT NULL,
    [AcademicTitle] nvarchar(80) NULL,
    [PhoneNumber] nvarchar(20) NULL,
    [IsActive] bit NOT NULL DEFAULT CAST(1 AS bit),
    CONSTRAINT [PK_Instructors] PRIMARY KEY ([InstructorID]),
    CONSTRAINT [FK_Instructors_Departments_DepartmentID] FOREIGN KEY ([DepartmentID]) REFERENCES [Departments] ([DepartmentID]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Instructors_Users_UserID] FOREIGN KEY ([UserID]) REFERENCES [Users] ([UserID]) ON DELETE NO ACTION
);

CREATE TABLE [Programs] (
    [ProgramID] int NOT NULL IDENTITY,
    [DepartmentID] int NOT NULL,
    [ProgramCode] nvarchar(20) NOT NULL,
    [ProgramName] nvarchar(120) NOT NULL,
    [DurationYears] tinyint NOT NULL,
    [Description] nvarchar(500) NULL,
    [IsActive] bit NOT NULL DEFAULT CAST(1 AS bit),
    CONSTRAINT [PK_Programs] PRIMARY KEY ([ProgramID]),
    CONSTRAINT [CK_Programs_DurationYears] CHECK ([DurationYears] > 0),
    CONSTRAINT [FK_Programs_Departments_DepartmentID] FOREIGN KEY ([DepartmentID]) REFERENCES [Departments] ([DepartmentID]) ON DELETE NO ACTION
);

CREATE TABLE [CoursePrerequisites] (
    [CoursePrerequisiteID] int NOT NULL IDENTITY,
    [CourseID] int NOT NULL,
    [PrerequisiteCourseID] int NOT NULL,
    CONSTRAINT [PK_CoursePrerequisites] PRIMARY KEY ([CoursePrerequisiteID]),
    CONSTRAINT [CK_CoursePrerequisites_NotSelf] CHECK ([CourseID] <> [PrerequisiteCourseID]),
    CONSTRAINT [FK_CoursePrerequisites_Courses_CourseID] FOREIGN KEY ([CourseID]) REFERENCES [Courses] ([CourseID]) ON DELETE NO ACTION,
    CONSTRAINT [FK_CoursePrerequisites_Courses_PrerequisiteCourseID] FOREIGN KEY ([PrerequisiteCourseID]) REFERENCES [Courses] ([CourseID]) ON DELETE NO ACTION
);

CREATE TABLE [CourseOfferings] (
    [OfferingID] int NOT NULL IDENTITY,
    [CourseID] int NOT NULL,
    [SemesterID] int NOT NULL,
    [ProgramID] int NOT NULL,
    [Status] nvarchar(20) NOT NULL,
    [CreatedAt] datetime2 NOT NULL DEFAULT (SYSUTCDATETIME()),
    CONSTRAINT [PK_CourseOfferings] PRIMARY KEY ([OfferingID]),
    CONSTRAINT [CK_CourseOfferings_Status] CHECK ([Status] IN ('Planned','Open','Closed','Completed','Cancelled')),
    CONSTRAINT [FK_CourseOfferings_Courses_CourseID] FOREIGN KEY ([CourseID]) REFERENCES [Courses] ([CourseID]) ON DELETE NO ACTION,
    CONSTRAINT [FK_CourseOfferings_Programs_ProgramID] FOREIGN KEY ([ProgramID]) REFERENCES [Programs] ([ProgramID]) ON DELETE NO ACTION,
    CONSTRAINT [FK_CourseOfferings_Semesters_SemesterID] FOREIGN KEY ([SemesterID]) REFERENCES [Semesters] ([SemesterID]) ON DELETE NO ACTION
);

CREATE TABLE [Curricula] (
    [CurriculumID] int NOT NULL IDENTITY,
    [ProgramID] int NOT NULL,
    [EffectiveFromAcademicYearID] int NOT NULL,
    [EffectiveToAcademicYearID] int NULL,
    [VersionCode] nvarchar(30) NOT NULL,
    [Description] nvarchar(500) NULL,
    [IsActive] bit NOT NULL DEFAULT CAST(1 AS bit),
    CONSTRAINT [PK_Curricula] PRIMARY KEY ([CurriculumID]),
    CONSTRAINT [FK_Curricula_AcademicYears_EffectiveFromAcademicYearID] FOREIGN KEY ([EffectiveFromAcademicYearID]) REFERENCES [AcademicYears] ([AcademicYearID]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Curricula_AcademicYears_EffectiveToAcademicYearID] FOREIGN KEY ([EffectiveToAcademicYearID]) REFERENCES [AcademicYears] ([AcademicYearID]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Curricula_Programs_ProgramID] FOREIGN KEY ([ProgramID]) REFERENCES [Programs] ([ProgramID]) ON DELETE NO ACTION
);

CREATE TABLE [Students] (
    [StudentID] int NOT NULL IDENTITY,
    [UserID] int NOT NULL,
    [ProgramID] int NOT NULL,
    [AdmissionAcademicYearID] int NOT NULL,
    [StudentNumber] nvarchar(30) NOT NULL,
    [FirstName] nvarchar(60) NOT NULL,
    [MiddleName] nvarchar(60) NULL,
    [LastName] nvarchar(60) NOT NULL,
    [Gender] nvarchar(20) NULL,
    [PhoneNumber] nvarchar(20) NULL,
    [EnrollmentStatus] nvarchar(max) NOT NULL,
    [CreatedAt] datetime2 NOT NULL DEFAULT (SYSUTCDATETIME()),
    CONSTRAINT [PK_Students] PRIMARY KEY ([StudentID]),
    CONSTRAINT [CK_Students_EnrollmentStatus] CHECK ([EnrollmentStatus] IN ('Active','Graduated','Suspended','Withdrawn')),
    CONSTRAINT [CK_Students_Gender] CHECK ([Gender] IS NULL OR [Gender] IN ('Male','Female','Other','NotSpecified')),
    CONSTRAINT [FK_Students_AcademicYears_AdmissionAcademicYearID] FOREIGN KEY ([AdmissionAcademicYearID]) REFERENCES [AcademicYears] ([AcademicYearID]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Students_Programs_ProgramID] FOREIGN KEY ([ProgramID]) REFERENCES [Programs] ([ProgramID]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Students_Users_UserID] FOREIGN KEY ([UserID]) REFERENCES [Users] ([UserID]) ON DELETE NO ACTION
);

CREATE TABLE [CourseSections] (
    [SectionID] int NOT NULL IDENTITY,
    [OfferingID] int NOT NULL,
    [SectionCode] nvarchar(20) NOT NULL,
    [Capacity] int NOT NULL,
    [Status] nvarchar(20) NOT NULL,
    CONSTRAINT [PK_CourseSections] PRIMARY KEY ([SectionID]),
    CONSTRAINT [CK_CourseSections_Capacity] CHECK ([Capacity] > 0),
    CONSTRAINT [CK_CourseSections_Status] CHECK ([Status] IN ('Open','Full','Closed','Completed','Cancelled')),
    CONSTRAINT [FK_CourseSections_CourseOfferings_OfferingID] FOREIGN KEY ([OfferingID]) REFERENCES [CourseOfferings] ([OfferingID]) ON DELETE NO ACTION
);

CREATE TABLE [CurriculumCourses] (
    [CurriculumCourseID] int NOT NULL IDENTITY,
    [CurriculumID] int NOT NULL,
    [CourseID] int NOT NULL,
    [StudyYear] tinyint NOT NULL,
    [RecommendedSemester] tinyint NOT NULL,
    [CourseType] nvarchar(20) NOT NULL,
    CONSTRAINT [PK_CurriculumCourses] PRIMARY KEY ([CurriculumCourseID]),
    CONSTRAINT [CK_CurriculumCourses_Semester] CHECK ([RecommendedSemester] IN (1,2)),
    CONSTRAINT [CK_CurriculumCourses_StudyYear] CHECK ([StudyYear] BETWEEN 1 AND 6),
    CONSTRAINT [CK_CurriculumCourses_Type] CHECK ([CourseType] IN ('Core','Elective')),
    CONSTRAINT [FK_CurriculumCourses_Courses_CourseID] FOREIGN KEY ([CourseID]) REFERENCES [Courses] ([CourseID]) ON DELETE NO ACTION,
    CONSTRAINT [FK_CurriculumCourses_Curricula_CurriculumID] FOREIGN KEY ([CurriculumID]) REFERENCES [Curricula] ([CurriculumID]) ON DELETE NO ACTION
);

CREATE TABLE [AssessmentComponents] (
    [AssessmentID] int NOT NULL IDENTITY,
    [SectionID] int NOT NULL,
    [AssessmentName] nvarchar(100) NOT NULL,
    [MaximumMark] decimal(6,2) NOT NULL,
    [WeightPercentage] decimal(5,2) NOT NULL,
    [DisplayOrder] tinyint NOT NULL DEFAULT CAST(1 AS tinyint),
    [CreatedAt] datetime2 NOT NULL DEFAULT (SYSUTCDATETIME()),
    CONSTRAINT [PK_AssessmentComponents] PRIMARY KEY ([AssessmentID]),
    CONSTRAINT [CK_AssessmentComponents_Max] CHECK ([MaximumMark] > 0),
    CONSTRAINT [CK_AssessmentComponents_Order] CHECK ([DisplayOrder] > 0),
    CONSTRAINT [CK_AssessmentComponents_Weight] CHECK ([WeightPercentage] > 0 AND [WeightPercentage] <= 100),
    CONSTRAINT [FK_AssessmentComponents_CourseSections_SectionID] FOREIGN KEY ([SectionID]) REFERENCES [CourseSections] ([SectionID]) ON DELETE NO ACTION
);

CREATE TABLE [Enrollments] (
    [EnrollmentID] int NOT NULL IDENTITY,
    [SectionID] int NOT NULL,
    [StudentID] int NOT NULL,
    [EnrollmentDate] datetime2 NOT NULL DEFAULT (SYSUTCDATETIME()),
    [AttemptNumber] tinyint NOT NULL DEFAULT CAST(1 AS tinyint),
    [EnrollmentStatus] nvarchar(20) NOT NULL,
    [CreatedByUserID] int NOT NULL,
    CONSTRAINT [PK_Enrollments] PRIMARY KEY ([EnrollmentID]),
    CONSTRAINT [CK_Enrollments_Attempt] CHECK ([AttemptNumber] > 0),
    CONSTRAINT [CK_Enrollments_Status] CHECK ([EnrollmentStatus] IN ('Pending','Enrolled','Dropped','Withdrawn','Completed')),
    CONSTRAINT [FK_Enrollments_CourseSections_SectionID] FOREIGN KEY ([SectionID]) REFERENCES [CourseSections] ([SectionID]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Enrollments_Students_StudentID] FOREIGN KEY ([StudentID]) REFERENCES [Students] ([StudentID]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Enrollments_Users_CreatedByUserID] FOREIGN KEY ([CreatedByUserID]) REFERENCES [Users] ([UserID]) ON DELETE NO ACTION
);

CREATE TABLE [InstructorAssignments] (
    [AssignmentID] int NOT NULL IDENTITY,
    [SectionID] int NOT NULL,
    [InstructorID] int NOT NULL,
    [AssignedByUserID] int NOT NULL,
    [AssignedAt] datetime2 NOT NULL DEFAULT (SYSUTCDATETIME()),
    CONSTRAINT [PK_InstructorAssignments] PRIMARY KEY ([AssignmentID]),
    CONSTRAINT [FK_InstructorAssignments_CourseSections_SectionID] FOREIGN KEY ([SectionID]) REFERENCES [CourseSections] ([SectionID]) ON DELETE NO ACTION,
    CONSTRAINT [FK_InstructorAssignments_Instructors_InstructorID] FOREIGN KEY ([InstructorID]) REFERENCES [Instructors] ([InstructorID]) ON DELETE NO ACTION,
    CONSTRAINT [FK_InstructorAssignments_Users_AssignedByUserID] FOREIGN KEY ([AssignedByUserID]) REFERENCES [Users] ([UserID]) ON DELETE NO ACTION
);

CREATE TABLE [FinalGrades] (
    [FinalGradeID] int NOT NULL IDENTITY,
    [EnrollmentID] int NOT NULL,
    [GradeScaleDetailID] int NULL,
    [FinalMark] decimal(5,2) NOT NULL,
    [GradeStatus] nvarchar(20) NOT NULL DEFAULT N'Draft',
    [SubmittedByUserID] int NULL,
    [ApprovedByUserID] int NULL,
    [SubmittedAt] datetime2 NULL,
    [ApprovedAt] datetime2 NULL,
    [PublishedAt] datetime2 NULL,
    [UpdatedAt] datetime2 NULL,
    CONSTRAINT [PK_FinalGrades] PRIMARY KEY ([FinalGradeID]),
    CONSTRAINT [CK_FinalGrades_Mark] CHECK ([FinalMark] >= 0 AND [FinalMark] <= 100),
    CONSTRAINT [CK_FinalGrades_Status] CHECK ([GradeStatus] IN ('Draft','Submitted','Approved','Rejected','Published')),
    CONSTRAINT [FK_FinalGrades_Enrollments_EnrollmentID] FOREIGN KEY ([EnrollmentID]) REFERENCES [Enrollments] ([EnrollmentID]) ON DELETE NO ACTION,
    CONSTRAINT [FK_FinalGrades_GradeScaleDetails_GradeScaleDetailID] FOREIGN KEY ([GradeScaleDetailID]) REFERENCES [GradeScaleDetails] ([GradeScaleDetailID]) ON DELETE NO ACTION,
    CONSTRAINT [FK_FinalGrades_Users_ApprovedByUserID] FOREIGN KEY ([ApprovedByUserID]) REFERENCES [Users] ([UserID]) ON DELETE NO ACTION,
    CONSTRAINT [FK_FinalGrades_Users_SubmittedByUserID] FOREIGN KEY ([SubmittedByUserID]) REFERENCES [Users] ([UserID]) ON DELETE NO ACTION
);

CREATE TABLE [StudentAssessmentMarks] (
    [MarkID] int NOT NULL IDENTITY,
    [AssessmentID] int NOT NULL,
    [EnrollmentID] int NOT NULL,
    [MarkObtained] decimal(6,2) NOT NULL,
    [RecordedByInstructorID] int NOT NULL,
    [RecordedAt] datetime2 NOT NULL DEFAULT (SYSUTCDATETIME()),
    [UpdatedAt] datetime2 NULL,
    CONSTRAINT [PK_StudentAssessmentMarks] PRIMARY KEY ([MarkID]),
    CONSTRAINT [CK_StudentAssessmentMarks_Mark] CHECK ([MarkObtained] >= 0),
    CONSTRAINT [FK_StudentAssessmentMarks_AssessmentComponents_AssessmentID] FOREIGN KEY ([AssessmentID]) REFERENCES [AssessmentComponents] ([AssessmentID]) ON DELETE NO ACTION,
    CONSTRAINT [FK_StudentAssessmentMarks_Enrollments_EnrollmentID] FOREIGN KEY ([EnrollmentID]) REFERENCES [Enrollments] ([EnrollmentID]) ON DELETE NO ACTION,
    CONSTRAINT [FK_StudentAssessmentMarks_Instructors_RecordedByInstructorID] FOREIGN KEY ([RecordedByInstructorID]) REFERENCES [Instructors] ([InstructorID]) ON DELETE NO ACTION
);

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'RoleID', N'Description', N'RoleName') AND [object_id] = OBJECT_ID(N'[Roles]'))
    SET IDENTITY_INSERT [Roles] ON;
INSERT INTO [Roles] ([RoleID], [Description], [RoleName])
VALUES (1, N'Manages the overall system.', N'Administrator'),
(2, N'Manages academic activities within a department.', N'Department Head'),
(3, N'Manages assigned courses, assessments, and grades.', N'Instructor'),
(4, N'Views personal courses, assessments, and published grades.', N'Student');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'RoleID', N'Description', N'RoleName') AND [object_id] = OBJECT_ID(N'[Roles]'))
    SET IDENTITY_INSERT [Roles] OFF;

CREATE UNIQUE INDEX [IX_AcademicYears_YearName] ON [AcademicYears] ([YearName]);

CREATE UNIQUE INDEX [IX_AssessmentComponents_SectionID_AssessmentName] ON [AssessmentComponents] ([SectionID], [AssessmentName]);

CREATE INDEX [IX_AuditLogs_UserID] ON [AuditLogs] ([UserID]);

CREATE UNIQUE INDEX [IX_CourseOfferings_CourseID_SemesterID_ProgramID] ON [CourseOfferings] ([CourseID], [SemesterID], [ProgramID]);

CREATE INDEX [IX_CourseOfferings_ProgramID] ON [CourseOfferings] ([ProgramID]);

CREATE INDEX [IX_CourseOfferings_SemesterID] ON [CourseOfferings] ([SemesterID]);

CREATE UNIQUE INDEX [IX_CoursePrerequisites_CourseID_PrerequisiteCourseID] ON [CoursePrerequisites] ([CourseID], [PrerequisiteCourseID]);

CREATE INDEX [IX_CoursePrerequisites_PrerequisiteCourseID] ON [CoursePrerequisites] ([PrerequisiteCourseID]);

CREATE UNIQUE INDEX [IX_Courses_CourseCode] ON [Courses] ([CourseCode]);

CREATE INDEX [IX_Courses_DepartmentID] ON [Courses] ([DepartmentID]);

CREATE UNIQUE INDEX [IX_CourseSections_OfferingID_SectionCode] ON [CourseSections] ([OfferingID], [SectionCode]);

CREATE INDEX [IX_Curricula_EffectiveFromAcademicYearID] ON [Curricula] ([EffectiveFromAcademicYearID]);

CREATE INDEX [IX_Curricula_EffectiveToAcademicYearID] ON [Curricula] ([EffectiveToAcademicYearID]);

CREATE UNIQUE INDEX [IX_Curricula_ProgramID_VersionCode] ON [Curricula] ([ProgramID], [VersionCode]);

CREATE INDEX [IX_CurriculumCourses_CourseID] ON [CurriculumCourses] ([CourseID]);

CREATE UNIQUE INDEX [IX_CurriculumCourses_CurriculumID_CourseID] ON [CurriculumCourses] ([CurriculumID], [CourseID]);

CREATE UNIQUE INDEX [IX_Departments_DepartmentCode] ON [Departments] ([DepartmentCode]);

CREATE UNIQUE INDEX [IX_Departments_HeadUserID] ON [Departments] ([HeadUserID]) WHERE [HeadUserID] IS NOT NULL;

CREATE INDEX [IX_Enrollments_CreatedByUserID] ON [Enrollments] ([CreatedByUserID]);

CREATE UNIQUE INDEX [IX_Enrollments_SectionID_StudentID] ON [Enrollments] ([SectionID], [StudentID]);

CREATE INDEX [IX_Enrollments_StudentID] ON [Enrollments] ([StudentID]);

CREATE INDEX [IX_FinalGrades_ApprovedByUserID] ON [FinalGrades] ([ApprovedByUserID]);

CREATE UNIQUE INDEX [IX_FinalGrades_EnrollmentID] ON [FinalGrades] ([EnrollmentID]);

CREATE INDEX [IX_FinalGrades_GradeScaleDetailID] ON [FinalGrades] ([GradeScaleDetailID]);

CREATE INDEX [IX_FinalGrades_SubmittedByUserID] ON [FinalGrades] ([SubmittedByUserID]);

CREATE UNIQUE INDEX [IX_GradeScaleDetails_GradeScaleID_LetterGrade] ON [GradeScaleDetails] ([GradeScaleID], [LetterGrade]);

CREATE UNIQUE INDEX [IX_GradeScales_OneActiveGeneral] ON [GradeScales] ([AcademicYearID]) WHERE [IsActive] = 1 AND [AcademicYearID] IS NULL;

CREATE UNIQUE INDEX [IX_GradeScales_OneActivePerAcademicYear] ON [GradeScales] ([AcademicYearID]) WHERE [IsActive] = 1 AND [AcademicYearID] IS NOT NULL;

CREATE INDEX [IX_InstructorAssignments_AssignedByUserID] ON [InstructorAssignments] ([AssignedByUserID]);

CREATE INDEX [IX_InstructorAssignments_InstructorID] ON [InstructorAssignments] ([InstructorID]);

CREATE UNIQUE INDEX [IX_InstructorAssignments_SectionID_InstructorID] ON [InstructorAssignments] ([SectionID], [InstructorID]);

CREATE INDEX [IX_Instructors_DepartmentID] ON [Instructors] ([DepartmentID]);

CREATE UNIQUE INDEX [IX_Instructors_EmployeeNumber] ON [Instructors] ([EmployeeNumber]);

CREATE UNIQUE INDEX [IX_Instructors_UserID] ON [Instructors] ([UserID]);

CREATE INDEX [IX_Programs_DepartmentID] ON [Programs] ([DepartmentID]);

CREATE UNIQUE INDEX [IX_Programs_ProgramCode] ON [Programs] ([ProgramCode]);

CREATE UNIQUE INDEX [IX_Roles_RoleName] ON [Roles] ([RoleName]);

CREATE UNIQUE INDEX [IX_Semesters_AcademicYearID_SemesterName] ON [Semesters] ([AcademicYearID], [SemesterName]);

CREATE UNIQUE INDEX [IX_StudentAssessmentMarks_AssessmentID_EnrollmentID] ON [StudentAssessmentMarks] ([AssessmentID], [EnrollmentID]);

CREATE INDEX [IX_StudentAssessmentMarks_EnrollmentID] ON [StudentAssessmentMarks] ([EnrollmentID]);

CREATE INDEX [IX_StudentAssessmentMarks_RecordedByInstructorID] ON [StudentAssessmentMarks] ([RecordedByInstructorID]);

CREATE INDEX [IX_Students_AdmissionAcademicYearID] ON [Students] ([AdmissionAcademicYearID]);

CREATE INDEX [IX_Students_ProgramID] ON [Students] ([ProgramID]);

CREATE UNIQUE INDEX [IX_Students_StudentNumber] ON [Students] ([StudentNumber]);

CREATE UNIQUE INDEX [IX_Students_UserID] ON [Students] ([UserID]);

CREATE UNIQUE INDEX [IX_Users_Email] ON [Users] ([Email]);

CREATE INDEX [IX_Users_RoleID] ON [Users] ([RoleID]);

CREATE UNIQUE INDEX [IX_Users_Username] ON [Users] ([Username]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261217120509_InitialCreate', N'10.0.15');

COMMIT;
GO

