

$(function () {
    $("#descripcion").focus();
    var msg = $("#msg").val();
    var errormsg = $("#errormsg").val();

    if (msg != '') {
        new PNotify({
            title: 'Perfecto!',
            text: msg,
            type: 'success'
        });
    }

    if (errormsg != '') {
        new PNotify({
            title: 'Oh No!',
            text: errormsg,
            type: 'error'
        });
    }
});

$(document).ready(function () {
    
    $("#descripcion").change(function () {
        var val = $("#descripcion").val();
        if (val.length > 4) {
            $("#btsubmit").prop("disabled", false);
        }
        else {
            $("#btsubmit").prop("disabled", true);
        }
       

       
    });


});
