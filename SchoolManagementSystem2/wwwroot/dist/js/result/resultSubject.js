$(document).ready(function () {
    
    $("#ClassRoomId").change(function () {
        $.ajax({
            url: '/Result/GetSubjectName',
            data: { classRoomId: this.value },
            type: "POST",
            success: function (data) {
                $("#divSubjectList").html(data);
            },
            error: function (error) {
                console.log(`Error ${error}`);
            }
        });

    });
});


