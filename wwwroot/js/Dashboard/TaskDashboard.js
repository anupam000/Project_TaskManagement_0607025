$(document).on('click', '#btn_Delete', function () {
    debugger;    
    if (confirm("Are you sure want to delete ?")) {
        var taskid = $(this).attr('taskId');
        if (taskid) {
            $.ajax({
                url: "/Admin/TaskDelete",
                type: "POST",
                data: { Id: taskid },
                success: function () {
                    location.reload();
                    console.log('Deleted record successfully!!');
                },
                error: function (xhr, status, error) {
                    console.error("Error deleting task:", error);
                    alert("Failed to delete the task.");
                }
            });
        }
        else {
            alert("Task ID not found.");
        }
    };
});
$(document).on('click', '#btn_Edit', function () {
    debugger;
    var taskid = $(this).attr('taskId');
  
    location.href = "/Admin/AddTask?taskId=" + taskid;
});