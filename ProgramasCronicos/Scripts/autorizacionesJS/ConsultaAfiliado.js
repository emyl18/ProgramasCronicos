
$('#motivo-cancelacion-input').focus(function () {
    if ($(this).data("requerido")) {
        $(this).removeClass("has-error-custom").val("").data("requerido", null);;
    }
});




function cargar() {
    $("#btsubmit").prop("disabled", true);
    $('#datatable-fixed-header').DataTable().ajax.url(urlaction +"/Autorizaciones/ListaReclamacionesAfiliados").load(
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




$(document).ready(function () {

    //var msg = '@TempData["Mensaje"]';
    //var errormsg = '@TempData["ErrorMensaje"]';

    //if (msg != '') {
    //    new PNotify({
    //        title: '¡Perfecto!',
    //        text: msg,
    //        type: 'success'
    //    });
    //}

    //if (errormsg != '') {
    //    new PNotify({
    //        title: '¡Mensaje!',
    //        text: errormsg,
    //        type: 'error'
    //    });
    //}



    DisplayProgressMessage();

    var tables1 = $('#datatable-fixed-header').DataTable({
        dom: "<'toolbar'>Bfrtip",
        "pageLength": 10,
        fixedHeader: true,
        order: [[1, "asc"]],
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
                title: "Consulta de Afiliados",
                className: "btn-sm"
            },
            {
                text: "<i class='fa fa-arrow-left'></i> Atras",
                className: "btn-sm",
                action: function (e, dt, node, config) {
                    window.location.href = urlaction +"/Home/Index";
                    SelectAll();
                }
            }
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

            { data: 'Codigo' },
            { data: 'Cedula' },
            { data: 'cdperson' },
            { data: 'Nombre' },
            { data: 'Edad' },
            { data: 'Sexo' },
            { data: 'Programa' },
            //{
            //    data: 'monto_autorizado',
            //    "className": "text-right",
            //},
            { data: 'Fecha_Inicio' },
            { data: 'Fecha_Reclamacion' },
            { data: 'Periodo' },
            { data: 'cant_act_edu' }
        ]

        ,
        "ajax": {
            "url": urlaction +"/Autorizaciones/ListaReclamacionesAfiliados",
            "type": "GET",
            "dataSrc": '',
            error: function () {
                RemoveProgressMessage();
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
        // window.location.href = "@Url.Action("UsuarioEdit","Configuracion")/" + data.codigo;
    });
});