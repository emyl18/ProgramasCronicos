


    var framePrint = document.createElement("iframe");
    framePrint.setAttribute("hidden", "hidden");
    document.body.appendChild(framePrint);
    framePrint.contentWindow.document.open();
    framePrint.contentWindow.document.write("<body>[PRINT]</body>")
    framePrint.contentWindow.document.close();

    var cont = 0;

//var urlaction = window.location.origin + "/" + window.location.pathname.split("/")[1];
//var ruta = window.location.origin + "/"




    function setValor( valor,cobertura) {
        debugger
    var tele = "";
    $("#txttele").val(valor);
        $('#datatable-fixed-header > tbody  > tr').each(function () {
            var $tds = $(this).find('td');
    if (tele == '') {
                if (cobertura == $tds.eq(0).text()) {
        $tds.eq(11).text(valor);
                    //alert($tds.eq(11).text());
                }
               
            }
           
        });

    $("#txtvalor").val("");
    }

    function cotizar() {
        alertify.confirm('MAPFRE SALUD ARS', '¿Está seguro que desea procesar la cotizacion?', function () {
            $("#cotizar-btn").attr("disabled", "disabled");
            $("#autorizar-btn").attr("disabled", "disabled");
            $("#autorizar-btn").attr("onclick", "void(0)");

            if (cont == 0) {
                new PNotify({ title: 'Aviso', text: 'No existen coberturas agregadas.', type: 'warning' });
                $("#cotizar-btn").removeAttr("disabled");
                $("#autorizar-btn").removeAttr("disabled");
                return;
            }

            var _reg = new RegExp('[0-9]+', "g");
            var obj = {};

            obj.header = $("#divCoberturas").data("headerCotizacion");

            obj.detalles = [];

            var coberturas = $(".cobertura-cell").get();

            for (var i in coberturas) {
                iter = $(coberturas[i]).parent();

                obj.detalles.push({
                    cobertura: iter.find(".cobertura-cell").attr("data-cobertura"),
                    descripcion: iter.find(".descripcion-cell").text(),
                    cantidad: iter.find(".cantidad-cell").find("input[type='number']").val(),
                    precio_und: iter.find(".precio-und-cell").text().match(_reg).join(""),
                    precio_rec: iter.find(".treclamado").text().match(_reg).join(""),
                    monto_pag: iter.find(".tpagado").text().match(_reg).join(""),
                    diferencia: iter.find(".tdiferencia").text().match(_reg).join(""),
                    porciento: iter.find(".porciento-cell").text()
                });
            }

            var requestUrl = urlaction + '/Autorizaciones/GuardarObjetoCotizacion';

            $.ajax({
                url: requestUrl,
                method: "POST",
                data: obj,
                success: function (response) {
                    framePrint.contentWindow.document.open();
                    framePrint.contentWindow.document.write(response);
                    framePrint.contentWindow.document.close();

                    setTimeout(function () {
                        $("#cotizar-btn").removeAttr("disabled");
                        //framePrint.contentWindow.print();
                    }, 1000);
                },
                error: function (err) {
                    new PNotify({ title: 'Aviso', text: 'Ocurrió un error al momento de generar la cotización.', type: 'error' });
                    $("#autorizar-btn").removeAttr("disabled");
                }
            });

            // console.warn(obj);
        }, null).set({
            labels: { ok: 'Cotizar', cancel: 'Cancelar' },
            buttonFocus: "ok"
        });
    }

    function printpage() {

        var reclamacion = $("#numeroAutorizacion").html();
        if (reclamacion.includes("-")) {
            $("<iframe>")                             // create a new iframe element
                .hide()                               // make it invisible
                .attr("src", urlaction + "/Autorizaciones/printfact?reclamacion=" + $("#numeroAutorizacion").html())
                .appendTo("body");                    // add iframe to the DOM to cause it to load the page

        }
        else {
            $("<iframe>")                             // create a new iframe element
                .hide()                               // make it invisible
                .attr("src", urlaction + "/Autorizaciones/printfactCapitado?reclamacion=" + $("#numeroAutorizacion").html())
                .appendTo("body");
        }
      
}


    $(function () {
        var offset = $("#sidebar").offset();
    var topPadding = 15;


    $("select[name='ddlDiagnosticos']").change(function (e) {
        e.stopPropagation();

    var session = $("#hfsession").val();
    var diagnostico = $("select[name='ddlDiagnosticos']").val();

    if (diagnostico == "0")
    return;

        var requestUrl = urlaction +'/Autorizaciones/ValidaDiagnostico?session=' + session + "&diagnostico=" + diagnostico;

    $.ajax({
        url: requestUrl,
    method: "GET",
    success: function (response) {
                    if (response.errCode != "0") {
        alertify.alert(response.errMsg, function () {
            $('.selectpicker[name="ddlDiagnosticos"]').selectpicker('val', '0');
            $(".selectpicker").trigger("changed.bs.select");
        });
                    }
                }
            });
        });

    $(".selectpicker").on("changed.bs.select", function (e, clickedIndex, isSelected, previousValue) {
            //console.warn(e.target, e.target.value, e, isSelected, previousValue);
            //console.warn(e.target.value)
            if (e.target.value == "0")
    $("input[name='next']").prop("disabled", true);
    else
    $("input[name='next']").prop("disabled", false);
        });

    $("input[name='previous']").click(function () {
            var diagnosticoTab = $($("#account")[0]);

    if (diagnosticoTab.hasClass("active")) {
        $("input[name='next']").prop("disabled", false);
            }

        });

    $("input[name='next']").click(function (e) {
            var mainTab = $($("#about")[0]);
    var diagnosticoTab = $($("#account")[0]);

    if (mainTab.hasClass("active") && ($("#numeroafiliado").val().length == 0 || $("#txtTel").val().length < 14)) {
        e.preventDefault();
            }
    else {
                var result = $(".selectpicker").val();
    if (result == "0")
    $("input[name='next']").prop("disabled", true);
            }
        });

    $(window).scroll(function () {

            if ($(window).scrollTop() > offset.top) {

        $("#sidebar").stop().animate({

            marginTop: $(window).scrollTop() - offset.top + topPadding

        });

            } else {

        $("#sidebar").stop().animate({

            marginTop: 0

        });

            }


        });

    });

    function Cprocesar() {
        //alertify.set({
        //    labels: {
        //        ok: "Autorizar",
        //        cancel: "Cancelar"
        //    },
        //    buttonFocus: "ok"
        //});
        var mensaje = $("#mensajeSanitas").val() ;
      
        //alertify.confirm().setting('modal', false);
        alertify.confirm('MAPFRE SALUD ARS', mensaje + "\n" +'¿Está seguro que desea procesar la autorización?', function () {
            //if (e) {
            procesar(); // user clicked "ok"
            //}
        }, null).set({
            labels: { ok: 'Autorizar', cancel: 'Cancelar' },
            buttonFocus: "ok"
        });
    }

    function procesar() {
        var obj = { };
    var coberturas = '';
    var Frecuencias = '';
    telemedicina = '';
    var list = [];
    debugger
        $('#datatable-fixed-header > tbody  > tr').each(function () {
            var $tds = $(this).find('td');
    if (coberturas == '') {
        coberturas = $tds.eq(0).text();
    Frecuencias = $tds.eq(2).find('input').val();

    telemedicina = $tds.eq(11).text();

            }
    else {
        coberturas += ';' + $tds.eq(0).text();
    Frecuencias += ';' + $tds.eq(2).find('input').val();
    telemedicina += ';' + $tds.eq(11).text();
            }
    list.push({
        cobertura: $tds.eq(0).text(),
    telemedicina: $tds.eq(11).text(),
               
            });
        });

    if (coberturas != '') {
            var diagnosticoVal = $('#diagnostico2').attr("data-diagnostico");

    DisplayProgressMessage();
        $.getJSON(urlaction + "/Autorizaciones/Procesar", {
        Session: $("#hfsession").val(),
    diagnostico: diagnosticoVal.length == 0 ? $("#ddlDiagnosticos").val() : diagnosticoVal,
    TipoPlanAfiliado: $("#hfplan").val(),
    ListaCoberturas: coberturas,
    ListaFrecuencias: Frecuencias,
    ListaTelemedicinas: telemedicina,
    Telemedicinaslist: list,
    Remitente: $("#hfsol").val(),
    NombreRemitente: $("#txtRemitente").val(),
    tel1: $("#txtTel").val(),
    me: 0,
    servicio: 0,
    TipoRemitente: $("#hfremitentetipo").val()
            }
    , function (data) {
        RemoveProgressMessage();
    if (data.errCode == "0") {
        $("#numeroAutorizacion").html(data.codigo_autorizacion);


    if (window.GuardarDentagramas)
    window.GuardarDentagramas(data.codigo_autorizacion);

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

    function hexToBase64(str) {
        return btoa(String.fromCharCode.apply(null, str.replace(/\r|\n/g, "").replace(/([\da-fA-F]{2}) ?/g, "0x$1 ").replace(/ +$/, "").split(" ")));
    }

    function Coberturas() {

        if ($("#txtRemitente").val().length < 4) {
        $("#txtRemitente").parent('div').addClass('has-error');
    $("#txtRemitente").focus();
    return;
        }

    $("#remitente2").html($("#txtRemitente").val())
    $("#divCoberturas").show('slow');
    $("#divWizard").hide('slow');
    $('div.dataTables_filter input').select();
    $('div.dataTables_filter input').focus();

    var numeroAfiliado = $("#numeroafiliado").val();

    $("#modalDentagrama").data("numeroafiliado", numeroAfiliado);

    var cotizarObj = $("#divCoberturas").data("headerCotizacion");

    cotizarObj.afiliado = numeroAfiliado;
    cotizarObj.remitente = $("#txtRemitente").val();
    var _reg = new RegExp('[0-9]+', "g");

    cotizarObj.num_tel = $("#txttel2").text().match(_reg).join('');

    cotizarObj.diagnostico = $('button[data-id="ddlDiagnosticos"]').attr("title");

    $("#divCoberturas").data("headerCotizacion", cotizarObj);

        //console.warn($("#divCoberturas").data("headerCotizacion"));

    }


    function validaAfiliado() {
        DisplayProgressMessage();
    frmclear(false);
        $.getJSON(urlaction +"/Autorizaciones/validaAfiliadoNormal?plastico=" + $("#numeroafiliado").val() + "&usuario=" + $("#usuarioN").val() ,
    function (data) {

               // console.warn(data);
               // console.warn($("#divCoberturas").data("headerCotizacion"));
debugger
    if (data.errCode == "0") {
        $("#divCoberturas").data("headerCotizacion", {
            afiliado: "",
            cedula: data.cedula,
            nom_ase: data.nombre_afiliado,
            sexo: data.sexo[0],
            tip_ase: data.tipo_afiliado,
            num_tel: "",
            edad: data.edad,
            diagnostico: "",
            fec_ingreso: data.fecha_ingreso,
            remitente: "",
            parentesco: data.parentesco,
            tipo_plan: data.tipo_plan,
            desc_plan: data.desc_plan
        });

    $("#afiliadodetalle").show();
    $("#hfsession").val(data.session);
    $("#hfplan").val(data.tipo_plan);
    $("#txtnombre").html(data.nombre_afiliado);
    $("#txtcedula").html(data.cedula);
    $("#txtsexo").html(data.sexo);
    $("#txtedad").html(data.edad);
    $("#txttipo").html(data.tipo_afiliado);
    $("#txtnombre2").html(data.nombre_afiliado);
    $("#txtcedula2").html(data.cedula);
    $("#txtsexo2").html(data.sexo);
    $("#txtedad2").html(data.edad + " años");
    $("#txttipo2").html(data.tipo_afiliado);
    try {
        //$("#Img1").attr("src", "data:image/jpeg;base64," + hexToBase64(data.foto));
        //$("#Img2").attr("src", "data:image/jpeg;base64," + hexToBase64(data.foto));
        $("#Img1").attr("src", "data:image/jpeg;base64," + data.foto);
    $("#Img2").attr("src", "data:image/jpeg;base64," + data.foto);
                    }
    catch (err) {
        // console.log(err);
        $("#Img1").attr("src", "~/assets/img/default-avatar.png");
    $("#Img2").attr("src", "~/assets/img/default-avatar.png");
                    }
    $("#txtTel").focus();
    //coberturas();
    cargarCoberturas();
                }
    else {
        frmclear(true);
    $("#lbMensaje").html(data.errMsg);
                }
    RemoveProgressMessage();
            });

    }

    function detallecoberturas(tipo, cobertura, descripcion, update, row, element, dienteColor, dienteSeleccion) {
        var stopp = false;
    // var update = '';
    var salir = false;
    var frecuencia = 1;
    DisplayProgressMessage();
    // console.log(update);
    if (update == "S") {

        frecuencia = accounting.parse($("#tr" + row + "c").val());
            //    alert(frecuencia);
        }
    else {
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
        });
        }
    if (salir == false) {
            
        return $.getJSON(urlaction +"/Autorizaciones/DetalleCobertura",
    {
        session: $("#hfsession").val(), tipoAfiliado: $("#hfplan").val(), tipoCobertura: tipo, cobertura: cobertura, frecuencia: frecuencia
                }
    , function(data) {
                    //console.warn(data);
                    if (data.errCode != "0") {




        stopp = false;
    //$("#dl").hide();
    //$("#ContentPlaceHolder_hfcc").val($("#ContentPlaceHolder_hfcc").val() + ' - ' + codigo);

    if (update == "S") {
        element.value = $("#tr" + row + "cant").val();
                    }
    RemoveProgressMessage();
    alertify.alert('MAPFRE SALUD ARS', data.errMsg, function () {
        $('div.dataTables_filter input').select();
    $('div.dataTables_filter input').focus();
                    });
    //alert(data.errMsg);
    // $('div.dataTables_filter input').select();
    // $('div.dataTables_filter input').focus();
    return false;
                }
    else {

                        debugger
    if (data.ind_telemedicina == "S") {
        $("#txtvalor").val(cobertura);
    $("#txttele").val("");
    //Mostrar dialogo con valores de telemedicina
    $("#telemedicinaModal").modal("show");
                        }







    var x = 1;
    var plan = $("#hfplan").val();
    var salir = false;
    if (plan == 'A')
    plan = 'B';
    //debugger
    $('#datatable-fixed-header tbody tr').each(function () {
                       // debugger
                        //Alert($.trim($("#" + this.id + "s").val()) + " != " + $.trim(data.servicio) + " || " + $.trim($("#" + this.id + "seq").val()) + " == " + data.servicio);
                        if ($.trim($("#" + this.id + "s").val()) != $.trim(data.servicio) /* && $.trim($("#" + this.id + "plan").val()) == data.plan*/) {

                            if (data.servicio_eq != $.trim($("#" + this.id + "s").val())) {
                                if ($.trim($("#" + this.id + "seq").val()) != $.trim(data.servicio)) {
        RemoveProgressMessage();
    alertify.alert("MAPFRE SALUD ARS","Debe crear otra autorización para esta cobertura.");

    stopp = false;
    salir = true;
    $("#dl").hide();
    return false;
                                }
                            }
                        }
                    }
    );

    if (salir)
    return false;
                }
    cont++;
    $("#txtrow").val(cont);
                //		    Alert(codigo);
                //		    if (codigo == "1923" || codigo == "997978")
                //            {
                //		        data.reclamado = "10000";
                //		    }

                //var command = "onchange='return display(\"" + list + "\"," + $.trim(tipo) + "," + $.trim(codigo) + ",\"" + $.trim(descripcion) + "\"," + montoEmergencia + ",\"" + $.trim(tipo_desc) + "\",\"S\"," + cont + ",this);'";
                //command = $.trim(command);
                // command = replace(command," ","");
                //var command = "onchange='display(\"" + list + "\"," + $.trim(tipo) + "," + $.trim(codigo) + ",\"" + $.trim(descripcion) + "\"," + $.trim(montoEmergencia) + ",\"" + $.trim(tipo_desc) + "\",\"" + $.trim(update) + "\");'";
               // console.log(update);
                if (update == "S") {
        $("#tr" + row + "c").defaultValue = $("#tr" + row + "c").val();
    $("#tr" + row + "cant").val(frecuencia);

    //$("#tr" + row + "r").val(data.reclamado);
    //$("#tr" + row + "p").val(data.pagado);
    //$("#tr" + row + "d").val(data.diferencia);

    $("#tr" + row + "tdr").html(accounting.formatNumber(data.reclamado.toFixed(2), 2));
    $("#tr" + row + "tdp").html(accounting.formatNumber(data.pagado.toFixed(2), 2));
    $("#tr" + row + "tdd").html(accounting.formatNumber(data.diferencia.toFixed(2), 2));
                }
    else {
                    // function detallecoberturas(tipo, cobertura, descripcion, update)
                    var command = "onchange='return detallecoberturas(" + $.trim(tipo) + "," + $.trim(cobertura) + ",\"" + $.trim(descripcion) + "\",\"S\"," + cont + ",this);'";
    command = $.trim(command);

    var dienteImg = '/Content/diente_icono.png';

    var r = '<tr id="tr' + cont + 'id" class="highlight"><td class="cobertura-cell" data-cobertura="' + cobertura + '">' + cobertura + '</td><td class="descripcion-cell">' + descripcion + '</td>' +
        '<td class="cantidad-cell"><input id="tr' + cont + 'cant" type="hidden" value="1" /><input id="tr' + cont + 'ids" type="hidden" value="' + $.trim(data.servicio) + '" /><input id="tr' + cont + 'c" type="number" value="1" style="width:35px;" ' + data.habilFrecuencia + ' ' + command + ' ></td>' +
        '<td class="precio-und-cell tright">' + accounting.formatNumber(data.reclamado.toFixed(2), 2) + '</td>' +
        '<td id="tr' + cont + 'tdr" class="tright treclamado">' + accounting.formatNumber(data.reclamado.toFixed(2), 2) + '</td>' +
        '<td id="tr' + cont + 'tdp" class="tright tpagado">' + accounting.formatNumber(data.pagado.toFixed(2), 2) + '</td>' +
        '<td id="tr' + cont + 'tdd" class="tright tdiferencia">' + accounting.formatNumber(data.diferencia.toFixed(2), 2) + '</td>' +
        '<td class="porciento-cell">' + accounting.formatNumber(data.porciento, 0) + '</td>' +
        '<td><a class="del" href="javascript:void(0)" onclick="eliminar(' + cont + ')" title="Eliminar"><i class="fa fa-trash" style="font-size: x-large;"></i></a></td>';


        if(dienteColor)
        r += '<td><a class="del" href="javascript:void(0)" onclick="editarModalDentagrama(' + cobertura + ')" title="Dentagrama"><img src="' + dienteImg + '" width="18" height="18"></img></a></td>';
        else
        r += '<td></td>'

        if (data.requiereImagen == "S") {
            r += '<td><a class="del" href="javascript:void(0)" title="Requiere imagen" ><i class="fa fa-paperclip" id="fa' + cobertura + '" style="font-size: x-large; color:red"></i></a></td>';
                    }
        else {
            r += '<td><a class="del" title="No requiere Attachment"><i class="fa fa-paperclip" style="font-size: x-large; color:#b5afaf;"></i></a></td>';
                    }

        if (data.ind_telemedicina == "S") {
            r += '</td > <td class="descripcion-telemedicina ocultar">' + '' + '</td>';
                    }

        r += '</tr>';

    var rows = $(r);
    rows.hide();
    $("#datatable-fixed-header tbody").append(rows);
    //$('.row-data:last-child').after(rows);
    rows.fadeIn("slow");
    rows.effect("highlight", {
        color: "#f1e38e"
                    }, 2000);

    if (dienteColor)
    $('td[data-cobertura="' + cobertura + '"]').data("color-diente", dienteColor);

    if(dienteSeleccion)
    $('td[data-cobertura="' + cobertura + '"]').data("color-seleccion", dienteSeleccion);


                }
    computat();

    // $("#dl").hide();
    stopp = false
    $("html, body").animate({scrollTop: $(document).height() - $(window).height() });
    $('div.dataTables_filter input').select();
    $('div.dataTables_filter input').focus();
    RemoveProgressMessage();

    return true;
            }
    );
        }
    }


    function editarModalDentagrama(cobertura) {
        var dentagramas = $('#modalDentagrama').data("dentagramas");
        console.log(dentagramas);
        debugger
    if (dentagramas.splice) {
            for (var i in dentagramas) {
                //console.warn(dentagramas[i], dentagramas[i].cobertura == cob);

                if (dentagramas[i].cobertura == cobertura.toString()) {
        $('#modalDentagrama').data("dentagramaEdit", dentagramas[i].dientes);
    break;
                    //$('#modalDentagrama').data("dentagramas", dentagramas.splice(i, 1));
                }
            }

    $('#modalDentagrama').data("coberturaSeleccionada", {
        cobertura: cobertura,
            });

    $('#modalDentagrama').data('color-diente', $('td[data-cobertura="' + cobertura + '"]').data("color-diente"));
    $('#modalDentagrama').data('tipo-seleccion', $('td[data-cobertura="' + cobertura + '"]').data("color-seleccion"));

    $('#modalDentagrama').modal();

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
                        //console.warn(dentagramas[i], dentagramas[i].cobertura == cob);

                        if (dentagramas[i].cobertura == cob) {
                            dentagramas.splice(i, 1);
                            break;
                            //$('#modalDentagrama').data("dentagramas", dentagramas.splice(i, 1));
                        }
                    }
                }

            }
            computat();


        });

    $('div.dataTables_filter input').select();
    $('div.dataTables_filter input').focus();

    }

    function computat() {
        var rowc = 0;
    var rec = 0;
    var pag = 0;
    var dif = 0;

        //'<td id="tr1tdr" class="tright treclamado">' + accounting.formatNumber(data.reclamado.toFixed(2), 2) + '</td>' +
        //           '<td id="tr1tdp" class="tright tpagado">' + accounting.formatNumber(data.pagado.toFixed(2), 2) + '</td>' +
        //           '<td id="tr1tdd" class="tright tdiferencia">'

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


        function coberturas() {
        var items = "";
            $.getJSON(urlaction +"/Autorizaciones/ListaCobertura?session=" + $("#hfsession").val() + "&solovoluntario=" + $("#hfplan").val(),
        function (data) {
            $.each(data, function (index, item) {
                if (items == "") {
                    items += "<option value='' selected></option>"
                    items += "<option value='" + item.Value + "' >" + item.Value + " " + item.Text + "</option>";
                } else {
                    items += "<option value='" + item.Value + "'>" + item.Value + " " + item.Text + "</option>";
                }
            });
        //   console.log(items);
        $("#ddlCoberturas").html(items);
        $('#ddlCoberturas').selectpicker('refresh');
                //$("#ddlCoberturas").change();
            });
    }
        function cargarCoberturas() {
            $('#datatable-fixed-cobertura').DataTable().ajax.url(urlaction +"/Autorizaciones/ListaCoberturas?session=" + $("#hfsession").val() + "&solovoluntario='" + $("#hfplan").val() + "'").load();
    }

        function frmclear(focus) {
            $("#hfsession").val(0);
        $("#txtnombre").html("&nbsp;");
        $("#txtcedula").html("&nbsp;");
        $("#txtsexo").html("&nbsp;");
        $("#txtedad").html("&nbsp;");
        $("#txttipo").html("&nbsp;");

        $("#txtnombre2").html("&nbsp;");
        $("#txtcedula2").html("&nbsp;");
        $("#txtsexo2").html("&nbsp;");
        $("#txtedad2").html("&nbsp;");
        $("#txttipo2").html("&nbsp;");

        $("#lbMensaje").html('');
        $("#Img1").attr("src", "/assets/img/default-avatar.png");
        $("#Img2").attr("src", "/assets/img/default-avatar.png");
        $("#afiliadodetalle").hide();
        if (focus)
        $("#numeroafiliado").focus();
    }
        function uploaded(cobertura) {
        if ($('#input-b9').fileinput('getFrames', '.file-preview-success').length > 0) {
            $("#fa" + cobertura).css("color", "#23ad0b");
        $("#fa" + cobertura).removeClass();
        $("#fa" + cobertura).addClass("fa fa-picture-o");
        }
    }
        function uploadImagenes(cobertura) {

            $("#input-b9").fileinput({
                uploadUrl: urlaction +"/Autorizaciones/upload?session='" + $("#hfsession").val() + "_" + cobertura + "'",
                showPreview: true,
                showUpload: true,
                maxFileCount: 5,
                //elErrorContainer: '#kartik-file-errors',
                allowedFileExtensions: ["jpg", "png", "gif", "jpeg", "tiff"]
                //uploadUrl: '/site/file-upload-single'
            });

        $("#input-b9").fileinput('clear');
        // $("#input-b9").fileinput('clear').fileinput('disable');
        $('#btcloseimg').removeAttr('onclick');
        $('#btcloseimg').attr('onClick', "uploaded(" + cobertura + ");");
    
        $("#exampleModal").modal('show');
    }

        $(document).ready(function () {
            $("#afiliadodetalle").hide();
        $("#numeroafiliado").keyup(function (e) {
            if (e.keyCode == 13) {
            sTime = new Date();
        return validaAfiliado();
            }
        });
        $('#telemedicinaModal').on('hidden.bs.modal', function () {
            debugger
        if ($("#txttele").val() == "") {
            eliminar($("#txtrow").val());
        new PNotify({title: 'Aviso', text: 'Debe selecconar el tipo de consulta.', type: 'warning' });

                
                
                
            }
            // do something…
        })
        $("#numeroafiliado").blur(function (e) {
            e.stopPropagation()
            if (e.target.value.length > 0) {
            sTime = new Date();
        return validaAfiliado();
            }
        });

        $("#ddlDiagnosticos").change(function () {
            var self = $(this);
            //   $("#diagnostico2").html(self.val());
        });

        $("#input-b9").fileinput({
            uploadUrl: urlaction +"/Autorizaciones/upload?session=11" + $("#hfsession").val(),
        showPreview: true,
        showUpload: true,
        maxFileCount: 5,
        //elErrorContainer: '#kartik-file-errors',
        allowedFileExtensions: ["jpg", "png", "gif","jpeg","tiff"]
            //uploadUrl: '/site/file-upload-single'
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
        {data: 'codigo' },
        {data: 'descripcion' }
        ],
        "ajax": {
            "url": "/Autorizaciones/ListaCoberturas?session=" + $("#hfsession").val() + "&solovoluntario='" + $("#hfplan").val() + "'",
        "type": "GET",
        "dataSrc": '',
        error: function () {

        }
            }
        });

        $('#datatable-fixed-cobertura tbody').on('click', 'tr', function () {
            var rowindex = $('#datatable-fixed-cobertura').DataTable().row(this).index();
        var coberura = $('#datatable-fixed-cobertura').DataTable().rows(rowindex).data()[0].codigo;
        var tip_cob = $('#datatable-fixed-cobertura').DataTable().rows(rowindex).data()[0].tip_cob;
        var descripcion = $('#datatable-fixed-cobertura').DataTable().rows(rowindex).data()[0].descripcion;

            if (window.DentagramaController) {
                var url = urlaction +'/Autorizaciones/GetConfiguracionDentagrama?cobertura=' + coberura;
                debugger
                $.post(url).then(function (response) {
                    $('#modalDentagrama').data('color-diente', response.color);
                    $('#modalDentagrama').data('tipo-seleccion', response.tipoSeleccion);

                    if (response) {
                        $('#modalDentagrama').data("coberturaSeleccionada", {
                            cobertura: coberura,
                            tip_cob: tip_cob,
                            descripcion: descripcion
                        });

                        $('#modalDentagrama').modal();
                    }
                    else {
                        detallecoberturas(tip_cob, coberura, descripcion);
                    }
                });
            }
        else
        {
            detallecoberturas(tip_cob, coberura, descripcion);
            }



        
        });

        $('div.dataTables_filter input').bind('keyup', function (e) {

            var keycode = (e.keyCode ? e.keyCode : e.which);
        if (keycode == 13 && $('#datatable-fixed-cobertura').DataTable().page.info().recordsDisplay == 1) {
                var coberura = $('#datatable-fixed-cobertura').DataTable().rows({page: 'current' }).data()[0].codigo;
        var tip_cob = $('#datatable-fixed-cobertura').DataTable().rows({page: 'current' }).data()[0].tip_cob;
        var descripcion = $('#datatable-fixed-cobertura').DataTable().rows({page: 'current' }).data()[0].descripcion;

        detallecoberturas(tip_cob, coberura, descripcion);
        return false;
            }
        });

        $("#txtRemitente").autocomplete({
            source: function (request, response) {
            // console.warn("executed");
            DisplayProgressMessage();
        $.ajax({
            url: urlaction +"/Autorizaciones/ListaRemitentes?valor=" + $("#txtRemitente").val(),
        type: "POST",
        dataType: "json",
        contentType: "application/json; charset=utf-8",
                    //data: "{f : '" + $("#ContentPlaceHolder_hfsoln").val() + "'}",
        dataFilter: function (data) { return data; },
        success: function (data) {
            // response(data.d);
            response($.map(data, function (item) {
                $("#hfsol").val('0');
                $("#hfremitentepbs").val('N');
                $("#hfremitenteinstitucional").val('N');
                $("#hfremitentetipo").val('');
                //console.log('1');
                return {
                    label: item.descripcion + ' [' + item.especialidades + ']',
                    value: item.descripcion,
                    id: item.codigo
                }
            }));
        RemoveProgressMessage();

                    },


        error: function (result) {
            alertify.alert("Error");
                    }
                });
            },
        minLength: 2,
        delay: 1000,
        select: function (event, item) {
            $.ajax({
                url: urlaction +"/Autorizaciones/ListaRemitentesCodigo?valor=" + item.item.id,
                type: "POST",
                dataType: "json",
                contentType: "application/json; charset=utf-8",
                dataFilter: function (data) { return data; },
                success: function (data) {
                    $("#hfsol").val(item.item.id);
                    $("#hfremitentepbs").val(data[0].pbs);
                    $("#hfremitenteinstitucional").val(data[0].institucional);
                    $("#hfremitentetipo").val(data[0].tiporemitente);
                },
                error: function (result) {
                    alertify.alert("Error");
                }
            });
            }
        });

        $("#txtRemitente2").autocomplete({
            source: function (request, response) {
            //console.warn("executed 2");
            DisplayProgressMessage();
        $.ajax({
            url: urlaction +"/Autorizaciones/ListaRemitentes?valor=" + $("#txtRemitente2").val(),
        type: "POST",
        dataType: "json",
        contentType: "application/json; charset=utf-8",
                    //data: "{f : '" + $("#ContentPlaceHolder_hfsoln").val() + "'}",
        dataFilter: function (data) { return data; },
        success: function (data) {
            // response(data.d);
            response($.map(data, function (item) {
                $("#hfsol").val('0');
                $("#hfremitentepbs").val('N');
                $("#hfremitenteinstitucional").val('N');
                $("#hfremitentetipo").val('');

                return {
                    label: item.descripcion + ' [' + item.especialidades + ']',
                    value: item.descripcion,
                    id: item.codigo
                }
            }));
        RemoveProgressMessage();
                        //debugger;
                    },


        error: function (result) {
            alertify.alert("Error");
                    }
                });
            },
        minLength: 2,
        delay: 1000,
        select: function (event, item) {
            $.ajax({
                url: urlaction +"/Autorizaciones/ListaRemitentesCodigo?valor=" + item.item.id,
                type: "POST",
                dataType: "json",
                contentType: "application/json; charset=utf-8",
                dataFilter: function (data) { return data; },
                success: function (data) {
                    $("#hfsol").val(item.item.id);
                    $("#hfremitentepbs").val(data[0].pbs);
                    $("#hfremitenteinstitucional").val(data[0].institucional);
                    $("#hfremitentetipo").val(data[0].tiporemitente);
                    $("#remitente2").html($("#txtRemitente2").val())
                    $("#txtRemitente").val($("#txtRemitente2").val())
                },
                error: function (result) {
                    alertify.alert("Error");
                }
            });
            }
        });
        //$("#txtRemitente").autocomplete({
            //    source: ["c++", "java", "php", "coldfusion", "javascript", "asp", "ruby"]
            //});


        });

