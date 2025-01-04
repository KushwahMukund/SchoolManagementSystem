$(document).ready(function () {
    $("#ShowMessage").onclick(function ({
        $.ajax({
            url: '/BroadCast/GetMessage',
            data: {},
            type: "GET",
            success: function (data) {
                $("#GetMessage").html(data);
            },
            error: function (error) {
                console.log(`Error ${error}`);
            }
        });
});