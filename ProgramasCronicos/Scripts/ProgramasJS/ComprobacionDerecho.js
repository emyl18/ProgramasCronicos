
var pluripatologico = $("#ploripatologico").val();
var urlaction = window.location.origin + "/" + window.location.pathname.split("/")[1];
var ruta = window.location.origin + "/";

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
        $.getJSON(urlaction +"/Programas/insertDiagnosticos", {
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
        //alertify.alert('MAPFRE SALUD ARS', "Debe seleccionar los diagnosticos.", function () {
        //    $('div.dataTables_filter input').select();
        //    $('div.dataTables_filter input').focus();
        //});
    }
}

function anularRegistro(diag) {
    var b = false;
    DisplayProgressMessage();
    $.getJSON(urlaction +"/Programas/anularDiagnostico", {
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
        window.location.href = urlaction +"/Programas/ComprobacionDerecho?plastico=" + $('#numeroafiliado').val();
    }
}
function autorizar() {
    DisplayProgressMessage();
    window.location.href = urlaction +"/Programas/AutorizarProgramas?plastico=" + $("#lbafiliado").html();
}

function deleteRow(id) {
    $("table#tb_Dignosticos tr#" + id).remove();
}

$(document).ready(function () {
    //$(".medico-select-reg").selectpicker('hide');
    debugger
    var datos = $("#puedeAsignarPrograma").val();
    if ($("#puedeAsignarPrograma").val().trim() == "S") {
        $(".asignarPrograma").removeAttr("disabled");
    }
    else {
        $(".asignarPrograma").attr("disabled", "disabled");
    }

    $("#formRegistrosEncuentro input[type='radio']").first().prop("checked", true);

    $("#divCargaRegistroEncuento, #divRegistroEncuentro").on("hidden.bs.modal", function (e) {
        $(".carga-select-reg, .medico-select-reg").selectpicker("val", "");

        //$("select.carga-select-reg option").removeAttr("data-icon");
        $("select.carga-select-reg option").css("color", "").removeAttr("data-cargado");

        $("select.carga-select-reg").selectpicker("refresh");
        $("#consultar-pluripatologico").text("Nuevo");
    });

    $('.carga-select-reg').on('changed.bs.select', function (e, clickedIndex, isSelected, previousValue) {
        var value = $('.carga-select-reg').selectpicker("val");
        //var cargado = $(".carga-select-reg option[value='" + value + "']").attr("data-icon");
        var cargado = $(".carga-select-reg option[value='" + value + "']").attr("data-cargado");
        console.warn(cargado);
        if (cargado && cargado.length > 0) {
            console.warn("cargado");
            $("#consultar-pluripatologico").text("Editar");
        }
        else {
            console.warn("no cargado");
            $("#consultar-pluripatologico").text("Nuevo");
        }
    });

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
                    var markup = "<tr id='" + $('#ddlDiagnosticos2').val() + "'><td  style='width: 95%;'>" + $('#ddlDiagnosticos2 option:selected').html() + "</td><td  style='width:5%;'><a href='#' onclick='deleteRow(\"" + $('#ddlDiagnosticos2').val() + "\")'><span class='glyphicon glyphicon-remove' aria-hidden='true'></span></></td></tr>";
                    $("#tb_Dignosticos").append(markup);
                }
            });
    });

    $(".programashijos").addClass("ocultar");

    $("#ddlprogramas").change(function (e) {

        return $.getJSON(urlaction + "/programas/BuscarProgramasHijos", {
            cdperson: $("#cdperson").val(), ramo: $('#hdramo').val(), programa: $('#ddlprogramas').val()
        }
            , function ( data) {

                debugger
            var option = '';
            $.each(data, function (index, value) {
                option += '<option value="'+value.Value +'">' + value.Text + '</option>';
            });
               
                $('#ddlHijos').html(option);
                if (data.length > 1) {
                    $(".programashijos").removeClass("ocultar");
                }
                else {
                    $(".programashijos").addClass("ocultar");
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

    var datos = $("#puedeAsignarPrograma").val();
    if ($("#puedeAsignarPrograma").val().trim() == "S") {
        $(".asignarPrograma").removeAttr("disabled");
    }
    else {
        RemoveProgressMessage();
        alert("El Afiliado debe ser marcado para asignar o cambiar de programa.");
        return;
    }
    var programa =  ($("#ddlHijos").val() == 0) ? $("#ddlprogramas").val() : $("#ddlHijos").val();
    //var programa = $("#ddlprogramas").val();
    if (programa == null) {
        programa =$("#ddlprogramas").val();
    }
    
    debugger

    $.getJSON(urlaction + "/Programas/AsignarProgramas?plastico=" + $("#lbafiliado").html() + "&programa=" + programa,
        function (data) {
            //console.log(data);
            debugger
            if (data.CodigoRespuesta == 0) {

                window.location.href = urlaction +"/Programas/ComprobacionDerecho?plastico=" + $('#lbafiliado').html();
            }
            else {
                RemoveProgressMessage();
                alert(data.DescripcionRespuesta);
            }

        });
}

if ($("#codigoRespuesta" == "0")) {
        debugger
         var tabs = { };
        var formularios = { };

        (function /* Timeline Functions */ (self, $) {
            self.timelineWrapper = {
                activeBubble: function (month) {
                    var bubble = $(".timeline-bubble[data-month='" + month + "']");
                    bubble.addClass("timeline-bubble-active");
                    return bubble;
                },
                desactiveBubble: function (month) {
                    var bubble = $(".timeline-bubble[data-month='" + month + "']");
                    bubble.removeClass("timeline-bubble-active");
                    bubble.removeAttr("data-tipo")
                    bubble.removeAttr("data-registro-id")
                    bubble.popover('destroy');
                    return bubble;
                },
                loadYearData: function (data) {
                    for (var i in data) {
                        var iter = data[i];

                        if (iter.completo) {
                            self.timelineWrapper.activeBubble(iter.mes);
                        }
                        else {
                            self.timelineWrapper.desactiveBubble(iter.mes);
                        }
                    }
                },
                initializeBubbles: function (anio, callback) {
                    var year = new Date().getFullYear();
                    anio = anio || year;
                    var plastico = $("#lbafiliado").text();
                    var actionUrl = urlaction +'/Programas/CargarMesesLineaDeTiempo?plastico=' + plastico + "&anio=" + anio;

                    $.ajax({
                        url: actionUrl,
                        method: "GET",
                        success: function (response) {

                            for (var i in response) {

                                var _bubble = self.timelineWrapper.activeBubble(response[i].mes);
                                var pluri = _bubble.data("pluri_list");
                                var reg_enc_list = _bubble.data("reg_enc_list");

                                if (!pluri) {
                                    _bubble.data("pluri_list", []);
                                    pluri = _bubble.data("pluri_list");
                                }

                                if (!reg_enc_list) {
                                    _bubble.data("reg_enc_list", []);
                                    reg_enc_list = _bubble.data("reg_enc_list");
                                }

                                if (response[i].tipo == "Pluripatologico") {
                                    //debugger
                                    pluri.push(response[i]);
                                    _bubble.data("pluri_list", pluri);

                                    _bubble.attr("data-tipo", response[i].tipo)
                                        .popover({
                                            html: true,
                                            content: "<b>Tipo de Registro:</b><br><span>Pluripatologico</span><br></span>",
                                            title: _bubble.attr("date-month-name"),
                                            trigger: "hover",
                                            placement: "bottom"
                                        });
                                }
                                else {
                                    debugger
                                    reg_enc_list.push(response[i]);
                                    _bubble.data("reg_enc_list", reg_enc_list);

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

                                    console.warn(pluri);

                                }

                            }

                            if (typeof callback == "function")
                                callback();
                        }
                    });

                    $("#consultar-pluripatologico").click(function (e) {
                        e.preventDefault();


                        var mesNo = $("#divPluripatologico").attr("data-month");
                        var bubble = $(".timeline-bubble[data-month='" + mesNo + "']");
                        var especialidad = $(".carga-select-reg").selectpicker("val");

                        console.warn(especialidad);


                        if ($(".carga-select-reg").selectpicker("val").length == 0) {
                            new PNotify({ text: "Seleccione una especialidad para continuar.", type: "warning", title: "Error" });

                            return;
                        }

                        $("#divCargaRegistroEncuento").modal('hide');

                        if (pluripatologico == "S") {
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

                            $("#divPluripatologico .tipo-registro-encuentro").text("Pluripatológico");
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

                    $(".timeline-bubble").each(function () {

                        $(this).off("click");
                        $(this).click(function () {
                            var bubble = $(this);
                            var tipoRegistro = bubble.attr("data-tipo");
                            var registroId = bubble.attr("data-registro-id");
                            var modalInstance = $("#divRegEncuentro");

                            if (bubble.attr("data-registro-id") && bubble.attr("data-registro-id").length > 0) {
                                //var radio = $("input[type='radio'][value='" + tipoRegistro + "']");
                                var radio = bubble.attr("data-tipo-reg-text");
                                var reg_enc_list = bubble.data("reg_enc_list")
                                modalInstance.find(".tipo-registro-encuentro").text(radio);
                                modalInstance.attr("data-registro-id", registroId);
                                modalInstance.attr("data-tipo-registro", tipoRegistro)
                                console.warn(tipoRegistro);

                                console.warn(reg_enc_list);

                                $.each(reg_enc_list, function (i, obj) {
                                    console.warn(obj.especialidad);
                                    //$("select.carga-select-reg option[value='" + obj.especialidad + "']").attr("data-icon", "fa fa-check-circle");
                                    $("select.carga-select-reg option[value='" + obj.especialidad + "']").css("color", "red").attr("data-cargado", 1);

                                });


                                $(".carga-select-reg").selectpicker("refresh");
                                $(".carga-select-reg").selectpicker("render");

                                $("#divCargaRegistroEncuento").modal("show");
                                //$("#divRegEncuentro").modal({ backdrop: "static" });
                            }
                            else {
                                //1234
                                var mes = new Date().getMonth() + 1;
                                if (mes < 10)
                                {
                                    mes = '0' + mes;
                                }
                                var x = $(".years-encuentro").val() + pad(bubble.attr("data-month"), 2);
                                var y = pad(new Date().getFullYear(), 4) + pad(mes, 2);
                    // console.log(x);
                    //  console.log(y);

                    if (accounting.parse(x) > accounting.parse(y))
                        return;
                    //debugger
                    if (bubble.data("pluri_list") && bubble.data("pluri_list").length > 0) {
                        $("#divCargaRegistroEncuento").modal("show");

                        $.each(bubble.data("pluri_list"), function (i, obj) {
                            $(".carga-select-reg option[value='" + obj.especialidad + "']").css("color", "red").attr("data-cargado", 1);
                            $(".carga-select-reg").selectpicker("refresh");
                        });
                    }
                    else {

                        $("#divRegistroEncuentro").modal('show');
                    }
                }

                            $("#divPluripatologico").attr("data-month", bubble.attr("data-month"));
                $("#divRegEncuentro").attr("data-month", bubble.attr("data-month"));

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
                };

        self.timelineWrapper.initializeBubbles(encuentro, function () {
            RemoveProgressMessage();
                });
            });

        $("#registroEncuentroBtn").click(function () {
                
                if ($(".medico-select-reg").selectpicker("val").length == 0 && pluripatologico == "S") {
            new PNotify({ text: "Seleccione una especialidad para continuar.", type: "warning", title: "Error" });
        return;
                }
        $('#DiagnosticoModalCenter').modal('hide');
        var opt = $("#formRegistrosEncuentro")[0].elements["registroEncuentroOption"];
        var especialidad = $(".medico-select-reg").selectpicker("val");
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
        .modal({backdrop: "static" });

        var title = selected;
        console.warn(selected);
        $("#divPluripatologico .tipo-registro-encuentro").text(selected);
        $("#divPluripatologico .especialidad-field").text($("div.medico-select-reg button").attr("title"));

                }
        else {

            $("#divRegistroEncuentro").modal('hide');

        $("#divRegEncuentro").attr("data-tipo-registro", selected)
        .attr("data-especialidad", especialidad)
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

        function pad(str, max) {
            str = str.toString();
        return str.length < max ?pad("0" + str, max) : str;
            }

    
}