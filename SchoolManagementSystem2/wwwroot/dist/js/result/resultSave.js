$(document).ready(function () {



   

     $("#saveButton1").click(function () {

         var classroomId = $('#ClassRoomId').val();
         var studentId = $('#StudentId').val();
         var examId = $('#ExamId').val();

         if (!classroomId || classroomId === "0" || classroomId === "") {
             $("#MessagePartial").html('<div class="alert alert-danger" role="alert">Please select a Class Room.</div>');
             return;
         }
         if (!studentId || studentId === "0" || studentId === "") {
             $("#MessagePartial").html('<div class="alert alert-danger" role="alert">Please select a Student.</div>');
             return;
         }
         if (!examId || examId === "0" || examId === "") {
             $("#MessagePartial").html('<div class="alert alert-danger" role="alert">Please select an Exam.</div>');
             return;
         }

         var totalSubject = $('#studentSubject>tbody>tr').length;
         if (totalSubject === 0) {
             $("#MessagePartial").html('<div class="alert alert-danger" role="alert">No subjects found to enter marks.</div>');
             return;
         }

         var subjectRecordArray = new Array();
         var validationError = false;
        
         for (var i = 0; i < totalSubject; i++) {
             var subjectId = $("#studentSubject").find("tbody").find("tr:eq(" + i + ")").find("td:eq(" + 0 + ")").html();
             var subjectName = $("#studentSubject").find("tbody").find("tr:eq(" + i + ")").find("td:eq(" + 1 + ")").html();
             var marksInput = $("#studentSubject").find("tbody").find("tr:eq(" + i + ")").find("td:eq(" + 2 + ")").find("input");
             var marks = marksInput.val();

             if (marks === undefined || marks.trim() === "") {
                 $("#MessagePartial").html('<div class="alert alert-danger" role="alert">Please enter marks for ' + subjectName + '.</div>');
                 marksInput.focus();
                 validationError = true;
                 break;
             }

             var numericMarks = Number(marks);
             if (isNaN(numericMarks) || numericMarks < 0 || numericMarks > 100) {
                 $("#MessagePartial").html('<div class="alert alert-danger" role="alert">Marks for ' + subjectName + ' must be a valid number between 0 and 100.</div>');
                 marksInput.focus();
                 validationError = true;
                 break;
             }

             subjectRecordArray.push({ SubjectId: subjectId, Marks: marks });
         }

         if (validationError) {
             return;
         }
        else {
            $.ajax({
                url: '/Result/Insert',
                data: {
                    classRoomId: classroomId,
                    studentId: studentId,
                    examId: examId,
                    subjects: JSON.stringify(subjectRecordArray)
                },
                type: "POST",
                success: function (data) {
                    $("#MessagePartial").html(data);
                },
                error: function (error) {
                    console.log(`Error ${error}`);
                }
            });
        }
    });

})