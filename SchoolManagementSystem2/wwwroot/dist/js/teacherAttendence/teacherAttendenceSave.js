$(document).ready(function () {
    $("#TeacherAttendenceSaveButton").click(function () {
        var teacherRecordArray = [];

        $('#teacherAttendence > tbody > tr').not('.no-results-row').each(function () {
            var $cells = $(this).find('td');
            if ($cells.length < 3) return;

            var teacherId = parseInt($cells.eq(0).text().trim(), 10);
            var status = $cells.eq(2).find('input').prop('checked');
            if (!isNaN(teacherId) && teacherId > 0) {
                teacherRecordArray.push({ TeacherId: teacherId, Status: Boolean(status) });
            }
        });

        if (teacherRecordArray.length === 0) {
            $("#MessagePartial").html('<div class="alert alert-danger" role="alert">No teacher records found to save attendance.</div>');
            return;
        }

        var token = $('#SaveAttendence input[name="__RequestVerificationToken"]').val()
            || $('input[name="__RequestVerificationToken"]').first().val()
            || '';

        $.ajax({
            url: '/TeacherAttendence/Insert',
            type: "POST",
            headers: token ? { 'RequestVerificationToken': token } : {},
            data: {
                __RequestVerificationToken: token,
                teachers: JSON.stringify(teacherRecordArray)
            },
            success: function (data) {
                $("#MessagePartial").html(data);
            },
            error: function (xhr) {
                var message = (xhr && xhr.responseText && xhr.status !== 400)
                    ? 'Unable to save teacher attendance. Please try again.'
                    : 'Request could not be validated or saved. Please refresh the page and try again.';
                $("#MessagePartial").html('<div class="alert alert-danger" role="alert">' + message + '</div>');
            }
        });
    });
});
