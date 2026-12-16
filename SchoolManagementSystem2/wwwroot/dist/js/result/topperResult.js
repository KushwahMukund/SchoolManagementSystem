function GetTopperResult(studentId, examType) {
    $.ajax({
        url: '/Home/GetTopperResult',
        data: { topperResult: studentId, examType: examType },
        type: "GET",
        success: function (data) {
            $("#divTopperResult").html(data);
            $("#exampleModal").modal("show");
        },
        error: function (error) {
            console.log(`Error ${error}`);
        }
    });
}


