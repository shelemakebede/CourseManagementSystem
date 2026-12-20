# Schema alignment notes

The 22 model classes correspond to the 22 principal entities in the approved dictionary:
Roles, Users, Departments, Programs, AcademicYears, Semesters, Students, Instructors, Courses, Curricula, CurriculumCourses, CoursePrerequisites, CourseOfferings, CourseSections, InstructorAssignments, Enrollments, AssessmentComponents, StudentAssessmentMarks, GradeScales, GradeScaleDetails, FinalGrades, AuditLogs.

Important dictionary details to validate in your local migration:
- `Semesters` includes academic-year relationship and the semester/registration date fields defined in the full dictionary.
- `Departments.HeadUserID` is nullable and unique when present; it must reference a Department Head role at service level.
- Each `Users` row has one primary role.
- `FinalGrades.EnrollmentID` is unique (at most one current final-grade row per enrollment).
- Cross-row invariants (assessment weights = 100, no grade range gaps/overlaps, same section for marks, assigned-instructor scope, prerequisite graph acyclic, capacity under concurrency) require service/transaction enforcement; SQL check constraints alone cannot enforce them.
- GPA/CGPA includes only Published results. Repeat, withdrawn, incomplete, and exceptional grade treatment is deliberately left to approved institutional policy.
