var cont = 0;

function printpage() {
    if ($("#hfPluri").val() != "0") {
        $("<iframe>")                             // create a new iframe element
            .hide()                               // make it invisible
            .attr("src", urlaction + "/Autorizaciones/printfactPluri?reclamacion=" + $("#numeroAutorizacion").html())
            .appendTo("body");

    }
    else {
        if ($("#hfCapitado").val() != "0") {
            debugger
            $("<iframe>")                             // create a new iframe element
                .hide()                               // make it invisible
                .attr("src", urlaction + "/Autorizaciones/printfactCapitado?reclamacion=" + $("#numeroAutorizacion").html())
                .appendTo("body");

        }
        else {

            $("<iframe>")                             // create a new iframe element
                .hide()                               // make it invisible
                .attr("src", urlaction + "/Autorizaciones/printfact?reclamacion=" + $("#numeroAutorizacion").html())
                .appendTo("body");                    // add iframe to the DOM to cause it to load the page
        }
    }
}




function setValor(valor, cobertura) {
    debugger
    var tele = "";
    $("#txttele").val(valor);
    $('#datatable-fixed-header > tbody  > tr').each(function () {
        var $tds = $(this).find('td');
        if (tele == '') {
            if (cobertura == $tds.eq(0).text()) {
                $tds.eq(9).text(valor);
                //alert($tds.eq(11).text());
            }

        }

    });

    $("#txtvalor").val("");
}

function setAspecto(Aspecto, Tema) {

    $("#txtAspecto").val(Aspecto);
    $('#lblTema').text(Tema);


}

function calcular(id, valor, cobertura) {


    const selectElement = document.querySelector("#tr" + id + "c");

    debugger
    if (selectElement.value > 2000) {
        selectElement.value = 2000
    }
    if (cobertura == 1131) {
        if (selectElement.value > 5) {
            selectElement.value = 5
        }
    }



    $("#tr" + id + "cant").val(selectElement.value);

    accounting.formatNumber((selectElement.value * valor).toFixed(2), 2);

    $("#tr" + id + "tdp").text(accounting.formatNumber((selectElement.value * valor).toFixed(2), 2));

    //selectElement.addEventListener('change', (event) => {
    //    //const resultado = document.querySelector(".tpagado");
    //    //resultado.textContent = `${event.target.value * valor}`;

    //    alert($("#tr" + id + "tdp").text());
    //    $("#tr" + id + "tdp").text(`${event.target.value * valor}`);
    //});
    computat();
}

function calcular2(id, cobertura, limite) {


    const selectElement = document.querySelector("#tr" + id + "p");
    const cantidad = document.querySelector("#tr" + id + "c");
    if (limite > 0 && limite > selectElement.max) {
        selectElement.max = accounting.formatNumber((limite).toFixed(2), 2);
    }

    debugger
    //if (selectElement.value > limite && limite>0) {
    //    selectElement.value = accounting.formatNumber((0).toFixed(2), 2)
    //}
    //if (limite == 0 && (parseFloat(selectElement.value) > parseFloat( selectElement.max))) {
    //    selectElement.value = selectElement.max
    //}
    $("#tr" + id + "cant").val(cantidad.value);
    $("#tr" + id + "pre").val(selectElement.value);

    var total = (selectElement.value * cantidad.value).toFixed(2);
    if (total > limite && cobertura != 997745) {
        alertify.alert('MAPFRE SALUD ARS', "El monto de la cobertura excede el monto permitido.");
        selectElement.value = 0;

    }
    if (cobertura == 997745) {
        if (selectElement.value > selectElement.max) {
            selectElement.value = selectElement.max;
        }
    }

    $("#tr" + id + "tdd").text(accounting.formatNumber((selectElement.value * cantidad.value).toFixed(2), 2));
    computat2();
}



function detallecoberturas(cobertura, descripcion, Es_Adicional, servicio, agrupador, limite) {
    var stopp = false;
    var salir = false;
    var frecuencia = 1;
    //  var cont = 0;
    DisplayProgressMessage();
    //console.log(update);

    var mostrar = 0;
    $('#datatable-fixed-header tbody tr').each(function () {
        var $tds = $(this).find('td');
        var v1 = $tds.eq(2).text();
        var v4 = $tds.eq(3).text();
        var v3 = $tds.eq(4).text();
        var v4 = $tds.eq(5).text();
        var v5 = $tds.eq(8).text();
        var v6 = $tds.eq(7).text().trim();
        debugger
        if ($tds.eq(8).text().trim() != servicio) {
            mostrar = mostrar + 1;

            RemoveProgressMessage();

            alertify.alert('MAPFRE SALUD ARS', "Debe crear otra autorización para esta cobertura");


            salir = true;



            return false;
        }

        if ($tds.eq(7).text().trim() != Es_Adicional) {
            mostrar = mostrar + 1;

            RemoveProgressMessage();
            if (mostrar >= 1) {
                if (Es_Adicional == "S") {
                    alertify.alert('MAPFRE SALUD ARS', "La cobertura adicional " + cobertura + " y las demás coberturas no pueden estar en la misma autorización");
                }
                else {
                    alertify.alert('MAPFRE SALUD ARS', "Existen coberturas adicionales agregadas a la lista. La cobertura no adicional " + cobertura + " y las demás coberturas no pueden estar en la misma autorización");
                }

                salir = true;
                RemoveProgressMessage();
            }

            return false;
        }

    });

    $('#datatable-fixed-header tbody tr').each(function () {
        var $tds = $(this).find('td');

        if ($tds.eq(0).text() == cobertura) {
            $("#" + this.id).effect("highlight", { color: "#f1e38e" }, 2000);
            salir = true;
            RemoveProgressMessage();
            $('div.dataTables_filter input').select();
            $('div.dataTables_filter input').focus();
            return false;
        }
        if (($tds.eq(0).text() == 9066418 || $tds.eq(0).text() == 9066435) && mostrar == 0) {

            mostrar = mostrar + 1;
            RemoveProgressMessage();
            if (mostrar >= 1) {
                alertify.alert('MAPFRE SALUD ARS', "La cobertura 9066418 y la cobertura 9066435 no pueden estar en la misma autorización");
                salir = true;
                RemoveProgressMessage();
            }

            return false;
        }
    });



    if (salir == false) {

        return $.getJSON(urlaction + "/Programas/VALIDA_AFILIADO_COBERTURA", {
            plastico: $("#lbafiliado").html(), programa: $("#hfprograma").val(), cobertura: cobertura, ind_capitado: $("#hfCapitado").val(), es_adicional: Es_Adicional
        }
            , function (data) {
                debugger
                if (data.errCode != "0") {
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

                debugger
                if (data.ind_telemedicina == "S") {
                    $("#txtvalor").val(cobertura);
                    $("#txttele").val("");
                    //Mostrar dialogo con valores de telemedicina
                    $("#telemedicinaModal").modal("show");
                }

                if (cobertura == 9066418 || cobertura == 9066435) {


                    $("#txtvalorCobertura").val(cobertura);
                    // $("#txttele").val("");
                    //Mostrar dialogo con valores de telemedicina
                    $("#CoberturaEdModal").modal("show");

                }




                cont++;
                $("#txtrow").val(cont);
                $("#txtrow2").val(cont);
                var command = "onchange='return detallecoberturas(" + $.trim(cobertura) + ",\"" + $.trim(descripcion) + "\",\"S\"," + cont + ",this);'";
                command = $.trim(command);

                var dienteImg = 'Content/diente_icono.png")';
                if ($("#hfprecio").val() == "S") {
                    $("#colPrecio").attr("style", "");
                }
                else {
                    /*     $("#colPrecio").attr("style", "display:none");*/
                }

                var r = '';
                if ($("#hfCapitado").val() > 0 && Es_Adicional == "N") {
                    if (cobertura == 997745) {
                        if ($("#hfprecio").val() == "S" && (agrupador == 34 || agrupador == 48)) {
                            r = '<tr id="tr' + cont + 'id" class="highlight"><td class="cobertura-cell" data-cobertura="' + cobertura + '">' + cobertura + '</td><td class="descripcion-cell">' + descripcion + '</td>' +
                                '<td class="cantidad-cell"><input id="tr' + cont + 'cant" type="hidden" value="1"  /><input id="tr' + cont + 'c"  type="number" min=1 onclick="calcular(' + cont + ',' + data.tarifa.toFixed(2) + ',' + cobertura + ')" onkeyup="calcular(' + cont + ',' + data.tarifa.toFixed(2) + ',' + cobertura + ')" value="1" max=2000 style="width:55px;"  ></td>' +
                                '<td class="precio-und-cell tright"  style="display:none">' + accounting.formatNumber(data.tarifa.toFixed(2), 2) + '</td>' +
                                '<td id="tr' + cont + 'tdr" class="tright treclamado"  style="display:none">' + accounting.formatNumber(data.tarifa.toFixed(2), 2) + '</td>' +
                                '<td id="tr' + cont + 'tdp" class="tright tpagado">' + '<input id="tr' + cont + 'pre" type="hidden" value="0"  /><input id="tr' + cont + 'p" disabled="disabled" type="number" min=0 onclick = "calcular2(' + cont + ',' + cobertura + ',' + limite + ')" onkeyup = "calcular2(' + cont + ',' + cobertura + ',' + limite + ')" value ="' + data.tarifa.toFixed(2) + '" max = 2000 style = "width:85px;" ></td>' +
                                '<td id="tr' + cont + 'tdd" class="tright tdiferencia"  style="display:none">' + accounting.formatNumber(data.tarifa.toFixed(2), 2) + ' </td>' +
                                '<td class="porciento-cell"  style="display:none">' + Es_Adicional + ' </td > ' +
                                '<td class="porciento-cell"  style="display:none">' + servicio + ' </td > '
                        }
                        else {
                            r = '<tr id="tr' + cont + 'id" class="highlight"><td class="cobertura-cell" data-cobertura="' + cobertura + '">' + cobertura + '</td><td class="descripcion-cell">' + descripcion + '</td>' +
                                '<td class="cantidad-cell"><input id="tr' + cont + 'cant" type="hidden" value="1"  /><input id="tr' + cont + 'c"  type="number" min=1 onclick="calcular(' + cont + ',' + data.tarifa.toFixed(2) + ',' + cobertura + ')" onkeyup="calcular(' + cont + ',' + data.tarifa.toFixed(2) + ',' + cobertura + ')" value="1" max=2000 style="width:55px;"  ></td>' +
                                '<td class="precio-und-cell tright"  style="display:none">' + accounting.formatNumber(data.tarifa.toFixed(2), 2) + '</td>' +
                                '<td id="tr' + cont + 'tdr" class="tright treclamado"  style="display:none">' + accounting.formatNumber(data.tarifa.toFixed(2), 2) + '</td>' +
                                '<td id="tr' + cont + 'tdp" class="tright tpagado" >' + accounting.formatNumber(data.tarifa.toFixed(2), 2) + '</td>' +
                                '<td id="tr' + cont + 'tdd" class="tright tdiferencia"  style="display:none">' + accounting.formatNumber(data.tarifa.toFixed(2), 2) + '</td>' +
                                '<td class="porciento-cell"  style="display:none">' + Es_Adicional + ' </td > ' +
                                '<td class="porciento-cell"  style="display:none">' + servicio + ' </td > '
                        }

                        //r = '<tr id="tr' + cont + 'id" class="highlight"><td class="cobertura-cell" data-cobertura="' + cobertura + '">' + cobertura + '</td><td class="descripcion-cell">' + descripcion + '</td>' +
                        //    '<td class="cantidad-cell"><input id="tr' + cont + 'cant" type="hidden" value="1"  /><input id="tr' + cont + 'c"  type="number" min=1 onclick="calcular(' + cont + ',' + data.tarifa.toFixed(2) + ',' + cobertura + ')" onkeyup="calcular(' + cont + ',' + data.tarifa.toFixed(2) + ',' + cobertura + ')" value="1" max=2000 style="width:55px;"  ></td>' +
                        //    '<td class="precio-und-cell tright"  style="display:none">' + accounting.formatNumber(data.tarifa.toFixed(2), 2) + '</td>' +
                        //    '<td id="tr' + cont + 'tdr" class="tright treclamado"  style="display:none">' + accounting.formatNumber(data.tarifa.toFixed(2), 2) + '</td>' +
                        //    '<td id="tr' + cont + 'tdp" class="tright tpagado">' + accounting.formatNumber(data.tarifa.toFixed(2), 2) + '</td>' +
                        //    '<td id="tr' + cont + 'tdd" class="tright tdiferencia"  style="display:none">0.00</td>' +
                        //    '<td class="porciento-cell"  style="display:none">' + Es_Adicional + ' </td > ' +
                        //    '<td class="porciento-cell"  style="display:none">' + servicio + ' </td > '
                    }
                    else {
                        if ($("#hfprecio").val() == "S" && (agrupador == 34 || agrupador == 48)) {
                            r = '<tr id="tr' + cont + 'id" class="highlight"><td class="cobertura-cell" data-cobertura="' + cobertura + '">' + cobertura + '</td><td class="descripcion-cell">' + descripcion + '</td>' +
                                '<td class="cantidad-cell"><input id="tr' + cont + 'cant" type="hidden" value="1" /><input id="tr' + cont + 'c" disabled="disabled" type="number" value="1" style="width:35px;"  ></td>' +
                                '<td class="precio-und-cell tright"  style="display:none">' + accounting.formatNumber(data.tarifa.toFixed(2), 2) + '</td>' +
                                '<td id="tr' + cont + 'tdr" class="tright treclamado"  style="display:none">' + accounting.formatNumber(data.tarifa.toFixed(2), 2) + '</td>' +
                                '<td id="tr' + cont + 'tdp" class="tright tpagado">' + '<input id="tr' + cont + 'pre" type="hidden" value="0"  /><input id="tr' + cont + 'p" disabled="disabled" type="number" min=0 onclick = "calcular2(' + cont + ',' + cobertura + ',' + limite + ')" onkeyup = "calcular2(' + cont + ',' + cobertura + ',' + limite + ')" value ="' + data.tarifa.toFixed(2) + '" max = 2000 style = "width:85px;" ></td>' +
                                '<td id="tr' + cont + 'tdd" class="tright tdiferencia"  style="display:none">' + accounting.formatNumber(data.tarifa.toFixed(2), 2) + '</td>' +
                                '<td class="porciento-cell"  style="display:none">' + Es_Adicional + '</td>' +
                                '<td class="porciento-cell"  style="display:none">' + servicio + '</td>'
                        }
                        else {
                            r = '<tr id="tr' + cont + 'id" class="highlight"><td class="cobertura-cell" data-cobertura="' + cobertura + '">' + cobertura + '</td><td class="descripcion-cell">' + descripcion + '</td>' +
                                '<td class="cantidad-cell"><input id="tr' + cont + 'cant" type="hidden" value="1" /><input id="tr' + cont + 'c" disabled="disabled" type="number" value="1" style="width:35px;"  ></td>' +
                                '<td class="precio-und-cell tright"  style="display:none">' + accounting.formatNumber(data.tarifa.toFixed(2), 2) + '</td>' +
                                '<td id="tr' + cont + 'tdr" class="tright treclamado"  style="display:none">' + accounting.formatNumber(data.tarifa.toFixed(2), 2) + '</td>' +
                                '<td id="tr' + cont + 'tdp" class="tright tpagado" >' + accounting.formatNumber(data.tarifa.toFixed(2), 2) + '</td>' +
                                '<td id="tr' + cont + 'tdd" class="tright tdiferencia"  style="display:none">' + accounting.formatNumber(data.tarifa.toFixed(2), 2) + '</td>' +
                                '<td class="porciento-cell"  style="display:none">' + Es_Adicional + '</td>' +
                                '<td class="porciento-cell"  style="display:none">' + servicio + '</td>'
                        }
                        //r = '<tr id="tr' + cont + 'id" class="highlight"><td class="cobertura-cell" data-cobertura="' + cobertura + '">' + cobertura + '</td><td class="descripcion-cell">' + descripcion + '</td>' +
                        //    '<td class="cantidad-cell"><input id="tr' + cont + 'cant" type="hidden" value="1" /><input id="tr' + cont + 'c" disabled="disabled" type="number" value="1" style="width:35px;"  ></td>' +
                        //    '<td class="precio-und-cell tright"  style="display:none">' + accounting.formatNumber(data.tarifa.toFixed(2), 2) + '</td>' +
                        //    '<td id="tr' + cont + 'tdr" class="tright treclamado"  style="display:none">' + accounting.formatNumber(data.tarifa.toFixed(2), 2) + '</td>' +
                        //    '<td id="tr' + cont + 'tdp" class="tright tpagado ocultar">' + accounting.formatNumber(data.tarifa.toFixed(2), 2) + '</td>' +
                        //    '<td id="tr' + cont + 'tdd" class="tright tdiferencia"  style="display:none">0.00</td>' +
                        //    '<td class="porciento-cell"  style="display:none">' + Es_Adicional + '</td>' +
                        //    '<td class="porciento-cell"  style="display:none">' + servicio + '</td>'
                    }
                    if (data.ind_telemedicina == "S") {
                        r += '<td class="ocultar"></td>';
                    }
                    r += '<td><a class="del" href="javascript:void(0)" onclick="eliminar(' + cont + ')" title="Eliminar"><i class="fa fa-trash" style="font-size: x-large;"></i></a></td>';


                    r += '</tr>';
                }
                else {

                    if (cobertura == 1207 || cobertura == 9097941 || cobertura == 1131 || cobertura == 997745) {

                        if ($("#hfprecio").val() == "S" && (agrupador == 34 || agrupador == 48)) {
                            r = '<tr id="tr' + cont + 'id" class="highlight"><td class="cobertura-cell" data-cobertura="' + cobertura + '">' + cobertura + '</td><td class="descripcion-cell">' + descripcion + '</td>' +
                                '<td class="cantidad-cell"><input id="tr' + cont + 'cant" type="hidden" value="1"  /><input id="tr' + cont + 'c"  type="number" min=1 onclick="calcular(' + cont + ',' + data.tarifa.toFixed(2) + ',' + cobertura + ')" onkeyup="calcular(' + cont + ',' + data.tarifa.toFixed(2) + ',' + cobertura + ')" value="1" max=2000 style="width:55px;"  ></td>' +
                                '<td class="precio-und-cell tright"  style="display:none">' + accounting.formatNumber(data.tarifa.toFixed(2), 2) + '</td>' +
                                '<td id="tr' + cont + 'tdr" class="tright treclamado"  style="display:none">' + accounting.formatNumber(data.tarifa.toFixed(2), 2) + '</td>' +
                                '<td id="tr' + cont + 'tdp" class="tright tpagado">' + '<input id="tr' + cont + 'pre" type="hidden" value="0"  /><input id="tr' + cont + 'p" disabled="disabled" type="number" min=0 onclick = "calcular2(' + cont + ',' + cobertura + ',' + limite + ')" onkeyup = "calcular2(' + cont + ',' + cobertura + ',' + limite + ')" value ="' + data.tarifa.toFixed(2) + '" max = 2000 style = "width:85px;" ></td>' +
                                '<td id="tr' + cont + 'tdd" class="tright tdiferencia"  style="display:none">' + accounting.formatNumber(data.tarifa.toFixed(2), 2) + '</td>' +
                                '<td class="porciento-cell"  style="display:none">' + Es_Adicional + ' </td > ' +
                                '<td class="porciento-cell"  style="display:none">' + servicio + ' </td > '
                        }
                        else {
                            r = '<tr id="tr' + cont + 'id" class="highlight"><td class="cobertura-cell" data-cobertura="' + cobertura + '">' + cobertura + '</td><td class="descripcion-cell">' + descripcion + '</td>' +
                                '<td class="cantidad-cell"><input id="tr' + cont + 'cant" type="hidden" value="1"  /><input id="tr' + cont + 'c"  type="number" min=1 onclick="calcular(' + cont + ',' + data.tarifa.toFixed(2) + ',' + cobertura + ')" onkeyup="calcular(' + cont + ',' + data.tarifa.toFixed(2) + ',' + cobertura + ')" value="1" max=2000 style="width:55px;"  ></td>' +
                                '<td class="precio-und-cell tright"  style="display:none">' + accounting.formatNumber(data.tarifa.toFixed(2), 2) + '</td>' +
                                '<td id="tr' + cont + 'tdr" class="tright treclamado"  style="display:none">' + accounting.formatNumber(data.tarifa.toFixed(2), 2) + '</td>' +
                                '<td id="tr' + cont + 'tdp" class="tright tpagado" >' + accounting.formatNumber(data.tarifa.toFixed(2), 2) + '</td>' +
                                '<td id="tr' + cont + 'tdd" class="tright tdiferencia"  style="display:none">' + accounting.formatNumber(data.tarifa.toFixed(2), 2) + '</td>' +
                                '<td class="porciento-cell"  style="display:none">' + Es_Adicional + ' </td > ' +
                                '<td class="porciento-cell"  style="display:none">' + servicio + ' </td > '
                        }

                        //r = '<tr id="tr' + cont + 'id" class="highlight"><td class="cobertura-cell" data-cobertura="' + cobertura + '">' + cobertura + '</td><td class="descripcion-cell">' + descripcion + '</td>' +
                        //    '<td class="cantidad-cell"><input id="tr' + cont + 'cant" type="hidden" value="1"  /><input id="tr' + cont + 'c"  type="number" min=1 onclick="calcular(' + cont + ',' + data.tarifa.toFixed(2) + ',' + cobertura + ')" onkeyup="calcular(' + cont + ',' + data.tarifa.toFixed(2) + ',' + cobertura + ')" value="1" max=2000 style="width:55px;"  ></td>' +
                        //    '<td class="precio-und-cell tright"  style="display:none">' + accounting.formatNumber(data.tarifa.toFixed(2), 2) + '</td>' +
                        //    '<td id="tr' + cont + 'tdr" class="tright treclamado"  style="display:none">' + accounting.formatNumber(data.tarifa.toFixed(2), 2) + '</td>' +
                        //    '<td id="tr' + cont + 'tdp" class="tright tpagado">' + accounting.formatNumber(data.tarifa.toFixed(2), 2) + '</td>' +
                        //    '<td id="tr' + cont + 'tdd" class="tright tdiferencia"  style="display:none">0.00</td>' +
                        //    '<td class="porciento-cell"  style="display:none">' + Es_Adicional + ' </td > ' +
                        //    '<td class="porciento-cell"  style="display:none">' + servicio + ' </td > '
                        if (data.ind_telemedicina == "S") {
                            r += '<td class="ocultar"></td>';
                        }

                        r += '<td><a class="del" href="javascript:void(0)" onclick="eliminar(' + cont + ')" title="Eliminar"><i class="fa fa-trash" style="font-size: x-large;"></i></a></td>';




                        r += '</tr>';
                    }
                    else {
                        if ($("#hfprecio").val() == "S" && (agrupador == 34 || agrupador == 48)) {
                            r = '<tr id="tr' + cont + 'id" class="highlight"><td class="cobertura-cell" data-cobertura="' + cobertura + '">' + cobertura + '</td><td class="descripcion-cell">' + descripcion + '</td>' +
                                '<td class="cantidad-cell"><input id="tr' + cont + 'cant" type="hidden" value="1" /><input id="tr' + cont + 'c" disabled="disabled" type="number" value="1" style="width:35px;"  ></td>' +
                                '<td class="precio-und-cell tright"  style="display:none">' + accounting.formatNumber(data.tarifa.toFixed(2), 2) + '</td>' +
                                '<td id="tr' + cont + 'tdr" class="tright treclamado"  style="display:none">' + accounting.formatNumber(data.tarifa.toFixed(2), 2) + '</td>' +
                                '<td id="tr' + cont + 'tdp" class="tright tpagado">' + '<input id="tr' + cont + 'pre" type="hidden" value="0"  /><input id="tr' + cont + 'p" disabled="disabled" type="number" min=0 onclick = "calcular2(' + cont + ',' + cobertura + ',' + limite + ')" onkeyup = "calcular2(' + cont + ',' + cobertura + ',' + limite + ')" value ="' + data.tarifa.toFixed(2) + '" max = 2000 style = "width:85px;" ></td>' +
                                '<td id="tr' + cont + 'tdd" class="tright tdiferencia"  style="display:none">' + accounting.formatNumber(data.tarifa.toFixed(2), 2) + '</td>' +
                                '<td class="porciento-cell"  style="display:none">' + Es_Adicional + ' </td > ' +
                                '<td class="porciento-cell"  style="display:none">' + servicio + ' </td > '
                        }
                        else {
                            r = '<tr id="tr' + cont + 'id" class="highlight"><td class="cobertura-cell" data-cobertura="' + cobertura + '">' + cobertura + '</td><td class="descripcion-cell">' + descripcion + '</td>' +
                                '<td class="cantidad-cell"><input id="tr' + cont + 'cant" type="hidden" value="1" /><input id="tr' + cont + 'c" disabled="disabled" type="number" value="1" style="width:35px;"  ></td>' +
                                '<td class="precio-und-cell tright"  style="display:none">' + accounting.formatNumber(data.tarifa.toFixed(2), 2) + '</td>' +
                                '<td id="tr' + cont + 'tdr" class="tright treclamado"  style="display:none">' + accounting.formatNumber(data.tarifa.toFixed(2), 2) + '</td>' +
                                '<td id="tr' + cont + 'tdp" class="tright tpagado" >' + accounting.formatNumber(data.tarifa.toFixed(2), 2) + '</td>' +
                                '<td id="tr' + cont + 'tdd" class="tright tdiferencia"  style="display:none">' + accounting.formatNumber(data.tarifa.toFixed(2), 2) + '</td>' +
                                '<td class="porciento-cell"  style="display:none">' + Es_Adicional + ' </td > ' +
                                '<td class="porciento-cell"  style="display:none">' + servicio + ' </td > '
                        }
                        //r = '<tr id="tr' + cont + 'id" class="highlight"><td class="cobertura-cell" data-cobertura="' + cobertura + '">' + cobertura + '</td><td class="descripcion-cell">' + descripcion + '</td>' +
                        //    '<td class="cantidad-cell"><input id="tr' + cont + 'cant" type="hidden" value="1" /><input id="tr' + cont + 'c" disabled="disabled" type="number" value="1" style="width:35px;"  ></td>' +
                        //    '<td class="precio-und-cell tright"  style="display:none">' + accounting.formatNumber(data.tarifa.toFixed(2), 2) + '</td>' +
                        //    '<td id="tr' + cont + 'tdr" class="tright treclamado"  style="display:none">' + accounting.formatNumber(data.tarifa.toFixed(2), 2) + '</td>' +
                        //    '<td id="tr' + cont + 'tdp" class="tright tpagado">' + accounting.formatNumber(data.tarifa.toFixed(2), 2) + '</td>' +
                        //    '<td id="tr' + cont + 'tdd" class="tright tdiferencia"  style="display:none">0.00</td>' +
                        //    '<td class="porciento-cell"  style="display:none">' + Es_Adicional + ' </td > ' +
                        //    '<td class="porciento-cell"  style="display:none">' + servicio + ' </td > '
                        if (data.ind_telemedicina == "S") {
                            r += '<td class="ocultar"></td>';
                        }

                        r += '<td><a class="del" href="javascript:void(0)" onclick="eliminar(' + cont + ')" title="Eliminar"><i class="fa fa-trash" style="font-size: x-large;"></i></a></td>';




                        r += '</tr>';
                    }



                }
                ////validar agrupador y indicador_prestador para crear el tabla con el precio
                if ($("#hfprecio").val() == "S" && (agrupador == 34 || agrupador == 48)) {

                    $("#colPrecio").attr("style", "");
                    if ($("#hfCapitado").val() > 0 && Es_Adicional == "N") {
                        if (cobertura == 997745) {
                            r = '<tr id="tr' + cont + 'id" class="highlight"><td class="cobertura-cell" data-cobertura="' + cobertura + '">' + cobertura + '</td><td class="descripcion-cell">' + descripcion + '</td>' +
                                '<td class="cantidad-cell"><input id="tr' + cont + 'cant" type="hidden" value="1"  /><input id="tr' + cont + 'c"  type="number" min=1 onclick="calcular2(' + cont + ',' + cobertura + ',' + limite + ')" onkeyup="calcular2(' + cont + ',' + cobertura + ',' + limite + ')" value="1" max=2000 style="width:55px;"  ></td>' +
                                '<td class="precio-und-cell tright"  style="display:none">' + accounting.formatNumber(data.tarifa.toFixed(2), 2) + '</td>' +
                                '<td id="tr' + cont + 'tdr" class="tright treclamado"  style="display:none">' + accounting.formatNumber(data.tarifa.toFixed(2), 2) + '</td>' +
                                '<td id="tr' + cont + 'tdp" class="tright tpagado">' + '<input id="tr' + cont + 'pre" type="hidden" value="1"  /><input id="tr' + cont + 'p" type="number" min=0 onclick = "calcular2(' + cont + ',' + cobertura + ',' + limite + ')" onkeyup = "calcular2(' + cont + ',' + cobertura + ',' + limite + ')" value ="' + data.tarifa.toFixed(2) + '" max = 2000 style = "width:85px;" ></td>' +
                                '<td id="tr' + cont + 'tdd" class="tright tdiferencia"  style="display:none">' + accounting.formatNumber(data.tarifa.toFixed(2), 2) + '</td>' +
                                '<td class="porciento-cell"  style="display:none">' + Es_Adicional + ' </td > ' +
                                '<td class="porciento-cell"  style="display:none">' + servicio + ' </td > '
                            '<td class="porciento-cell ttotal"  style="display:none">0.00 </td > '
                        }
                        else {
                            r = '<tr id="tr' + cont + 'id" class="highlight"><td class="cobertura-cell" data-cobertura="' + cobertura + '">' + cobertura + '</td><td class="descripcion-cell">' + descripcion + '</td>' +
                                '<td class="cantidad-cell"><input id="tr' + cont + 'cant" type="hidden" value="1" /><input id="tr' + cont + 'c" disabled="disabled" type="number" value="1" style="width:35px;"  ></td>' +
                                '<td class="precio-und-cell tright"  style="display:none">' + accounting.formatNumber(data.tarifa.toFixed(2), 2) + '</td>' +
                                '<td id="tr' + cont + 'tdr" class="tright treclamado"  style="display:none">' + accounting.formatNumber(data.tarifa.toFixed(2), 2) + '</td>' +
                                '<td id="tr' + cont + 'tdp" class="tright tpagado" >' + '<input id="tr' + cont + 'pre" type="hidden" value="1"  /><input id="tr' + cont + 'p" type="number" min=0 onclick = "calcular2(' + cont + ',' + cobertura + ',' + limite + ')" onkeyup = "calcular2(' + cont + ',' + cobertura + ',' + limite + ')" value ="' + data.tarifa.toFixed(2) + '" max = 2000 style = "width:85px;" ></td>' +
                                '<td id="tr' + cont + 'tdd" class="tright tdiferencia"  style="display:none">' + accounting.formatNumber(data.tarifa.toFixed(2), 2) + '</td>' +
                                '<td class="porciento-cell"  style="display:none">' + Es_Adicional + '</td>' +
                                '<td class="porciento-cell"  style="display:none">' + servicio + '</td>'
                        }
                        if (data.ind_telemedicina == "S") {
                            r += '<td class="ocultar"></td>';
                        }
                        r += '<td><a class="del" href="javascript:void(0)" onclick="eliminar(' + cont + ')" title="Eliminar"><i class="fa fa-trash" style="font-size: x-large;"></i></a></td>';


                        r += '</tr>';
                    }
                    else {

                        if (cobertura == 1207 || cobertura == 9097941 || cobertura == 1131 || cobertura == 997745) {
                            r = '<tr id="tr' + cont + 'id" class="highlight"><td class="cobertura-cell" data-cobertura="' + cobertura + '">' + cobertura + '</td><td class="descripcion-cell">' + descripcion + '</td>' +
                                '<td class="cantidad-cell"><input id="tr' + cont + 'cant" type="hidden" value="1"  /><input id="tr' + cont + 'c"  type="number" min=1 onclick="calcular2(' + cont + ',' + cobertura + ',' + limite + ')" onkeyup="calcular2(' + cont + ',' + cobertura + ',' + limite + ')" value="1" max=2000 style="width:55px;"  ></td>' +
                                '<td class="precio-und-cell tright"  style="display:none">' + accounting.formatNumber(data.tarifa.toFixed(2), 2) + '</td>' +
                                '<td id="tr' + cont + 'tdr" class="tright treclamado"  style="display:none">' + accounting.formatNumber(data.tarifa.toFixed(2), 2) + '</td>' +
                                '<td id="tr' + cont + 'tdp" class="tright tpagado">' + '<input id="tr' + cont + 'pre" type="hidden" value="1"  /><input id="tr' + cont + 'p" type="number" min=0 onclick = "calcular2(' + cont + ',' + cobertura + ',' + limite + ')" onkeyup = "calcular2(' + cont + ',' + cobertura + ',' + limite + ')" value ="' + data.tarifa.toFixed(2) + '" max = 2000 style = "width:85px;" ></td>' +
                                '<td id="tr' + cont + 'tdd" class="tright tdiferencia"  style="display:none">0.00</td>' +
                                '<td class="porciento-cell"  style="display:none">' + Es_Adicional + ' </td > ' +
                                '<td class="porciento-cell"  style="display:none">' + servicio + ' </td > '
                            if (data.ind_telemedicina == "S") {
                                r += '<td class="ocultar"></td>';
                            }

                            r += '<td><a class="del" href="javascript:void(0)" onclick="eliminar(' + cont + ')" title="Eliminar"><i class="fa fa-trash" style="font-size: x-large;"></i></a></td>';




                            r += '</tr>';
                        }
                        else {
                            r = '<tr id="tr' + cont + 'id" class="highlight"><td class="cobertura-cell" data-cobertura="' + cobertura + '">' + cobertura + '</td><td class="descripcion-cell">' + descripcion + '</td>' +
                                '<td class="cantidad-cell"><input id="tr' + cont + 'cant" type="hidden" value="1" /><input id="tr' + cont + 'c" disabled="disabled" type="number" value="1" style="width:35px;"  ></td>' +
                                '<td class="precio-und-cell tright"  style="display:none">' + accounting.formatNumber(data.tarifa.toFixed(2), 2) + '</td>' +
                                '<td id="tr' + cont + 'tdr" class="tright treclamado"  style="display:none">' + accounting.formatNumber(data.tarifa.toFixed(2), 2) + '</td>' +
                                '<td id="tr' + cont + 'tdp" class="tright tpagado">' + '<input id="tr' + cont + 'pre" type="hidden" value="1"  /><input id="tr' + cont + 'p" type="number" min=0 onclick = "calcular2(' + cont + ',' + cobertura + ',' + limite + ')" onkeyup = "calcular2(' + cont + ',' + cobertura + ',' + limite + ')" value ="' + 0 + '" max = 2000 style = "width:85px;" ></td>' +
                                '<td id="tr' + cont + 'tdd" class="tright tdiferencia"  style="display:none">0.00</td>' +
                                '<td class="porciento-cell"  style="display:none">' + Es_Adicional + ' </td > ' +
                                '<td class="porciento-cell"  style="display:none">' + servicio + ' </td > '
                            if (data.ind_telemedicina == "S") {
                                r += '<td class="ocultar"></td>';
                            }

                            r += '<td><a class="del" href="javascript:void(0)" onclick="eliminar(' + cont + ')" title="Eliminar"><i class="fa fa-trash" style="font-size: x-large;"></i></a></td>';




                            r += '</tr>';
                        }



                    }
                }



                var rows = $(r);



                rows.hide();
                $("#datatable-fixed-header tbody").append(rows);
                rows.fadeIn("slow");
                rows.effect("highlight", {
                    color: "#f1e38e"
                }, 2000);
                //}
                if ($("#hfprecio").val() == "S" ) {
                    computat2();
                }
                else {
                    computat();
                }


                stopp = false
                //$("html, body").animate({ scrollTop: $(document).height() - $(window).height() });
                $('div.dataTables_filter input').select();
                $('div.dataTables_filter input').focus();
                RemoveProgressMessage();

                return true;
            });
    }
}

function Cprocesar() {
    //if ($("#hfPluri").val() != "0") {
    //    $('#DiagnosticoModalCenter').modal();
    //} else {
    //    alertify.confirm('MAPFRE SALUD ARS', 'Está seguro de procesar la autorización ahora?', function () {
    //        procesar();
    //    }, null).set({
    //        labels: { ok: 'Autorizar', cancel: 'Cancelar' },
    //        buttonFocus: "ok"
    //    });
    //}
    $('#DiagnosticoModalCenter').modal();
}

function Dprocesar() {
    debugger
    var Diagnostico = '';
    if ($("#txtTel").val().length < 14) {
        alertify.alert('MAPFRE SALUD ARS', "Indique el telefono del afiliado");
        $("#txtTel").focus();
        return false;
    }

    if ($("#hfPluri").val() != "0" || $("#hfpaliativo").val() != "") {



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
            alertify.alert('MAPFRE SALUD ARS', "Debe seleccionar los diagnosticos.", function () {
                $('div.dataTables_filter input').select();
                $('div.dataTables_filter input').focus();
            });
        }
    }
    else {
        procesar($("#txtTel").val());
        $('#DiagnosticoModalCenter').modal('hide');
    }
}


function procesar(Telefono, Diagnostico, DiagnosticoPrincipal) {
    $("#autorizar-btn").prop("disabled", true);
    $("btnAutorizarD").prop("disabled", true);

    debugger

    var coberturas = '';
    var Frecuencias = '';
    var precios = '';
    telemedicina = '';
    var list = [];
    var ind_pluri = $("#hfPluri").val();
    var ind_capitado = $("#hfCapitado").val();
    $('#datatable-fixed-header > tbody  > tr').each(function () {
        var $tds = $(this).find('td');
        var p = $tds.eq(4).find('input').val();
        var pp = $tds.eq(3).text();
        var ppp = $tds.eq(6).find('input').val();

        if (coberturas == '') {
            coberturas = $tds.eq(0).text();
            Frecuencias = $tds.eq(2).find('input').val();
            precios = $tds.eq(5).find('input').val();
            if (precios == undefined) {
                precios = pp;
            }
            telemedicina = $tds.eq(9).text();
        }
        else {
            coberturas += ';' + $tds.eq(0).text();
            Frecuencias += ';' + $tds.eq(2).find('input').val();
            if ($tds.eq(5).find('input').val() == undefined) {
                precios += ';' + pp;
            }
            else {
                precios += ';' + $tds.eq(5).find('input').val();
            }

            telemedicina += ';' + $tds.eq(9).text();
        }

        list.push({
            cobertura: $tds.eq(0).text(),
            telemedicina: $tds.eq(9).text(),

        });
    });
       if (Frecuencias == '' || (Frecuencias == '0')) {
        alertify.alert('MAPFRE SALUD ARS', "Debe indicar la cantidad", function () {
            $('div.dataTables_filter input').select();
            $('div.dataTables_filter input').focus();
        });
        return;
    }
    if (coberturas != '') {
        var diagnosticoVal = $('#diagnostico2').attr("data-diagnostico");

        DisplayProgressMessage();
        $.getJSON(urlaction + "/Programas/CREAR_RECLAMACION_PROG", {
            ListaCoberturas: coberturas,
            ListaFrecuencias: Frecuencias,
            ListaTelemedicinas: telemedicina,
            //Telemedicinaslist: list,
            DiagnosticoPrincipal: DiagnosticoPrincipal,
            Plastico: $("#lbafiliado").html(),
            Programa: $("#hfprograma").val(),
            Diagnostico: Diagnostico,
            Telefono: Telefono,
            ind_pluri: ind_pluri,
            ind_capitado: ind_capitado,
            tema: $("#lblTema").text(),
            aspecto: $("#txtAspecto").val(),
            coberturaEducativa: $("#txtvalorCobertura").val(),
            ListaPrecios: precios
        }
            , function (data) {
                RemoveProgressMessage();
                $("#autorizar-btn").prop("disabled", false);
                $("btnAutorizarD").prop("disabled", false);
                console.log(data);
                if (data.errCode == "0") {
                    $("#numeroAutorizacion").html(data.codigo_autorizacion);

                    //CREAR_RECLAMACION_PROG(string nIn_Plastico, string nIn_Programa, string rIn_Coberturas, string rIn_Frecuencias)
                    //if (window.GuardarDentagramas)
                    //    window.GuardarDentagramas(data.codigo_autorizacion);

                    $('#exampleModalCenter').modal('show', {
                        backdrop: 'static',
                        keyboard: false
                    });
                    //$("#dgo").html(wait4.replace("token", data.codigo_autorizacion));
                }
                else {
                    alertify.alert('MAPFRE SALUD ARS', data.errMsg, function () {
                        $('div.dataTables_filter input').select();
                        $('div.dataTables_filter input').focus();
                    });
                    //$("#dgo").html(wait2.replace("token", data.errMsg))
                }

            });
    }
}

function eliminar(cobertura) {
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
        if ($("#hfprecio").val() == "S" ) {
            computat2();
        }
        else {
            computat();
        }
    });

    $('div.dataTables_filter input').select();
    $('div.dataTables_filter input').focus();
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

function computat2() {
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


    $('#totalr').text(accounting.formatNumber(rec.toFixed(2), 2));
    $('#totalp').text(accounting.formatNumber(dif.toFixed(2), 2));
    $('#totald').text(accounting.formatNumber(dif.toFixed(2), 2))
}
function deleteRow(id) {
    $("table#tb_Dignosticos tr#" + id).remove();
}

$(document).ready(function () {

    //$('#datatable-fixed-cobertura').DataTable({
    //    "columnDefs": [
    //        {
    //            "targets": [2],
    //            "visible": false
    //        },
    //        {
    //            "targets": [3],
    //            "visible": false
    //        }
    //    ]
    //});



    $("select[name='ddlDiagnosticos2']").change(function (e) {

        return $.getJSON(urlaction + "/programas/VALIDA_AFILIADO_DIAGNOSTICO", {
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


    $('#telemedicinaModal').on('hidden.bs.modal', function () {
        debugger
        if ($("#txttele").val() == "") {
            eliminar($("#txtrow").val());
            new PNotify({ title: 'Aviso', text: 'Debe selecconar el tipo de consulta.', type: 'warning' });




        }
        // do something…
    });
    $('#CoberturaEdModal').on('hidden.bs.modal', function () {
        debugger
        if ($("#txtTema").val() == "" || $('#ddlAspectoActividad option:selected').val() == "0") {
            var valor = $("#txtvalorCobertura").val();
            var dd = $('#ddlAspectoActividad option:selected').text();
            var tema = $("#txtTema").val();
            eliminar($("#txtrow2").val());
            new PNotify({ title: 'Aviso', text: 'Debe llenar todos los campos.', type: 'warning' });
            $("#txtvalorCobertura").val('');
            $("#lblTema").text('');
            $("#txtAspecto").val('');


        }
        // do something…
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
        "columnDefs": [
            {
                "targets": [2],
                "visible": false
            },
            {
                "targets": [3],
                "visible": false
            }
            ,
            {
                "targets": [4],
                "visible": false
            }
            ,
            {
                "targets": [5],
                "visible": false
            }
        ],
        columns: [
            { data: 'codigo' },
            { data: 'descripcion' },
            { data: 'Es_Adicional' },
            { data: 'servicio' },
            { data: 'agrupador' },
            { data: 'limite' }
        ],
        "ajax": {
            "url": urlaction + "/Programas/ListaCobertura?ramo=" + $("#hframo").val() + "&programa=" + $("#hfprograma").val() + "&cdperson=" + $("#hfcdperson").val() + "&paliativo=" + $("#hfpaliativo").val(),
            "type": "GET",
            "dataSrc": '',
            error: function () {
                //     RemoveProgressMessage();
                //alertify.alert('Error');
            }
        }
    });

    $('#datatable-fixed-cobertura tbody').on('click', 'tr', function () {
        debugger
        var rowindex = $('#datatable-fixed-cobertura').DataTable().row(this).index();
        var cobertura = $('#datatable-fixed-cobertura').DataTable().rows(rowindex).data()[0].codigo;
        // var tip_cob = $('#datatable-fixed-cobertura').DataTable().rows(rowindex).data()[0].tip_cob;
        var descripcion = $('#datatable-fixed-cobertura').DataTable().rows(rowindex).data()[0].descripcion;
        var esAdicional = $('#datatable-fixed-cobertura').DataTable().rows(rowindex).data()[0].Es_Adicional;
        var servicio = $('#datatable-fixed-cobertura').DataTable().rows(rowindex).data()[0].servicio;
        var agrupador = $('#datatable-fixed-cobertura').DataTable().rows(rowindex).data()[0].agrupador;
        var limite = $('#datatable-fixed-cobertura').DataTable().rows(rowindex).data()[0].limite;
        detallecoberturas(cobertura, descripcion, esAdicional, servicio, agrupador, limite);
    });

    $('div.dataTables_filter input').bind('keyup', function (e) {

        var keycode = (e.keyCode ? e.keyCode : e.which);
        if (keycode == 13 && $('#datatable-fixed-cobertura').DataTable().page.info().recordsDisplay == 1) {
            var coberura = $('#datatable-fixed-cobertura').DataTable().rows({ page: 'current' }).data()[0].codigo;
            //var tip_cob = $('#datatable-fixed-cobertura').DataTable().rows({ page: 'current' }).data()[0].tip_cob;
            var descripcion = $('#datatable-fixed-cobertura').DataTable().rows({ page: 'current' }).data()[0].descripcion;
            var esAdicional = $('#datatable-fixed-cobertura').DataTable().rows(rowindex).data()[0].Es_Adicional;
            var servicio = $('#datatable-fixed-cobertura').DataTable().rows(rowindex).data()[0].servicio;
            var agrupador = $('#datatable-fixed-cobertura').DataTable().rows(rowindex).data()[0].agrupador;
            var limite = $('#datatable-fixed-cobertura').DataTable().rows(rowindex).data()[0].limite;
            detallecoberturas(coberura, descripcion, esAdicional, servicio, agrupador, limite);
            return false;
        }
    });
});