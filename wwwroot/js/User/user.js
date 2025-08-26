    $("#GetAllUser").click(function () {
        var id = $("#EmployeeId").val();

    $.ajax({
        url: "/User/Dashboard/" + EmployeeId,
    type: "GET",
    success: function (Employees) {
        $("#userDetails").html(
            "<p><b>Emp_ID:</b> " + Employees.EmployeeId + "</p>" +
            "<p><b>Emp_Name:</b> " + Employees.EmployeeName + "</p>"
        );
            },
    error: function () {
        alert("User not found!");
            }
        });
    });