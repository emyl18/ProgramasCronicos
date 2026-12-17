
$(document).ready(function () {
    
})

//  NOTIFICATION

function notifyByType(message, type) {
    console.log("notifyByType:" + message)
    $.notify({
        message: message
    }, {
            delay: 4000,
            type: type
        });
}

function notifySuccess(message) {
    console.log("notifySuccess:" + message)
    $.notify({
        message: message
    }, {
            delay: 2000,
            type: 'success'
        });
}

function notifyInfo(message) {
    console.log("notifyInfo:" + message)
    $.notify({
        message: message
    }, {
            delay: 1000,
            type: 'info'
        });
}


function notifyError(message) {
    console.log("notifyError:" + message)
    $.notify({
        message: message
    }, {
            delay: 1000,
            type: 'danger',
            autoHide: true
        });
}
