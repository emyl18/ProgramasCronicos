////var urlaction = window.location.origin + "/" + window.location.pathname.split("/")[1];
////var ruta = window.location.origin + "/"

function editarModalDentagrama(ano, ramo, secuencial) {
    var dentagramas ;
    $.ajax({
        url: urlaction + '/Autorizaciones/ConsultaDentagrama',
        method: "POST",
        data: {

            ano: ano,
            ramo: ramo,
            secuencial: secuencial

        },
        success: function (data) {
            
            $('#modalDentagrama').data("dentagramas", data);

            dentagramas = data;
            console.log(dentagramas);
            $('#modalDentagrama').data("dentagramaEdit", data.dientes);
           // if (dentagramas.splice) {
                //for (var i in dentagramas) {
                //    //console.warn(dentagramas[i], dentagramas[i].cobertura == cob);

                //  //  if (dentagramas[i].cobertura == cobertura.toString()) {
                //        $('#modalDentagrama').data("dentagramaEdit", dentagramas[i].dientes);
                //        break;
                      
                //   // }
                //}
        //    rows.effect("highlight", {
        //        color: "#f1e38e"
        //    }, 2000);

        //    if (dienteColor)
        //        $('td[data-cobertura="' + cobertura + '"]').data("color-diente", dienteColor);

        //    if (dienteSeleccion)
        //        $('td[data-cobertura="' + cobertura + '"]').data("color-seleccion", dienteSeleccion);


        //}
            var url = urlaction + '/Autorizaciones/GetConfiguracionDentagrama?cobertura=' + data.cobertura;
            debugger
            $.post(url).then(function (response) {
                $('#modalDentagrama').data('color-diente', response.color);
                $('#modalDentagrama').data('tipo-seleccion', response.tipoSeleccion);
                $('#modalDentagrama').data("coberturaSeleccionada", {
                    cobertura: data.cobertura
                });

            //$('#modalDentagrama').data('color-diente', "#f1e38e");
            //    $('#modalDentagrama').data('tipo-seleccion', 3);

                $('#modalDentagrama').modal();

               
            });

               
          //  }
           
        },
        error: function (err) {
            new PNotify({
                title: 'Aviso',
                text: 'Error al momento de cancelar la autorización.',
                type: 'error'
            });
        }
    });
   
    //if (dentagramas.splice) {
      

   // }

}

$('#motivo-cancelacion-input').focus(function () {
            if ($(this).data("requerido")) {
        $(this).removeClass("has-error-custom").val("").data("requerido", null);;
            }
        });

    function printpage() {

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
            //if (M[1] === 'Chrome') {
            //    tem = ua.match(/\b(OPR|Edge)\/(\d+)/);
            //    if (tem != null) return tem.slice(1).join(' ').replace('OPR', 'Opera');
            //}
            //M = M[2] ? [M[1], M[2]] : [navigator.appName, navigator.appVersion, '-?'];
            //if ((tem = ua.match(/version\/(\d+)/i)) != null) M.splice(1, 1, tem[1]);



        if ($("#txt_ind_pluri").text() == 'S' || $("#txt_ind_pluri").text() == 'D') {
        $("<iframe>")                             // create a new iframe element
            .hide()                               // make it invisible
            .attr("src", urlaction +"/Autorizaciones/printfactPluri")
            .appendTo("body");

            }
    else {
                if ($("#txt_ind_capitado").text() == 'S') {
        $("<iframe>")                             // create a new iframe element
            .hide()                               // make it invisible
            .attr("src", urlaction +"/Autorizaciones/printfactCapitado")
            .appendTo("body");

                }
    else {

        $("<iframe>")                             // create a new iframe element
            .hide()                               // make it invisible
            .attr("src", urlaction + "/Autorizaciones/printfact")
            .appendTo("body");
                }


            }

                               // add iframe to the DOM to cause it to load the page
        }

    function hexToBase64(str) {
            return btoa(String.fromCharCode.apply(null, str.replace(/\r|\n/g, "").replace(/([\da-fA-F]{2}) ?/g, "0x$1 ").replace(/ +$/, "").split(" ")));
        }


    function cancelarReclamacion() {
            var input = $('#motivo-cancelacion-input');


    if (input.data("requerido") || input.val().length == 0) {
        input.addClass("has-error-custom").val("Requerido.").data("requerido", true);
    return;

            }

    var obj = $('#detallesModal').data("modal-data");
    var reclamacion = $("#header-values").data("autorizacion");
    var reclamante = $("#header-values").data("reclamante");
    var comentario = $('#motivo-cancelacion-input').val();
    console.warn(reclamacion);

    //  alert($("#txt_ind_capitado").text());
    if ($("#txt_ind_capitado").text() == 'S') {

        $.ajax({
            url: urlaction +'/Autorizaciones/Actualizar_PreReclamacion',
            method: "POST",
            data: {

                reclamacion: reclamacion,
                estatus: "CANCELADO",
                comentario: comentario

            },
            success: function () {

                new PNotify({
                    title: 'Aviso',
                    text: '¡Proceso de cancelación realizado exitosamente!',
                    type: 'success'
                });
                $('#button-actions-screen').hide();
                $('#button-cancelar-screen').show();
                $('#button-cancelar-screen #confirmar-cancelacion-btn, #imprimir-btn, #volver').prop("disabled", true);
                $('#motivo-cancelacion-input').val(responseHeader.comentario).prop("disabled", true);
                cargar();
            },
            error: function (err) {
                new PNotify({
                    title: 'Aviso',
                    text: 'Error al momento de cancelar la autorización.',
                    type: 'error'
                });
            }
        });

            }
    else {
        $.ajax({
            url: urlaction +'/Autorizaciones/cancelar_reclamacion',
            method: "POST",
            data: {
                afiliado: reclamante,
                reclamacion: reclamacion.split("-")[2],
                numSession: obj.session,
                comentario: comentario,
                autorizacion: reclamacion
            },
            success: function () {
                new PNotify({
                    title: 'Aviso',
                    text: '¡Proceso de cancelación realizado exitosamente!',
                    type: 'success'
                });
                $('#button-actions-screen').hide();
                $('#button-cancelar-screen').show();
                $('#button-cancelar-screen #confirmar-cancelacion-btn, #imprimir-btn, #volver').prop("disabled", true);
                $('#motivo-cancelacion-input').val(responseHeader.comentario).prop("disabled", true);
                cargar();
            },
            error: function (err) {
                new PNotify({
                    title: 'Aviso',
                    text: 'Error al momento de cancelar la autorización.',
                    type: 'error'
                });
            }
        });
            }



        }

    function cargar() {
        $("#btsubmit").prop("disabled", true);
    DisplayProgressMessage();
        $('#datatable-fixed-header').DataTable().ajax.url(urlaction +"/Autorizaciones/ListaReclamaciones?fechaDesde=" + $("#fechadesde").val() + "&fechaHasta=" + $("#fechahasta").val() + "&usuario=" + $("#ddlUsuarios").val()).load(
    function () {
                //      console.log($('#datatable-fixed-header').DataTable().data().count());

                    if ($('#datatable-fixed-header').DataTable().data().count() == 0) {
        new PNotify({
            title: '¡Alerta!',
            text: 'No existen datos con los filtros seleccionados.',
            type: 'error'
        });
                    }

                    //new PNotify({
        //    title: 'Alerta!',
        //    text: errormsg,
        //    type: 'error'
        //});
        $("#btsubmit").prop("disabled", false);
    RemoveProgressMessage();
                }
    );


    return false;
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

    function cargarPersonasSinPluri() {
        DisplayProgressMessage();
    $('#tbPluri').DataTable().clear().draw();

    $('#ModalCobertura').css("margin-right", $(window).height() / 2 - $('.modal-content').height() / 2);
    $("#ModalCobertura").modal("show");
    $("#lblPersonasPluri").text("Autorizaciones con Cobertura");
      
    var today = new Date();
    var tables11 = $('#tbPluri').DataTable({
        dom: "<'toolbar'>Bfrtip",
    "pageLength":10,
    fixedHeader: true,
    destroy: true,
    order: [[2, "asc"]],
    buttons: [
    {
        text: "<i class='fa fa-copy'></i> Copy",
    extend: "copy",
    className: "btn-sm"
                  },
    {
        text: "<i class='fa fa-file-excel-o'></i> Excel",
    extend: "csv",
    title: 'RegistrosSinPluripatologico',
    className: "btn-sm"
                  },
    {
        text: "<i class='fa fa-file-excel-o'></i> Excel",
    extend: "excel",
    title: 'RegistrosSinPluripatologico' ,
    className: "btn-sm"
                  },
    {
        text: "<i class='fa fa-file-pdf-o'></i> PDF",
    extend: "pdfHtml5",
    className: "btn-sm"
                  },
                  //{
                  //    text: "<i class='fa fa-print'></i> Print",
                  //    extend: "print",
                  //    title:"Consulta Reguistro de Encuentro",
                  //    className: "btn-sm"
                  //},
               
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

        RemoveProgressMessage();
                },
    columns: [

    {data: 'afiliado' },
    {data: 'cdperson' },
    {data: 'Nombre' },
    {data: 'autorizacion' },
    {data: 'cobertura' },
    {data: 'monto' },
    {data: 'Telemedicina' },
    {data: 'descripcion_estatus' },
    {data: 'fecha' },
        { data: 'UserCrea' }

      


    ],
    "ajax": {
        "url": urlaction +"/Autorizaciones/ListaReclamacionesCobertura?fechaDesde=" + $("#fechadesde").val() + " &fechaHasta=" + $("#fechahasta").val() + " & usuario=" + $("#ddlUsuarios").val(),
    "type": "GET",
    "dataSrc": '',
    error: function () {
        RemoveProgressMessage();
                   // alert('Error');
                }
                }
            });
    RemoveProgressMessage();

    return false;
    }

    function cargarCobertura() {
        $("#btsubmit").prop("disabled", true);
    DisplayProgressMessage();
        $('#datatable-fixed-header').DataTable().ajax.url(urlaction +"/Autorizaciones/ListaReclamacionesCobertura?fechaDesde=" + $("#fechadesde").val() + "&fechaHasta=" + $("#fechahasta").val() + "&usuario=" + $("#ddlUsuarios").val()).load(
    function () {
                //      console.log($('#datatable-fixed-header').DataTable().data().count());

                    if ($('#datatable-fixed-header').DataTable().data().count() == 0) {
        new PNotify({
            title: '¡Alerta!',
            text: 'No existen datos con los filtros seleccionados.',
            type: 'error'
        });
                    }

                    //new PNotify({
        //    title: 'Alerta!',
        //    text: errormsg,
        //    type: 'error'
        //});
        $("#btsubmit").prop("disabled", false);
    RemoveProgressMessage();
                }
    );


    return false;
        }

    function Imprimir() {
        var printUrl = urlaction + "/Autorizaciones/printfact?reclamacion=" + $("#header-values").data("autorizacion");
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
    singleClasses: "picker_1"
            }, function (start, end, label) {
        console.log(start.toISOString(), end.toISOString(), label);
            });

    $('#fechahasta').daterangepicker({
        singleDatePicker: true,
    singleClasses: "picker_1"
            }, function (start, end, label) {
        console.log(start.toISOString(), end.toISOString(), label);
            });
   
    var tables1 = $('#datatable-fixed-header').DataTable({
        dom: "<'toolbar'>Bfrtip",
    "pageLength":10,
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

        //RemoveProgressMessage();
    },
    columns: [

    {data: 'afiliado' },
    {data: 'Nombre' },
    {data: 'autorizacion' },
    {data: 'Programa' },
    {data: 'Telemedicina' },
    {data: 'fecha' },
    {
        data: 'monto_autorizado',
    "className": "text-right",
                  },
    {data: 'descripcion_estatus' },
        { data: 'UserCrea' },
        { data: 'UserActualiza' },
        {
            data: null, render: function (value, type, obj, settings) {
                var dt = "<div class='btn-group' id='divEditar' style=''>"
                var au = obj.autorizacion.toString().split("-");
                var autorizacion = "";
                if (au.length > 1) {
                   var dienteImg = '/Content/diente_icono.png';
                if (obj.dentagrama == "1") {
                        dt += "<a class='del' href='javascript: void (0)' title='Dentagrama' onclick='editarModalDentagrama(" + au[0] + "," + au[1] + "," + au[2] + ")'><img src='" + dienteImg + "' width='18' height='18'></img></button>";
                } 
                }
             
               
                dt += "</div>";
                return dt;
            }
        }


    ],
    createdRow: function (row, data, index) {

                    var rowJq = $(row);

    rowJq.attr("data-toggle", "tooltip").attr("data-placement", "top").attr("title", "Doble click para desplegar detalles.").tooltip();

    rowJq.dblclick(function () {
        //$('#detallesModal').modal('show')
        //return;

        $("#modal-loading-view").show();
    $("#modal-content-view").hide();
    $("#button-actions-screen").hide();
    $('#detallesModal').modal('show');

    //console.warn(data);

    if (data.ind_telemedicina == "0") {
        $("#txtTelemedicina").text("");
    $("#divTelemedicina").addClass("ocultar");
                        }
    else {

        $("#txtTelemedicina").text("CONSULTA TELEMEDICINA");
    $("#divTelemedicina").removeClass("ocultar");
                        }

    if(data.ind_capitado == "N")
    {
        $.post(urlaction +"/Autorizaciones/consulta_detalles_reclamacion?autorizacion=" + data.autorizacion + "&reclamante=" + data.afiliado + "&anio=" + data.anio + "&ramo=" + data.ramo + "&reclamo=" + data.secuencial + "&tipo=" + 'T' + "&usuario=" + data.nombreUser + "&afiliado=" + data.afiliado, function (response) {
            responseHeader = response.Header;
            responseHeader.detalles = response.Detail;
            $("#header-values").data("reclamante", data.afiliado).data("autorizacion", data.autorizacion);
            //console.log(response.programa);
            //console.warn(responseHeader);
            $("#modal-loading-view").hide();
            $("#modal-content-view").show();
            $("#button-actions-screen").show();

            $('#detallesModal').data("modal-data", responseHeader);

            var fecha = new Date(parseInt(responseHeader.fecha.replace(')/', '').replace('/Date(', ''))).toDateString();
            $("#txt_ind_pluri").text(responseHeader.Ind_PluriPatologico).prop("hidden", true);
            $("#txt_ind_capitado").text(responseHeader.ind_capitado).prop("hidden", true);
            $("#txt_nom_ase").text(responseHeader.nombre_afiliado).parent().prop("hidden", false);
            $("#txt_afiliado").text(responseHeader.afiliado).parent().prop("hidden", false);
            $("#txt_edad").text(responseHeader.edad).parent().prop("hidden", false);
            $("#txt_sexo").text(responseHeader.sexo).parent().prop("hidden", false);
            $("#txt_tip_afi").text(responseHeader.tipo_afiliado).parent().prop("hidden", false);
            $("#txt_fec_img").text(fecha).parent().prop("hidden", false);
            $("#txt_ced_act").text(responseHeader.cedula).parent().prop("hidden", false);
            $("#txt_parentezco").text(responseHeader.parentesco).parent().prop("hidden", false);
            $("#txt_tip_rec").text(responseHeader.tipo_reclamante).parent().prop("hidden", false);
            $("#txt_proveedor_remitente").text(responseHeader.remitente).parent().prop("hidden", false);
            $("#txt_nombre_prov_remitente").text(responseHeader.nombre_remitente).parent().prop("hidden", false);
            $("#txt_diagnostico").text(responseHeader.diagnostico + " - " + responseHeader.desc_diagnostico).parent().prop("hidden", false);
            //$("#txt_desc_diagnostico").text(responseHeader.desc_diagnostico).parent().prop("hidden", false);

            //$("#txt_monto_rec").text(responseHeader.monto_reclamado).parent().prop("hidden", false);
            //$("#txt_monto_pag").text(responseHeader.monto_pagado).parent().prop("hidden", false);
            //$("#txt_monto_diferencia").text(responseHeader.monto_diferencia).parent().prop("hidden", false);

            $("#mont_pag_total").text(accounting.formatNumber(responseHeader.monto_pagado, 2));

            $("#mont_rec_total").text(accounting.formatNumber(responseHeader.monto_reclamado, 2));
            $("#mont_diff_total").text(accounting.formatNumber(responseHeader.monto_diferencia, 2));

            if (response.programa > 0) {
                $("#mont_rec_total").hide();
                $("#mont_diff_total").hide();

                $("#tdmont_rec_total").hide();
                $("#tdmont_diff_total").hide();
                $("#tdporciento_total").hide();
                $("#tdReclamado").hide();
                $("#tdDiferencia").hide();
                $("#porciento_total").hide();
                $("#tdPorcentaje").hide();
            }
            else {
                $("#tdmont_rec_total").show();
                $("#tdmont_diff_total").show();
                $("#tdporciento_total").show();
                $("#mont_rec_total").show();
                $("#mont_diff_total").show();
                $("#tdReclamado").show();
                $("#tdDiferencia").show();
                $("#porciento_total").show();
                $("#tdPorcentaje").show();
            }

            $("#txt_session").text(responseHeader.session).parent().prop("hidden", false);
            $("#txt_desc_estatus").text(responseHeader.estatus).parent().prop("hidden", false);
            $("#txt_tip_pla_afi").text(responseHeader.tipo_plan).parent().prop("hidden", false);
            //$("#txt_comentario").text(responseHeader.comentario).parent().prop("hidden", false);
            $("#txt_tel_casa").text(responseHeader.telefono_casa).parent().prop("hidden", false);
            $("#txt_tel_cel").text(responseHeader.telefono_celular).parent().prop("hidden", false);
            $("#txt_tel_otro").text(responseHeader.telefono_otros).parent().prop("hidden", false);
            //$("#txt_fecha_reclamo").text(responseHeader.fecha).parent().prop("hidden", false);
            $("#txt_usu_crea").text(responseHeader.UserCrea).parent().prop("hidden", false);
            $("#txt_usu_mod").text(responseHeader.UserModif).parent().prop("hidden", false);


            if ((responseHeader.nombre_afiliado || "").length == 0) $("#txt_nom_ase").parent().prop("hidden", true);
            if (responseHeader.afiliado.length == 0) $("#txt_afiliado").parent().prop("hidden", true);
            if (responseHeader.edad.length == 0) $("#txt_edad").parent().prop("hidden", true);
            if (responseHeader.sexo.length == 0) $("#txt_sexo").parent().prop("hidden", true);
            if (responseHeader.tipo_afiliado.length == 0) $("#txt_tip_afi").parent().prop("hidden", true);
            if (responseHeader.fecha_ser.length == 0) $("#txt_fec_img").parent().prop("hidden", true);
            if (responseHeader.cedula.length == 0) $("#txt_ced_act").parent().prop("hidden", true);
            if (responseHeader.parentesco.length == 0) $("#txt_parentezco").parent().prop("hidden", true);
            if (responseHeader.tipo_reclamante.length == 0) $("#txt_tip_rec").parent().prop("hidden", true);
            if (responseHeader.remitente.length == 0) $("#txt_proveedor_remitente").parent().prop("hidden", true);
            if (responseHeader.nombre_remitente.length == 0) $("#txt_nombre_prov_remitente").parent().prop("hidden", true);
            if (responseHeader.diagnostico.length == 0) $("#txt_diagnostico").parent().prop("hidden", true);

            //if (responseHeader.monto_reclamado.length == 0) $("#txt_monto_rec").parent().prop("hidden", true);
            //if (responseHeader.monto_pagado.length == 0) $("#txt_monto_pag.").parent().prop("hidden", true);
            //if (responseHeader.monto_diferencia.length == 0) $("#txt_monto_diferencia").parent().prop("hidden", true);

            if (responseHeader.session.length == 0) $("#txt_session").parent().prop("hidden", true);
            if (responseHeader.estatus.length == 0) $("#txt_desc_estatus").parent().prop("hidden", true);
            if (responseHeader.tipo_plan.length == 0) $("#txt_tip_pla_afi").parent().prop("hidden", true);

            if (responseHeader.telefono_casa.length == 0) $("#txt_tel_casa").parent().prop("hidden", true);
            if (responseHeader.telefono_celular.length == 0) $("#txt_tel_cel").parent().prop("hidden", true);
            if (responseHeader.telefono_otros.length == 0) $("#txt_tel_otro").parent().prop("hidden", true);

            if (responseHeader.UserCrea.length == 0) $("#txt_usu_crea").parent().prop("hidden", true);
            if (responseHeader.UserModif.length == 0) $("#txt_usu_mod").parent().prop("hidden", true);

            if (responseHeader.foto && responseHeader.foto.length > 0) {
                try {
                    //$("#consulta-img").attr("src", "data:image/jpeg;base64," + hexToBase64(responseHeader.foto));
                    //$("#consulta-img").attr("src", "data:image/jpeg;base64," + hexToBase64(responseHeader.foto));
                    $("#consulta-img").attr("src", "data:image/jpeg;base64," + responseHeader.foto);
                    $("#consulta-img").attr("src", "data:image/jpeg;base64," + responseHeader.foto);
                }
                catch (err) {
                    $("#consulta-img").attr("src", "/assets/img/default-avatar.png");
                    $("#consulta-img").attr("src", "/assets/img/default-avatar.png");
                }
            }
            debugger
            if (responseHeader.estatus != 'APERTURADA' && responseHeader.estatus != "PENDIENTE DOCUMENTO O REGISTRO" && responseHeader.estatus != "PENDIENTE") {
                $('#button-actions-screen').hide();
                $('#button-cancelar-screen').show();
                debugger
                $('#button-cancelar-screen #confirmar-cancelacion-btn, #imprimir-btn, #volver').prop("disabled", true);
                $('#motivo-cancelacion-input').val(responseHeader.comentario).prop("disabled", true);
            }

            //headerHtml.find('div[data-toggle="tooltip"]').remove();

            //for (var item in responseHeader) {
            //    if (item != "detalles" && responseHeader[item] && responseHeader[item].length > 0) {
            //        var div = $('<div style="cursor:pointer;" class="col-md-12 col-xs-12" data-toggle="tooltip" data-placement="left" title="' + item + '"></div>');


            //        var elem = null;

            //        if (item == "nom_ase")
            //            elem = $('<h4 class="' + item + '">' + responseHeader[item] + '</h4>');

            //        else if (item == "fec_img" || item == "fecha_reclamo")
            //            elem = $('<span><i class="fa fa-calendar" aria-hidden="true"></i> <span class="' + item + '"> ' + responseHeader[item] + '</span></span>');

            //        else if (item == "monto_rec" || item == "monto_pag" || item == "monto_diferencia")
            //            elem = $('<span><i class="fa fa-money" aria-hidden="true"></i> <span class="' + item + '"> ' + responseHeader[item] + '</span></span>');

            //        else if (item == "tel_casa" || item == "tel_cel" || item == "tel_otro")
            //            elem = $('<span><i class="fa fa-phone" aria-hidden="true"></i> <span class="' + item + '"> ' + responseHeader[item] + '</span></span>');

            //        else
            //            elem = $('<span><span class="' + item + '"><i class="fa fa-user-circle user-profile-icon"></i> ' + responseHeader[item] + '</span></span>');

            //        div.css({
            //            paddingTop: 5
            //        });

            //        div.append(elem);
            //        headerHtml.append(div);
            //    }
            //}

            var detallesHtml = $(".detalles-values");

            detallesHtml.children().remove();

            for (var item in responseHeader.detalles) {
                var tr = $("<tr></tr>");

                var row = responseHeader.detalles[item];
                var x = 0;
                //console.log(responseHeader);

                for (var col in row) {

                    if (x >= 3 && x < 6) {

                        if (response.programa > 0) {
                            if (x == 4) {
                                if (responseHeader.Medicamento == "S") {
                                    var column = $('<td class="' + col + '  text-right"></td>')
                                    tr.append(column);
                                }
                                else {
                                    var column = $('<td class="' + col + '  text-right">' + accounting.formatNumber(row[col], 2) + '</td>')
                                    tr.append(column);
                                }

                            }
                        }
                        else {
                            var column = $('<td class="' + col + '  text-right">' + accounting.formatNumber(row[col], 2) + '</td>')
                            tr.append(column);
                        }

                    }
                    else {
                        if (response.programa > 0) {
                            //if (x == 6) {
                            //    var column = $('<td class="' + col + '">' + row[col] + '</td>')
                            //    tr.append(column);
                            //}
                            //else
                            if (x < 6) {
                                if (col == 'descripcion' && row["ind_telemedicina"] == "1") {
                                    var column = $('<td class="' + col + '"> <i class="fa fa-phone"  style="font-size:18px;color:red"></i>' + row[col] + '</td>')
                                    tr.append(column);
                                }
                                else {
                                    var column = $('<td class="' + col + '"> ' + row[col] + '</td>')
                                    tr.append(column);
                                }

                            }
                        }
                        else {
                            if (col == 'descripcion' && row["ind_telemedicina"] == "1") {
                                var column = $('<td class="' + col + '"> <i class="fa fa-phone"  style="font-size:18px;color:red"></i> ' + row[col] + '</td>')
                                tr.append(column);
                            }
                            else {
                                var column = $('<td class="' + col + '"> ' + row[col] + '</td>')
                                tr.append(column);
                            }
                        }
                    }
                    x++;
                    //console.log(row[col]);
                }
                detallesHtml.append(tr);
            }


            $('[data-toggle="tooltip"]').tooltip();

        });

                        }
    else
    {
        $.post(urlaction +"/Autorizaciones/consulta_detalles_PreReclamacion?autorizacion=" + data.autorizacion + "&reclamante=" + data.afiliado + "&anio=" + data.anio + "&ramo=" + data.ramo + "&reclamo=" + data.secuencial + "&tipo=" + 'T' + "&usuario=" + data.nombreUser + "&afiliado=" + data.afiliado, function (response) {
            responseHeader = response.Header;
            responseHeader.detalles = response.Detail;
            $("#header-values").data("reclamante", data.afiliado).data("autorizacion", data.autorizacion);
            //console.log(response.programa);
            //console.warn(responseHeader);
            $("#modal-loading-view").hide();
            $("#modal-content-view").show();
            $("#button-actions-screen").show();

            $('#detallesModal').data("modal-data", responseHeader);

            var fecha = new Date(parseInt(responseHeader.fecha.replace(')/', '').replace('/Date(', ''))).toDateString();
            $("#txt_ind_pluri").text(responseHeader.Ind_PluriPatologico).prop("hidden", true);
            $("#txt_ind_capitado").text(responseHeader.ind_capitado).prop("hidden", true);
            $("#txt_nom_ase").text(responseHeader.nombre_afiliado).parent().prop("hidden", false);
            $("#txt_afiliado").text(responseHeader.afiliado).parent().prop("hidden", false);
            $("#txt_edad").text(responseHeader.edad).parent().prop("hidden", false);
            $("#txt_sexo").text(responseHeader.sexo).parent().prop("hidden", false);
            $("#txt_tip_afi").text(responseHeader.tipo_afiliado).parent().prop("hidden", false);
            $("#txt_fec_img").text(fecha).parent().prop("hidden", false);
            $("#txt_ced_act").text(responseHeader.cedula).parent().prop("hidden", false);
            $("#txt_parentezco").text(responseHeader.parentesco).parent().prop("hidden", false);
            $("#txt_tip_rec").text(responseHeader.tipo_reclamante).parent().prop("hidden", false);
            $("#txt_proveedor_remitente").text(responseHeader.remitente).parent().prop("hidden", false);
            $("#txt_nombre_prov_remitente").text(responseHeader.nombre_remitente).parent().prop("hidden", false);
            $("#txt_diagnostico").text(responseHeader.diagnostico + " - " + responseHeader.desc_diagnostico).parent().prop("hidden", false);
            //$("#txt_desc_diagnostico").text(responseHeader.desc_diagnostico).parent().prop("hidden", false);

            //$("#txt_monto_rec").text(responseHeader.monto_reclamado).parent().prop("hidden", false);
            //$("#txt_monto_pag").text(responseHeader.monto_pagado).parent().prop("hidden", false);
            //$("#txt_monto_diferencia").text(responseHeader.monto_diferencia).parent().prop("hidden", false);

            $("#mont_pag_total").text(accounting.formatNumber(responseHeader.monto_pagado, 2));

            $("#mont_rec_total").text(accounting.formatNumber(responseHeader.monto_reclamado, 2));
            $("#mont_diff_total").text(accounting.formatNumber(responseHeader.monto_diferencia, 2));

            if (response.programa > 0) {
                $("#mont_rec_total").hide();
                $("#mont_diff_total").hide();

                $("#tdmont_rec_total").hide();
                $("#tdmont_diff_total").hide();
                $("#tdporciento_total").hide();
                $("#tdReclamado").hide();
                $("#tdDiferencia").hide();
                $("#porciento_total").hide();
                $("#tdPorcentaje").hide();
            }
            else {
                $("#tdmont_rec_total").show();
                $("#tdmont_diff_total").show();
                $("#tdporciento_total").show();
                $("#mont_rec_total").show();
                $("#mont_diff_total").show();
                $("#tdReclamado").show();
                $("#tdDiferencia").show();
                $("#porciento_total").show();
                $("#tdPorcentaje").show();
            }

            $("#txt_session").text(responseHeader.session).parent().prop("hidden", false);
            $("#txt_desc_estatus").text(responseHeader.estatus).parent().prop("hidden", false);
            $("#txt_tip_pla_afi").text(responseHeader.tipo_plan).parent().prop("hidden", false);
            //$("#txt_comentario").text(responseHeader.comentario).parent().prop("hidden", false);
            $("#txt_tel_casa").text(responseHeader.telefono_casa).parent().prop("hidden", false);
            $("#txt_tel_cel").text(responseHeader.telefono_celular).parent().prop("hidden", false);
            $("#txt_tel_otro").text(responseHeader.telefono_otros).parent().prop("hidden", false);
            //$("#txt_fecha_reclamo").text(responseHeader.fecha).parent().prop("hidden", false);
            $("#txt_usu_crea").text(responseHeader.UserCrea).parent().prop("hidden", false);
            $("#txt_usu_mod").text(responseHeader.UserModif).parent().prop("hidden", false);


            if ((responseHeader.nombre_afiliado || "").length == 0) $("#txt_nom_ase").parent().prop("hidden", true);
            if (responseHeader.afiliado.length == 0) $("#txt_afiliado").parent().prop("hidden", true);
            if (responseHeader.edad.length == 0) $("#txt_edad").parent().prop("hidden", true);
            if (responseHeader.sexo.length == 0) $("#txt_sexo").parent().prop("hidden", true);
            if (responseHeader.tipo_afiliado.length == 0) $("#txt_tip_afi").parent().prop("hidden", true);
            if (responseHeader.fecha_ser.length == 0) $("#txt_fec_img").parent().prop("hidden", true);
            if (responseHeader.cedula.length == 0) $("#txt_ced_act").parent().prop("hidden", true);
            if (responseHeader.parentesco.length == 0) $("#txt_parentezco").parent().prop("hidden", true);
            if (responseHeader.tipo_reclamante.length == 0) $("#txt_tip_rec").parent().prop("hidden", true);
            if (responseHeader.remitente.length == 0) $("#txt_proveedor_remitente").parent().prop("hidden", true);
            if (responseHeader.nombre_remitente.length == 0) $("#txt_nombre_prov_remitente").parent().prop("hidden", true);
            if (responseHeader.diagnostico.length == 0) $("#txt_diagnostico").parent().prop("hidden", true);

            //if (responseHeader.monto_reclamado.length == 0) $("#txt_monto_rec").parent().prop("hidden", true);
            //if (responseHeader.monto_pagado.length == 0) $("#txt_monto_pag.").parent().prop("hidden", true);
            //if (responseHeader.monto_diferencia.length == 0) $("#txt_monto_diferencia").parent().prop("hidden", true);

            if (responseHeader.session.length == 0) $("#txt_session").parent().prop("hidden", true);
            if (responseHeader.estatus.length == 0) $("#txt_desc_estatus").parent().prop("hidden", true);
            if (responseHeader.tipo_plan.length == 0) $("#txt_tip_pla_afi").parent().prop("hidden", true);

            if (responseHeader.telefono_casa.length == 0) $("#txt_tel_casa").parent().prop("hidden", true);
            if (responseHeader.telefono_celular.length == 0) $("#txt_tel_cel").parent().prop("hidden", true);
            if (responseHeader.telefono_otros.length == 0) $("#txt_tel_otro").parent().prop("hidden", true);

            if (responseHeader.UserCrea.length == 0) $("#txt_usu_crea").parent().prop("hidden", true);
            if (responseHeader.UserModif.length == 0) $("#txt_usu_mod").parent().prop("hidden", true);

            if (responseHeader.foto && responseHeader.foto.length > 0) {
                try {
                    //$("#consulta-img").attr("src", "data:image/jpeg;base64," + hexToBase64(responseHeader.foto));
                    //$("#consulta-img").attr("src", "data:image/jpeg;base64," + hexToBase64(responseHeader.foto));
                    $("#consulta-img").attr("src", "data:image/jpeg;base64," + responseHeader.foto);
                    $("#consulta-img").attr("src", "data:image/jpeg;base64," + responseHeader.foto);
                }
                catch (err) {
                    $("#consulta-img").attr("src", "/assets/img/default-avatar.png");
                    $("#consulta-img").attr("src", "/assets/img/default-avatar.png");
                }
            }

            if (responseHeader.estatus != 'APERTURADA' && responseHeader.estatus != "PENDIENTE DOCUMENTO O REGISTRO" && responseHeader.estatus != "PENDIENTE") {
                $('#button-actions-screen').hide();
                $('#button-cancelar-screen').show();
                $('#button-cancelar-screen #confirmar-cancelacion-btn, #imprimir-btn, #volver').prop("disabled", true);
                $('#motivo-cancelacion-input').val(responseHeader.comentario).prop("disabled", true);
            }

            //headerHtml.find('div[data-toggle="tooltip"]').remove();

            //for (var item in responseHeader) {
            //    if (item != "detalles" && responseHeader[item] && responseHeader[item].length > 0) {
            //        var div = $('<div style="cursor:pointer;" class="col-md-12 col-xs-12" data-toggle="tooltip" data-placement="left" title="' + item + '"></div>');


            //        var elem = null;

            //        if (item == "nom_ase")
            //            elem = $('<h4 class="' + item + '">' + responseHeader[item] + '</h4>');

            //        else if (item == "fec_img" || item == "fecha_reclamo")
            //            elem = $('<span><i class="fa fa-calendar" aria-hidden="true"></i> <span class="' + item + '"> ' + responseHeader[item] + '</span></span>');

            //        else if (item == "monto_rec" || item == "monto_pag" || item == "monto_diferencia")
            //            elem = $('<span><i class="fa fa-money" aria-hidden="true"></i> <span class="' + item + '"> ' + responseHeader[item] + '</span></span>');

            //        else if (item == "tel_casa" || item == "tel_cel" || item == "tel_otro")
            //            elem = $('<span><i class="fa fa-phone" aria-hidden="true"></i> <span class="' + item + '"> ' + responseHeader[item] + '</span></span>');

            //        else
            //            elem = $('<span><span class="' + item + '"><i class="fa fa-user-circle user-profile-icon"></i> ' + responseHeader[item] + '</span></span>');

            //        div.css({
            //            paddingTop: 5
            //        });

            //        div.append(elem);
            //        headerHtml.append(div);
            //    }
            //}

            var detallesHtml = $(".detalles-values");

            detallesHtml.children().remove();

            for (var item in responseHeader.detalles) {
                var tr = $("<tr></tr>");

                var row = responseHeader.detalles[item];
                var x = 0;
                //console.log(responseHeader);
                for (var col in row) {

                    if (x >= 3 && x < 6) {

                        if (response.programa > 0) {
                            if (x == 4) {
                                if (responseHeader.Medicamento == "S") {
                                    var column = $('<td class="' + col + '  text-right"></td>')
                                    tr.append(column);
                                }
                                else {
                                    var column = $('<td class="' + col + '  text-right">' + accounting.formatNumber(row[col], 2) + '</td>')
                                    tr.append(column);
                                }

                            }
                        }
                        else {
                            var column = $('<td class="' + col + '  text-right">' + accounting.formatNumber(row[col], 2) + '</td>')
                            tr.append(column);
                        }

                    }
                    else {
                        if (response.programa > 0) {
                            //if (x == 6) {
                            //    var column = $('<td class="' + col + '">' + row[col] + '</td>')
                            //    tr.append(column);
                            //}
                            //else
                            if (x < 6) {
                                if (col == 'descripcion' && row["ind_telemedicina"] == "1") {
                                    var column = $('<td class="' + col + '"> <i class="fa fa-phone"  style="font-size:18px;color:red"></i>' + row[col] + '</td>')
                                    tr.append(column);
                                }
                                else {
                                    var column = $('<td class="' + col + '"> ' + row[col] + '</td>')
                                    tr.append(column);
                                }
                            }
                        }
                        else {
                            if (col == 'descripcion' && row["ind_telemedicina"] == "1") {
                                var column = $('<td class="' + col + '"> <i class="fa fa-phone"  style="font-size:18px;color:red"></i>' + row[col] + '</td>')
                                tr.append(column);
                            }
                            else {
                                var column = $('<td class="' + col + '"> ' + row[col] + '</td>')
                                tr.append(column);
                            }
                        }
                    }
                    x++;
                    //console.log(row[col]);
                }
                detallesHtml.append(tr);
            }


            $('[data-toggle="tooltip"]').tooltip();

        });

                        }
                        //$("#consultaView").hide("slow");
                        //$("#divDetalles").show("slow");


                    });
                },
    "ajax": {
        "url": urlaction +"/Autorizaciones/ListaReclamaciones",
    "type": "GET",
    "dataSrc": '',
    error: function () {
        //     RemoveProgressMessage();
        alert('Error');
                }
                }
            });

    $('#detallesModal').on('hidden.bs.modal', function (e) {
        $('#button-actions-screen').show();
    $('#button-cancelar-screen').hide();
    $('#button-cancelar-screen #confirmar-cancelacion-btn, #imprimir-btn').prop("disabled", false);
    $('#button-cancelar-screen #volver').prop("disabled", false);
    $('#motivo-cancelacion-input').val("").prop("disabled", false);
            });

    $('#datatable-fixed-header tbody').on('click', 'tr', function () {
                var data = tables1.row(this).data();
                
            });
    });



