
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



    if ($("#txt_ind_pluri").text() == 'S') {
        $("<iframe>")                             // create a new iframe element
            .hide()                               // make it invisible
            .attr("src", urlaction +"/Autorizaciones/printfactPluri")
            .appendTo("body");

    }
    else {
        $("<iframe>")                             // create a new iframe element
        .hide()                               // make it invisible
            .attr("src", urlaction + "/Autorizaciones/printfact")
        .appendTo("body");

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
    // console.warn(reclamacion);
    $.ajax({
        url: urlaction +'/Autorizaciones/cancelar_reclamacion',
        method: "POST",
        data: {
            afiliado: reclamante,
            reclamacion: reclamacion.split("-")[2],
            numSession: obj.session,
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

function cargarPersonasSinPluri() {
    $('#tbPluri').DataTable().clear().draw();

    $('#ModalPluri').css("margin-right", $(window).height() / 2 - $('.modal-content').height() / 2);
    $("#ModalPluri").modal("show");
    $("#lblPersonasPluri").text("Personas Sin Registro de encuentro");

    var today = new Date();
    var tables11 = $('#tbPluri').DataTable({
        dom: "<'toolbar'>Bfrtip",
        "pageLength": 10,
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
                title: 'RegistrosSinPluripatologico',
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

            //RemoveProgressMessage();
        },
        columns: [

            { data: 'Fecha' },
            { data: 'Cedula' },
            { data: 'Nombre' },
            { data: 'Fecha_ultimo_registro' }
        ],
        "ajax": {
            "url": urlaction +"/Autorizaciones/ListaPresonasSinPluri",
            "type": "GET",
            "dataSrc": '',
            error: function () {
                //     RemoveProgressMessage();
                // alert('Error');
            }
        }
    });


    return false;
}

function cargarPersonasPendiente() {
    $('#tbpendiente').DataTable().clear().draw();

    $('#ModalPendiente').css("margin-right", $(window).height() / 2 - $('.modal-content').height() / 2);
    $("#ModalPendiente").modal("show");

    var today = new Date();
    var tables11 = $('#tbpendiente').DataTable({
        dom: "<'toolbar'>Bfrtip",
        "pageLength": 10,
        fixedHeader: true,
        destroy: true,
        columnDefs: [
            { className: "my_class", "targets": 4 }
        ],
        order: [[4, "des"]],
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
                title: 'RegistrosSinPluripatologico',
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

            //RemoveProgressMessage();
        },

        columns: [

            { data: 'Plastico' },
            { data: 'Nombre' },
            { data: 'Cobertura' },
            { data: 'Autorizacion' },
            { data: 'Fecha' }
        ],
        "ajax": {
            "url": urlaction +"/Autorizaciones/ListaSegTelPendientes",
            "type": "GET",
            "dataSrc": '',
            error: function () {
                //     RemoveProgressMessage();
                // alert('Error');
            }
        }
    });


    return false;
}


function cargarPersonasPluri() {
    debugger
    $('#ModalPluri').css("margin-right", $(window).height() / 2 - $('.modal-content').height() / 2);
    $("#ModalPluri").modal("show");
    var today = new Date();
    $("#lblPersonasPluri").text("Personas Con Registro de encuentro");


    var tables11 = $('#tbPluri').DataTable({
        dom: "<'toolbar'>Bfrtip",
        "pageLength": 10,
        fixedHeader: true,
        responsive: true,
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
                title: 'RegistrosConPluripatologico',
                className: "btn-sm"
            },
            {
                text: "<i class='fa fa-file-excel-o'></i> Excel",
                extend: "excel",
                title: 'RegistrosConPluripatologico',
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

            //RemoveProgressMessage();
        },
        columns: [

            { data: 'Fecha' },
            { data: 'Cedula' },
            { data: 'Nombre' },
            { data: 'Fecha_ultimo_registro' }
        ],
        "ajax": {
            "url": urlaction +"/Autorizaciones/ListaPresonasPluri",
            "type": "GET",
            "dataSrc": '',
            error: function () {
                //     RemoveProgressMessage();
                // alert('Error');
            }
        }
    });
    return false;
}

function cargar() {
    $("#btsubmit").prop("disabled", true);
    $('#datatable-fixed-header').DataTable().ajax.url(urlaction +"/Autorizaciones/ListaReclamacionesSegTel?fechaDesde=" + $("#fechadesde").val() + "&fechaHasta=" + $("#fechahasta").val()).load(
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
        }
    );


    return false;
}

function Imprimir() {

    var printUrl = urlaction +"/Autorizaciones/printfact?reclamacion=" + $("#header-values").data("autorizacion");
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
    var empresa = $("#empresa").val();
    $("#btnSinPluri").removeClass("modal");
    $("#btnPluri").removeClass("modal");
    //if (empresa == '8273981') {
    //    $("#btnSinPluri").removeClass("modal");
    //    $("#btnPluri").removeClass("modal");
    //    //ocultando hasta nuevo aviso 2019- oct-24
    //    //$("#btnSinPluri").addClass("modal");
    //    //$("#btnPluri").addClass("modal");


    //}
    //else {
    //    //$("#btnSinPluri").addClass("modal");
    //    //$("#btnPluri").addClass("modal");
    //      $("#btnSinPluri").removeClass("modal");
    //    $("#btnPluri").removeClass("modal");

    //}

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
        //   console.log(start.toISOString(), end.toISOString(), label);
    });

    $('#fechahasta').daterangepicker({
        singleDatePicker: true,
        singleClasses: "picker_1"
    }, function (start, end, label) {
        //   console.log(start.toISOString(), end.toISOString(), label);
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
                title: "Consulta Seguimiento Telefónico",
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

            { data: 'Afiliado' },
            { data: 'Nombre' },
            { data: 'Cedula' },
            { data: 'Especialidad' },
            //{
            //    data: 'monto_autorizado',
            //    "className": "text-right",
            //},
            { data: 'Usuario' },
            { data: 'Fecha' }
        ],
        createdRow: function (row, data, index) {

            var rowJq = $(row);

            rowJq.attr("data-toggle", "tooltip").attr("data-placement", "top").attr("title", "Doble click para ir a seguimiento telefónico.").tooltip();

            rowJq.dblclick(function () {
                //$('#detallesModal').modal('show')
                //return;

                window.location.href = urlaction +"/Programas/Telefonico?plastico=" + data.Cedula;



            });
        },
        "ajax": {
            "url": urlaction +"/Autorizaciones/ConsultaSegTelefonico",
            "type": "GET",
            "dataSrc": '',
            error: function () {
                //     RemoveProgressMessage();
                // alert('Error');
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