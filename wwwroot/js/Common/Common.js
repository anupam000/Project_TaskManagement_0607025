function AjaxPost(url, data) {
    var response = null;
    $.ajax({
        type: "POST",
        url: url,
        data: data,
        dataType: "json",
        async: false,
        success: function (data) {
            response = data;
        },
        error: function (xhr, status, error) {
            response = "Error: " + error + " Status: " + status; 
        }
    });
    return response;
}

function GetAjaxHtml(Url, Id) {   
    $.ajax({
        type: "Get",
        url: Url,       
        dataType: "html",
        async: false,
        success: function (data) {
            $("#" + Id).html(data);
        },
        error: function (xhr, status, error) {
            response = "Error: " + error + " Status: " + status;
        }
    });
}