
var idevento = $("#eventoId").val();
function MarcarCompletado() {
    alertify.confirm('Gestión de afiliados', 'Desea procesar el gestión como completado?', function () {
        location.href = urlaction + "/GestionAfiliados/Afiliados/Completado/" + idevento;
    }, null);


}
function Borrar(participante) {
    alertify.confirm('Gestión de afiliados', 'Desea eliminar el afiliado?', function () {
        location.href = urlaction + "/GestionAfiliados/Afiliados/delete/" + idevento + "?idp=" + participante;
    }, null);


}

function Gestionar(id,afiliado,estatus,telefono,diagnostico,cdperson,comentario) {
    $("#id_detalle").text(id);
    $("#lblafiliado2").text(afiliado);
    $("#telefono").val(telefono);
    $("#estatus").val(estatus);
    $("#diagnostico").val(diagnostico);
    $("#cdperson").val(cdperson);
    $("#comentario").val(comentario)
    debugger
    $("#gestionarModalCenter").modal('show', {
        backdrop: 'static',
        keyboard: false
    });


}
function Historico(participante) {
     $.getJSON(urlaction + "/GestionAfiliados/Afiliados/historico", {
        id: idevento, cdperson: participante
    }
        , function (data) {
            debugger
            if (data[0].id == "0") {
                alertify.alert('MAPFRE SALUD ARS', "No existe datos para esta consulta.");
                return false;
            }
            else {
                var markup = "";
                $(".bodyTabla").html("");
                $(data).each(function (index, value) {

                    markup += "<tr><td>" + data[index].estatus + "</td><td style='text-align:center;'>" + data[index].comentario + "</td><td>" + data[index].usuario + "</td><td>" + data[index].fecha + "</td></tr>";


                });
                $("#tb_historico").append(markup);
                $("#lblafiliado").text(data[0].afiliado);
                $("#historicoModalCenter").modal('show', {
                    backdrop: 'static',
                    keyboard: false
                });
            }
        });


}

function GuadarGestion() {
    $.getJSON(urlaction + "/GestionAfiliados/Afiliados/GuardarGestion", {
        id: $("#id_detalle").text(), comentario: $("#comentario").val(), estatus: $("#estatus").val(), cdperson: $("#cdperson").val(), idevento: idevento
    }
        , function (data) {
          
            if (data== "0") {
                alertify.alert('MAPFRE SALUD ARS', "Error guardando la gestión.");
                return false;
            }
            else {
             
                window.location.href = urlaction + "/GestionAfiliados/Afiliados/create/" + idevento 
            }
        });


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
                    if (completado) {
                        window.location.href = urlaction + "/GestionAfiliados/Afiliados/Edit/" + idevento + "?idp=0"
                    }
                }
            },
            {
                extend: "copy",
                text: "<i class='fa fa-copy'></i> Copy",
                className: "btn-sm",
                title: 'Pacientes a captar',
                exportOptions: {
                    columns: [0, 1, 2, 3, 4, 5]
                }
            },
            {
                extend: "csv",
                text: "<i class='fa fa-file-excel-o'></i> CSV",
                className: "btn-sm",
                title: 'Pacientes a captar',
                exportOptions: {
                    columns: [0, 1, 2, 3, 4, 5]
                }
            },
            {
                extend: "excel",
                className: "btn-sm",
                title: 'Pacientes a captar',
                exportOptions: {
                    columns: [0, 1, 2, 3, 4, 5]
                }
            },
            {
                extend: "pdfHtml5",
                className: "btn-sm",
                title: 'Pacientes a captar',
                exportOptions: {
                    columns: [0, 1, 2, 3, 4, 5]
                }
            },

            {
                text: "<i class='fa fa-chevron-left'></i> Volver",
                className: "btn-sm",
                action: function (e, dt, node, config) {
                    window.location.href = urlaction + "/GestionAfiliados/Getstion/Index"
                }
            }
        ],
        select: true,
        columns: [
            { data: 'identificacion' },
            { data: 'afiliado' },
            { data: 'diagnostico' },
            { data: 'telefono' },
            
             {data: 'estatus'},
            { data: 'comentario' },
            {

                render: function (data, type, full) {
   var session = $("#session").val();
                    if (completado) {

                        var obj = {}
                        obj.afiliado = "'"+full.afiliado+"'";
                        obj.id = full.id;
                        obj.estatus = "'" + full.estatus + "'";
                        obj.diagnostico = "'" + full.diagnostico + "'";
                        obj.telefono = "'" + full.telefono + "'";
                        obj.comentario = "'" + full.comentario + "'";

                        if (session == "AdministradorPalic") {
                            return '<a class="btn btn-default btn-sm" href=' + urlaction + "/GestionAfiliados/Afiliados/edit/" + idevento + '?idp=' + full.id + '>' + 'Editar' + '</a> ' + '<a class="btn btn-default btn-sm" style="margin-right:3px"  href="javascript: void (0)"  onclick=" return Gestionar(' + obj.id + ',' + obj.afiliado + ',' + obj.estatus + ',' + obj.telefono + ',' + obj.diagnostico + ',' + full.cdperson+','+obj.comentario+')" >' + 'Gestionar' + '</a>' + '<a class="btn btn-primary btn-sm" style="margin-right:3px"  href="javascript: void (0)"  onclick=" return Borrar(' + full.id + ')" >' + 'Borrar' + '</a>' + '<a class="btn btn-default btn-sm" href="javascript: void (0)"  onclick=" return Historico(' + full.cdperson + ')" >' + "<span class='glyphicon glyphicon-list-alt' aria-hidden='true'></span>" + '</a>';


                        }

                        return '<a class="btn btn-default btn-sm" href=' + urlaction + "/GestionAfiliados/Afiliados/edit/" + idevento + '?idp=' + full.id + '>' + 'Editar' + '</a> ' + '<a class="btn btn-default btn-sm" style="margin-right:3px"  href="javascript: void (0)"  onclick=" return Gestionar(' + obj.id + ',' + obj.afiliado + ',' + obj.estatus + ',' + obj.telefono + ',' + obj.diagnostico + ',' + full.cdperson + ','+obj.comentario+')" >' + '</a>' + '<a class="btn btn-primary btn-sm" onclick=" return Borrar(' + full.id + ')" >' + 'Borrar' + '</a>';

                    }
                    else {
                        if (session == "AdministradorPalic") {
                            return '<a class="btn btn-default btn-sm" href="javascript: void (0)"  onclick=" return Historico(' + full.cdperson + ')" >' + "<span class='glyphicon glyphicon-list-alt' aria-hidden='true'></span>" + '</a>';


                        }
                        return "";
                    }

                }
            },
        ],
        "ajax": {
            "url": urlaction + "/GestionAfiliados/Afiliados/LoadDataParticipantes/" + idevento,
            "type": "GET",
            "dataSrc": ''
        }
    });
});