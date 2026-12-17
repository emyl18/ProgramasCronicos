
function subirImagen(NoPrestador) {
    NoPrestador = $("#empresa").val();//NoPrestador || $('#searchBtn').attr("data-prestador");
    var ctd = 0;
    var formData = new FormData();

    $(".img-pendiente").each(function () {
        //console.warn(this);
        var secuencial = $(this).parent().parent().find(".secuencial-value").text();
        var cobertura = $(this).parent().parent().find(".cobertura-value").text();


        if (this.files.length > 0) {
            for (var i in this.files) {
                formData.append(secuencial + "-" + cobertura + "-" + ctd, this.files[i]);
                ctd++;
            }
            //formData.append(secuencial, this.files[0]);
        }
    });

    console.log(formData);

    if (ctd == 0) {
        new PNotify({
            title: 'Aviso',
            text: 'Debe almenos anexar una imagen a un registro para poder realizar este proceso.',
            type: 'warning',
        });

        window.instanceTable();
        return;
    }

    $.ajax({
        url: urlaction +"/Autorizaciones/ProcesarImagenReclamacion?NoPrestador=" + NoPrestador,
        method: "POST",
        data: formData,
        contentType: false,
        processData: false,
        success: function (response) {
            if (response.Message) {
                new PNotify({
                    title: 'Oh No!',
                    text: response.Message,
                    type: 'error',
                });

                window.instanceTable();
                return;
            }

            new PNotify({
                title: 'Aviso',
                text: "Proceso realizado exitosamente!",
                type: "success"
            });
            window.instanceTable();


        },
        error: function (err) {
            console.log(err);
        }
    });

}
$(document).ready(function () {

    //$('input[type="search"]').addClass("form-control input-sm derecha");
    // $('[aria-controls="datatable-fixed-header"]').addClass("form-control input-sm ");
    $('div.datatable-fixed-header_filter input').addClass('form-control input-sm ');
    //$('div.dataTables_filter input').focus();
    var table = null;

    function instanceTable() {
        if (table)
            table.destroy();

        table = $('#datatable-fixed-header').DataTable({
            // dom: "frtip",
            dom: '<"top"i>rt<"top"flp><"form-control input-sm">',
            data: [],
            paging: true,
            searching: false,
            columns: [
                { title: "Fecha", data: "fecha" },
                { title: "Afiliado", data: "afiliado" },
                { title: "A&ntilde;o", data: "anio" },
                { title: "Ramo", data: "ramo" },
                { title: "Secuencial", data: "secuencial" },
                { title: "Cobertura", data: "cobertura" },
                { title: "Descripción", data: "descripcion" },
                { title: "Imagenes Requeridas", data: "cant_imagenes" },
                { title: "imagen", data: "pic" },
            ],
            columnDefs: [
                {
                    targets: 7,
                    className: "dt-body-right",
                }
            ]
        });

        cargar();
    }

    instanceTable();

    $("#searchBtn").click(cargar);

    function cargar(e) {

        $("#subirBtn").prop("disabled", false);
        var noPrestador = $("#empresa").val();//$("#NoPrestadorValue").val();
        //$(e.target).attr("data-prestador", noPrestador);

        var url = urlaction +"/Autorizaciones/ListaReclamacionesImagen?NoPrestador=" + (noPrestador.length == 0 ? 0 : noPrestador);


        $.post(url, function (response) {
            if (response && response.length == 0) {

                new PNotify({
                    title: 'Aviso',
                    text: 'No existen reclamaciones pendientes asociadas al No. Prestador escrito.',
                    type: 'error'
                });
            }


            for (var x in response) {
                response[x].pic = "a";
            }

            if (table)
                table.destroy();

            //console.warn(response);

            table = $('#datatable-fixed-header').DataTable({
                //   dom: "frtip",


                data: response,
                paging: true,
                searching: true,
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
                columns: [
                    { title: "Fecha", data: "fecha" },
                    { title: "Afiliado", data: "afiliado" },
                    { title: "A&ntilde;o", data: "anio" },
                    { title: "Ramo", data: "ramo" },
                    { title: "Secuencial", data: "secuencial" },
                    { title: "Cobertura", data: "cobertura" },
                    { title: "Descripción", data: "descripcion" },
                    { title: "Imagenes Requeridas", data: "cant_imagenes" },
                    { title: "Imagen", defaultContent: "" },
                ],
                columnDefs: [
                    {
                        targets: 7,
                        className: "dt-body-right",
                    }
                ],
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
                createdRow: function (row, data, index) {
                    var SUBIR_IMAGEN_TEXT = "Subir Imagen";
                    var SUBMIT_WRAPPER = '<button class="img-pend-wrapper btn btn-next btn-fill btn-default btn-wd"><i class="fa fa-cloud-upload" aria-hidden="true"></i></button>';
                    var ELIMINAR_BUTTON = '<button class="img-pend-clear btn btn-next btn-fill btn-default btn-wd""><i style="color: darkred;" class="fa fa-arrows-alt" aria-hidden="true"></i></button>';
                    var INPUT_BUTTON = '<input multiple type="file" accept="image/png, image/jpeg, image/gif, image/jpeg, image/tiff" value="Anexar" class="img-pendiente"/>';
                    var secuencialCell = $(row).find("td:eq(4)");
                    var coberturaCell = $(row).find("td:eq(5)");

                    if (data.onBaseEnProceso)
                        $(row).find("td:eq(8)").html("En Proceso");
                    else {
                        $(row).find("td:eq(8)").html(SUBMIT_WRAPPER + ELIMINAR_BUTTON + INPUT_BUTTON);

                        var imgBtn = $(row).find("td:eq(8)").find(".img-pendiente");
                        var deleteBtn = $(row).find("td:eq(8)").find(".img-pend-clear");
                        var wrapper = $(row).find("td:eq(8)").find(".img-pend-wrapper");

                        imgBtn.css({
                            display: "none"
                        });

                        wrapper.tooltip({
                            placement: "top",
                            title: "Subir Imagen"
                        });

                        deleteBtn.click(function () {
                            imgBtn.val("");
                            imgBtn.change();
                            wrapper.tooltip('hide')
                                .removeAttr("data-original-title")
                                .attr("data-original-title", SUBIR_IMAGEN_TEXT);

                            $(this).tooltip('hide')
                                .blur()
                                .prop("disabled", true);

                        }).tooltip({
                            placement: "top",
                            title: "Limpiar"
                        });

                        deleteBtn.prop("disabled", true);

                        wrapper.click(function () {
                            imgBtn.click();
                        });

                        imgBtn.change(function () {
                            if (imgBtn[0].files.length == 0) {
                                wrapper.html('<i class="fa fa-cloud-upload" aria-hidden="true"></i>')
                                    .tooltip('hide')
                                    .blur()
                                    .removeAttr("data-original-title")
                                    .attr("data-original-title", SUBIR_IMAGEN_TEXT);

                                deleteBtn.prop("disabled", true);
                            }
                            else {

                                if (data.cant_imagenes != imgBtn[0].files.length) {
                                    new PNotify({
                                        title: 'Aviso',
                                        text: 'La cantidad de Imagenes seleciconadas debe ser: ' + data.cant_imagenes,
                                        type: 'warning'
                                    });
                                }
                                else {
                                    wrapper.html('<i style="color: green;" class="fa fa-check" aria-hidden="true"></i>')
                                        .tooltip('hide')
                                        .blur()
                                        .removeAttr("data-original-title")
                                        .attr("data-original-title", "No. Imagenes: " + imgBtn[0].files.length);

                                    deleteBtn.prop("disabled", false);
                                }

                                //wrapper.tooltip({
                                //    placement: "top",
                                //    title: "Subir Imagen"
                                //});
                            }
                        });

                        //console.warn(wrapper);
                    }



                    if (secuencialCell.length > 0) {
                        $(secuencialCell[0]).addClass("secuencial-value");
                        $(coberturaCell[0]).addClass("cobertura-value");
                    }
                }
            });


            $("#NoPrestadorValue").val("");


        });
    };

    window.instanceTable = instanceTable;

});
