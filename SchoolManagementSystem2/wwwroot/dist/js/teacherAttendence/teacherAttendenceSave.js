$(document).ready(function () {
    $("#TeacherAttendenceSaveButton").click(function () {

        

        var totalTeacher = $('#teacherAttendence>tbody>tr').length;
        var teacherRecordArray = new Array();
        

        for (var i = 0; i < totalTeacher; i++) {
            var teacherId = $("#teacherAttendence").find("tbody").find("tr:eq(" + i + ")").find("td:eq(" + 0 + ")").html();
            var status = $("#teacherAttendence").find("tbody").find("tr:eq(" + i + ")").find("td:eq(" + 2 + ")").find("input").prop("checked");
            teacherRecordArray.push({ TeacherId: teacherId, Status: status });

        }
        if (teacherRecordArray.length == 0) {
            $("#MessagePartial").html('<div class="alert alert-danger" role="alert">No teacher records found to save attendance.</div>');
        }
        else {
            $.ajax({
                url: '/TeacherAttendence/Insert',
                data: {
                    
                    teachers: JSON.stringify(teacherRecordArray)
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