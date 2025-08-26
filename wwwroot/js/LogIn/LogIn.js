$(document).on('click', '#btnLogIn', function () {
    debugger;
    var email = $('#EmailId').val(), Password = $('#Password').val();
    var url = "/LogIn/Login";
    var data = { email: email, password: Password };
    var result = AjaxPost(url, data);
    if (result.statusId == "00")//json always convert first letter to small in the model property name 
    {
        if (result.roleName == "Admin") {
            location.href = "/Admin/Dashboard";
        }
        else if (result.roleName == "User") {
            location.href = "/User/Dashboard";
        }

    }
    else {
        alert(result.statusMessage);
    }
});