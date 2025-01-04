$(document).ready(function () {
   
    $("#ClassRoomId").change(function () {
        $.ajax({
            url: '/Result/GetStudentName',
            data: { classRoomId: this.value },
            type: "POST",
            success: function (data) {
                $("#divStudentList").html(data);
            },
            error: function (error) {
                console.log(`Error ${error}`);
            }
        });

    });
});


