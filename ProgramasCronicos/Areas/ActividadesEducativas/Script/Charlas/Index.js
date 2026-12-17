

    $(document).ready(function() {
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
    columnDefs: [ {
        "targets": 2,
    "data": null,
    "defaultContent": "<button>Click!</button>"
                  }],
    language: {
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
        window.location.href = urlaction + "/ActividadesEducativas/Charlas/Create"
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
                    }
    ],
    select: true,
    //   data: datas.rows,
    initComplete : function (){
        RemoveProgressMessage();
                  },
    columns: [
    {data: 'Id' },
                    //{data: 'DescripcionPrograma' },
    {data: 'Descripcion' },
    {data: 'Estatus' }
    ],
    createdRow: function (row, data, index) {

                    var rowJq = $(row);

    rowJq.attr("data-toggle", "tooltip").attr("data-placement", "top").attr("title", "Click para ir al registro.").tooltip();

    rowJq.dblclick(function () {
        //$('#detallesModal').modal('show')
        //return;

        window.location.href = urlaction + "/ActividadesEducativas/Charlas/edit/" + data.Id ;



                    });
                },
    "ajax": {
        "url": urlaction + "/ActividadesEducativas/Charlas/loaddata",
    "type": "GET",
    "dataSrc": ''
                  }
                      });

    $('#datatable-fixed-header tbody').on('click', 'tr', function () {
                  var data = tables1.row(this).data();
        window.location.href = urlaction + "/ActividadesEducativas/Charlas/edit/" + data.Id;
              });
      });


