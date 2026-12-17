

    function Delete(id) {
        alertify.confirm('Actividades Educativas', 'Seguro que desea eliminar este registro?', function () {
            location.href = urlaction + "/ActividadesEducativas/Charlas/Delete/" + id;
        }, null);
    }

    $(function () {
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
        //    $("#TipoCoberturaId").change();
    })

