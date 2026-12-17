

var pluripatologico = $("#pluripatologico").val();
var periodoSelected = "";

$('#DiagnosticoModalCenter').on('shown.bs.modal', function () {
    $('#numeroafiliado').focus();
});

function ConfirmAnularRegistro(diag) {
    $("#hdig").val(diag);
    $("#motivoDiagnostico").val('');
    $('#digModalCenter').modal();
}

function Dprocesar() {
    var diag = null;
    var b = false;

    $('#tb_Dignosticos > tbody  > tr').each(function () {

        if (diag == null)
            diag = this.id;
        else
            diag += ";" + this.id;

        b = true;
    });

    if (b) {
        DisplayProgressMessage();
        $.getJSON(urlaction + "/Programas/insertDiagnosticos", {
            diag: diag,
            cdperson: $("#cdperson").val()
        }
            , function (data) {
                location.reload();
                //RemoveProgressMessage();

            });
        $('#DiagnosticoModalCenter').modal('hide');
    }
    else {

        RemoveProgressMessage();
        //alertify.alert('ARS PALIC', "Debe seleccionar los diagnosticos.", function () {
        //    $('div.dataTables_filter input').select();
        //    $('div.dataTables_filter input').focus();
        //});
    }
}

function anularRegistro(diag) {
    var b = false;
    DisplayProgressMessage();
    $.getJSON("/Programas/anularDiagnostico", {
        diag: $("#hdig").val(),
        cdperson: $("#cdperson").val(),
        comentario: $("#motivoDiagnostico").val()
    }
        , function (data) {
            location.reload();
            RemoveProgressMessage();
        });

}


function comprobarDerecho() {
    if ($('#numeroafiliado').val() != "") {
        DisplayProgressMessage();
        window.location.href = urlaction + "/Programas/RegistroEncuentro?plastico=" + $('#numeroafiliado').val();
    }
}
function autorizar() {
    DisplayProgressMessage();
    window.location.href = urlaction + "/Programas/AutorizarProgramas?plastico=" + $("#lbafiliado").html();
}

function deleteRow(id) {
    $("table#tb_Dignosticos tr#" + id).remove();
}
var Esedit;
$(document).ready(function () {
    //$(".medico-select-reg").selectpicker('hide');


    $("#formRegistrosEncuentro input[type='radio']").first().prop("checked", true);

    $("#divCargaRegistroEncuento, #divRegistroEncuentro").on("hidden.bs.modal", function (e) {
        $(".carga-select-reg, .medico-select-reg").selectpicker("val", "");

        //$("select.carga-select-reg option").removeAttr("data-icon");
        $("select.carga-select-reg option").css("color", "").removeAttr("data-cargado");

        $("select.carga-select-reg").selectpicker("refresh");
        $("select.medico-select-reg").selectpicker("refresh");
        $("#consultar-pluripatologico").text("Nuevo");
        $("#consultar-pluripatologico").attr("disabled", false);
    });


    $('.medico-select-reg').on('changed.bs.select', function (e, clickedIndex, isSelected, previousValue) {
        var requiere_reclamacion = $("#requiereReclamacion").val();
        debugger

        var periodo = periodoSelected;
        var cdperson = $("#cdperson").val();
        var value = $('.medico-select-reg').selectpicker("val");
        value = e.target.value;
        var cargado = $(".medico-select-reg option[value='" + value + "']").attr("data-cargado");

        if (cargado && cargado.length > 0) {
            console.warn("cargado");
            $("#consultar-pluripatologico").text("Editar");
            $("#consultar-pluripatologico").attr("disabled", false);
            //MIGUEL WILLMORE Deshabilitando el bonto nuevo si esta lleno
            if (pluripatologico == "S") {
                $("#consultar-pluripatologico").text("Nuevo");
                $("#consultar-pluripatologico").attr("disabled", false);
            }

            // $("#consultar-pluripatologico").attr("disabled",true);
        }
        else {
            $("#consultar-pluripatologico").text("Nuevo");
            $("#consultar-pluripatologico").attr("disabled", false);

            if (requiere_reclamacion && requiere_reclamacion == "S") {
                var cobertura = 997479;


                $.getJSON(urlaction + "/programas/VALIDA_REQ_RECLAMACION_SEG_TEL", {
                    cdperson: cdperson, cobertura: cobertura, periodo: periodo
                }
                    , function (data) {
                        if (data.errCode != "00") {
                            alertify.alert('MAPFRE SALUD ARS', data.errMsg);
                            $("#registroEncuentroBtn").prop('disabled', true);
                            return false;
                        }
                        else {
                            $("#registroEncuentroBtn").prop('disabled', false);
                            $("#consultar-pluripatologico").attr("disabled", false);
                        }
                    });


            }
        }


    });



    $('.carga-select-reg').on('changed.bs.select', function (e, clickedIndex, isSelected, previousValue) {
        var value = $('.carga-select-reg').selectpicker("val");
        //var cargado = $(".carga-select-reg option[value='" + value + "']").attr("data-icon");
        var cargado = $(".carga-select-reg option[value='" + value + "']").attr("data-cargado");
        var autorizacion = $("#lblautorizacion").text();//$(".carga-select-reg option[value='" + value + "']").attr("data-auto");
        Esedit = cargado;
        console.warn(cargado);
        $("#consultar-pluripatologico").attr("disabled", false);
        var requiere_reclamacion = $("#requiereReclamacion").val();
        debugger
        var periodo = periodoSelected;
        var cdperson = $("#cdperson").val();
        var valueselected = $('.carga-select-reg').selectpicker("val");
        valueselected = e.target.value;

        $("#lblautorizacion").text(autorizacion);
        $("#divRegEncuentro").first()
            .attr("data-auto", $("#lblautorizacion").text());

        if (cargado && cargado.length > 0) {
            console.warn("cargado");
            $("#consultar-pluripatologico").text("Editar");
            $("#consultar-pluripatologico").attr("disabled", false);
            //MIGUEL WILLMORE Deshabilitando el bonto nuevo si esta lleno
            if (pluripatologico == "S") {
                $("#consultar-pluripatologico").text("Nuevo");
                $("#consultar-pluripatologico").attr("disabled", false);
            }

            // $("#consultar-pluripatologico").attr("disabled",true);
        }
        else {
            console.warn("no cargado");
            $("#consultar-pluripatologico").text("Nuevo");
            $("#consultar-pluripatologico").attr("disabled", false);
            if (requiere_reclamacion && requiere_reclamacion == "S") {
                var cobertura = 997479; - //SEGUIMIENTO TELEFONICO


                    $.getJSON(urlaction + "/programas/VALIDA_REQ_RECLAMACION_SEG_TEL", {
                        cdperson: cdperson, cobertura: cobertura, periodo: periodo
                    }
                        , function (data) {
                            if (data.errCode != "00") {
                                alertify.alert('MAPFRE SALUD ARS', data.errMsg);
                                $("#consultar-pluripatologico").prop('disabled', true);
                                return false;
                            }
                            else {
                                $("#consultar-pluripatologico").prop('disabled', false);

                            }
                        });


            }
        }
    });

    $("select[name='ddlDiagnosticos2']").change(function (e) {

        return $.getJSON(urlaction + "/programas/VALIDA_AFILIADO_DIAGNOSTICO", {
            plastico: $("#lbafiliado").html(), diagnostico: $('#ddlDiagnosticos2').val()
        }
            , function (data) {
                if (data.errCode != "00") {
                    alertify.alert('Mapfre ARS', data.errMsg);
                    return false;
                }
                else {
                    var markup = "<tr id='" + $(' #ddlDiagnosticos2').val() + "'><td style='width: 95%;'>" + $('#ddlDiagnosticos2 option:selected').html() + "</td><td style='width:5%;'><a href='#' onclick='deleteRow(\"" + $(' #ddlDiagnosticos2').val() + "\")'><span class='glyphicon glyphicon-remove' aria-hidden='true'></span></></td></tr > ";
                    $("#tb_Dignosticos").append(markup);
                }
            });
    });

    $("#numeroafiliado").keyup(function (e) {
        if (e.keyCode == 13) {
            DisplayProgressMessage();
            return comprobarDerecho();
        }
    });


    $("#tb_Dignosticos td delete").click(function () {
        $(this).parent().parent().parent().fadeTo(400, 0, function () {
            $(this).remove();
        });
        return false;
    });



});


function asignarPrograma() {
    DisplayProgressMessage();
    $.getJSON(urlaction + "/Programas/AsignarProgramas?plastico=" + $("#lbafiliado").html() + "&programa=" + $("#ddlprogramas").val(),
        function (data) {
            //console.log(data);
            if (data.CodigoRespuesta == 0) {
                if (data.Programas[0].Pluripatologico == 'S') {
                    $('#ProgramasModalCenter').modal('hide')
                    $('#DiagnosticoModalCenter').modal();
                    RemoveProgressMessage();
                }
                else
                    window.location.href = urlaction + "/Programas/RegistroEncuentro?plastico=" + $('#lbafiliado').html();
            }
            else {
                RemoveProgressMessage();
                alert(data.DescripcionRespuesta);
            }

        });
}
if ($("#codigoRespuesta").val() == "0") {

    var tabs = {};
    var formularios = {};
    $(document).ready(function () {

        (function /* Timeline Functions */(self, $) {
            self.timelineWrapper = {
                activeBubble: function (month) {
                    var bubble = $(".timeline-bubble[data-month='" + month + "']");
                    bubble.addClass("timeline-bubble-active");
                    return bubble;
                },
                pendienteBubble: function (month, anio) {
                    debugger
                    var bubble = $(".timeline-bubble[data-month='" + month + "']");
                    bubble.removeClass("timeline-bubble-active");
                    bubble.removeClass("timeline-bubble-pendiente");
                    if (anio == $(".years-encuentro").val()) {
                        bubble.addClass("timeline-bubble-pendiente");
                    }

                    return bubble;
                },
                desactiveBubble: function (month) {
                    var bubble = $(".timeline-bubble[data-month='" + month + "']");
                    bubble.removeClass("timeline-bubble-active");
                    bubble.removeClass("timeline-bubble-pendiente");
                    bubble.removeAttr("data-tipo")
                    bubble.removeAttr("data-registro-id")
                    bubble.popover('destroy');
                    return bubble;
                },
                loadYearData: function (data) {
                    for (var i in data) {
                        var iter = data[i];
                        debugger
                        if (iter.completo) {
                            self.timelineWrapper.activeBubble(iter.mes);
                            if (iter.Pendiente)
                                self.timelineWrapper.pendienteBubble(iter.mes, iter.anio);
                        }
                        else {
                            self.timelineWrapper.desactiveBubble(iter.mes);
                            if (iter.Pendiente)
                                self.timelineWrapper.pendienteBubble(iter.mes, iter.anio);
                        }
                    }
                },
                initializeBubbles: function (anio, callback) {
                    var year = new Date().getFullYear();
                    anio = anio || year;
                    var plastico = $("#lbafiliado").text();
                    var actionUrl = urlaction + '/programas/CargarMesesLineaDeTiempoSegTel?plastico=' + plastico + "&anio=" + anio;
                    // debugger
                    $.ajax({
                        url: actionUrl,
                        method: "GET",
                        success: function (response) {
                            debugger
                            for (var i in response) {

                                var _bubble = self.timelineWrapper.activeBubble(response[i].mes);
                                if (response[i].Pendiente)
                                    self.timelineWrapper.pendienteBubble(response[i].mes, anio);
                                //  GetlineaTiempoPendiente(anio, plastico, response[i].mes);
                                var pluri = _bubble.data("pluri_list");
                                var reg_enc_list = _bubble.data("reg_enc_list");
                                var seg_tel_list = _bubble.data("seg_tel_list");
                                var reg_enc_Pend_list = _bubble.data("reg_enc_Pend_list");
                                var seg_tel_Pend_list = _bubble.data("seg_tel_Pend_list");

                                if (!pluri) {
                                    _bubble.data("pluri_list", []);
                                    pluri = _bubble.data("pluri_list");
                                }

                                if (!reg_enc_list) {
                                    _bubble.data("reg_enc_list", []);
                                    reg_enc_list = _bubble.data("reg_enc_list");
                                }

                                if (!seg_tel_list) {
                                    _bubble.data("seg_tel_list", []);
                                    seg_tel_list = _bubble.data("seg_tel_list");
                                }

                                if (!reg_enc_Pend_list) {
                                    _bubble.data("reg_enc_Pend_list", []);
                                    reg_enc_Pend_list = _bubble.data("reg_enc_Pend_list");
                                }

                                if (!seg_tel_Pend_list) {
                                    _bubble.data("seg_tel_Pend_list", []);
                                    seg_tel_Pend_list = _bubble.data("seg_tel_Pend_list");
                                }
                                if (response[i].tipo == "Pluripatologico") {
                                    //debugger
                                    //RemoveProgressMessage();
                                    pluri.push(response[i]);
                                    _bubble.data("pluri_list", pluri);
                                    GetlineaTiempoPendiente(anio, plastico, response[i].mes, _bubble);
                                    _bubble.attr("data-tipo", response[i].tipo)
                                        .popover({
                                            html: true,
                                            content: "<b>Tipo de Registro:</b><br><span>Pluripatologico</span><br></span>",
                                            title: _bubble.attr("date-month-name"),
                                            trigger: "hover",
                                            placement: "bottom"
                                        });

                                }
                                if (response[i].tipo == "Paliativo") {
                                    seg_tel_list.push(response[i]);
                                    _bubble.data("seg_tel_list", seg_tel_list);
                                    _bubble.attr("data-registro-id", response[i].idRegistro);
                                    _bubble.attr("data-tipo", response[i].tipo)
                                        .popover({
                                            html: true,
                                            content: "<b>Tipo de Registro:</b><br><span>Paliativo</span><br></span>",
                                            title: _bubble.attr("date-month-name"),
                                            trigger: "hover",
                                            placement: "bottom"
                                        });
                                }
                                else {
                                    reg_enc_list.push(response[i]);
                                    _bubble.data("reg_enc_list", reg_enc_list);
                                    GetlineaTiempoPendiente(anio, plastico, response[i].mes, _bubble);


                                    var tituloTipo = "";
                                    if (response[i].tipo == "Hipertension_Arterial") {
                                        tituloTipo = "HTA";
                                    }
                                    else if (response[i].tipo == "Diabetes_Mellitus") {
                                        tituloTipo = "Diabetes Mellitus";
                                    }
                                    else if (response[i].tipo == "Enfermedad_Renal") {
                                        tituloTipo = "Enfermedad Renal Crónica";
                                    }
                                    else if (response[i].tipo == "Hipertension_Arterial_Diabetes") {
                                        tituloTipo = "HTA/DM";
                                    }
                                    else if (response[i].tipo == "Enfermadad_Renal_en_Diálisis") {
                                        tituloTipo = "ERC/Diálisis";
                                    }
                                    //response[i].tipo.replace(new RegExp("(_)", "gm"), " ")

                                    _bubble.attr("data-tipo", response[i].tipo)
                                        .attr("data-registro-id", response[i].idRegistro)
                                        .attr("data-tipo-reg-text", tituloTipo)
                                        .popover({
                                            html: true,
                                            content: "<b>Tipo de Registro:</b><br><span>" + tituloTipo + "</span>",
                                            title: _bubble.attr("date-month-name"),
                                            trigger: "hover",
                                            placement: "bottom"
                                        });



                                }

                            }
                            // var _bubble = self.timelineWrapper.activeBubble(0);
                            // var reg_enc_Pend_list = _bubble.data("reg_enc_Pend_list");
                            // if (!reg_enc_Pend_list) {
                            //     _bubble.data("reg_enc_Pend_list", []);
                            //     reg_enc_Pend_list = _bubble.data("reg_enc_Pend_list");
                            // }
                            //GetlineaTiempoPendiente(anio, plastico, 0, _bubble);
                            if (typeof callback == "function")
                                callback();
                        }
                    });



                    $("#consultar-pluripatologico").click(function (e) {
                        e.preventDefault();


                        var mesNo = $("#divPluripatologico").attr("data-month");
                        var bubble = $(".timeline-bubble[data-month='" + mesNo + "']");
                        var especialidad = $(".carga-select-reg").selectpicker("val");
                        var autorizacion = $("#lblautorizacion").text();
                        console.warn(especialidad);

                        var value = $('.carga-select-reg').selectpicker("val");

                        var opt = $("#formRegistrosEncuentro")[0].elements["registroEncuentroOption"];
                        // var especialidad = valor //$(".medico-select-reg").selectpicker("val");
                        var selected = opt.value;

                        if (selected == "Paliativo") {

                            var valor = $("#ddlespecialidad :selected").val();
                            // valor = $("div.medico-select-reg button").attr("title");
                            especialidad = valor;
                            debugger
                            if (valor.length == 0) {
                                new PNotify({ text: "Seleccione una especialidad para continuar.", type: "warning", title: "Error" });

                                return;
                            }
                        }
                        else {
                            if ($(".carga-select-reg").selectpicker("val").length == 0) {
                                new PNotify({ text: "Seleccione una especialidad para continuar.", type: "warning", title: "Error" });

                                return;
                            }

                        }

                        //if ($(".carga-select-reg").selectpicker("val").length == 0) {
                        //    new PNotify({ text: "Seleccione una especialidad para continuar.", type: "warning", title: "Error" });

                        //    return;
                        //}

                        $("#divCargaRegistroEncuento").modal('hide');

                        if (pluripatologico == "S" || pluripatologico == "L") {

                            debugger
                            var pluri_list = bubble.data("pluri_list");
                            var tipoRegistro = bubble.attr("data-tipo");
                            var seg_tel_list = bubble.data("seg_tel_list");
                            var result = $.grep(pluri_list, function (obj, i) {
                                return obj.especialidad == especialidad;
                            });
                            if (pluripatologico == "L") {
                                result = $.grep(seg_tel_list, function (obj, i) {
                                    return obj.especialidad == especialidad;
                                });
                            }

                            console.warn(result);

                            if (result.length > 0) {
                                var pluri = result[0];
                                console.warn(pluri);
                                console.warn(pluri.idRegistro);
                                //miguel willmore para que siempre sea uno nuevo


                                pluri.autorizacion = autorizacion;
                                $("#divPluripatologico").first()
                                    .attr("data-registro-id", pluri.idRegistro)
                                    .attr("data-especialidad", especialidad)
                                    .attr("data-tipo-registro", pluri.tipoRegistro)
                                    .modal({ backdrop: "static" });
                            }
                            else {
                                $("#divPluripatologico").first()
                                    .removeAttr("data-registro-id")
                                    .attr("data-especialidad", especialidad)
                                    .attr("data-tipo-registro", tipoRegistro)
                                    .modal({ backdrop: "static" });
                            }
                            if (selected == "Paliativo") {
                                $("#divPluripatologico .tipo-registro-encuentro").text("Paliativo");
                                $("#divPluripatologico .especialidad-field").text($("#ddlespecialidad :selected").val());
                            }
                            else {
                                $("#divPluripatologico .tipo-registro-encuentro").text("Pluripatológico");
                                $("#divPluripatologico .especialidad-field").text($("div.carga-select-reg button").attr("title"));
                            }
                        }


                        else {
                            var reg_enc_list = bubble.data("reg_enc_list")
                            var tipoRegistro = bubble.attr("data-tipo");
                            var reg_enc_Pend_list = bubble.data("reg_enc_Pend_list")

                            var result = $.grep(reg_enc_list, function (obj, i) {
                                return obj.especialidad == especialidad;
                            });

                            if (result.length > 0) {
                                var reg_enc_item = result[0];
                                console.warn(reg_enc_item);
                                console.warn(reg_enc_item.idRegistro);

                                $("#divRegEncuentro").first()
                                    .attr("data-registro-id", reg_enc_item.idRegistro)
                                    .attr("data-especialidad", especialidad)
                                    .attr("data-tipo-registro", reg_enc_item.tipoRegistro)
                                    .modal({ backdrop: "static" });
                            }
                            else {
                                $("#divRegEncuentro").first()
                                    .removeAttr("data-registro-id")
                                    .attr("data-especialidad", especialidad)
                                    .attr("data-tipo-registro", tipoRegistro)
                                    .modal({ backdrop: "static" });
                            }

                            console.warn(result);

                            $("#divRegEncuentro .tipo-registro-encuentro").text(bubble.attr("data-tipo-reg-text"));
                            sessionStorage.setItem("tipo-registro-encuentro", bubble.attr("data-tipo-reg-text"))
                            //$("#divPluripatologico .especialidad-field").text(especialidad);


                        }
                    });

                    $(".timeline-bubble").each(function () {

                        $(this).off("click");
                        $(this).click(function () {
                            var bubble = $(this);
                            var tipoRegistro = bubble.attr("data-tipo");
                            var registroId = bubble.attr("data-registro-id");
                            var modalInstance = $("#divRegEncuentro");
                            var mes = bubble.attr("data-month");
                            var anio = anio || new Date().getFullYear();
                            // debugger
                            if ($(".years-encuentro").val() != anio) {
                                anio = $(".years-encuentro").val();
                            }
                            $(".medico-select-reg option").css("background-color", "white");
                            $(".medico-select-reg").children().css("background-color", "white");

                            $('select .medico-select-reg option').change(
                                function () {


                                    $(this).css('background-color', 'yellow');
                                }

                            ).change();

                            if (bubble.attr("data-registro-id") && bubble.attr("data-registro-id").length > 0) {
                                //var radio = $("input[type='radio'][value='" + tipoRegistro + "']");
                                var radio = bubble.attr("data-tipo-reg-text");
                                var reg_enc_list = bubble.data("reg_enc_list");
                                var seg_tel_list = bubble.data("seg_tel_list");
                                var reg_enc_pend_list = bubble.data("reg_enc_Pend_list");
                                var seg_tel_pend_list = bubble.data("seg_tel_Pend_list")
                                modalInstance.find(".tipo-registro-encuentro").text(radio);
                                modalInstance.attr("data-registro-id", registroId);
                                modalInstance.attr("data-tipo-registro", tipoRegistro)
                                console.warn(tipoRegistro);

                                console.warn(reg_enc_list);
                                console.warn(reg_enc_pend_list);

                                GetlineaTiempoPendiente(anio, plastico, mes, bubble);


                                $.each(seg_tel_list, function (i, obj) {
                                    console.warn(obj.especialidad);
                                    //  debugger
                                    //$("select.carga-select-reg option[value='" + obj.especialidad + "']").attr("data-icon", "fa fa-check-circle");
                                    // $("select.carga-select-reg option[value='" + obj.especialidad + "']").css("color", "black").removeAttr("data-cargado");
                                    $("select.medico-select-reg option[value='" + obj.especialidad + "']").css("color", "black").removeAttr("data-cargado");
                                    if (obj.anio == anio) {
                                        //$("select.carga-select-reg option[value='" + obj.especialidad + "']").css("color", "red").attr("data-cargado", 1);
                                        $("select.medico-select-reg  option[value='" + obj.especialidad + "']").css("color", "red").attr("data-cargado", 1);
                                    }

                                });

                                $.each(reg_enc_list, function (i, obj) {
                                    console.warn(obj.especialidad);
                                    //  debugger
                                    //$("select.carga-select-reg option[value='" + obj.especialidad + "']").attr("data-icon", "fa fa-check-circle");
                                    $("select.carga-select-reg option[value='" + obj.especialidad + "']").css("color", "black").removeAttr("data-cargado");
                                    // $("select.medico-select-reg option[value='" + obj.especialidad + "']").css("color", "black").removeAttr("data-cargado");
                                    if (obj.anio == anio) {
                                        $("select.carga-select-reg option[value='" + obj.especialidad + "']").css("color", "red").attr("data-cargado", 1);
                                        // $("select.medico-select-reg  option[value='" + obj.especialidad + "']").css("color", "red").attr("data-cargado", 1);
                                    }

                                });
                                //   $("select.carga-select-reg option").css("background-color", "white");
                                //  $.each(reg_enc_pend_list, function (i, obj) {
                                $(reg_enc_pend_list).each(function (i, obj) {
                                    debugger

                                    console.log(i);
                                    if (obj && obj.length > 0) {

                                        for (var ii = 0; ii < obj.length; ii++) {
                                            $("select.medico-select-reg option[value='" + obj[ii].listaPendiente + "']").css("background-color", "white");
                                            $("select.medico-select-reg option[value='" + obj[ii].listaPendiente + "']").attr("data-auto", 0);
                                            if (obj[ii].mes == mes) {

                                                $("select.carga-select-reg option[value='" + obj[ii].listaPendiente + "']").css("background-color", "yellow");
                                                $("select.carga-select-reg option[value='" + obj[ii].listaPendiente + "']").attr("data-auto", obj[ii].autorizacion);

                                                $("select.medico-select-reg option[value='" + obj[ii].listaPendiente + "']").css("background-color", "yellow");
                                                $("select.medico-select-reg option[value='" + obj[ii].listaPendiente + "']").attr("data-auto", obj[ii].autorizacion);
                                            }
                                        }


                                    }
                                    //$("select.carga-select-reg option[value='" + obj.especialidad + "']").attr("data-icon", "fa fa-check-circle");



                                });

                                $(seg_tel_pend_list).each(function (i, obj) {
                                    debugger

                                    console.log(i);
                                    if (obj && obj.length > 0) {

                                        for (var ii = 0; ii < obj.length; ii++) {
                                            $("select.medico-select-reg option[value='" + obj[ii].listaPendiente + "']").css("background-color", "white");
                                            $("select.medico-select-reg option[value='" + obj[ii].listaPendiente + "']").attr("data-auto", 0);
                                            if (obj[ii].mes == mes) {

                                                $("select.carga-select-reg option[value='" + obj[ii].listaPendiente + "']").css("background-color", "yellow");
                                                $("select.carga-select-reg option[value='" + obj[ii].listaPendiente + "']").attr("data-auto", obj[ii].autorizacion);

                                                $("select.medico-select-reg option[value='" + obj[ii].listaPendiente + "']").css("background-color", "yellow");
                                                $("select.medico-select-reg option[value='" + obj[ii].listaPendiente + "']").attr("data-auto", obj[ii].autorizacion);
                                            }
                                        }


                                    }
                                    //$("select.carga-select-reg option[value='" + obj.especialidad + "']").attr("data-icon", "fa fa-check-circle");



                                });



                                $(".carga-select-reg").selectpicker("refresh");
                                $(".carga-select-reg").selectpicker("render");
                                $(".medico-select-reg").selectpicker("refresh");
                                $(".medico-select-reg").selectpicker("render");
                                if (tipoRegistro == "") {
                                    $(".medico-select-reg").selectpicker("refresh");
                                    $(".medico-select-reg").selectpicker("render");
                                    $(".medico-select-reg").selectpicker("refresh");
                                    $(".medico-select-reg").selectpicker("render");
                                    $("select.medico-select-reg option").css("background-color", "white");
                                    $("select.medico-select-reg option").attr("data-auto", 0);
                                    $("#divRegistroEncuentro").modal('show');
                                }
                                else {
                                    $("#divCargaRegistroEncuento").modal("show");
                                }


                                //$("#divRegEncuentro").modal({ backdrop: "static" });

                                // miguel willmore capturando el año y mes
                                var mes = new Date().getMonth() + 1;
                                if (mes < 10) {
                                    mes = '0' + mes;
                                }
                                var y = pad(new Date().getFullYear(), 4) + pad(mes, 2);
                                var periodo = pad(bubble.attr("data-month"), 2) + $(".years-encuentro").val();
                                periodoSelected = periodo;
                                // debugger
                            }
                            else {
                                //1234
                                //  debugger
                                var mes = new Date().getMonth() + 1;
                                if (mes < 10) {
                                    mes = '0' + mes;
                                }
                                var x = $(".years-encuentro").val() + pad(bubble.attr("data-month"), 2);
                                var periodo = pad(bubble.attr("data-month"), 2) + $(".years-encuentro").val();
                                periodoSelected = periodo;
                                var y = pad(new Date().getFullYear(), 4) + pad(mes, 2);
                                // console.log(x);
                                //  console.log(y);
                                GetlineaTiempoPendiente(anio, plastico, mes, bubble);
                                if (accounting.parse(x) > accounting.parse(y))
                                    return;
                                //debugger


                                if (bubble.data("pluri_list") && bubble.data("pluri_list").length > 0) {


                                    $.each(bubble.data("pluri_list"), function (i, obj) {
                                        //$(".carga-select-reg option[value='" + obj.especialidad + "']").css("color", "red").attr("data-cargado", 1);
                                        $(".carga-select-reg").selectpicker("refresh");
                                    });

                                    //llenar la lista de  registros para editar
                                    var idafilaido = $("#lbafiliado").text();
                                    DisplayProgressMessage();
                                    var urlAction = urlaction + '/programas/CONSULTA_PLURI_AFI_MES?idAfiliado=' + idafilaido + "&mes=" + periodo;
                                    $.ajax({
                                        url: urlAction,
                                        method: "POST",
                                        success: function (response) {
                                            $(".registrosPluri-table tbody tr").remove();//limpiando los registros

                                            for (var i in response) {
                                                var val = response[i];

                                                var iter = {
                                                    Fecha: val.fechaPotasio,
                                                    Especialidad: val.especialidad


                                                }
                                                var table = $(".registrosPluri-table tbody");
                                                AddItemTable(table, iter, val.Id);
                                                //if (i == "Id" && val && val.length > 0) {
                                                //    var table = $(".registrosPluri-table tbody");
                                                //    //var select = $("#divPluripatologico .diagnostico-select");


                                                //    for (var x in val) {
                                                //        var iter = val[x];

                                                //        AddItemTable(table, iter, iter.Id);
                                                //    }
                                                //}

                                            }
                                            RemoveProgressMessage();
                                        }
                                    });








                                    if (registroId != "0") {
                                        $("#divCargaRegistroEncuento").modal("show");
                                    }
                                    else {


                                        $("#divRegistroEncuentro").modal('show');
                                    }

                                }
                                else {
                                    $("select.medico-select-reg option").css("background-color", "white");
                                    $(".medico-select-reg").selectpicker("refresh");
                                    $(".medico-select-reg").selectpicker("render");
                                    $("select.medico-select-reg option").css("background-color", "white");
                                    $("select.medico-select-reg option").attr("data-auto", 0);
                                    $("#divRegistroEncuentro").modal('show');
                                }
                            }
                            debugger
                            $("#divPluripatologico").attr("data-month", bubble.attr("data-month"));
                            $("#divRegEncuentro").attr("data-year", $(".years-encuentro").text());
                            $("#divRegEncuentro").attr("data-month", bubble.attr("data-month"));
                            $("#divRegEncuentro").attr("data-auto", $("#lblautorizacion").text());
                            $("#divPluripatologico").attr("data-auto", $("#lblautorizacion").text());
                            $("#divPluripatologico").attr("data-year", $(".years-encuentro").text());
                        });

                    });
                }
            }

            $("#consultar-encuentro").click(function () {
                DisplayProgressMessage();
                var encuentro = $(".years-encuentro").val();

                console.log(encuentro);

                for (var i = 0; i <= 12; i++) {
                    self.timelineWrapper.desactiveBubble(i);
                    //self.timelineWrapper.pendienteBubble(i,encuentro);
                };

                self.timelineWrapper.initializeBubbles(encuentro, function () {
                    RemoveProgressMessage();
                });
            });

            $("#registroEncuentroBtn").click(function () {


                var valor = $(".medico-select-reg").children("option:selected").val();
                if (valor.length == 0 && pluripatologico == "S") {
                    new PNotify({ text: "Seleccione una especialidad para continuar.", type: "warning", title: "Error" });

                    return;
                }
                $('#DiagnosticoModalCenter').modal('hide');
                var opt = $("#formRegistrosEncuentro")[0].elements["registroEncuentroOption"];
                var especialidad = valor //$(".medico-select-reg").selectpicker("val");
                var selected = opt.value;
                //var selected = "RegistroEncuentro";

                if (especialidad.length == 0) {
                    new PNotify({ text: "Seleccione una especialidad para continuar.", type: "warning", title: "Error" });
                    return;
                }

                if (selected == "Pluripatologico") {


                    $("#divRegistroEncuentro").modal('hide');


                    $("#divPluripatologico").first()
                        .attr("data-especialidad", especialidad)
                        .attr("data-tipo-registro", selected)
                        .modal({ backdrop: "static" });

                    var title = selected;
                    console.warn(selected);
                    $("#divPluripatologico .tipo-registro-encuentro").text(selected);
                    $("#divPluripatologico .especialidad-field").text($("div.medico-select-reg button").attr("title"));

                }
                else if (selected == "Paliativo") {


                    $("#divRegistroEncuentro").modal('hide');


                    $("#divPluripatologico").first()
                        .attr("data-especialidad", especialidad)
                        .attr("data-tipo-registro", selected)
                        .modal({ backdrop: "static" });

                    var title = selected;
                    console.warn(selected);
                    $("#divPluripatologico .tipo-registro-encuentro").text(selected);
                    $("#divPluripatologico .especialidad-field").text($("div.medico-select-reg button").attr("title"));

                }
                else {

                    $("#divRegistroEncuentro").modal('hide');
                    debugger
                    $("#divRegEncuentro").attr("data-tipo-registro", selected)
                        .attr("data-especialidad", especialidad)
                        .attr("data-auto", $("#lblautorizacion").text())
                        .modal("show");

                    var title = $(opt).parent()
                        .find(":checked")
                        .parent()
                        .find("span").text();

                    $("#divRegEncuentro .tipo-registro-encuentro").text($(opt)
                        .parent()
                        .find(":checked")
                        .attr("data-tipo-registro"));
                }
            });

            self.timelineWrapper.initializeBubbles();
        })(this, $);



    });


    function pad(str, max) {
        str = str.toString();
        return str.length < max ? pad("0" + str, max) : str;
    }
    var listaPendiente = null;
    function GetlineaTiempoPendiente(anio, plastico, mes, datos) {
        // debugger
        $("select.carga-select-reg").children().css("color", "black").removeAttr("data-cargado");

        var op1 = $("select.carga-select-reg").children().css("background-color", "white");
        //self.timelineWrapper.desactiveBubble(mes);
        //self.timelineWrapper.pendienteBubble(anio,mes);
        //var bubble = $(".timeline-bubble[data-month='" + mes + "']");
        //                        bubble.removeClass("timeline-bubble-pendiente");
        var actionUrl = urlaction + '/programas/CargarMesesLineaDeTiempoPendienteSegTel?plastico=' + plastico + "&anio=" + anio + "&mes=" + mes;;
        $.get(actionUrl, function (data) {


            var reg_enc_list = datos.data("reg_enc_Pend_list");

            //if (!reg_enc_list) {
            //    datos.data("reg_enc_Pend_list", []);
            //    reg_enc_list = datos.data("reg_enc_Pend_list");
            //}
            if (data && data.length > 0) {
                if (reg_enc_list && reg_enc_list.length == 0) {
                    reg_enc_list.push(data);
                }
            }
            // debugger
            datos.data("reg_enc_Pend_list", reg_enc_list);

            //  $("#lblPendientes").text("");
            if (reg_enc_list && reg_enc_list.length > 0 && data.length > 0) {

                listaPendiente = reg_enc_list;
                $.each(reg_enc_list, function (i, obj) {
                    if (obj && obj.length > 0) {

                        if (obj[i] && obj[i].mes == mes) {
                            debugger
                            //el problema esta aqui

                            //self.timelineWrapper.pendienteBubble(obj[i].mes);
                            // self.timelineWrapper.pendienteBubble(obj[i].mes, anio);
                            var bubble = $(".timeline-bubble[data-month='" + obj[i].mes + "']");
                            bubble.removeClass("timeline-bubble-pendiente");
                            if (anio == $(".years-encuentro").val()) {
                                bubble.addClass("timeline-bubble-pendiente");
                            }


                            // var op1 = $("select.medico-select-reg option[value='" + obj[i].listaPendiente + "']").css("background-color", "yellow");
                            //var op3 =$(".medico-select-reg").children("option[value='" + obj[i].listaPendiente + "']").css("background-color", "yellow");
                            // var op2 = $("select.carga-select-reg option[value='" + obj[i].listaPendiente + "']").css("background-color", "yellow");
                            debugger
                            $("#lblPendientes").text("Cantidad de registros pendientes:" + data.length);
                            $("#lblautorizacion").text(obj[i].autorizacion);
                            $("#divRegEncuentro").first()
                                .attr("data-auto", $("#lblautorizacion").text());

                        }
                        else {
                            //$("#lblPendientes").text("");
                            //$("#lblautorizacion").text("");
                        }
                    }


                    // $("select.carga-select-reg option[value='" + obj.especialidad + "']").attr("data-icon", "fa fa-check-circle");
                    //    var objeto = $("select.carga-select-reg option[value='" + obj[i].listaPendiente + "']").css("color", "green").attr("data-cargado", 1);
                    // alert(objeto.html());
                });
            }
            else {
                //debugger
                //var bubble2 = $(".timeline-bubble[data-month='" + mes + "']");
                //                bubble2.removeClass("timeline-bubble-pendiente");
                //    $.each(data, function (i, obj) {
                //        if (obj ) {
                //            debugger

                //            if (obj.mes == mes && anio == $(".years-encuentro").val()) {
                //                var bubble = $(".timeline-bubble[data-month='" + obj.mes + "']");
                //                bubble.removeClass("timeline-bubble-pendiente");
                //                bubble.addClass("timeline-bubble-pendiente");
                //                $("#lblPendientes").text("Cantidad de registros pendientes:" + data.length);
                //                //$("select.carga-select-reg option[value='" + obj.listaPendiente + "']").css("background-color", "yellow");
                //                $("#lblautorizacion").text(obj.autorizacion);

                //            }
                //        }


                //});

                $("#lblPendientes").text("");
                $("#lblautorizacion").text("");
            }

        });
    }

    function AddItemTable(tableBody, items, types, value, onItemDeleted) {
        this.onItemDeleted = onItemDeleted || {};
        var elem = $("<tr>");
        elem.attr("data-value", types);
        elem.attr("data-value-especialidad", items.Especialidad);
        elem.attr("data-form-type", types);

        var editarBtn = $('<button class="btn btn-default"><span class="glyphicon glyphicon-edit" aria-hidden="true"></span></button>');
        editarBtn.click(function (e) {

            e.preventDefault();


            var mesNo = $("#divPluripatologico").attr("data-month");
            var bubble = $(".timeline-bubble[data-month='" + mesNo + "']");
            var especialidad = items.Especialidad;

            // alert(items.Especialidad);
            console.warn(especialidad);

            var value = especialidad;
            //var cargado = $(".carga-select-reg option[value='" + value + "']").attr("data-icon");
            //var cargado = $(".carga-select-reg option[value='" + value + "']").attr("data-cargado");
            //console.warn(cargado);
            //if (cargado && cargado.length > 0) {
            //    console.warn("cargado");
            //    //  $("#consultar-pluripatologico").text("Editar");
            //    //MIGUEL WILLMORE Deshabilitando el bonto nuevo si esta lleno
            //    $("#consultar-pluripatologico").text("Nuevo");
            //    //  $("#consultar-pluripatologico").attr("disabled", true);
            //    new PNotify({ text: "Esta especialidad no permite mas registros.", type: "warning", title: "Información" });

            //    return;
            //}
            //else {
            //    console.warn("no cargado");
            //    $("#consultar-pluripatologico").text("Nuevo");
            //    $("#consultar-pluripatologico").attr("disabled", false);
            //}


            //if ($(".carga-select-reg").selectpicker("val").length == 0) {
            //    new PNotify({ text: "Seleccione una especialidad para continuar.", type: "warning", title: "Error" });

            //    return;
            //}

            $("#divCargaRegistroEncuento").modal('hide');

            if (pluripatologico == "S" || pluripatologico == "L") { //pluripatologico=L significa que es paliativo
                var pluri_list = bubble.data("pluri_list")
                var tipoRegistro = bubble.attr("data-tipo");
                var result = $.grep(pluri_list, function (obj, i) {
                    return obj.especialidad == especialidad;
                });

                console.warn(result);

                if (result.length > 0) {
                    var pluri = result[0];
                    console.warn(pluri);
                    console.warn(pluri.idRegistro);

                    pluri.idRegistro = types;

                    $("#divPluripatologico").first()
                        .attr("data-registro-id", pluri.idRegistro)
                        .attr("data-especialidad", especialidad)
                        .attr("data-tipo-registro", pluri.tipoRegistro)
                        .modal({ backdrop: "static" });
                }
                else {
                    $("#divPluripatologico").first()
                        .removeAttr("data-registro-id")
                        .attr("data-especialidad", especialidad)
                        .attr("data-tipo-registro", tipoRegistro)
                        .modal({ backdrop: "static" });
                }

                if (pluripatologico == "L") {
                    $("#divPluripatologico .tipo-registro-encuentro").text("Paliativo");
                } else {
                    $("#divPluripatologico .tipo-registro-encuentro").text("Pluripatológico");
                }

                $("#divPluripatologico .especialidad-field").text($("div.carga-select-reg button").attr("title"));
            }
            else {
                var reg_enc_list = bubble.data("reg_enc_list")
                var tipoRegistro = bubble.attr("data-tipo");
                var result = $.grep(reg_enc_list, function (obj, i) {
                    return obj.especialidad == especialidad;
                });

                if (result.length > 0) {
                    var reg_enc_item = result[0];
                    console.warn(reg_enc_item);
                    console.warn(reg_enc_item.idRegistro);

                    $("#divRegEncuentro").first()
                        .attr("data-registro-id", reg_enc_item.idRegistro)
                        .attr("data-especialidad", especialidad)
                        .attr("data-tipo-registro", reg_enc_item.tipoRegistro)
                        .modal({ backdrop: "static" });
                }
                else {
                    $("#divRegEncuentro").first()
                        .removeAttr("data-registro-id")
                        .attr("data-especialidad", especialidad)
                        .attr("data-tipo-registro", tipoRegistro)
                        .modal({ backdrop: "static" });
                }

                console.warn(result);

                $("#divRegEncuentro .tipo-registro-encuentro").text(bubble.attr("data-tipo-reg-text"));
                sessionStorage.setItem("tipo-registro-encuentro", bubble.attr("data-tipo-reg-text"))
                //$("#divPluripatologico .especialidad-field").text(especialidad);


            }


        });

        items.editar = editarBtn;

        for (var i in items) {
            var td = $("<td>");

            if (typeof items[i] == "string") {
                td.append(items[i]);

                if (typeof items[i] == "string")
                    td.attr("data-keyname", i);
            }
            else {
                if (items[i].description) {
                    td.attr("data-keyname", i);
                    td.append(items[i].description);
                    td.attr("data-value", items[i].value);
                }
                else {
                    td.append(items[i]);
                }

            }

            td.addClass("table-row-reg");

            elem.append(td);
        }

        tableBody.append(elem);
        $(elem).hide();
        $(elem).fadeIn();
        // $(elem).fadeIn("slow");

    }

}
