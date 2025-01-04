$(document).ready(function () {

    $("#PersonalChat li").click(function () {
        var teacherId = this.id;
        $.ajax({
            url: '/Home/GetTeacherForChat',
            data: { TeacherId: teacherId },
            type: "POST",
            success: function (data) {
                $("#GetCharPersonalChat").html(data);
            },
            error: function (error) {
                console.log(`Error ${error}`);
            }
        });
    })
})

