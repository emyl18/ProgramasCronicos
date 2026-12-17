var cont = 0;

function printpage() {
    $("<iframe>")                             // create a new iframe element
        .hide()                               // make it invisible
        .attr("src", urlaction +"/Programas/printReceta?ID=" + $("#numeroAutorizacion").html())
        .appendTo("body");                    // add iframe to the DOM to cause it to load the page
}



function llenarMedimacmentos(cobertura, descripcion, Frecuencia, Dosis, Dia, UsoContinuo, tipo) {
    var stopp = false;
    var salir = false;
    var frecuencia = 1;
    //  var cont = 0;
    debugger
    DisplayProgressMessage();
    //console.log(update);

    $('#datatable-fixed-header tbody tr').each(function () {
        var $tds = $(this).find('td');

        if ($tds.eq(1).text() == descripcion) {
            $("#" + this.id).effect("highlight", { color: "#f1e38e" }, 2000);
            salir = true;
            RemoveProgressMessage();
            //$('div.dataTables_filter input').select();
            //$('div.dataTables_filter input').focus();
            return false;
        }
    });

    if (salir == false) {

        return $.getJSON(urlaction +"/programas/VALIDA_AFILIADO_MEDICAMENTO", {
            plastico: $("#lbafiliado").html(), programa: $("#hfprograma").val(), cobertura: cobertura
        }, function (data) {
            //  console.log(data.errMsg);
            if (data.errMsg != "OK") {
                stopp = false;

                //if (update == "S") {
                //    element.value = $("#tr" + row + "cant").val();
                //}
                RemoveProgressMessage();
                alertify.alert('MAPFRE SALUD ARS', data.errMsg, function () {
                    $('div.dataTables_filter input').select();
                    $('div.dataTables_filter input').focus();
                });
                return false;
            }
            cont++;
            //var command = "onchange='return detallecoberturas(" + $.trim(cobertura) + ",\"" + $.trim(descripcion) + "\",\"S\"," + cont + ",this);'";
            //command = $.trim(command);


            var r = '<tr id="tr' + cont + 'id" class="highlight"><td class="cobertura-cell" data-cobertura="' + cobertura + '">' + cobertura + '</td><td class="descripcion-cell">' + descripcion + '</td>' +

                '<td id="tr' + cobertura + 'tdf" class="frecuencia tright"  >' +
                '<select style="width:120px" class="form-control" id="dboFrecuencia"> <option value="">Seleccione...</option><option value="1">Cada 12 horas</option><option value="2">Cada 24 horas</option> <option value="3">Cada 4 horas</option>' +
                '<option value="4">Cada 6 horas</option><option value="5">Cada 8 horas</option><option value="6">Cena</option><option value="7">Comida</option></select>' +
                '</td>' +

                '<td id="tr' + cobertura + 'tdr" class="tright treclamado"  >' +
                '<input id="txtDosis' + cobertura + '" type="number" max="3" min="0" value="0" />'
                + '</td>' +
                '<td id="tr' + cobertura + 'tdp" class="tright tpagado">' +
                '<input id="txtDia' + cobertura + '" type="number" max="30" min="1" value="30" />' +
                '</td>' +
                '<td id="tr' + cobertura + 'tdd" class="tright tdiferencia" >' +
                '<select  class="form-control" id="dboUsocontinuo" ><option  value="">Seleccione...</option><option value="0">1 Mes</option><option value="2">2 Meses</option><option value="3">3 Meses</option><option value="4">4 Meses</option>' +
                '</td> ' +
                '<td class="porciento-cell"  style="display:none">0</td>' +
                '<td><a class="del" href="javascript:void(0)" onclick="eliminar(' + cont + ')" title="Eliminar"><i class="fa fa-trash" style="font-size: x-large;"></i></a><input id="txtTipo" type="text" style="display:none" style="width:30px" value="' + tipo + '" /></td>';

            r += '</tr>';

            var rows = $(r);
            rows.hide();
            $("#datatable-fixed-header tbody").append(rows);
            rows.fadeIn("slow");
            rows.effect("highlight", {
                color: "#f1e38e"
            }, 2000);

            computat();

            stopp = false
            RemoveProgressMessage();

            var x = 0;
            $('#datatable-fixed-header > tbody  > tr').each(function () {
                var $tds = $(this).find('td');
                if ($tds.eq(0).text() == cobertura) {
                    //   alert(Dia);
                    $tds.find("#dboFrecuencia").val(Frecuencia);
                    $tds.find("#txtDosis" + cobertura).val(Dosis);
                    $tds.find("#txtDia" + cobertura).val(Dia);
                    $tds.find("#dboUsocontinuo").val(UsoContinuo);
                }
                x++;
            });

            return true;
        });
    }
}

function validaDosis(e) {
    //  debugger
    if (accounting.parse($("#txtDosis" + e).val()) == 0) {
        new PNotify({
            title: 'Aviso',
            text: 'El valor de la dosis deber ser: mayor de 0 y menor de ' + $("#txtDosis" + e).attr('max'),
            type: 'warning'
        });

    }

    if (accounting.parse($("#txtDosis" + e).val()) > accounting.parse($("#txtDosis" + e).attr('max'))) {
        //   e.preventDefault();
        $("#txtDosis" + e).val($("#txtDosis" + e).attr('max'));
        new PNotify({
            title: 'Aviso',
            text: 'El valor de la dosis deber ser: mayor de 0 y menor de ' + $("#txtDosis" + e).attr('max'),
            type: 'warning'
        });
    }
}

function validaDias(e) {
    debugger
    if (accounting.parse($("#txtDia" + e).val()) > accounting.parse($("#txtDia" + e).attr('max'))) {
        //   e.preventDefault();
        $("#txtDia" + e).val($("#txtDia" + e).attr('max'));
        new PNotify({
            title: 'Aviso',
            text: 'El valor de los dias deber ser: mayor de 0 y menor de 30 ',
            type: 'warning'
        });
    }
}


function detallecoberturas(cobertura, descripcion, tipo, dosis, principiosActivo) { //***
    var stopp = false;
    var salir = false;
    var frecuencia = 1;
    var cont = 0;
    DisplayProgressMessage();
    //console.log(update);

    $('#datatable-fixed-header tbody tr').each(function () {
        var $tds = $(this).find('td');

        if ($tds.eq(1).text() == descripcion) {
            $("#" + this.id).effect("highlight", { color: "#f1e38e" }, 2000);
            salir = true;
            RemoveProgressMessage();
            //$('div.dataTables_filter input').select();
            //$('div.dataTables_filter input').focus();
            return false;
        }
        cont++;
    });

    if (salir == false) {

        return $.getJSON(urlaction +"/programas/VALIDA_AFILIADO_MEDICAMENTO", {
            plastico: $("#hcdperson").val(), programa: $("#hfprograma").val(), cobertura: cobertura, tipo: tipo
        }
            , function (data) {
                if (data.errMsg != "OK") {
                    stopp = false;

                    //if (update == "S") {
                    //    element.value = $("#tr" + row + "cant").val();
                    //}
                    RemoveProgressMessage();
                    alertify.alert('MAPFRE SALUD ARS ', data.errMsg, function () {
                        $('div.dataTables_filter input').select();
                        $('div.dataTables_filter input').focus();
                    });
                    return false;
                }

                var command = "onchange='return detallecoberturas(" + $.trim(cobertura) + ",\"" + $.trim(descripcion) + "\",\"S\"," + cont + ",this);'";
                command = $.trim(command);



                var r = '<tr id="tr' + cont + 'id" class="highlight"><td class="cobertura-cell" data-cobertura="' + cobertura + '">' + cobertura + '</td><td class="descripcion-cell">' + descripcion + '</td>' +

                    '<td id="tr' + cobertura + 'tdf" class="frecuencia tright"  >' +
                    '<select style="width:120px" class="form-control" id="dboFrecuencia"> <option value="">Seleccione...</option><option value="1">Cada 12 horas</option><option value="2">Cada 24 horas</option> <option value="3">Cada 4 horas</option>' +
                    '<option value="4">Cada 6 horas</option><option value="5">Cada 8 horas</option><option value="6">Cena</option><option value="7">Comida</option></select>' +
                    '</td>' +

                    '<td id="tr' + cobertura + 'tdr" class="tright treclamado"  >' +
                    '<input id="txtDosis' + cobertura + '"  type="number" max="' + dosis + '" min="1" value="0" class="equipCatValidation" onchange="validaDosis(' + cobertura + ')" /><input id="txtPrincipioactivo" style="display:none" type="number" value="' + principiosActivo + '" />'
                    + '</td>' +
                    '<td id="tr' + cobertura + 'tdp" class="tright tpagado">' +
                    '<input id="txtDia' + cobertura + '" type="number" max="30" min="1" value="30" onchange="validaDias(' + cobertura + ')"/>' +
                    '</td>' +
                    '<td id="tr' + cobertura + 'tdd" class="tright tdiferencia" >' +
                    '<select style="width:120px" class="form-control" id="dboUsocontinuo" ><option  value="">Seleccione...</option><option value="0">1 Mes</option><option value="2">2 Meses</option><option value="3">3 Meses</option><option value="4">4 Meses</option>' +
                    '</td> ' +
                    '<td class="porciento-cell"  style="display:none">0</td>' +
                    '<td><a class="del" href="javascript:void(0)" onclick="eliminar(' + cont + ')" title="Eliminar"><i class="fa fa-trash" style="font-size: x-large;"></i></a><input id="txtTipo" type="text" style="display:none" style="width:30px" value="' + tipo + '" /> </td>';

                r += '</tr>';

                var rows = $(r);
                rows.hide();
                $("#datatable-fixed-header tbody").append(rows);
                rows.fadeIn("slow");
                rows.effect("highlight", {
                    color: "#f1e38e"
                }, 2000);
                //}
                computat();

                stopp = false
                //$("html, body").animate({ scrollTop: $(document).height() - $(window).height() });
                //$('div.dataTables_filter input').select();
                //$('div.dataTables_filter input').focus();
                RemoveProgressMessage();
                cont++;
                return true;
            });
    }
}

function Cprocesar() {
    var salir = false;
    var tbody = $('#datatable-fixed-header tbody');
    if (tbody.children().length == 0) {

        new PNotify({
            title: 'Aviso',
            text: 'Debe introducir al menos un medicamento',
            type: 'warning'
        });
        return false;
    }

    var x = 0;
    $('#datatable-fixed-header tbody tr').each(function () {
        var $tds = $(this).find('td');


        if ($tds.find("#dboFrecuencia option:selected").text() == "Seleccione...") {
            $("#" + this.id).effect("highlight", { color: "#f1e38e" }, 2000);
            salir = true;
            RemoveProgressMessage();
            new PNotify({
                title: 'Aviso',
                text: 'Debe seleccionar la frecuencia',
                type: 'warning'
            });


            return false;
        }

        if ($tds.find("#txtDosis" + x).val() < 1 || $tds.find("#txtDosis" + x).val() > $tds.find("#txtDosis" + x).attr('max')) {
            $("#" + this.id).effect("highlight", { color: "#f1e38e" }, 2000);
            salir = true;
            RemoveProgressMessage();
            new PNotify({
                title: 'Aviso',
                text: 'El valor de la dosis deber ser: mayor de 0 y menor de ' + $tds.find("#txtDosis" + x).attr('max'),
                type: 'warning'
            });
            return false;
        }

        if ($tds.find("#txtDia" + x).val() < 1 || $tds.find("#txtDia" + x).val() > 30) {
            $("#" + this.id).effect("highlight", { color: "#f1e38e" }, 2000);
            salir = true;
            RemoveProgressMessage();
            new PNotify({
                title: 'Aviso',
                text: 'El valor de los dias deber ser: mayor de 0 y menor de 30 ',
                type: 'warning'
            });


            return false;
        }

        if ($tds.find("#dboUsocontinuo option:selected").text() == "Seleccione...") {
            $("#" + this.id).effect("highlight", { color: "#f1e38e" }, 2000);
            salir = true;
            RemoveProgressMessage();
            new PNotify({
                title: 'Aviso',
                text: 'Debe seleccionar el uso continuo',
                type: 'warning'
            });

            return false;
        }
        x++;
    });

    if (salir == false) {
        procesar();
        //$('#DiagnosticoModalCenter').modal();
    }


}

function Dprocesar() {
    var Diagnostico = '';
    $("#autorizar-btn").attr("disabled", true);
    if ($("#txtTel").val().length < 14) {
        alertify.alert('MAPFRE SALUD ARS', "Indique el telefono del afiliado");
        $("#txtTel").focus();
        $("#autorizar-btn").attr("disabled", false);
        return false;
    }

    if ($("#hfPluri").val() != "0") {
        $('#tb_Dignosticos > tbody  > tr').each(function () {
            if (Diagnostico == '') {
                Diagnostico = this.id;
            }
            else {
                Diagnostico += ';' + this.id;
            }
        });

        var DiagnosticoPrincipal = $('input[type=radio]:checked', '#tb_Dignosticos').val();
        if (DiagnosticoPrincipal == null) {
            $("#autorizar-btn").attr("disabled", false);
            alertify.alert('MAPFRE SALUD ARS', "Debe seleccionar el diagnosticos principal.", function () {
                $('div.dataTables_filter input').select();
                $('div.dataTables_filter input').focus();
            });
        }
        else if (Diagnostico != '') {
            procesar($("#txtTel").val(), Diagnostico, DiagnosticoPrincipal);
            $('#DiagnosticoModalCenter').modal('hide');
        }
        else {
            $("#autorizar-btn").attr("disabled", false);
            alertify.alert('MAPFRE SALUD ARS', "Debe seleccionar los diagnosticos.", function () {
                $('div.dataTables_filter input').select();
                $('div.dataTables_filter input').focus();
            });
        }
    } else {
        procesar($("#txtTel").val());
        $('#DiagnosticoModalCenter').modal('hide');
    }
}

function limpiarGrid() {
    $('#datatable-fixed-header tbody tr').each(function () {
        $(this).remove();



    });
}

function printreceta(ID) {
    window.open(urlaction +"/Programas/printReceta?ID=" + ID, '_blank');


}

function procesar() {

    $("#autorizar-btn").attr("disabled", true);
    $("#autorizar-btn").prop("disabled", true);
    var coberturas = '';
    var Frecuencias = '';

    debugger
    var obj = {};
    obj.ID = $("#idReceta").val();
    obj.Afiliado = $("#hnombre").val();;
    obj.Plastico = $("#lbafiliado").html();
    // Programa= $("#hfprograma").val();
    obj.Cedula = $("#txtcedula2").val();
    obj.CDPerson = $("#hcdperson").val();
    obj.comentario = $("#txtcomentario").val();
    obj.Cod_Estatus = $("#dboEstatus option:selected").val();
    obj.Fecha_Fin = $("#fechahasta").val();
    //  $("#dboEstatus option: selected").val();
    obj.Detalle = [];
    var x = 0;
    $('#datatable-fixed-header > tbody  > tr').each(function () {
        var $tds = $(this).find('td');
        obj.Detalle.push({
            MedicamentoId: $tds.eq(0).text(),
            MedicamentoNombre: $tds.eq(1).text(),
            Frecuencia: $tds.find("#dboFrecuencia option:selected").val(),
            Dosis: $tds.find("#txtDosis" + $tds.eq(0).text()).val(),
            Dia: $tds.find("#txtDia" + $tds.eq(0).text()).val(),
            UsoContinuo: $tds.find("#dboUsocontinuo option:selected").val(),
            Tipo: $tds.find("#txtTipo").val()
        });
        x++;
    });

    var requestUrl = urlaction +'/Programas/GuardarReceta';

    $.ajax({
        url: requestUrl,
        method: "POST",
        data: obj,
        success: function (response) {
            limpiarGrid();
            $("#numeroAutorizacion").html(response);
            $("#autorizar-btn").attr("disabled", false);
            $("#autorizar-btn").prop("disabled", false);
            $('#exampleModalCenter').modal('show', {
                backdrop: 'static',
                keyboard: false
            });
            //printreceta(response)
            //new PNotify({ title: 'Aviso', text: 'Receta guardada exitosamente.', type: 'success' });
        },
        error: function (request, status, error, data) {
            //debugger
            //var s = status;
            //var e = error;
            //var d = data;
            //alert(request.responseText);
            $("#autorizar-btn").attr("disabled", false);
            $("#autorizar-btn").prop("disabled", false);
            new PNotify({ title: 'Aviso', text: request.responseText, type: 'error' });

        }
    });











}

function eliminar(cobertura) {
    var result = confirm("¿Esta seguro que desea eliminar esta cobertura?");
    if (result == false) {
        return;
    }
    $("#tr" + cobertura + "id").hide('slow', function () {
        var coberturaItem = $("#tr" + cobertura + "id");

        var cob = coberturaItem.find(".cobertura-cell").text();

        coberturaItem.remove();

        if (window.DentagramaController) {

            var dentagramas = $('#modalDentagrama').data("dentagramas");

            if (dentagramas.splice) {
                for (var i in dentagramas) {
                    if (dentagramas[i].cobertura == cob) {
                        dentagramas.splice(i, 1);
                        break;
                    }
                }
            }
        }
        computat();
    });

    //$('div.dataTables_filter input').select();
    //$('div.dataTables_filter input').focus();
}

function computat() {
    var rowc = 0;
    var rec = 0;
    var pag = 0;
    var dif = 0;

    $(".treclamado").each(function () {
        rec += accounting.parse($(this).text());
    });
    $(".tpagado").each(function () {
        pag += accounting.parse($(this).text());
    });
    $(".tdiferencia").each(function () {
        dif += accounting.parse($(this).text());
    });

    // $('#totalc').text(rowc);
    $('#totalr').text(accounting.formatNumber(rec.toFixed(2), 2));
    $('#totalp').text(accounting.formatNumber(pag.toFixed(2), 2));
    $('#totald').text(accounting.formatNumber(dif.toFixed(2), 2))
}

function deleteRow(id) {
    $("table#tb_Dignosticos tr#" + id).remove();
}

$(document).ready(function () {
    DisplayProgressMessage();



    $("select[name='ddlDiagnosticos2']").change(function (e) {

        return $.getJSON(urlaction +"/programas/VALIDA_AFILIADO_DIAGNOSTICO", {
            plastico: $("#lbafiliado").html(), diagnostico: $('#ddlDiagnosticos2').val()
        }
            , function (data) {
                if (data.errCode != "00") {
                    alertify.alert('MAPFRE SALUD ARS', data.errMsg);
                    return false;
                }
                else {
                    var markup = "<tr id='" + $('#ddlDiagnosticos2').val() + "'><td  style='width: 95%;'>" + $('#ddlDiagnosticos2 option:selected').html() + "</td><td style='text-align:center;'><input type='radio' name='gender' id='rd" + $('#ddlDiagnosticos2').val() + "' value='" + $('#ddlDiagnosticos2').val() + "'></td><td  style='width:5%;'><a href='#' onclick='deleteRow(\"" + $('#ddlDiagnosticos2').val() + "\")'><span class='glyphicon glyphicon-remove' aria-hidden='true'></span></></td></tr>";
                    $("#tb_Dignosticos").append(markup);
                }
            });
    });


    $("#tb_Dignosticos td delete").click(function () {
        $(this).parent().parent().parent().fadeTo(400, 0, function () {
            $(this).remove();
        });
        return false;
    });

    var tables1 = $('#datatable-fixed-cobertura').DataTable({
        dom: "frtip",
        fixedHeader: true,
        "scrollY": "200px",
        "scrollCollapse": true,
        "paging": false,
        order: [[1, "asc"]],
        "language": {
            "sProcessing": "Procesando...",
            "sLengthMenu": "Mostrar _MENU_ registros",
            "sZeroRecords": "No se encontraron resultados",
            "sEmptyTable": "Ningún dato disponible en esta tabla",
            "sInfo": "",
            "sInfoEmpty": "",
            "sInfoFiltered": "",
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
        //  select: true,
        columns: [
            { data: 'ID' },
            { data: 'Descripcion' }
        ],
        "ajax": {
            "url": urlaction +"/Programas/ListaMedicamento?cdperson=" + $("#hcdperson").val(),
            "type": "GET",
            "dataSrc": '',
            //success: function (data) {
            //   debugger
            //    if (data[0] == null) {
            //        new PNotify({ title: 'Aviso', text: 'Este afiliado no aplica para la creación de receta.', type: 'waring' });

            //       //    document.getElementById("autorizar-btn").disabled = true;
            //        $("#autorizar-btn").attr('disabled', 'disabled');
            //        $("#lblError").text('Este afiliado no aplica para la creación de receta.');
            //    }
            //    else {

            //        $("#autorizar-btn").removeAttr('disabled');
            //        $("#lblError").text('');
            //    }

            //},
            error: function () {
                RemoveProgressMessage();
                //alertify.alert('Error');
            }
        }
        ,
        "initComplete": function (settings, json) {

            if (json[0] == null) {
                //  new PNotify({ title: 'Aviso', text: 'Este afiliado no aplica para la creación de receta.', type: 'waring' });
                $("#divAviso").removeClass("ocultar");
                $("#autorizar-btn").attr('disabled', 'disabled');
                $("#lblError").text('Este afiliado no aplica para la creación de receta.');
                RemoveProgressMessage();
            }
            else {
                $("#divAviso").addClass("ocultar");
                $("#autorizar-btn").removeAttr('disabled');
                $("#lblError").text('');
                RemoveProgressMessage();
            }
        }

    });

    var tables2 = $('#datatable-fixed-farmacia').DataTable({
        dom: "rtip",
        fixedHeader: true,
        "scrollY": "200px",
        "scrollCollapse": true,
        "paging": false,
        order: [[0, "asc"]],
        "language": {
            "sProcessing": "Procesando...",
            "sLengthMenu": "Mostrar _MENU_ registros",
            "sZeroRecords": "No se encontraron resultados",
            "sEmptyTable": "Ningún dato disponible en esta tabla",
            "sInfo": "",
            "sInfoEmpty": "",
            "sInfoFiltered": "",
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
        //  select: true,
        columns: [
            //  { data: 'codigo' },
            { data: 'Descripcion' }
        ],
        "ajax": {
            "url": urlaction +"/Programas/ListaFarmacia",
            "type": "GET",
            "dataSrc": '',
            error: function () {
                RemoveProgressMessage();
                //alertify.alert('Error');
            }
        }
    });
    // RemoveProgressMessage();
    $('#datatable-fixed-cobertura tbody').on('click', 'tr', function () {
        debugger;
        var id = $("#idReceta").val();


        var rowindex = $('#datatable-fixed-cobertura').DataTable().row(this).index();
        var cobertura = $('#datatable-fixed-cobertura').DataTable().rows(rowindex).data()[0].ID;
        var Tipo = $('#datatable-fixed-cobertura').DataTable().rows(rowindex).data()[0].Tipo;
        var descripcion = $('#datatable-fixed-cobertura').DataTable().rows(rowindex).data()[0].Descripcion;
        var dosis = $('#datatable-fixed-cobertura').DataTable().rows(rowindex).data()[0].Dosis;
        var principiosActivo = $('#datatable-fixed-cobertura').DataTable().rows(rowindex).data()[0].principiosActivo;
        var salir = false;
        //si es update no permitas agregar
        if (id != null && id != 0) {
            salir = true;
            RemoveProgressMessage();
            new PNotify({ title: 'Aviso', text: 'Acción no permitida.', type: 'warning' });
            return false;
        }
        $('#datatable-fixed-header tbody tr').each(function () {
            var $tds = $(this).find('td');

            console.log('1-' + $tds.find("#txtPrincipioactivo").val());
            console.log('2-' + principiosActivo);

            if (accounting.parse($tds.find("#txtPrincipioactivo").val()) == accounting.parse(principiosActivo)) {
                $("#" + this.id).effect("highlight", { color: "#f1e38e" }, 2000);
                salir = true;
                RemoveProgressMessage();
                //$('div.dataTables_filter input').select();
                //$('div.dataTables_filter input').focus();
                return false;
            }
        });
        if (!salir)
            detallecoberturas(cobertura, descripcion, Tipo, dosis, principiosActivo);
    });

    $('div.dataTables_filter input').bind('keyup', function (e) {
     
        var keycode = (e.keyCode ? e.keyCode : e.which);
        if (keycode == 13 && $('#datatable-fixed-cobertura').DataTable().page.info().recordsDisplay == 1) {
            var coberura = $('#datatable-fixed-cobertura').DataTable().rows({ page: 'current' }).data()[0].ID;
            var Tipo = $('#datatable-fixed-cobertura').DataTable().rows(rowindex).data()[0].Tipo;
            var descripcion = $('#datatable-fixed-cobertura').DataTable().rows({ page: 'current' }).data()[0].Descripcion;
            var dosis = $('#datatable-fixed-cobertura').DataTable().rows(rowindex).data()[0].dosis;
            var principiosActivo = $('#datatable-fixed-cobertura').DataTable().rows(rowindex).data()[0].principiosActivo;

            $('#datatable-fixed-header tbody tr').each(function () {
                var $tds = $(this).find('td');

                if (accounting.parse($tds.find("#txtPrincipioactivo").val()) == accounting.parse(principiosActivo)) {
                    $("#" + this.id).effect("highlight", { color: "#f1e38e" }, 2000);
                    // salir = true;
                    RemoveProgressMessage();
                    //$('div.dataTables_filter input').select();
                    //$('div.dataTables_filter input').focus();
                    return false;
                }
            });

            detallecoberturas(cobertura, descripcion, Tipo, dosis, principiosActivo);
            return false;
        }
    });

    //llenando la receta
    // debugger
    var estatus = $("#Cod_estatus").val();

    $("#dboEstatus > option").each(function () {
        if (this.value == estatus) {
            $(this).prop('selected', true);
            // alert(this.text + ' ' + this.value);
        }

    });
    var comentario = $("#comentario").val();

    if (comentario != null) {
        $("#txtcomentario").val(comentario);
    }

    var idr = $("#idReceta").val();
    if (idr != null && idr != 0) {
        $("#autorizar-btn").text("Actualizar");
    }
    else {
        $("#autorizar-btn").text("Crear");
    }
    
    var medicamentos = JSON.parse( $("#medicamentos").val());
    if (medicamentos != null) {
        $(medicamentos).each(function (index, value) {
            DisplayProgressMessage();
            llenarMedimacmentos(medicamentos[index].MedicamentoId, medicamentos[index].MedicamentoNombre, medicamentos[index].Frecuencia, medicamentos[index].Dosis, medicamentos[index].Dia, medicamentos[index].UsoContinuo, medicamentos[index].Tipo);
            RemoveProgressMessage();


        });



        $('.equipCatValidation').change(function (e) {
            debugger
            if ($(this).val() > $(this).attr('max')
                && e.keyCode !== 46 // keycode for delete
                && e.keyCode !== 8 // keycode for backspace
            ) {
                e.preventDefault();
                $(this).val($(this).attr('max'));
            }
        });

    }
    $('#fechahasta').datepicker({
        dateFormat: "dd/mm/yy",
        changeMonth: true,
        changeYear: true,
        yearRange: "1:+10",
        //onSelect: function (dateText) {
        //    alert("Selected date: " + dateText + "; input's current value: " + this.value);
        //    alert($("#fechahasta").val());
        //}
    });



});