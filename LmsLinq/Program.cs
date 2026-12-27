using LmsLinq;
using LmsLinq.Data;
using LmsLinq.Models;
using Microsoft.VisualBasic;
using System.ComponentModel.DataAnnotations;
using System.Runtime.Intrinsics.X86;
using System.Text.RegularExpressions;
using static System.Collections.Specialized.BitVector32;

// Pure C# (.NET 10) in-memory LMS — practice LINQ against real-shaped data.
var db = LmsDb.CreateSeeded(seed: 42);

//Q01 - method syntax
var today = new DateTime(2026, 3, 15);
var Students = db.StudentList
    .Where(student => student.AdmissionDate.Year == 2025 && (!student.User.LastLoginAtUtc.HasValue || student.User.LastLoginAtUtc.Value < today.AddDays(-30)))
    .Select(student => new StudentRespnse
    (
        student.Id,
        $"{student.User.FirstName} {student.User.LastName}",
        student.User.LastLoginAtUtc

    )).OrderBy(student => student.LastLogIn);


//Q01 - query syntax - order by what execute first in db .

var studentsQuery =
    from student in db.StudentList
    where student.AdmissionDate.Year == 2025 &&
        (!student.User.LastLoginAtUtc.HasValue || student.User.LastLoginAtUtc.Value < today.AddDays(-30))
    orderby student.User.LastLoginAtUtc
    select new StudentRespnse(
        student.Id,
        $"{student.User.FirstName} {student.User.LastName}",
        student.User.LastLoginAtUtc
    );


foreach (var student in Students)
{
    var lastLogin = student.LastLogIn?.ToString("yyyy-MM-dd") ?? "never";
    Console.WriteLine($"{student.Id}  {student.Name}  last login: {lastLogin}");
}

foreach (var response in studentsQuery)
{
    var lastLogin = response.LastLogIn?.ToString("yyyy-MM-dd") ?? "never";
    Console.WriteLine($"{response.Id}  {response.Name}  last login: {lastLogin}");
}




//-------------------------------

// Q02 - method syntax

var Module = db.CourseList
    .Where(coures => coures.Code == "CS101")
    .SelectMany(coures => coures.Modules)
    .SelectMany(module => module.Lessons)
    .Select(lesson => new CourseRespnse(
        lesson.Title,
        lesson.EstimatedMinutes
        )).OrderBy(lesson => lesson.Code);

//Q02 - query syntax

var Module =
    from course in db.CourseList
    where course.Code == "CS101"
    from module in course.Modules
    from lesson in module.Lessons
    orderby lesson.Title
    select new CourseRespnse(
        lesson.Title,
        lesson.EstimatedMinutes
    );



foreach (var item in Module) { Console.WriteLine(item); }

//Q03 - method syntax

var Sections = db.SectionList
    .Where(section => section.Term.TermCode == "2026-SPRING"
    && !section.Enrollments.Any())
    .Select(section => new SectionResponse(
    section.SectionCode,
    section.Course.Title,
    section.Capacity


    ));

foreach (var section in Sections)
{ Console.WriteLine(section); }
;

//Q04 - method syntax

var Instructors = db.DepartmentList
    .Where(department => department.Code == "SE")
    .SelectMany(instructor => instructor.Instructors)
    .Select(top => new InstructorResponse(
          top.AcademicTitle,
          top.HireDate)).OrderBy(top => top.HireDate);


foreach (var item in Instructors.Take(5))

{ Console.WriteLine(item); }


//Q05 - method syntax

var Student = db.StudentList
    .Where(student => student.StudentNumber == "S202500108")
    .SelectMany(studentProfile => studentProfile.Enrollments)
    .Where(enrollment => enrollment.Section.Term.TermCode == "2026-SPRING" &&
        enrollment.EnrollmentStatus.IsActive)
    .SelectMany(enrollment => enrollment.Section.MeetingSlots, (enrollment, meetingSlot) => new
    StudentAppResponse(
        meetingSlot.DayCode,
        meetingSlot.StartTime,
        meetingSlot.EndTime,
        meetingSlot.Section.Location
        )).OrderBy(meetingSlot => meetingSlot.Day)
        .ThenBy(meetSlot => meetSlot.StartTime);

foreach (var item in Student)


{
    Console.WriteLine(item);
}

//Q06 - method syntax



var instructorSections = db.EnrollmentList
    .Where(enrollments => enrollments.Section.Instructors.Any(sectionInstructor =>
            sectionInstructor.Instructor.EmployeeNumber == "EMP-2015-1000")
        && enrollments.Section.Term.TermCode == "2026-SPRING")
    .Select(enrollments => new EnrollmentsResponse(
        enrollments.Section.SectionCode,
        enrollments.Section.Enrollments.Count(enrollment => enrollment.EnrollmentStatus.Name == "Enrolled"),
        enrollments.Section.Capacity,
        enrollments.Section.Enrollments.Count(enrollment => enrollment.EnrollmentStatus.Name == "Waitlisted")))
       .OrderByDescending(response => response.Capacity == 0 ? 0 : response.Enrolled * 100.0 / response.Capacity);



foreach (var item in instructorSections)


{
    var percentage = item.Capacity == 0 ? 0 : item.Enrolled * 100.0 / item.Capacity;
    Console.WriteLine($"{item.Sections}  {item.Enrolled}/{item.Capacity} ({percentage:F0}%)  waitlist {item.Waitlist}");
}



//Q07 - method syntax

var payments = db.PaymentList
    .Select(payment => new PaymentResponse(

        payment.PaymentMethod.Name,
        payment.PaymentMethod.Payments.Sum(payment => payment.Amount),
        payment.PaymentMethod.Payments.Max(payment => (decimal?)payment.Amount ?? 0)

        ))
    .OrderByDescending(response => response.Total)
    .Distinct();

foreach (var response in payments)
{
    Console.WriteLine($"{response.PaymentMethod}  {response.Total:N0} JOD  largest {response.Largest:N0}");
}


//Q08 - method syntax

var instructors = db.InstructorList
   .Where(instructor => !db.SectionList.Any(section => section.Term.TermCode == "2026-SPRING" 
    && section.Instructors.Any(sectionInstructor =>sectionInstructor.Instructor.EmployeeNumber == instructor.EmployeeNumber)))
   .Select(instructor => new InstructorResp(
       instructor.Department.Code,
       $"{instructor.User.FirstName} {instructor.User.LastName}",
       instructor.AcademicTitle

       ));


foreach (var item in instructors) { Console.WriteLine(item); }


//Q09 - method syntax

var searchResults = db.CourseList
    .Where(course => course.Title.Contains("data", StringComparison.OrdinalIgnoreCase))
    .Select(course => (object)course)
    .Concat(db.ProgramList
        .Where(program => program.Name.Contains("data", StringComparison.OrdinalIgnoreCase)))
    .Concat(db.DepartmentList
        .Where(department => department.Name.Contains("data", StringComparison.OrdinalIgnoreCase)));

Console.WriteLine($"{searchResults.Count()} results; Courses tab:");

foreach (var course in searchResults.OfType<Course>())
{
    Console.WriteLine($"{course.Code} {course.Title}");
}


// Q10 - method syntax

var register = db.SectionList
    .Where(section => section.Term.TermCode == "2026-SPRING" && section.Enrollments
    .Count(enrollment => enrollment.EnrollmentStatus.Name == "Enrolled") < section.Capacity)
    .Select(section => new
    {
        section.SectionCode,
        Next = section.Enrollments
        .Where(enrollment => enrollment.EnrollmentStatus.Name == "Waitlisted")
        .OrderBy(enrollment => enrollment.WaitlistPosition)
        .FirstOrDefault()
    }).Where(result => result.Next != null);

foreach (var result in register)
{
    var student = result.Next!.Student;
    Console.WriteLine($"{result.SectionCode}: promote {student.StudentNumber} (waitlist {result.Next.WaitlistPosition})");
}

//Q11 - method syntax

int pageSize = 10;
int pageNumber = 2;
var classPage = db.SectionList
    .Where(section => section.SectionCode == "CS101-T6-S1")
    .SelectMany(section => section.Enrollments)
    .Where(enrolled => enrolled.EnrollmentStatus.Name == "Enrolled")
    .Select(student => new
    {
        LastName = student.Student.User.LastName,
        FirstName = student.Student.User.FirstName

    }).OrderBy(student => student.LastName)
    .ThenBy(student => student.FirstName)
    .Skip((pageNumber - 1) * pageSize)
    .Take(pageSize);

foreach (var student in classPage)
{

    Console.WriteLine(student);
}

//Q12 - method syntax

var StudentAccount = db.InvoiceList
    .Where(invoice => invoice.InvoiceNumber == "INV-2026-SPRING-S202100014")
.SelectMany(invoice => invoice.Items,
        (invoice, item) => new
{
   item.Description,
   item.LineAmount,
   Paid = invoice.PaidAmount,
   Left = invoice.TotalAmount - invoice.PaidAmount
});
foreach (var student in StudentAccount)
{


    Console.WriteLine(student);
}


//Q13 - method syntax

var financeAmount = db.InvoiceList
    .Where(invoice => (invoice.TotalAmount - invoice.PaidAmount) != 0)
    .Select(invoice => new
                       {
                           invoice.Student.User.Email,
                           Name = $"{invoice.Student.User.FirstName}.{invoice.Student.User.LastName}."
                       }).Where(user => user.Email is not null)
                       .OrderBy(email => email.Email)
                       .Distinct()
                       .Chunk(100);


foreach (var batch in financeAmount)
    Console.WriteLine($"batch of {batch.Length}: {batch.First()} .. {batch.Last()}");

//Q14 - method syntax

var advisedStudent = db.StudentList
    .FirstOrDefault(student => student.StudentNumber == "S202400059");

if (advisedStudent != null)
{
    var passed = advisedStudent.Enrollments
        .Where(enrollment => enrollment.EnrollmentStatus.Name == "Completed");

    var nextCourses = advisedStudent.Memberships
     .Select(membership => membership.Program)
     .SelectMany(program => program.ProgramCourses)
     .Select(programCourse => programCourse.Course)
     .Where(course =>
         !passed.Any(enrollment => enrollment.Section.Course.Code == course.Code)
         && course.Prerequisites.All(prerequisite =>
             passed.Any(enrollment =>
                 enrollment.Section.Course.Code == prerequisite.PrerequisiteCourse.Code
                 && enrollment.FinalScore >= prerequisite.MinimumGradePercent)))
     .OrderBy(course => course.Code);
    var passedCount = passed
        .Select(enrollment => enrollment.Section.Course.Code)
        .Distinct()
        .Count();

    Console.WriteLine($"{advisedStudent.Memberships.First().Program.Code}, passed {passedCount} courses");
    Console.WriteLine(string.Join(", ", nextCourses.Select(course => course.Code)));
}


//Q15 - method syntax

var acdemicAdvisor = db.StudentList
    .Where(student => student.CurrentGpa < 2.0m )
    .SelectMany(student => student.Enrollments,
        (student, enrollment) => new { student, enrollment })
    .Where(row => row.enrollment.Section.Term.TermCode == "2026-SPRING"
        && row.enrollment.EnrollmentStatus.Name == "Enrolled"
        && row.enrollment.AttendanceRecords.Any(record => record.AttendanceStatus.Name == "Absent"));

foreach (var row in acdemicAdvisor)
{
    Console.WriteLine($"{row.student.StudentNumber} {row.student.CurrentGpa}  {row.enrollment.Section.Course.Code} ");
}

//Q16 - method syntax

var perfectAttendance = db.EnrollmentList
    .Where(enrollment => enrollment.Section?.Term?.TermCode == "2025-SPRING"
        && enrollment.AttendanceRecords != null
        && enrollment.AttendanceRecords.Count > 0 // better than Any() and Count() for performance
        && enrollment.AttendanceRecords.All(record => record.AttendanceStatus?.Name == "Present"));

foreach (var enrollment in perfectAttendance)
{
    Console.WriteLine($"{enrollment.Student?.StudentNumber}  {enrollment.Section?.Course?.Code}  ({enrollment.AttendanceRecords!.Count()} sessions)");
}

//Q17 - method syntax

var studentAtRisk = db.StudentList
    .Where(student => student.CurrentGpa < 2.0m
    && student.Enrollments.Any(enrollment => enrollment.EnrollmentStatus.Name == "Enrolled"
    && student.Invoices.Any(invoice => invoice.TotalAmount - invoice.PaidAmount != 0)))
    .OrderBy(gpa => gpa.CurrentGpa)
    .ThenByDescending(student => student.Invoices.Sum(invoice => invoice.TotalAmount - invoice.PaidAmount) > 0);

foreach (var student in studentAtRisk)
{
    var debt = student.Invoices.Sum(invoice => invoice.TotalAmount - invoice.PaidAmount);
    Console.WriteLine($"{student.StudentNumber}  GPA {student.CurrentGpa:F2}  owes {debt}");
}


//Q18 - method syntax

var hardestCourses = db.CourseList
    .Select(course => new
                      {
                          course.Code,
                          course.Title,
                          Scores = course.Sections
            .Where(section => section.Term.TermCode == "2025-SPRING")
            .SelectMany(section => section.Enrollments)
            .Where(enrollment => enrollment.FinalScore != null)
            .Select(enrollment => (decimal)enrollment.FinalScore!)
                      })
    .Where(course => course.Scores.Any())
    .Select(course => new
    {
        course.Code,
        course.Title,
        Average = course.Scores.Average(),
        Lowest = course.Scores.Min(),
        Highest = course.Scores.Max()
    })
    .OrderBy(course => course.Average)
    .Take(5);

foreach (var course in hardestCourses)
{
    Console.WriteLine($"{course.Code}  avg {course.Average:F1}  min {course.Lowest}  max {course.Highest}");
}

//Q19 - method syntax


var transcript = db.StudentList
    .Where(student => student.StudentNumber == "S202300178")
    .SelectMany(student => student.Enrollments)
    .Where(enrollment => enrollment.FinalGrade != null
        && enrollment.Section?.Term != null
        && enrollment.Section.Course != null)
    .OrderBy(enrollment => enrollment.Section.Term.StartDate)
    .ThenBy(enrollment => enrollment.Section.Course.Code);

foreach (var enrollment in transcript)
{
    Console.WriteLine($"{enrollment.Section.Term.TermCode,-12}{enrollment.Section.Course.Code}  {enrollment.FinalGrade,-4}{enrollment.Section.Course.CreditHours}h");
}

var earnedCredits = transcript
    .Where(enrollment => enrollment.FinalGrade?.ToString() != "F")
    .Sum(enrollment => enrollment.Section.Course.CreditHours);

var lastTerm = transcript.LastOrDefault()?.Section.Term.TermCode ?? "none";

Console.WriteLine($"Credits earned: {earnedCredits}");
Console.WriteLine($"Last term studied: {lastTerm}");

// Q20 - method syntax
var coursesNeedingSection = db.CourseList
    .Select(course => new
    {
        course.Code,
        Sections = course.Sections
            .Where(section => section.Term.TermCode == "2026-SPRING")
    })
    .Where(course => course.Sections.Any()
        && course.Sections.All(section =>
            section.Enrollments.Count(enrollment => enrollment.EnrollmentStatus.Name == "Enrolled") * 100
                >= section.Capacity * 80)
        && course.Sections.Any(section =>
            section.Enrollments.Any(enrollment => enrollment.EnrollmentStatus.Name == "Waitlisted")));

foreach (var course in coursesNeedingSection)
{
    Console.WriteLine($"{course.Code}: {course.Sections.Count()} sections");
}


record InstructorResp(string NameCode, string UserName, string? AcademicName);

record PaymentResponse(string PaymentMethod, decimal Total, decimal Largest);

record EnrollmentsResponse(string Sections, double Enrolled, double Capacity, int Waitlist);

record StudentAppResponse(char Day, TimeOnly StartTime, TimeOnly EndTime, string? Room);

record StudentRespnse(long Id, string Name, DateTime? LastLogIn);

record CourseRespnse(string Code, short? TotalTime);

record SectionResponse(string Code, string Name, short Capacity);

record InstructorResponse(string? Title, DateOnly HireDate);


