var urlaction = window.location.origin + "/" + window.location.pathname.split("/")[1];
function Actualizar(idevento) {
    alertify.confirm('Actividades Educativas', 'Desea actualizar el estatus de esta actividad a Aperturada?', function () {
        location.href = urlaction + "/ActividadesEducativas/Participantes/ActualizarAperturada/" + idevento;
    }, null);


}
$(document).ready(function () {
    // var handleDataTableButtons = function () {
    //  cargaMenu();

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

    DisplayProgressMessage();

    var tables1 = $('#datatable-fixed-header').DataTable({
        dom: "Bfrtip",
        "order": [[3, "desc"], [4, 'desc']],
        columnDefs: [
           
            {
                "targets": 6,
                "className": "text-center",
            }
        ], language: {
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
                text: "<i class='fa fa-plus'></i> Nuevo Registro",
                className: "btn-sm",
                action: function (e, dt, node, config) {
                    window.location.href = urlaction + "/ActividadesEducativas/Actividades/Create"
                }
            },
            {
                text: "<i class='fa fa-copy'></i> Copy",
                extend: "copy",
                className: "btn-sm"
            },
            {
                text: "<i class='fa fa-file-excel-o'></i> Excel",
                extend: "csv",
                className: "btn-sm",
                title: 'Actividad educativa',
                exportOptions: {
                    columns: [0, 1, 2, 3, 4, 5, 6, 7]
                }
            },
            {
                text: "<i class='fa fa-file-excel-o'></i> Excel",
                extend: "excel",
                className: "btn-sm",
                title: 'Actividad educativa',
                exportOptions: {
                    columns: [0, 1, 2, 3, 4, 5, 6, 7]
                }
            },
            {
                text: "<i class='fa fa-file-pdf-o'></i> PDF",
                extend: "pdfHtml5",
                className: "btn-sm",
                title: 'Actividad educativa',
                exportOptions: {
                    columns: [0, 1, 2, 3, 4, 5, 6, 7]
                }
            },
            {
                text: "<i class='fa fa-print'></i> Print",
                extend: "print",
                className: "btn-sm",
                title: 'Actividad educativa',
                exportOptions: {
                    columns: [0, 1, 2, 3, 4, 5, 6, 7]
                }
            }
        ],
        select: true,
        initComplete: function () {
            RemoveProgressMessage();
        },
        columns: [
            //  {data: 'Id' },
            { data: 'Charla' },
            { data: 'Tema' },
            { data: 'facilitador' },


            {
                data: 'FechaActividad'
                , render: function (d) {
                    return moment(d).format("MM/DD/YYYY");
                }
            },
            { data: 'descHorario' },
            { data: 'modalidadvalor' },

            { data: 'Estatus' },
            //{
            //    data: 'FechaCreacion', render: function (d) {
            //        return moment(d).format("DD/MM/YYYY");
            //    }
            //},
            {
                data: 'Cantidad'
            },
            {
                data: 'Estatus',
                render: function (data, type, full) {
                    if (full.Estatus == "VALIDADA") {

                        var session = $("#session").val();

                        if (session == "AdministradorPalic") {
                            return '<a class="btn btn-primary btn-sm" href=' + urlaction + "/ActividadesEducativas/Actividades/edit/" + full.Id + '>' + 'Editar' + '</a> ' + '<a class="btn btn-default btn-sm" href=' + urlaction + "/ActividadesEducativas/Participantes/create/" + full.Id + '>' + 'Participantes' + '</a>'
                                +
                                '<a class="btn btn-success btn-sm " id="divEditar" style="margin-top:5px"  onclick="return Actualizar(' + full.Id + ')">Actualizar</a>';


                        }
                        else {
                            return '<a class="btn btn-primary btn-sm" href=' + urlaction + "/ActividadesEducativas/Actividades/edit/" + full.Id + '>' + 'Editar' + '</a> ' + '<a class="btn btn-default btn-sm" href=' + urlaction + "/ActividadesEducativas/Participantes/create/" + full.Id + '>' + 'Participantes' + '</a>';

                        }
                    }
                    else {
                        return '<a class="btn btn-primary btn-sm" href=' + urlaction + "/ActividadesEducativas/Actividades/edit/" + full.Id + '>' + 'Editar' + '</a> ' + '<a class="btn btn-default btn-sm" href=' + urlaction + "/ActividadesEducativas/Participantes/create/" + full.Id + '>' + 'Participantes' + '</a>';

                    }


                  
                }
            },

        ],

        "ajax": {
            "url": urlaction + "/ActividadesEducativas/Actividades/loaddata",
            "type": "GET",
            "dataSrc": ''
        }
    });
});
