$(document).on('click', '#btnSubmit', function () {
    debugger;
    var model = {
        Id: $("#hdnTaskId").val(),
        ProjectId: $("#projectName").val(),
        TaskTitle: $("#taskTitle").val(),
        TaskDescription: $("#taskDes").val(),
        DueDate: $("#dueDate").val(),
        Status: $("#ddlStatus").val(),
        Priority: $("#ddlPriority").val(),
        AssignedTo: $("#assignedTo").val(),
        FileUpload: $("#fUpload").val(),
        AssignedBy: $("#assignedBy").val()
    };

    $.ajax({
        url: '/Admin/TaskReg',
        type: 'POST',
        data: model,
        success: function (data) {
            debugger
            if (data>0) {
                /*location.href = '/Next/Step';*/
                console.log("Add Task Successfully!");
                location.href = '/Admin/Dashboard';
            }
        },
        error: function () {
            alert('Something went wrong.');
        }
    });
});

