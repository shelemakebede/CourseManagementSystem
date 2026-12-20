
using CourseManagement.Api.Data;
using Microsoft.EntityFrameworkCore;

namespace CourseManagement.Api.Services;

public record GradeResult(
    decimal FinalMark,
    string LetterGrade,
    decimal GradePoint,
    bool IsPassing
);

public record GpaResult(
    decimal? Gpa,
    decimal QualityPoints,
    decimal CreditHours
);

public interface IAcademicService
{
    Task<GradeResult> CalculateFinalGradeAsync(
        int sectionId,
        int enrollmentId,
        CancellationToken ct = default
    );

    Task<GpaResult> CalculateGpaAsync(
        int studentId,
        int? semesterId,
        CancellationToken ct = default
    );

    Task<GpaResult> CalculateCgpaAsync(
        int studentId,
        CancellationToken ct = default
    );
}

public sealed class AcademicService(ApplicationDbContext db)
    : IAcademicService
{
   
public async Task<GradeResult> CalculateFinalGradeAsync(
    int sectionId,
    int enrollmentId,
    CancellationToken ct = default)
{
    // 1. Verify enrollment belongs to the requested section.
    var enrollment = await db.Enrollments
        .SingleOrDefaultAsync(
            x => x.EnrollmentID == enrollmentId &&
                 x.SectionID == sectionId,
            ct
        );

    if (enrollment == null)
        throw new InvalidOperationException(
            "Enrollment does not belong to this section."
        );

    // 2. Retrieve section assessments.
    var assessments = await db.AssessmentComponents
        .Where(x => x.SectionID == sectionId)
        .OrderBy(x => x.DisplayOrder)
        .ToListAsync(ct);

    if (assessments.Count == 0)
        throw new InvalidOperationException(
            "No assessments have been configured for this section."
        );

    // 3. Validate assessment categories.
    var midtermAssessments = assessments
        .Where(x => x.AssessmentType == "Midterm")
        .ToList();

    var assignmentAssessments = assessments
        .Where(x => x.AssessmentType == "Assignment")
        .ToList();

    var finalExamAssessments = assessments
        .Where(x => x.AssessmentType == "FinalExam")
        .ToList();

    if (midtermAssessments.Count == 0)
        throw new InvalidOperationException(
            "At least one Midterm assessment is required."
        );

    if (assignmentAssessments.Count == 0)
        throw new InvalidOperationException(
            "At least one Assignment assessment is required."
        );

    if (finalExamAssessments.Count == 0)
        throw new InvalidOperationException(
            "At least one FinalExam assessment is required."
        );

    // 4. Validate the approved category weights.
    var midtermWeight = midtermAssessments.Sum(
        x => x.WeightPercentage
    );

    var assignmentWeight = assignmentAssessments.Sum(
        x => x.WeightPercentage
    );

    var finalExamWeight = finalExamAssessments.Sum(
        x => x.WeightPercentage
    );

    if (midtermWeight != 30m)
        throw new InvalidOperationException(
            $"Midterm assessments must total 30%. Current total: {midtermWeight}%."
        );

    if (assignmentWeight != 20m)
        throw new InvalidOperationException(
            $"Assignment assessments must total 20%. Current total: {assignmentWeight}%."
        );

    if (finalExamWeight != 50m)
        throw new InvalidOperationException(
            $"FinalExam assessments must total 50%. Current total: {finalExamWeight}%."
        );

    if (assessments.Sum(x => x.WeightPercentage) != 100m)
        throw new InvalidOperationException(
            "All assessment weights must total exactly 100%."
        );

    // 5. Validate maximum marks.
    if (assessments.Any(x => x.MaximumMark <= 0))
        throw new InvalidOperationException(
            "Assessment maximum marks must be greater than zero."
        );

    // 6. Retrieve marks for this enrollment and section.
    var assessmentIds = assessments
        .Select(x => x.AssessmentID)
        .ToList();

    var marks = await db.StudentAssessmentMarks
        .Where(x =>
            x.EnrollmentID == enrollmentId &&
            assessmentIds.Contains(x.AssessmentID))
        .ToListAsync(ct);

    // 7. Require every assessment mark.
    if (assessments.Any(a =>
        !marks.Any(m => m.AssessmentID == a.AssessmentID)))
    {
        throw new InvalidOperationException(
            "All assessment marks must be recorded before calculating the final grade."
        );
    }

    // 8. Calculate the weighted final mark.
    decimal total = 0m;

    foreach (var assessment in assessments)
    {
        var mark = marks.Single(
            x => x.AssessmentID == assessment.AssessmentID
        );

        if (mark.MarkObtained < 0 ||
            mark.MarkObtained > assessment.MaximumMark)
        {
            throw new InvalidOperationException(
                $"Invalid mark for assessment: {assessment.AssessmentName}."
            );
        }

        var weightedMark =
            (mark.MarkObtained / assessment.MaximumMark) *
            assessment.WeightPercentage;

        total += weightedMark;
    }

    var finalMark = Math.Round(
        total,
        2,
        MidpointRounding.AwayFromZero
    );

    // 9. Find the semester for this section.
    var semesterId = await db.CourseSections
        .Where(x => x.SectionID == sectionId)
        .Select(x => x.Offering!.SemesterID)
        .SingleAsync(ct);

    var academicYearId = await db.Semesters
        .Where(x => x.SemesterID == semesterId)
        .Select(x => x.AcademicYearID)
        .SingleAsync(ct);

    // 10. Select the applicable grading scale.
    var gradingScale = await db.GradeScales
        .Where(x =>
            x.IsActive &&
            (x.AcademicYearID == academicYearId ||
             x.AcademicYearID == null))
        .OrderByDescending(x => x.AcademicYearID != null)
        .FirstOrDefaultAsync(ct);

    if (gradingScale == null)
        throw new InvalidOperationException(
            "No active grading scale is configured."
        );

    // 11. Find the matching grade range.
    var gradeDetail = await db.GradeScaleDetails
        .SingleOrDefaultAsync(x =>
            x.GradeScaleID == gradingScale.GradeScaleID &&
            x.MinimumMark <= finalMark &&
            x.MaximumMark >= finalMark,
            ct
        );

    if (gradeDetail == null)
        throw new InvalidOperationException(
            "The grading scale has a gap or overlapping range."
        );

    // 12. Return the calculated grade.
    return new GradeResult(
        finalMark,
        gradeDetail.LetterGrade,
        gradeDetail.GradePoint,
        gradeDetail.IsPassing
    );
}


    
private async Task<GpaResult> CalculateAsync(
    int studentId,
    int? semesterId,
    CancellationToken ct)
{
    // Retrieve every published grade for this student.
    var publishedGrades = await (
        from grade in db.FinalGrades
        join enrollment in db.Enrollments
            on grade.EnrollmentID equals enrollment.EnrollmentID
        join section in db.CourseSections
            on enrollment.SectionID equals section.SectionID
        join offering in db.CourseOfferings
            on section.OfferingID equals offering.OfferingID
        join course in db.Courses
            on offering.CourseID equals course.CourseID
        where enrollment.StudentID == studentId &&
              grade.GradeStatus == "Published"
        select new
        {
            CourseID = course.CourseID,
            offering.SemesterID,
            course.CreditHours,
            grade.GradeScaleDetailID,
            enrollment.AttemptNumber,
            enrollment.EnrollmentID
        }
    ).AsNoTracking().ToListAsync(ct);

    if (publishedGrades.Any(x => x.GradeScaleDetailID == null))
    {
        throw new InvalidOperationException(
            "A published grade is missing its grading scale detail."
        );
    }

    // Load the grading details for published grades.
    var detailIds = publishedGrades
        .Select(x => x.GradeScaleDetailID!.Value)
        .Distinct()
        .ToList();

    var gradeDetails = await db.GradeScaleDetails
        .Where(x => detailIds.Contains(x.GradeScaleDetailID))
        .Select(x => new
        {
            x.GradeScaleDetailID,
            x.GradePoint,
            x.IsPassing
        })
        .AsNoTracking()
        .ToDictionaryAsync(x => x.GradeScaleDetailID, ct);

    if (publishedGrades.Any(x =>
        !gradeDetails.ContainsKey(x.GradeScaleDetailID!.Value)))
    {
        throw new InvalidOperationException(
            "A published grade references a missing grading scale detail."
        );
    }

    // Attach the grading details to each attempt.
    var attempts = publishedGrades.Select(x =>
    {
        var detail = gradeDetails[x.GradeScaleDetailID!.Value];

        return new
        {
            x.CourseID,
            x.SemesterID,
            x.CreditHours,
            detail.GradePoint,
            detail.IsPassing,
            x.AttemptNumber,
            x.EnrollmentID
        };
    });

    // Select the effective attempt for each course.
    // Latest passing attempt wins.
    // If every attempt failed, retain the earliest failing attempt.
    var effectiveGrades = attempts
        .GroupBy(x => x.CourseID)
        .Select(group =>
        {
            var passingAttempt = group
                .Where(x => x.IsPassing)
                .OrderByDescending(x => x.AttemptNumber)
                .ThenByDescending(x => x.EnrollmentID)
                .FirstOrDefault();

            return passingAttempt ?? group
                .OrderBy(x => x.AttemptNumber)
                .ThenBy(x => x.EnrollmentID)
                .First();
        });

    // Filter by the semester of the effective attempt for semester GPA.
    if (semesterId.HasValue)
    {
        effectiveGrades = effectiveGrades.Where(
            x => x.SemesterID == semesterId.Value
        );
    }

    var selectedGrades = effectiveGrades.ToList();

    var totalCreditHours = selectedGrades.Sum(
        x => x.CreditHours
    );

    var totalQualityPoints = selectedGrades.Sum(
        x => x.CreditHours * x.GradePoint
    );

    decimal? gpa = totalCreditHours == 0
        ? null
        : Math.Round(
            totalQualityPoints / totalCreditHours,
            2,
            MidpointRounding.AwayFromZero
        );

    return new GpaResult(
        gpa,
        totalQualityPoints,
        totalCreditHours
    );
}


    public Task<GpaResult> CalculateGpaAsync(
        int studentId,
        int? semesterId,
        CancellationToken ct = default)
    {
        return CalculateAsync(studentId, semesterId, ct);
    }

    public Task<GpaResult> CalculateCgpaAsync(
        int studentId,
        CancellationToken ct = default)
    {
        return CalculateAsync(studentId, null, ct);
    }
}
