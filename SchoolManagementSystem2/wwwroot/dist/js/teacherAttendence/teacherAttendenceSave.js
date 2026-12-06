$(document).ready(function () {
    $("#TeacherAttendenceSaveButton").click(function () {
        var teacherRecordArray = [];

        $('#teacherAttendence > tbody > tr').not('.no-results-row').each(function () {
            var $cells = $(this).find('td');
            if ($cells.length < 3) return;

            var teacherId = $cells.eq(0).text().trim();
            var status = $cells.eq(2).find('input').prop('checked');
            if (teacherId) {
                teacherRecordArray.push({ TeacherId: teacherId, Status: status });
            }
        });

        if (teacherRecordArray.length === 0) {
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
});
