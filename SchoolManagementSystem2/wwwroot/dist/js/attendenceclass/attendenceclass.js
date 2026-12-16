$(document).ready(function () {
    function getAntiForgeryToken() {
        return $('#SaveAttendence input[name="__RequestVerificationToken"]').val()
            || $('input[name="__RequestVerificationToken"]').first().val()
            || '';
    }

    $("#ClassRoomId").change(function () {
        var classRoomId = this.value;
        if (!classRoomId || classRoomId === "0") {
            $("#divAttendance").html('');
            return;
        }

        var token = getAntiForgeryToken();
        $.ajax({
            url: '/Attendence/GetStudentDetail',
            type: "POST",
            headers: token ? { 'RequestVerificationToken': token } : {},
            data: {
                __RequestVerificationToken: token,
                classRoomId: classRoomId
            },
            success: function (data) {
                $("#divAttendance").html(data);
            },
            error: function () {
                $("#MessagePartial").html('<div class="alert alert-danger" role="alert">Unable to load students for the selected class room.</div>');
            }
        });
    });

    $("#saveButton").click(function () {
        var classroomId = $('#ClassRoomId').val();

        if (!classroomId || classroomId === "0" || classroomId === "") {
            $("#MessagePartial").html('<div class="alert alert-danger" role="alert">Please select a Class Room.</div>');
            return;
        }

        var studentRecordArray = [];
        $('#studentAttendence > tbody > tr').each(function () {
            var $cells = $(this).find('td');
            if ($cells.length < 3) return;

            var studentId = parseInt($cells.eq(0).text().trim(), 10);
            var status = $cells.eq(2).find('input').prop('checked');
            if (!isNaN(studentId) && studentId > 0) {
                studentRecordArray.push({ StudentId: studentId, Status: Boolean(status) });
            }
        });

        if (studentRecordArray.length === 0) {
            $("#MessagePartial").html('<div class="alert alert-danger" role="alert">No student records found to save attendance.</div>');
            return;
        }

        var token = getAntiForgeryToken();
        $.ajax({
            url: '/Attendence/Insert',
            type: "POST",
            headers: token ? { 'RequestVerificationToken': token } : {},
            data: {
                __RequestVerificationToken: token,
                classRoomId: classroomId,
                students: JSON.stringify(studentRecordArray)
            },
            success: function (data) {
                $("#MessagePartial").html(data);
            },
            error: function () {
                $("#MessagePartial").html('<div class="alert alert-danger" role="alert">Failed to save student attendance. Please refresh and try again.</div>');
            }
        });
    });
});
