$(document).on('click', '#btnSave', function () {

    var model = {
        Name: $("#Name").val(),
        Age: parseInt($("#Age").val()),
        ContactNumber: parseInt($("#ContactNumber").val()),
        EmailId: $("#EmailId").val(),
        Salary: parseFloat($("#Salary").val())
    };

    $.ajax({
        url: '/Registration/Registration',//Controller/action
        type: 'Post',
        data: model,
        success: function (data) {
            if (data) {
                location.href = "LogIn/AddLogIn";
            }
        },
        error: function () {
            alert('Something Went wrong');
        }
    });
});




