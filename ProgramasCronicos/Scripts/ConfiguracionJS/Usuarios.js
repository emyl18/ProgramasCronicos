
$(document).ready(function () {

    var msg = $("#msg").val();
    var errormsg = $("#msgErr").val();

    if (msg != '') {
        new PNotify({
            title: '¡Perfecto!',
            text: msg,
            type: 'success'
        });
    } else if (errormsg != '') {
        new PNotify({
            title: '¡Mensaje!',
            text: errormsg,
            type: 'error'
        });
    }
    

        var tables1 = $('#datatable-fixed-header').DataTable({
            dom: "<'toolbar'>Bfrtip",
            "pageLength": 10,
            fixedHeader: true,
            order: [[1, "asc"]],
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
            buttons: [
                {
                    text: "<i class='fa fa-plus'></i> Nuevo usuario",
                    className: "btn-sm",
                    action: function (e, dt, node, config) {
                        window.location.href = urlaction +"/Configuracion/UsuarioNew"
                        // SelectAll();
                    }
                },
                {
                    text: "<i class='fa fa-copy'></i> Copiar",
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
                    text: "<i class='fa fa-print'></i> Imprimir",
                    extend: "print",
                    className: "btn-sm"
                },
                {
                    text: "<i class='fa fa-plus'></i> Volver",
                    className: "btn-sm",
                    action: function (e, dt, node, config) {
                        window.location.href = urlaction +"/Configuracion/Index"
                    }
                }
            ],
            select: true,
            initComplete: function () {

                //RemoveProgressMessage();
            },
            columns: [

                { data: 'usuarioID' },
                { data: 'nombre' },
                { data: 'rol' },
                { data: 'email' },
                { data: 'impresora' },
                { data: 'sucursal' },
                { data: 'estatus' }
            ],
            "ajax": {
                "url": urlaction +"/Configuracion/ListaUsuarios",
                "type": "GET",
                "dataSrc": '',
                error: function () {
                    alert('Error');
                }
            }
        });

    $('#datatable-fixed-header tbody').on('click', 'tr', function () {
        var data = tables1.row(this).data();
        window.location.href = urlaction +"/Configuracion/UsuarioEdit/" + data.codigo;
    });
});
