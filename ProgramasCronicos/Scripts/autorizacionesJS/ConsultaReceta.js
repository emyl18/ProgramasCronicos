$('#motivo-cancelacion-input').focus(function () {
    if ($(this).data("requerido")) {
        $(this).removeClass("has-error-custom").val("").data("requerido", null);;
    }
});

function printpage() {
    // debugger
    var ua = navigator.userAgent, tem,
        M = ua.match(/(opera|chrome|safari|firefox|msie|trident(?=\/))\/?\s*(\d+)/i) || [];
    if (/trident/i.test(M[1])) {
        tem = /\brv[ :]+(\d+)/g.exec(ua) || [];

        new PNotify({
            title: 'Aviso',
            text: '¡Favor utilizar el navegardor Chrome u otro navegardor distinto al "Explorer" para la impresión!',
            type: 'warning'
        });
        return;
    }

    var obj = $('#detallesModal').data("modal-data");
    // window.open("@Url.Action("printReceta", "Programas")?ID=" + ID, '_blank');
    if (obj != null) {
        $("<iframe>")                             // create a new iframe element
            .hide()                               // make it invisible
            .attr("src", urlaction +"/Programas/printReceta?ID=" + obj.Receta.ID)
            .appendTo("body");

    }


}

function hexToBase64(str) {
    return btoa(String.fromCharCode.apply(null, str.replace(/\r|\n/g, "").replace(/([\da-fA-F]{2}) ?/g, "0x$1 ").replace(/ +$/, "").split(" ")));
}

function MostrarAlerta() {
    if ($("#motivo-cancelacion-input").val() == "") {
        new PNotify({
            title: '¡Aviso!',
            text: 'Favor introducir el motivo de la cancelación.',
            type: 'warning'
        });
        $("#motivo-cancelacion-input").focus();
        return;
    }
    // $('#ModalAlerta').css("margin-right", $(window).height() / 2 - $('.modal-content').height() / 2);
    $("#ModalAlerta").modal("show");
}


function cancelarReclamacion() {
    var input = $('#motivo-cancelacion-input');




    var obj = $('#detallesModal').data("modal-data");
    // var reclamacion = $("#header-values").data("autorizacion");
    var reclamante = $("#header-values").data("reclamante");
    var comentario = $('#motivo-cancelacion-input').val();
    // console.warn(reclamacion);
    $.ajax({
        url: urlaction +'/Autorizaciones/CancelarReceta',
        method: "POST",
        data: {
            ID: obj.Receta.ID,
            comentario: comentario
        },
        success: function () {
            new PNotify({
                title: 'Aviso',
                text: '¡Proceso de cancelación realizado exitosamente!',
                type: 'success'
            });


            //$('#button-cancelar-screen').show();
            //$('#button-cancelar-screen #confirmar-cancelacion-btn, #imprimir-btn, #volver').prop("disabled", true);
            //$('#motivo-cancelacion-input').val(responseHeader.comentario).prop("disabled", true);
            cargar();
            $(".close").trigger("click");
        },
        error: function (err) {
            new PNotify({
                title: 'Aviso',
                text: 'Error al momento de cancelar la receta.',
                type: 'error'
            });
        }
    });
}

function cargar() {
    $("#btsubmit").prop("disabled", true);
    DisplayProgressMessage();
    $('#datatable-fixed-header').DataTable().ajax.url(urlaction +"/Autorizaciones/ListaRecetas?fechaDesde=" + $('#fechadesde').data('daterangepicker').startDate.format("MM/DD/YYYY") + "&fechaHasta=" + $('#fechahasta').data('daterangepicker').startDate.format("MM/DD/YYYY")).load(
        function () {
            //      console.log($('#datatable-fixed-header').DataTable().data().count());
            RemoveProgressMessage();
            if ($('#datatable-fixed-header').DataTable().data().count() == 0) {
                new PNotify({
                    title: '¡Alerta!',
                    text: 'No existen datos con los filtros seleccionados.',
                    type: 'error'
                });
            }


            $("#btsubmit").prop("disabled", false);
        }
    );


    return false;
}

function Imprimir() {

    var printUrl = urlaction +"/printfact?reclamacion=" + $("#header-values").data("autorizacion");
    $.ajax({
        url: printUrl,
        method: "POST",
        success: function (response) {
            new PNotify({
                title: 'Aviso',
                text: 'Proceso realizado exitosamente.',
                type: 'success'
            });
        },
        error: function (err) {
            new PNotify({
                title: 'Aviso',
                text: 'Hubo un error durante el procso de impresión.',
                type: 'error'
            });
        },
    });
}



$(document).ready(function () {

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

    $('#fechadesde').daterangepicker({
        singleDatePicker: true,
        singleClasses: "picker_1",
        locale: {
            format: 'DD/MM/YYYY'
        }
    }, function (start, end, label) {
        // console.log(start.toISOString(), end.toISOString(), label);
    });

    $('#fechahasta').daterangepicker({
        singleDatePicker: true,
        singleClasses: "picker_1",
        locale: {
            format: 'DD/MM/YYYY'
        }
    }, function (start, end, label) {
        //console.log(start.toISOString(), end.toISOString(), label);
    });


    var tables1 = $('#datatable-fixed-header').DataTable({
        dom: "<'toolbar'>Bfrtip",
        "pageLength": 10,
        fixedHeader: true,
        // order: [[1, "desc"]],
        buttons: [
            {
                text: "<i class='fa fa-copy'></i> Copy",
                extend: "copy",
                className: "btn-sm"
            },
            {
                text: "<i class='fa fa-file-excel-o'></i> Excel",
                extend: "csv",
                className: "btn-sm"
            },
            {
                text: "<i class='fa fa-file-excel-o'></i> Excel",
                extend: "excel",
                className: "btn-sm"
            },
            {
                text: "<i class='fa fa-file-pdf-o'></i> PDF",
                extend: "pdfHtml5",
                className: "btn-sm"
            },
            {
                text: "<i class='fa fa-print'></i> Print",
                extend: "print",
                title: "Consulta de Receta",
                className: "btn-sm"
            },

        ],
        "language": {
            "sProcessing": "Procesando...",
            "sLengthMenu": "Mostrar _MENU_ registros",
            "sZeroRecords": "No se encontraron resultados",
            "sEmptyTable": "Ningún dato disponible en esta tabla",
            "sInfo": "Mostrando registros del _START_ al _END_ de un total de _TOTAL_ registros",
            "sInfoEmpty": "Mostrando registros del 0 al 0 de un total de 0 registros",
            "sInfoFiltered": "(filtrado de un total de _MAX_ registros)",
            "sInfoPostFix": "",
            "sSearch": "Buscar:",
            "sUrl": "",
            "sInfoThousands": ",",
            "sLoadingRecords": "Cargando...",
            "oPaginate": {
                "sFirst": "Primero",
                "sLast": "Último",
                "sNext": "Siguiente",
                "sPrevious": "Anterior"
            },
            "oAria": {
                "sSortAscending": ": Activar para ordenar la columna de manera ascendente",
                "sSortDescending": ": Activar para ordenar la columna de manera descendente"
            }
        },
        select: true,
        initComplete: function () {

            var session = $("#session").val();// '@Session["ROL"]';
         
            if (session == "AdministradorPalic") {
                $("#divEditar").removeClass("ocultar");
                $(".del").removeClass("ocultar");
            }
            else {
                $("#divEditar").addClass("ocultar");
                $(".del").addClass("ocultar");
            }
            //RemoveProgressMessage();
        },
        fnRowCallback: function (nRow, aData, iDisplayIndex, iDisplayIndexFull) {
            // console.log(aData.Estatus);
            //console.log(nRow);
            if (aData.Estatus == "CANCELADO" || aData.Estatus == "VENCIDA" || aData.Estatus == "VENCIDO") {
                $('td', nRow).css('color', 'Red');
            }
            else if (aData.Estatus == "VIGENTE") {
                $('td', nRow).css('color', 'blue');
            }

        },
        columns: [

            { data: 'Plastico' },
            { data: 'Afiliado' },
            { data: 'ID' },
            { data: 'Fecha_inicio' },
            { data: 'Fecha_Fin' },
            //{ data: 'Programa' },
            //{
            //    data: 'monto_autorizado',
            //    "className": "text-right",
            //},
            //{ data: 'CAP' },
            { data: 'Estatus' },
            { data: 'Fecha' },
            { data: 'Usuario' },
            { data: 'Usuario_actualiza' },
            { data: 'Cedula', "visible": false },
            {
                data: null, render: function (value, type, obj, settings) {
                    var dt = "<div class='btn-group' id='divEditar' style=''>"
                    var session = $("#session").val();

                    if (session == "AdministradorPalic") {
                        dt += "<a class='del' href='javascript: void (0)' title='Editar' onclick='editar(" + obj.ID + "," + obj.Plastico + ")'><span class='glyphicon glyphicon-edit' aria-hidden='true'></span></button>";
                    }
                    dt += "</div>";
                    return dt;
                }
            }
            //{

            //        data: null,
            //    defaultContent: '<a class="del" href="javascript:void(0)"  title="Editar"><i class="fa fa-edit" style="font-size: x-large;"></i></a> '


            //}
        ],


        createdRow: function (row, data, index) {

            var rowJq = $(row);

            rowJq.attr("data-toggle", "tooltip").attr("data-placement", "top").attr("title", "Doble click para ir a la receta.").tooltip();

            rowJq.dblclick(function () {
                //$('#detallesModal').modal('show')
                //return;

                //  window.location.href = "@Url.Action("RECETAProgramas", "Programas")?plastico=" + data.Plastico +"&ID_Receta="+data.ID;


                //$("#modal-loading-view").show();
                DisplayProgressMessage();
                $("#modal-content-view").hide();
                $("#button-actions-screen").hide();


                //console.warn(data);
                $.post(urlaction +"/Autorizaciones/consulta_detalles_receta?plastico=" + data.Plastico + "&ID_Receta=" + data.ID, function (response) {
                    responseHeader = response;
                    responseHeader.detalles = response.Medicamentos;
                    RemoveProgressMessage();
                    debugger
                    //  $("#header-values").data("reclamante", data.afiliado).data("autorizacion", data.autorizacion);

                    //$("#modal-loading-view").hide();
                    RemoveProgressMessage();
                    if (responseHeader.CodigoRespuesta != "0") {
                        new PNotify({
                            title: 'Aviso',
                            text: responseHeader.DescripcionRespuesta,
                            type: 'warning'
                        });
                        return;
                    }
                    $('#detallesModal').modal('show');
                    $("#modal-content-view").show();
                    $("#button-actions-screen").show();
                    $('#button-cancelar-screen').hide();

                    if (data.Cod_estatus != 507) {
                        $('#cancelar-autorizacion-btn, #confirmar-cancelacion-btn, #imprimir-btn, #volver').prop("disabled", true);
                        $('#button-actions-screen').hide();
                        $('#button-cancelar-screen').show();
                    }
                    else {
                        $('#cancelar-autorizacion-btn, #confirmar-cancelacion-btn, #imprimir-btn, #volver').prop("disabled", false);
                    }
                    var session = $("#session").val();;
                    if (session == "ConsultaReceta") {
                        $('#cancelar-autorizacion-btn, #confirmar-cancelacion-btn').prop("disabled", true);
                    }


                    $('#detallesModal').data("modal-data", responseHeader);
                    $('#motivo-cancelacion-input').val(responseHeader.Receta.comentario);
                    //  var fecha = new Date(parseInt(responseHeader.fecha.replace(')/', '').replace('/Date(', ''))).toDateString();
                    $("#txt_ind_pluri").text(responseHeader.Pluripatologico).prop("hidden", true);
                    $("#txt_nom_ase").text(responseHeader.PrimerNombre + ' ' + responseHeader.PrimerApellido).parent().prop("hidden", false);
                    $("#txt_afiliado").text(responseHeader.NumeroPlastico).parent().prop("hidden", false);
                    $("#txt_edad").text(responseHeader.Edad).parent().prop("hidden", false);
                    $("#txt_Sexo").text(responseHeader.Sexo).parent().prop("hidden", false);
                    //$("#txt_tip_afi").text(responseHeader.tipo_afiliado).parent().prop("hidden", false);

                    $("#txt_ced_act").text(responseHeader.Receta.Cedula).parent().prop("hidden", false);
                    $("#txt_nombre_prov_remitente").text(responseHeader.Receta.CAP).parent().prop("hidden", false);
                    $("#txt_diagnostico").text(responseHeader.Receta.CodigoPrograma + " - " + responseHeader.Receta.Programa).parent().prop("hidden", false);
                    //  console.log(responseHeader);
                    $("#txt_prestador").text(responseHeader.Receta.Prestador).parent().prop("hidden", false);
                    $("#txt_fechacreacion").text(responseHeader.Receta.Fecha_creacion).parent().prop("hidden", false);
                    $("#txt_usuariofarmacia").text(responseHeader.Receta.Usuario_Farmacia).parent().prop("hidden", false);
                    $("#txt_periodo").text(responseHeader.Receta.periodo).parent().prop("hidden", false);

                    if (responseHeader.Receta.Prestador.length == 0) $("#txt_prestador").parent().prop("hidden", true);
                    if (responseHeader.Receta.Fecha_creacion.length == 0) $("#txt_fechacreacion").parent().prop("hidden", true);
                    if (responseHeader.Receta.Usuario_Farmacia.length == 0) $("#txt_usuariofarmacia").parent().prop("hidden", true);
                    //if (responseHeader.sexo.length == 0) $("#txt_sexo").parent().prop("hidden", true);
                    //if (responseHeader.tipo_afiliado.length == 0) $("#txt_tip_afi").parent().prop("hidden", true);
                    //if (responseHeader.fecha_ser.length == 0) $("#txt_fec_img").parent().prop("hidden", true);
                    //if (responseHeader.cedula.length == 0) $("#txt_ced_act").parent().prop("hidden", true);
                    //if (responseHeader.parentesco.length == 0) $("#txt_parentezco").parent().prop("hidden", true);
                    //if (responseHeader.tipo_reclamante.length == 0) $("#txt_tip_rec").parent().prop("hidden", true);
                    //if (responseHeader.remitente.length == 0) $("#txt_proveedor_remitente").parent().prop("hidden", true);
                    //if (responseHeader.nombre_remitente.length == 0) $("#txt_nombre_prov_remitente").parent().prop("hidden", true);
                    //if (responseHeader.diagnostico.length == 0) $("#txt_diagnostico").parent().prop("hidden", true);





                    if (responseHeader.imagen && responseHeader.imagen.length > 0) {
                        try {

                            $("#consulta-img").attr("src", "data:image/jpeg;base64," + responseHeader.imagen);
                            $("#consulta-img").attr("src", "data:image/jpeg;base64," + responseHeader.imagen);
                        }
                        catch (err) {
                            $("#consulta-img").attr("src", "/assets/img/default-avatar.png");
                            $("#consulta-img").attr("src", "/assets/img/default-avatar.png");
                        }
                    }
                    else {
                        $("#consulta-img").attr("src", "/assets/img/default-avatar.png");
                        $("#consulta-img").attr("src", "/assets/img/default-avatar.png");
                    }





                    var detallesHtml = $(".detalles-values");

                    detallesHtml.children().remove();

                    for (var item in responseHeader.detalles) {
                        var tr = $("<tr></tr>");

                        var row = responseHeader.detalles[item];
                        var x = 0;
                        var td = $('<td class="frecuencia">' + row.MedicamentoNombre + '</td>')
                        tr.append(td);
                        var tdf = $('<td class="frecuencia">' + row.FrecuenciaDesc + '</td>')
                        tr.append(tdf);
                        var tdDi = $('<td class="dias">' + row.Dia + '</td>')
                        tr.append(tdDi);
                        var tdDosis = $('<td class="dosis">' + row.Dosis + '</td>')
                        tr.append(tdDosis);
                        var tdu = $('<td class="usoContinuo">' + row.UsoContinuoDesc + '</td>')
                        tr.append(tdu);
                        //console.log(responseHeader);
                        //for (var col in row) {
                        //    if (x >= 3 && x < 6) {

                        //        if (response.programa > 0) {
                        //            if (x == 4) {
                        //                if (responseHeader.Medicamento == "S")
                        //                {
                        //                    var column = $('<td class="' + col + '  text-right"></td>')
                        //                    tr.append(column);
                        //                }
                        //                else {
                        //                    var column = $('<td class="' + col + '  text-right">' + accounting.formatNumber(row[col], 2) + '</td>')
                        //                    tr.append(column);
                        //                }

                        //            }
                        //        }
                        //        else {
                        //            var column = $('<td class="' + col + '  text-right">' + accounting.formatNumber(row[col], 2) + '</td>')
                        //            tr.append(column);
                        //        }

                        //    }
                        //    else {
                        //        if (response.programa > 0) {

                        //            if (x < 6) {
                        //                var column = $('<td class="' + col + '">' + row[col] + '</td>')
                        //            tr.append(column);}
                        //        }
                        //        else {
                        //            var column = $('<td class="' + col + '">' + row[col] + '</td>')
                        //            tr.append(column);
                        //        }
                        //    }
                        //    x++;

                        //}



                        detallesHtml.append(tr);
                    }


                    $('[data-toggle="tooltip"]').tooltip();

                });


            });
        },
        "ajax": {
            "url": urlaction +"/Autorizaciones/ListaRecetas?fechaDesde=" + $('#fechadesde').data('daterangepicker').startDate.format("MM/DD/YYYY") + "&fechaHasta=" + $('#fechahasta').data('daterangepicker').startDate.format("MM/DD/YYYY"),
            "type": "GET",
            "dataSrc": '',
            error: function () {
                //     RemoveProgressMessage();
                // alert('Error');
            }
        }
    });

    $('#detallesModal').on('hidden.bs.modal', function (e) {
        //$('#button-actions-screen').show();
        //$('#button-cancelar-screen').hide();
        //$('#button-cancelar-screen #confirmar-cancelacion-btn, #imprimir-btn').prop("disabled", false);
        //$('#button-cancelar-screen #volver').prop("disabled", false);
        //$('#motivo-cancelacion-input').val("").prop("disabled", false);
    });

    $('#datatable-fixed-header tbody').on('click', 'tr', function () {
        var data = tables1.row(this).data();
        // window.location.href = "@Url.Action("UsuarioEdit","Configuracion")/" + data.codigo;
    });


    var session = $("#session").val();
    debugger
    if (session == "AdministradorPalic") {
        $("#divEditar").removeClass("ocultar");
        $(".del").removeClass("ocultar");
    }
    else {
        $("#divEditar").addClass("ocultar");
        $(".del").addClass("ocultar");
    }

});
$('#datatable-fixed-header').on('click', 'a', function () {
    var data = table.row($(this).parents('tr')).data();
    alert(data[0] + "'s salary is: " + data[2])
});
function editar(cobertura, plastico) {

    window.location.href = urlaction +"/Programas/RecetaProgramas?plastico=" + plastico + "&v=8" + "&ID_Receta=" + cobertura;
}
