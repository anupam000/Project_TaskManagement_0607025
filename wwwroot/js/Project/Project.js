$(function() {
    debugger;  
    GetAjaxHtml('/Project/_ShowProject', 'showProjectPartial');
});

$(document).on('click', '#btnAddProject', function () {
    debugger;
    var model = {
        ProjectName: $("#ProjectName").val(),
        ProjectDescription: $("#ProjectDescription").val(),
        ProjectStartDate: $("#ProjectStartDate").val(),
        ProjectEndDate: $("#ProjectEndDate").val()
    };
    $.ajax({
        url: '/Project/Project', // Controller/action
        type: 'Post',
        data: model,
        success: function (data) {
            if (data) {
                GetAjaxHtml('/Project/_ShowProject', 'showProjectPartial');
               $("#ProjectName").val('')
               $("#ProjectDescription").val('')
               $("#ProjectStartDate").val('')
               $("#ProjectEndDate").val('')
            }
            else {
                alert('Project could not be added');
            }
        },
        error: function () {
            alert('Something went wrong');
        }
    });
});