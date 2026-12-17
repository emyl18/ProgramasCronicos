
    $(function () {
        $("#Descripcion").focus();
    var msg = $("#msg").val();
        var errormsg = $("#errormsg").val();

    console.log(errormsg);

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
        $("#TipoCoberturaId").change();
    })
