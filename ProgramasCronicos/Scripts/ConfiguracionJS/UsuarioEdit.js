$(function () {

    var msg = $("#msg").val();
    var errormsg = $("#msgErr").val();

    if (msg != '') {
        new PNotify({
            title: '¡Perfecto!',
            text: msg,
            type: 'success'
        });
    }

    if (errormsg != '') {
        new PNotify({
            title: '¡Mensaje!',
            text: errormsg,
            type: 'error'
        });
    }
});