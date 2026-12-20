/* Run against CourseManagementDB. Schema is created by EF Core migrations. */
IF NOT EXISTS (SELECT 1 FROM dbo.Roles WHERE RoleName=N'Administrator') INSERT dbo.Roles(RoleName,Description) VALUES(N'Administrator',N'System-wide administration');
IF NOT EXISTS (SELECT 1 FROM dbo.Roles WHERE RoleName=N'Department Head') INSERT dbo.Roles(RoleName,Description) VALUES(N'Department Head',N'Department academic oversight');
IF NOT EXISTS (SELECT 1 FROM dbo.Roles WHERE RoleName=N'Instructor') INSERT dbo.Roles(RoleName,Description) VALUES(N'Instructor',N'Assigned course and assessment management');
IF NOT EXISTS (SELECT 1 FROM dbo.Roles WHERE RoleName=N'Student') INSERT dbo.Roles(RoleName,Description) VALUES(N'Student',N'Own academic profile and course registration');
IF NOT EXISTS (SELECT 1 FROM dbo.GradeScales WHERE ScaleName=N'Confirmed Project Grading Scale')
 INSERT dbo.GradeScales(AcademicYearID,ScaleName,Description,IsActive,CreatedAt) VALUES(NULL,N'Confirmed Project Grading Scale',N'Approved A+ through F grading configuration',1,SYSUTCDATETIME());
DECLARE @ScaleId INT=(SELECT TOP 1 GradeScaleID FROM dbo.GradeScales WHERE ScaleName=N'Confirmed Project Grading Scale' ORDER BY GradeScaleID);
IF NOT EXISTS(SELECT 1 FROM dbo.GradeScaleDetails WHERE GradeScaleID=@ScaleId)
INSERT dbo.GradeScaleDetails(GradeScaleID,LetterGrade,MinimumMark,MaximumMark,GradePoint,IsPassing) VALUES
(@ScaleId,N'A+',90,100,4.00,1),(@ScaleId,N'A',85,89.99,4.00,1),(@ScaleId,N'A-',80,84.99,3.75,1),(@ScaleId,N'B+',75,79.99,3.50,1),(@ScaleId,N'B',70,74.99,3.00,1),(@ScaleId,N'B-',65,69.99,2.75,1),(@ScaleId,N'C+',60,64.99,2.50,1),(@ScaleId,N'C',50,59.99,2.00,1),(@ScaleId,N'C-',45,49.99,1.75,1),(@ScaleId,N'D',40,44.99,1.00,1),(@ScaleId,N'F',0,39.99,0.00,0);
/* Create the first administrator through a secure one-time bootstrap process; never insert a plain-text password. */
