$(document).ready(function () {
   
    $("#saveRoleButton").click(function () {

        var RoleId = $('#RoleTypes').val();

        if (!RoleId || RoleId === "" || RoleId === "-Select Role--") {
            $("#MessagePartial").html('<div class="alert alert-danger" role="alert">Please select a Role.</div>');
            return;
        }

        var studentRecordArray = new Array();

        studentRecordArray.push({ ScreenId: $("#Teacher_ScreenId").val(), IsAdd: $("#Teacher_IsAdd").is(":checked"), IsEdit: $("#Teacher_IsEdit").is(":checked"), IsDelete: $("#Teacher_IsDelete").is(":checked") });

        studentRecordArray.push({ ScreenId: $("#TeacherAttendence_ScreenId").val(), IsAdd: $("#TeacherAttendence_IsAdd").is(":checked"), IsEdit: $("#TeacherAttendence_IsEdit").is(":checked"), IsDelete: $("#TeacherAttendence_IsDelete").is(":checked") });

        studentRecordArray.push({ ScreenId: $("#Student_ScreenId").val(), IsAdd: $("#Student_IsAdd").is(":checked"), IsEdit: $("#Student_IsEdit").is(":checked"), IsDelete: $("#Student_IsDelete").is(":checked") });

        studentRecordArray.push({ ScreenId: $("#StudentClass_ScreenId").val(), IsAdd: $("#StudentClass_IsAdd").is(":checked"), IsEdit: $("#StudentClass_IsEdit").is(":checked"), IsDelete: $("#StudentClass_IsDelete").is(":checked") });

        studentRecordArray.push({ ScreenId: $("#Class_ScreenId").val(), IsAdd: $("#Class_IsAdd").is(":checked"), IsEdit: $("#Class_IsEdit").is(":checked"), IsDelete: $("#Class_IsDelete").is(":checked") });

        studentRecordArray.push({ ScreenId: $("#Subject_ScreenId").val(), IsAdd: $("#Subject_IsAdd").is(":checked"), IsEdit: $("#Subject_IsEdit").is(":checked"), IsDelete: $("#Subject_IsDelete").is(":checked") });

        studentRecordArray.push({ ScreenId: $("#TimeTable_ScreenId").val(), IsAdd: $("#TimeTable_IsAdd").is(":checked"), IsEdit: $("#TimeTable_IsEdit").is(":checked"), IsDelete: $("#TimeTable_IsDelete").is(":checked") });

        studentRecordArray.push({ ScreenId: $("#Attendence_ScreenId").val(), IsAdd: $("#Attendence_IsAdd").is(":checked"), IsEdit: $("#Attendence_IsEdit").is(":checked"), IsDelete: $("#Attendence_IsDelete").is(":checked") });

        studentRecordArray.push({ ScreenId: $("#Exam_ScreenId").val(), IsAdd: $("#Exam_IsAdd").is(":checked"), IsEdit: $("#Exam_IsEdit").is(":checked"), IsDelete: $("#Exam_IsDelete").is(":checked") });

        studentRecordArray.push({ ScreenId: $("#Result_ScreenId").val(), IsAdd: $("#Result_IsAdd").is(":checked"), IsEdit: $("#Result_IsEdit").is(":checked"), IsDelete: $("#Result_IsDelete").is(":checked") });

        studentRecordArray.push({ ScreenId: $("#Issue_ScreenId").val(), IsAdd: $("#Issue_IsAdd").is(":checked"), IsEdit: $("#Issue_IsEdit").is(":checked"), IsDelete: $("#Issue_IsDelete").is(":checked") });

        studentRecordArray.push({ ScreenId: $("#BroadCast_ScreenId").val(), IsAdd: $("#BroadCast_IsAdd").is(":checked"), IsEdit: $("#BroadCast_IsEdit").is(":checked"), IsDelete: $("#BroadCast_IsDelete").is(":checked") });


        $.ajax({
            url: '/RoleManagement/Create',
            data: {
                roleType: RoleId,
                details: JSON.stringify(studentRecordArray)
            },
            type: "POST",
            success: function (data) {

                $("#MessagePartial").html(data);
            },
            error: function (error) {
                console.log(`Error ${error}`);
            }
        });

    })

    $("#RoleTypes").change(function () {
        $.ajax({
            url: '/RoleManagement/GetRoleDetails',
            data: { roleType: this.value },
            type: "POST",
            success: function (data) {
                $("#divRoleDetails").html(data);
            },
            error: function (error) {
                console.log(`Error ${error}`);
            }
        });

    });

});









