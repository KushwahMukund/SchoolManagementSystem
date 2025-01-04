$(document).ready(function () {



   

    $("#saveButton1").click(function () {

        var classroomId = $('#ClassRoomId option:selected').val();
        var studentId = $('#StudentId option:selected').val();
        var examId = $('#ExamId option:selected').val();

        var totalSubject = $('#studentSubject>tbody>tr').length;
        var subjectRecordArray = new Array();
       
        for (var i = 0; i < totalSubject; i++) {
            var subjectId = $("#studentSubject").find("tbody").find("tr:eq(" + i + ")").find("td:eq(" + 0 + ")").html();
            var marks = $("#studentSubject").find("tbody").find("tr:eq(" + i + ")").find("td:eq(" + 2 + ")").find("input").val();
            subjectRecordArray.push({ SubjectId: subjectId, Marks:marks });

        }
        if (subjectRecordArray.length == 0) {
            $("#MessagePartial").html(data);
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