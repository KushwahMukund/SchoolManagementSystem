function GetTopperResult(StudentId){
    
    $.ajax({
        url: '/Home/GetTopperResult',
        data: { topperResult: StudentId },
        type: "POST",
        success: function (data) {
            $("#divTopperResult").html(data);
            $("#exampleModal").modal("show");
        },
        error: function (error) {
            console.log(`Error ${error}`);
        }
    });

}


