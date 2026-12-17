
var idevento = $("#eventoId").val();
function MarcarCompletado() {
    alertify.confirm('Actividades Educativas', 'Desea procesar el evento como completado?', function () {
        location.href = urlaction + "/ActividadesEducativas/Participantes/Completado/" + idevento;
    }, null);


}
function Borrar(participante) {
    alertify.confirm('Actividades Educativas', 'Desea eliminar el paticipante?', function () {
        location.href = urlaction + "/ActividadesEducativas/Participantes/delete/" + idevento + "?idp=" + participante;
    }, null);


}




$(function () {
    $("#Descripcion").focus();
    var errormsg = $("#errormsg").val();
    var msg = $("#msg").val();
    var msg2 = $("#msg2").val();
    var warning = $("#warningmsg").val()
    console.log(msg);

    if (msg != '') {
        var data = Json.Encode(smg);

        msg = JSON.stringify(data.Data);
     //   var errormsg = '@TempData["ErrorMensaje"]';
        var obj = jQuery.parseJSON(msg);

        var tabla = '<table style="width:100%"><tbody><tr><td><strong>Cantidad registros</strong></td><td style="text-align: right;">' + obj.totalregistro + '</td></tr><tr><td><strong>Duplicados</strong></td><td style="text-align: right;">' + obj.totalduplicado + '</td></tr><tr><td><strong>Total rechazados</strong></td><td style="text-align: right;">' + obj.totalRechazados + '</td></tr><tr style="font-size:medium;border-top: 1px solid #2a3f54;"><td><strong>Total Registrados</strong></td><td style="text-align: right;"><strong>' + obj.totalregistrados + '<strong></td></tr></tbody></table>';

        console.log(obj);
        new PNotify({
            title: 'Información!',
            text: tabla,
            type: 'info'
        });
    }

    if (msg2 != '') {
        new PNotify({
            title: 'Perfecto!',
            text: msg2,
            type: 'success'
        });
    }
    if (warning != '') {
        new PNotify({
            title: 'Alerta!',
            text: warning,
            type: 'warinig'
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

    var idevento = $("#eventoId").val();
    var completado = $("#completado").val();
    var warning = $("#warningmsg").val();
    if (warning != '') {
        new PNotify({
            title: 'Alerta!',
            text: warning,
            type: 'warinig'
        });
    }

    var tables1 = $('#datatable-fixed-header').DataTable({
        dom: "Bfrtip",
        pageLength: 50,
        columnDefs: [{
            "targets": 2,
            "data": null,
            "defaultContent": "<button>Click!</button>"
        }],
        header: true,
        buttons: [
            {
                text: "<i class='fa fa-plus'></i> Nuevo Registro ",
                className: "btn-sm",
                action: function (e, dt, node, config) {
                    if (completado ) {
                        window.location.href = urlaction + "/ActividadesEducativas/Participantes/Edit/"+idevento+"?idp=0"
                    }
                }
            },
            {
                extend: "copy",
                text: "<i class='fa fa-copy'></i> Copy",
                className: "btn-sm",
                title: 'Participates Actividad Educativa',
                exportOptions: {
                    columns: [0, 1, 2, 3, 4, 5]
                }
            },
            {
                extend: "csv",
                text: "<i class='fa fa-file-excel-o'></i> CSV",
                className: "btn-sm",
                title: 'Participates Actividad Educativa',
                exportOptions: {
                    columns: [0, 1, 2, 3, 4, 5]
                }
            },
            {
                extend: "excel",
                className: "btn-sm",
                title: 'Participates Actividad Educativa',
                exportOptions: {
                    columns: [0, 1, 2, 3, 4, 5]
                }
            },
            {
                extend: "pdfHtml5",
                className: "btn-sm",
                title: 'Participates Actividad Educativa',
                exportOptions: {
                    columns: [0, 1, 2, 3, 4, 5]
                }
            },
          
    {
        text: "<i class='fa fa-chevron-left'></i> Volver",
        className: "btn-sm",
        action: function (e, dt, node, config) {
            window.location.href = urlaction + "/ActividadesEducativas/Actividades/Index"
        }
    }
            ],
    select: true,
        columns: [
            { data: 'Identificacion' },
            { data: 'Afiliado' },
            { data: 'Diagnostico' },
            { data: 'Telefono' },
            { data: 'Correo' },
            //  {data: 'Estatus'},
            { data: 'NumeroAutorizacion' },
            {

                render: function (data, type, full) {

                    if (completado ) {
                        return '<a class="btn btn-default btn-sm" href=' + urlaction + "/ActividadesEducativas/Participantes/edit/" + idevento + '?idp=' + full.Id + '>' + 'Editar' + '</a> ' + '<a class="btn btn-primary btn-sm" onclick=" return Borrar(' + full.Id + ')" >' + 'Borrar' + '</a>';

                    }
                    else {
                        return "";
                    }

                }
            },
        ],
            "ajax": {
        "url": urlaction + "/ActividadesEducativas/Participantes/LoadDataParticipantes/" + idevento,
        "type": "GET",
            "dataSrc": ''
    }
});
    });