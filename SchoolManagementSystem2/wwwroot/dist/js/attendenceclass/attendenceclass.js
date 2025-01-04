$(document).ready(function () {
   
    $("#ClassRoomId").change(function () {
        $.ajax({
            url: '/Attendence/GetStudentDetail',
            data: { classRoomId: this.value },
            type: "POST",
            success: function (data) {
                $("#divAttendance").html(data);
            },
            error: function (error) {
                console.log(`Error ${error}`);
            }
        });

    });

    $("#saveButton").click(function () {

        var classroomId = $('select option:selected').val();

        var totalStudent = $('#studentAttendence>tbody>tr').length;
        var studentRecordArray = new Array();
        var studentObject = new Object();

        for (var i = 0; i < totalStudent; i++) {
            var studentId = $("#studentAttendence").find("tbody").find("tr:eq(" + i + ")").find("td:eq(" + 0 + ")").html();
            var status = $("#studentAttendence").find("tbody").find("tr:eq(" + i + ")").find("td:eq(" + 2 + ")").find("input").prop("checked");
            studentRecordArray.push({ StudentId: studentId, Status: status });

        }
        if (studentRecordArray.length == 0) {
            $("#MessagePartial").html(data);
        }
        else {
            $.ajax({
                url: '/Attendence/Insert',
                data: {
                    classRoomId: classroomId,
                    students: JSON.stringify(studentRecordArray)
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



});


