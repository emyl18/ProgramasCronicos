$.prototype.datepicker = function (a) {

    if (a = "setDate") {
        $(this).val("");
    }

    $(this).each(function () {
        $(this).attr("type", "date");
    })
}


$(document).ready(function () {

    var espe = $("#paliativo").val();
    debugger
    if (espe && espe != "") {
        $(".divEsas").removeClass("ocultar");
        // $(".required-mark").addClass("ocultar");
        $("#ocultarcampo").addClass("ocultar");
        $("#frecuencia_cardiaca").removeClass("ocultar");
        $("#frecuencia_resp").removeClass("ocultar");
        $("#saturacion_o2").removeClass("ocultar");
        $("#temperatura").removeClass("ocultar");
        $("#escalaEsas").removeClass("ocultar");




    }
    else {
        $(".required-mark").removeClass("ocultar");

        $(".divEsas").addClass("ocultar");
        $("#ocultarcampo").removeClass("ocultar");
        $("#frecuencia_cardiaca").addClass("ocultar");
        $("#frecuencia_resp").addClass("ocultar");
        $("#saturacion_o2").addClass("ocultar");
        $("#temperatura").addClass("ocultar");
        $("#escalaEsas").addClass("ocultar");
        //$("#divRegEncuentro [data-field='perimetro_abdominal']").removeAttr("data-parsley-required");
        //$("#divRegEncuentro [data-field='perimetro_cadera']").removeAttr("data-parsley-required");
    }

});



if (formularios) {
    formularios.divPluripatologico = {};
    (function ($, tabs) {

        //$(".tab-content").css("height", screen.height - 368);
        //$(".tab-pane-content").css("height", screen.height - 378);

        function DisplayCurrentTime() {
            var date = new Date();
            var hours = date.getHours() > 12 ? date.getHours() - 12 : date.getHours();
            var am_pm = date.getHours() >= 12 ? "PM" : "AM";
            hours = hours < 10 ? "0" + hours : hours;
            var minutes = date.getMinutes() < 10 ? "0" + date.getMinutes() : date.getMinutes();
            //var seconds = date.getSeconds() < 10 ? "0" + date.getSeconds() : date.getSeconds();
            //time = hours + ":" + minutes + ":" + seconds + " " + am_pm;
            time = hours + ":" + minutes + " " + am_pm;
            return time;
        };
        var NO_SITUACION = "Se requiere al menos una Situación médica dentro del registro de encuentro.";
        var NO_DIAGNOSTICO_AGREGADO = "Se requiere al menos un diagnóstico dentro del registro de encuentro.";
        var VALOR_LIMITE_DIASTOLICO = "Valor inválido dentro del campo <b>Presión Diastólica</b> (Mínimo : 40, Máximo : 200).";
        var VALOR_LIMITE_SISTOLICO = "Valor inválido dentro del campo <b>Presión Sistólica</b> (Mínimo : 80, Máximo : 250).";
        var VALOR_PERIMETRO_LIMITE = "Valor inválido dentro del campo <b>Talla</b> (Min :4, Máximo : 9).";
        var VALOR_PESO_LIMITE = "Valor inválido dentro del campo <b>Perímetro peso</b> (Min : 40, Máximo : 1000).";
        var FECHA_VISITA_MAYOR_ACTUAL = "Favor de seleccionar una fecha mayor a la actual en caso de querer agregar un valor.";
        var FECHA_MAYOR_ACTUAL = "Favor de seleccionar una fecha menor o igual a la actual dentro de este campo.";
        var VALOR_OXIMETRIA_LIMITE = "Valor inválido dentro del campo <b>Oximetria</b> (Minimo : 1 Máximo : 110).";
        var VALOR_CADERA_LIMITE = "Valor inválido dentro del campo <b>Perimetro Cadera</b> (Min : 1, Máximo : 110).";
        var VALOR_ABDOMINAL_LIMITE = "Valor inválido dentro del campo <b>Perimetro Abdominal</b> (Min : 10).";
        var NO_ESCALAESAS_AGREGADO = "Se requiere al menos una escala ESAS dentro del registro de encuentro.";
        var date = new Date();
        var year = date.getFullYear();

        var month = (1 + date.getMonth()).toString();
        month = month.length > 1 ? month : '0' + month;

        var day = date.getDate().toString();
        day = day.length > 1 ? day : '0' + day;

        var fechaActual = month + '/' + day + '/' + year;


        var cedula = $("#txtcedula2[data-cedula]").text();
        var afiliado = $("#lbafiliado").text();


        function AddItemTable(tableBody, items, types, value, onItemDeleted) {
            this.onItemDeleted = onItemDeleted || {};
            var elem = $("<tr>");
            elem.attr("data-value", value);

            elem.attr("data-form-type", types);

            var eliminarBtn = $('<button class="btn btn-default"><span class="glyphicon glyphicon-remove" aria-hidden="true"></span></button>');
            eliminarBtn.click(function () {
                elem.remove();

                if (typeof (onItemDeleted) == "function")
                    onItemDeleted(items, value, types);
            });

            items.eliminar = eliminarBtn;

            for (var i in items) {
                var td = $("<td>");

                if (typeof items[i] == "string") {
                    td.append(items[i]);

                    if (typeof items[i] == "string")
                        td.attr("data-keyname", i);
                }
                else {
                    if (items[i] != null) {

                        if (items[i].description) {
                            td.attr("data-keyname", i);
                            td.append(items[i].description);
                            td.attr("data-value", items[i].value);
                        }
                        else {
                            td.append(items[i]);
                        }
                    }
                    else { td.append(items[i]); }


                }

                td.addClass("table-row-reg");

                elem.append(td);
            }

            tableBody.append(elem);
            $(elem).hide();
            $(elem).fadeIn();
            //$(elem).fadeIn("slow");

        }


        formularios.divPluripatologico.Guardar = function () {
            tabs.active = 2;
            tabs.NextTab();
            tabs.active = tabs.maxTab;
            tabs.NextTab();
            $("#divPluripatologico .alert-danger").hide();
            debugger
            var tipoRegistro = $("#divPluripatologico").attr("data-tipo-registro");
            if (!tipoRegistro) {
                tipoRegistro = $("#divRegEncuentro").attr("data-tipo-registro");
            }
            var result = {};
            var ptr = result;
            //nuevos campos mwillmore



            // get all Categories with data-fields.
            $("#divPluripatologico div[data-category]").each(function (i, obj) {

                var getDataFromField = function (_field) {
                    if (_field.attr("type") == "checkbox") {
                        ptr[_field.attr("data-field")] = _field.prop("checked");
                    }
                    else if (_field.attr("type") == "number") {

                        var fieldVal = _field.hasClass("has-placeholder") ? 0 : _field.val();
                        ptr[_field.attr("data-field")] = fieldVal.length > 0 ? parseFloat(fieldVal) : 0;
                    }
                    else {
                        ptr[_field.attr("data-field")] = _field.val();
                    }
                }

                $(obj).find("[data-field]").each(function (index, field) {
                    //console.warn(index);
                    var _field = $(field);
                    if (_field.attr("data-unique-tipo")) {
                        var tipos = _field.parent().attr("data-tipo-field").split(",");

                        for (var i in tipos) {
                            var iter = tipos[i];


                            if (iter == tipoRegistro) {
                                getDataFromField(_field);
                                break;
                            }

                        }

                    }
                    else {
                        getDataFromField(_field);
                    }
                });

                $(obj).find("*[data-tipo-field='" + tipoRegistro + "']").find("[data-field]").each(function (index, field) {
                    var _field = $(field);
                    getDataFromField(_field);
                });

            });

            result.nombre = $("#divPluripatologico [data-field='nombre']").val();
            //result.Comentario_Consulta = $("#txtComentario").val();
            result.otros_comentarios = $("#txtComentario").val()
            result.especialidad = $("#divPluripatologico").attr("data-especialidad");
            result.cedula = cedula;
            result.afiliado = afiliado;
            result.periodo = $("#divPluripatologico").attr("data-month") + $(".years-encuentro").val();
            // debugger
            var mes0 = new Date().getMonth() + 1;
            if (mes0 < 10) {
                mes0 = '0' + mes0;
            }
            var y = pad(new Date().getFullYear(), 4) + accounting.parse(mes0);

            var x = $(".years-encuentro").val() + $("#divPluripatologico").attr("data-month");

            var mes2 = accounting.parse(mes0);
            var mes = $("#divRegEncuentro").attr("data-month");
            if (mes2 < 10) {
                mes2 = "0" + mes2.toString(); //string(mes2);
                y = pad(new Date().getFullYear(), 4) + mes2// $(".years-encuentro").val() + mes2;
            }
            var d = "";
            if (mes.length == 1) {
                mes = "0" + mes.toString();//String(mes);
                d = $(".years-encuentro").val() + mes;
            }
            else {
                d = $(".years-encuentro").val() + $("#divRegEncuentro").attr("data-month");
            }
            var x = d;// $(".years-encuentro").val() + $("#divRegEncuentro").attr("data-month");

            var fecha_servicio = $("#divRegEncuentro").attr("data-month") + "-01-" + $(".years-encuentro").val();

            if ((y - x) > 1 ) {
                tabs.noError = false;
                tabs.notifyError({ title: 'Error', text: "Este registro no puede ser modificado.", type: 'notice' });
                return;
            }


            result.tipo_registro = tipoRegistro;

            if ($("#divPluripatologico").attr("data-registro-id")) {
                result.Id = parseInt($("#divPluripatologico").attr("data-registro-id")) || 0;
                //console.warn(result.Id);
            }


            // get tablas diagnostico y medicina.
            var tables = $("#divPluripatologico table[data-category-table]");
            tables.each(function (i, table) {
                var propName = $(table).attr("data-category-table");
                if (propName == "diagnosticos") {
                    propName = "diagnosticosPaliativo";
                }
                var ptr = result[propName] = [];
                // debugger
                $(table).find("tbody").find("tr").each(function (i, row) {
                    var item = {};
                    $(row).find("td").each(function (i, cell) {
                        var _cell = $(cell);
                        var attr = _cell.attr("data-keyname");
                        if (attr) {
                            item[_cell.attr("data-keyname")] = ($(_cell).attr("data-value") && $(_cell).attr("data-value").length > 0) ? $(_cell).attr("data-value") : _cell.text();
                        }
                    });
                    ptr.push(item);
                });
            });


            var invalid = false;
            var firstInvalidTab = null;
            var espe = $("#paliativo").val();
            if (espe == "") {



                $("#divPluripatologico input[data-required-field], #divPluripatologico select[data-required-field]").each(function () {
                    console.warn(this);
                    console.warn($(this).val());
                    console.warn($(this).val().length);
                    console.warn($(this).hasClass("has-placeholder"));

                    if ($(this).val().length == 0 || $(this).hasClass("has-placeholder")) {

                        if (firstInvalidTab == null) {
                            var id = $(this).closest(".tab-pane").attr("id");
                            firstInvalidTab = $("#divPluripatologico .nav li a[href='#" + id + "']").attr("data-tab-id");
                        }

                        invalid = true;
                        $(this).addClass("required-warning");
                    }
                });

                //if (tipoRegistro != "Hipertension_Arterial_Diabetes") {
                //    var fechaTiempo = $(".fecha-servicio-lbl").text().split("-");
                //    result.fecha_servicio = fechaTiempo[0].trim();
                //    result.tiempo_servicio = fechaTiempo[1].trim();
                //};

                if (result.diagnosticos.length == 0) {
                    tabs.goToTab(1)
                    tabs.noError = false;
                    tabs.notifyError({ title: 'Error', text: NO_DIAGNOSTICO_AGREGADO, type: 'error' });
                    //$("#divPluripatologico .common-alert")
                    //    .show()
                    //    .find(".error-message").text();
                    return;
                }


                if (result.presion_sistolica < 80 || result.presion_sistolica > 250) {
                    tabs.goToTab(3)
                    tabs.noError = false;
                    tabs.notifyError({ title: 'Error', text: VALOR_LIMITE_SISTOLICO, type: 'error' });
                    //$("#divPluripatologico .common-alert").show()
                    //    .find(".error-message")
                    //    .html(VALOR_LIMITE_SISTOLICO);
                    return;
                }

                if (result.presion_diastolica < 40 || result.presion_diastolica > 200) {
                    tabs.goToTab(3)
                    tabs.noError = false;
                    tabs.notifyError({ title: 'Error', text: VALOR_LIMITE_DIASTOLICO, type: 'error' });

                    //$("#divPluripatologico .common-alert").show()
                    //    .find(".error-message")
                    //    .html(VALOR_LIMITE_DIASTOLICO);
                    return;
                }
                // debugger
                if (result.oximetria < 0 || result.oximetria > 110) {
                    tabs.goToTab(3)
                    tabs.noError = false;
                    tabs.notifyError({ title: 'Error', text: VALOR_OXIMETRIA_LIMITE, type: 'error' });

                    //$("#divPluripatologico .common-alert").show()
                    //    .find(".error-message")
                    //    .html(VALOR_LIMITE_DIASTOLICO);
                    return;
                }

                if (result.perimetro_cadera < 0 || result.perimetro_cadera > 210) {
                    tabs.goToTab(3)
                    tabs.noError = false;
                    tabs.notifyError({ title: 'Error', text: VALOR_CADERA_LIMITE, type: 'error' });

                    //$("#divPluripatologico .common-alert").show()
                    //    .find(".error-message")
                    //    .html(VALOR_LIMITE_DIASTOLICO);
                    return;
                }



                if (result.perimetro_abdominal > 200) {
                    tabs.goToTab(3)
                    tabs.noError = false;
                    tabs.notifyError({ title: 'Error', text: VALOR_PERIMETRO_LIMITE, type: 'error' });

                    //$("#divPluripatologico .common-alert").show()
                    //    .find(".error-message")
                    //    .html(VALOR_LIMITE_DIASTOLICO);
                    return;
                }





            }

            debugger
            if (result.escalaEsas.length == 0) {
                tabs.goToTab(1)
                tabs.noError = false;
                tabs.notifyError({ title: 'Error', text: NO_ESCALAESAS_AGREGADO, type: 'error' });
                //$("#divPluripatologico .common-alert")
                //    .show()
                //    .find(".error-message").text();
                return;
            }

            if ($("#txtComentario").val().length == 0) {
                tabs.goToTab(1)
                tabs.noError = false;
                tabs.notifyError({ title: 'Error', text: "Campo de comentarios es obligatorio", type: 'error' });
                return;
            }
            if (invalid) {
                //console.warn("invalid field: ", invalid);
                tabs.goToTab(firstInvalidTab);
                tabs.noError = false;
                tabs.notifyError({ title: 'Error', text: "Algunos campos requeridos se encuentran vacios, favor rellenarlos.", type: 'notice' });
                //$("#divPluripatologico .required-alert").show();
                return;
            }
            else {
                debugger
                //  result.fecha_servicio = fecha_servicio;
                var fechaTiempo = $(".fecha-servicio-lbl").text().split("-");
                result.fecha_servicio = fechaTiempo[0].trim();
                result.num_autorizacion = $("#divPluripatologico").attr("data-auto");
                result.fecha_Fallecimiento = $("#fecha_Fallecimiento").val();
                result.lugar_fallecimiento = $("#lugar_fallecimiento :selected").val();
                result.opioides = $("#opioides :selected").val();
                var actionUrl = urlaction + "/programas/GuardarSeguimientoTelefonico";
                $.ajax({
                    url: actionUrl,
                    method: "POST",
                    data: result,
                    success: function (response) {
                        tabs.successNotify();

                        setTimeout(function () {
                            window.location.href = urlaction + "/programas/Telefonico?plastico=" + afiliado
                        }, 2000);

                        //new PNotify({title: 'Aviso', text: 'Registro de Encuentro guardado exitosamente!', type: 'success' });
                        //console.warn(response);
                    },
                    error: function (err) {
                        tabs.notifyError({ title: 'Error', text: 'Ocurrió un error al crear el Seguimiento telefonico.', type: 'error' });
                        //console.warn(err);
                    }
                });

                //$('#divPluripatologico').modal('hide');
            }
        }


        $("#divPluripatologico .last-tab-buttons").css("display", "");
        $("#divPluripatologico *[data-datepicker]").datepicker({
            locale: {
                format: 'DD/MM/YYYY'
            }
        });
        $("#divPluripatologico *[data-timepicker]").timepicker({
            showPeriod: true,
            hourText: 'Horas',
            minuteText: 'Minutos',
            myPosition: 'right top',
            atPosition: 'right bottom',
        });

        //$("#divPluripatologico *[data-timepicker]").mask("__:__ __").val("");

        //$("#divPluripatologico .vigencia-condicion").datepicker();
        $("#divPluripatologico fecha-envio").html("01/01/0101");

        //$("#divPluripatologico .medico-select").on("changed.bs.select", function () {
        //    var val = $("#divPluripatologico .medico-select").selectpicker("val");
        //    var picker = $("#divPluripatologico .medico-fecha-visita");

        //    //if (val.length == 0)
        //    //    $("#divPluripatologico .agregar-medico-btn").prop("disabled", true);
        //    //else {
        //    //    if (val == "Medico_General" || val == "Actividades_Educativas" || val == "Endocrinologo")
        //    //        picker.prop("disabled", true);
        //    //    else
        //    //        picker.prop("disabled", false);

        //    //    $("#divPluripatologico .agregar-medico-btn").prop("disabled", false);
        //    //}


        //});

        $("#divPluripatologico .diagnostico-select").on("changed.bs.select", function () {
            //debugger
            var val = $("#divPluripatologico .diagnostico-select").selectpicker("val");

            if (val.length == 0 || val == "0")
                $("#divPluripatologico .agregar-diagnostico-btn").prop("disabled", true);
            else {
                $("#divPluripatologico .agregar-diagnostico-btn").prop("disabled", false);
            }
        });
        $("#divPluripatologico .diagnosticoDefuncion-select").on("changed.bs.select", function () {
            //debugger
            var val = $("#divPluripatologico .diagnosticoDefuncion-select").selectpicker("val");

            if (val.length == 0 || val == "0")
                $("#divPluripatologico .agregar-diagnosticoDefuncion-btn").prop("disabled", true);
            else {
                $("#divPluripatologico .agregar-diagnosticoDefuncion-btn").prop("disabled", false);
            }
        });


        $("#divPluripatologico .sentimiento-select").on("changed.bs.select", function () {
            //debugger
            var val = $("#divPluripatologico .sentimiento-select").selectpicker("val");

            if (val && val.length == 0 || val == "")
                $("#divPluripatologico .agregar-sentimiento-btn").prop("disabled", true);
            else {
                $("#divPluripatologico .agregar-sentimiento-btn").prop("disabled", false);
            }
        });


        //SituacionesMedicas-select
        $("#divPluripatologico .SituacionesMedicas-select").on("changed.bs.select", function () {


            //$(this).selectpicker("val");
            //$(#foo).find("option:selected").val();
            var val = $(".selectpicker[name='ddlSituacionesMedicas2']").selectpicker("val")




            if (val.length == 0 || val == "0")
                $("#divPluripatologico .agregar-Situaciones-btn").prop("disabled", true);
            else {
                $("#divPluripatologico .agregar-Situaciones-btn").prop("disabled", false);
            }


        });

        $("#divPluripatologico input[data-required-field], select[data-required-field]").blur(function () {
            if ($(this).hasClass("required-warning") && $(this).val().length > 0) {
                $(this).removeClass("required-warning");
            }
        });

        $("#divPluripatologico").on("hidden.bs.modal", function (e) {
            $("#divPluripatologico .invalid-mark").each(function () {
                this.value = "";
                $(this).removeClass("invalid-mark");
                $(this).attr("type", "number");
            });

            tabs.active = 0;
            PNotify.removeAll();

            // dettach idRegistro
            $("#divPluripatologico").removeAttr("data-registro-id");

            $("#divPluripatologico .alert-danger").hide();
            $("#divPluripatologico .medico-select").selectpicker("val", "");
            $("#divPluripatologico .diagnostico-select").selectpicker("val", "");
            $("#divPluripatologico .sentimiento-select").selectpicker("val", "");
            $("#divPluripatologico .SituacionesMedicas-select").selectpicker("val", "");
            $("#divPluripatologico").removeAttr("data-tipo-registro");

            $("#divPluripatologico div[data-category]").each(function (i, obj) {
                $(obj).find("[data-field]").each(function (index, field) {
                    var _field = $(field);
                    if (_field.attr("type") == "checkbox") {
                        _field.prop("checked", false);
                    }
                    else {
                        _field.val("");
                    }
                });
            });

            $("#divPluripatologico input[data-required-field], select[data-required-field]").each(function () {
                $(this).removeClass("required-warning");
            });

            var tables = $("#divPluripatologico table[data-category-table]").each(function () {
                var cat = $(this);

                if (cat.attr("data-category-table") == "medicos") {
                    cat.find("tbody").find("tr").each(function () {
                        var row = $(this);
                        //var option = new Option(row.find("td[data-keyname='tipo']").text(), row.attr("data-value"), false, false);

                        //$("#divPluripatologico .medico-select").find("option[value='" + row.attr("data-value") + "']").css({ color: "black" }).prop("disabled", false);

                        //console.warn(row.attr("data-form-type"));
                        //$(option).attr("data-item-field", row.attr("data-form-type"));
                        //$(option).insertAfter($("#divPluripatologico .medico-select").find("option").first());

                        row.remove();
                    });
                    //$("#divPluripatologico .medico-select").selectpicker("refresh");
                }
                else {
                    cat.find("tbody").find("tr").remove();
                }

            });
            $('#divPluripatologico .nav a[data-tab-id="' + 0 + '"]').tab('show');
            $("#divPluripatologico .next-tab").prop("disabled", false);
            $("#divPluripatologico .last-tab-buttons").css("display", "");
            //$("#divPluripatologico .medico-select").find("*[data-item-field]").show();
        });

        $("#divPluripatologico").on('show.bs.modal', function (e) {
            var modalInstance = $("#divPluripatologico");
            //$("#divPluripatologico .reg-encuentro-loading").show();
            DisplayProgressMessage();
            $("#divPluripatologico .reg-encuentro-content").hide();
            // debugger
            $("#divPluripatologico input").each(function () {

                $(this).addClass("input-sm");
            });

            $("#tabsRegistroPluripatologico").hide();

            var tipoRegistro = modalInstance.attr("data-tipo-registro");

            var campos = $("#divPluripatologico *[data-tipo-field]");
            campos.each(function () {
                var found = false;
                var formularios = $(this).attr("data-tipo-field");

                if (formularios.indexOf(",") >= 0)
                    formularios = formularios.split(",");
                else
                    formularios = [formularios];

                for (var i in formularios) {
                    var iter = formularios[i];

                    if (iter.trim() == tipoRegistro) {
                        found = true;
                        break;
                    }
                }

                if (found == true) $(this).show();
                else $(this).hide();

            });


            // oculta opciones tab. 5.
            $("#divPluripatologico *[data-category-container]").each(function () {
                var found = false;
                var tipos = $(this).attr("data-category-container");


                if (tipos && tipos.length > 0) {
                    if (tipos.indexOf(",") >= 0)
                        tipos = tipos.split(",");
                    else
                        tipos = [tipos];

                    for (var i in tipos) {
                        var iter = tipos[i];

                        if (iter.trim() == tipoRegistro) {
                            found = true;
                            break;
                        }
                    }

                    if (found == true) $(this).show();
                    else $(this).hide();
                }
            });
        });
        var idregistroValidar = 0;
        $("#divPluripatologico").on('shown.bs.modal', function (e) {
            //var modalInstance = $("#divPluripatologico");
            var modalInstance = $("#divPluripatologico");
            idregistroValidar = 0;
            var idRegistro = modalInstance.attr("data-registro-id");
            if (idRegistro && idRegistro.length > 0) {
                idregistroValidar = idRegistro;
            }
            else {
                idregistroValidar = 0;
            }

            $(" #divPluripatologico [type='number']").each(function () {
                var obj = this;

                var left = parseInt($(obj).attr("data-n-left") || 3);
                var right = parseInt($(obj).attr("data-n-right") || 2);
                var mask = "000.00"; //"0".repeat(left) + (right && right > 0 ? "." + "0".repeat(right) : "");

                //console.warn(obj);
                //console.warn($(obj).attr("data-field"), $(obj).hasClass("has-placeholder"), $(obj).val(), mask);

                if (!$(obj).hasClass("has-placeholder")) {
                    $(obj).addClass("has-placeholder");
                }
                //console.warn(mask);
                $(obj).val(mask);
            });
            console.warn(idRegistro);
            //buscar

            debugger

            if (idRegistro && idRegistro.length > 0 && idRegistro != 0) {
                var urlAction = urlaction + "/programas/ConsultaSeguimentoTelefonico?idRegistro=" + idRegistro;
                $.ajax({
                    url: urlAction,
                    method: "POST",
                    success: function (response) {
                        //$("#divPluripatologico .reg-encuentro-loading").hide();
                        RemoveProgressMessage();
                        $("#divPluripatologico .reg-encuentro-content").show();
                        console.log(response);

                        for (var i in response) {

                            var val = response[i];




                            if (i == "referimiento" && val && val.length > 0) {
                                var table = $("#divPluripatologico .referimiento-table tbody");
                                //var select = $("#divPluripatologico .diagnostico-select");
                                for (var x in val) {
                                    var iter = val[x];


                                    //iter.diagnostico = {
                                    //    description: iter.diagnostico,
                                    //    value: iter.diagnostico
                                    //}

                                    //iter.frecuencia = {
                                    //    description: iter.frecuencia,//$("select.e-frecuencia-med option[value='" + iter.frecuencia + "']").text(),
                                    //    value: iter.frecuencia
                                    //}

                                    //var values = { codigo: select.selectpicker('val'), descripcion: $("#divPluripatologico .diagnostico-select").find("button[data-toggle='dropdown']").attr("title") };
                                    AddItemTable(table, iter, iter.referimiento);
                                }
                            }

                            if (i == "medicamentos_prescritos" && val && val.length > 0) {
                                var table = $("#divPluripatologico .medicamentos-prescritos-table tbody");
                                //var select = $("#divPluripatologico .diagnostico-select");
                                for (var x in val) {
                                    var iter = val[x];


                                    iter.diagnostico = {
                                        description: iter.diagnostico,
                                        value: iter.diagnostico
                                    }

                                    iter.frecuencia = {
                                        description: iter.frecuencia,//$("select.e-frecuencia-med option[value='" + iter.frecuencia + "']").text(),
                                        value: iter.frecuencia
                                    }

                                    //var values = {codigo: select.selectpicker('val'), descripcion: $("#divPluripatologico .diagnostico-select").find("button[data-toggle='dropdown']").attr("title") };
                                    AddItemTable(table, iter, iter.codigo);
                                }
                            }
                            else if (i == "diagnosticos" && val && val.length > 0) {
                                var table = $("#divPluripatologico .diagnostico-table tbody");
                                //var select = $("#divPluripatologico .diagnostico-select");

                                for (var x in val) {
                                    var iter = val[x];
                                    //var values = {codigo: select.selectpicker('val'), descripcion: $("#divPluripatologico .diagnostico-select").find("button[data-toggle='dropdown']").attr("title") };
                                    AddItemTable(table, iter, iter.codigo);
                                }
                            }

                            else if (i == "Situaciones" && val && val.length > 0) {
                                var table = $("#divPluripatologico .Situaciones-table tbody");

                                for (var x in val) {
                                    var iter = val[x];
                                    AddItemTable(table, iter, iter.codigo);
                                }
                            }


                            else if (i == "diagnosticosDefuncion" && val && val.length > 0) {
                                var table = $("#divPluripatologico .diagnosticoDefuncion-table tbody");
                                //var select = $("#divPluripatologico .diagnostico-select");

                                for (var x in val) {
                                    var iter = val[x];
                                    //var values = {codigo: select.selectpicker('val'), descripcion: $("#divPluripatologico .diagnostico-select").find("button[data-toggle='dropdown']").attr("title") };
                                    AddItemTable(table, iter, iter.codigo);
                                }
                            }
                            else if (i == "escalaEsas" && val && val.length > 0) {
                                var table = $("#divPluripatologico .escalaEsas-table tbody");
                                //var select = $("#divPluripatologico .diagnostico-select");

                                for (var x in val) {
                                    var iter = val[x];
                                    //var values = {codigo: select.selectpicker('val'), descripcion: $("#divPluripatologico .diagnostico-select").find("button[data-toggle='dropdown']").attr("title") };
                                    AddItemTable(table, iter, iter.codigo);
                                }
                            }
                            else if (i == "Alergias_historico" && val && val.length > 0) {
                                var table = $("#divPluripatologico .alergia-historico-table tbody");
                                //var select = $("#divPluripatologico .diagnostico-select");

                                for (var x in val) {
                                    var iter = val[x];
                                    //var values = {codigo: select.selectpicker('val'), descripcion: $("#divPluripatologico .diagnostico-select").find("button[data-toggle='dropdown']").attr("title") };
                                    AddItemTable(table, iter, iter.codigo);
                                }
                            }
                            else if (i == "Familiar_historico" && val && val.length > 0) {
                                var table = $("#divPluripatologico .familiar-historico-table tbody");
                                //var select = $("#divPluripatologico .diagnostico-select");

                                for (var x in val) {
                                    var iter = val[x];
                                    //var values = {codigo: select.selectpicker('val'), descripcion: $("#divPluripatologico .diagnostico-select").find("button[data-toggle='dropdown']").attr("title") };
                                    AddItemTable(table, iter, iter.codigo);
                                }
                            }
                            else {
                                if (typeof (val) == "boolean") {
                                    var _field = $("#divPluripatologico *[data-field='" + i + "']");
                                    _field.prop("checked", val);
                                }
                                else if (typeof (val) == "string") {
                                    if (val && val.length > 0) {
                                        var _field = $("#divPluripatologico *[data-field='" + i + "']");
                                        _field.val(val);

                                    }
                                }
                                else if (typeof (val) == "number") {
                                    if (val && val > 0) {
                                        var _field = $("#divPluripatologico *[data-field='" + i + "']");
                                        _field.removeClass("has-placeholder");
                                        _field.val(val);
                                    }
                                }


                            }
                            if (i == "opioides" && val && val.length > 0) {

                                // $("#opioides :selected").val(val);
                                $("#opioides").val(val).change();;

                            }
                            if (i == "lugar_fallecimiento" && val && val.length > 0) {

                                // $("#opioides :selected").val(val);
                                $("#lugar_fallecimiento").val(val).change();;

                            }
                            if (i == "otros_comentarios" && val && val.length > 0) {

                                // $("#opioides :selected").val(val);
                                $("#txtComentario").text(val);

                            }

                        }


                        $("#divPluripatologico [data-field='pulgadas']").change();


                        var _fecTiempo = (response.fecha_servicio || ""); //+ " -.- " + (response.tiempo_servicio || "");
                        if (response.fecha_servicio == null) {


                        }
                        else {
                            $("#divPluripatologico .fecha-servicio-lbl").text(_fecTiempo);
                        }

                        //$("#divPluripatologico #cbTabaquismo").change();
                        //$("#divPluripatologico #cbAlcohol").change();
                        var icc = $("#divPluripatologico [data-field='perimetro_abdominal']").val() / $("#divPluripatologico [data-field='perimetro_cadera']").val();
                        $("#divPluripatologico .icc-number").val(icc.toFixed(2));
                    }
                });
            }
            else {

                var urlAction = urlaction + "/programas/ConsultaPluripatologicoUlt?cedula=" + $("#txtcedula2[data-cedula]").text();
                $.ajax({
                    url: urlAction,
                    method: "POST",
                    success: function (response) {
                        //$("#divPluripatologico .reg-encuentro-loading").hide();
                        RemoveProgressMessage();
                        $("#divPluripatologico .reg-encuentro-content").show();

                        for (var i in response) {

                            var val = response[i];

                            if (i == "medicamentos_prescritos" && val && val.length > 0) {
                                var table = $("#divPluripatologico .medicamentos-prescritos-table tbody");
                                //var select = $("#divPluripatologico .diagnostico-select");
                                for (var x in val) {
                                    var iter = val[x];


                                    iter.diagnostico = {
                                        description: iter.diagnostico,
                                        value: iter.diagnostico
                                    }

                                    iter.frecuencia = {
                                        description: iter.frecuencia,//$("select.e-frecuencia-med option[value='" + iter.frecuencia + "']").text(),
                                        value: iter.frecuencia
                                    }

                                    //var values = {codigo: select.selectpicker('val'), descripcion: $("#divPluripatologico .diagnostico-select").find("button[data-toggle='dropdown']").attr("title") };
                                    AddItemTable(table, iter, iter.diagnostico);
                                }
                            }
                            else if (i == "diagnosticos" && val && val.length > 0) {
                                var table = $("#divPluripatologico .diagnostico-table tbody");
                                //var select = $("#divPluripatologico .diagnostico-select");

                                for (var x in val) {
                                    var iter = val[x];
                                    //var values = {codigo: select.selectpicker('val'), descripcion: $("#divPluripatologico .diagnostico-select").find("button[data-toggle='dropdown']").attr("title") };
                                    AddItemTable(table, iter, iter.codigo);
                                }
                            }
                            else if (i == "Situaciones" && val && val.length > 0) {
                                var table = $("#divPluripatologico .Situaciones-table tbody");

                                for (var x in val) {
                                    var iter = val[x];
                                    AddItemTable(table, iter, iter.codigo);
                                }
                            }
                            else if (i == "Familiar_historico" && val && val.length > 0) {
                                var table = $("#divPluripatologico .familiar-historico-table tbody");
                                //var select = $("#divPluripatologico .diagnostico-select");

                                for (var x in val) {
                                    var iter = val[x];

                                    //var values = {codigo: select.selectpicker('val'), descripcion: $("#divPluripatologico .diagnostico-select").find("button[data-toggle='dropdown']").attr("title") };
                                    AddItemTable(table, iter, iter.codigo);
                                }
                            }
                            else if (i == "Alergias_historico" && val && val.length > 0) {
                                var table = $("#divPluripatologico .alergia-historico-table tbody");
                                //var select = $("#divPluripatologico .diagnostico-select");

                                for (var x in val) {
                                    var iter = val[x];
                                    //var values = {codigo: select.selectpicker('val'), descripcion: $("#divPluripatologico .diagnostico-select").find("button[data-toggle='dropdown']").attr("title") };

                                    AddItemTable(table, iter, iter.codigo);
                                }
                            }
                            else {
                                if (typeof (val) == "boolean") {
                                    var _field = $("#divPluripatologico *[data-field='" + i + "']");
                                    _field.prop("checked", val);
                                }
                                else if (typeof (val) == "string") {
                                    if (val && val.length > 0) {
                                        var _field = $("#divPluripatologico *[data-field='" + i + "']");
                                        _field.val(val);

                                    }
                                }
                                else if (typeof (val) == "number") {
                                    if (val && val > 0) {
                                        var _field = $("#divPluripatologico *[data-field='" + i + "']");
                                        _field.removeClass("has-placeholder");
                                        _field.val(val);
                                    }
                                }

                            }
                        }


                        $("#divPluripatologico [data-field='pulgadas']").change();
                        $(".tipo-consulta").val("consulta_seguimiento");
                        //$("#divPluripatologico #cbTabaquismo").change();
                        //$("#divPluripatologico #cbAlcohol").change();

                        var d = new Date(fechaActual).getMonth() + 1;
                        var a = new Date(fechaActual).getFullYear();
                        // alert(d + " " + $("#divRegEncuentro").attr("data-month") + " anio " + a + " anio2" + $(".years-encuentro").val());

                        if (a == $(".years-encuentro").val() && $("#divPluripatologico").attr("data-month") == d) {
                            $("#divRegEncuentro .fecha-servicio-lbl").text(mifecha);
                            $("#divPluripatologico .fecha-servicio-lbl").text(fechaActual);
                        }
                        else {
                            var mifecha = $("#divPluripatologico").attr("data-month") + "/01" + "/" + $(".years-encuentro").val() + " -.- " + DisplayCurrentTime();

                            $("#divRegEncuentro .fecha-servicio-lbl").text(mifecha);
                            $("#divPluripatologico .fecha-servicio-lbl").text(mifecha);
                        }
                    }
                });



                var mifecha = $("#divPluripatologico").attr("data-month") + "/01" + "/" + $(".years-encuentro").val() + " -.- " + DisplayCurrentTime();

                //$("#divRegEncuentro .fecha-servicio-lbl").text(mifecha);
                $("#divRegEncuentro .fecha-servicio-lbl").text(fechaActual + " -.- " + DisplayCurrentTime());
                $("#divPluripatologico .fecha-servicio-lbl").text(fechaActual + " -.- " + DisplayCurrentTime());
                //$("#divPluripatologico .reg-encuentro-loading").hide();
                RemoveProgressMessage();
                $("#divPluripatologico .reg-encuentro-content").show();
                $("#divPluripatologico .metros-number").val("");
                $("#divPluripatologico .imc-number").val("");
                $("#divPluripatologico .icc-number").val("");
            }

            tabs.activeNotif = 0;
            tabs.pNotifyStack = {
                'dir1': 'down',
                'dir2': 'left',
                "context": $("#divPluripatologico .modal-content"),
            };

            tabs.successNotify = function () {
                new PNotify({
                    title: "",
                    text: "Guardando...",
                    type: "success",
                    stack: {
                        'dir1': 'down',
                        'dir2': 'left',
                        'firstpos2': 25,
                        "context": $("#divPluripatologico .modal-content"),
                        'modal': true,
                        'overlayClose': true
                    }
                });
            }

            tabs.notifyError = function (obj) {
                if (tabs.active == 2 || tabs.activeNotif == 2) {
                    PNotify.removeAll();
                    tabs.activeNotif = 0;
                }

                tabs.activeNotif++;

                new PNotify({
                    title: "Error",
                    text: obj.text,
                    type: "notice",
                    stack: tabs.pNotifyStack,
                    after_close: function (notice, timer_hide) {
                        tabs.activeNotif--;
                    }
                });
            }

            tabs.active = 0;
            tabs.maxTab = $("#divPluripatologico .nav li[role='presentation']").length - 1;
            console.warn(tabs.maxTab);
            tabs.noError = true;
            tabs.NextTab = function () {

                if (tabs.active == 0) {

                    if ($("#divPluripatologico [data-field='tipo_visita']").val() == "") {
                        tabs.notifyError({ title: 'Error', text: 'Seleccione el tipo de visita.', type: 'error' });
                        tabs.noError = false;
                        $("#divPluripatologico [data-field='tipo_visita']").focus();
                        return;
                    }
                    //
                    if ($("#cbTabaquismo").val() == "ex_fumador" && $(".fecha_dejo_tabaquismo").val() == "") {
                        tabs.notifyError({ title: 'Error', text: 'Seleccione fecha en la que lo dejó.', type: 'error' });
                        tabs.noError = false;
                        $(".fecha_dejo_tabaquismo").focus();
                        return;
                    }
                    //
                    if ($("#cbTabaquismo").val() == "fuma") {
                        if ($(".frecuencia_tabaquismo").val() == "" || $(".duracion_tabaquismo").val() == "" || accounting.parse($(".cantidad_tabaquismo").val()) == 0 || $(".Presentacion_tabaquismo").val() == "") {
                            tabs.notifyError({ title: 'Error', text: 'Los campos de tabaquismo son requeridos.', type: 'error' });
                            tabs.noError = false;
                            return;
                        }
                    }
                    //--------------------------------------------------------------------
                    if ($("#cbAlcohol").val() == "ex_alcohol" && $(".fecha_dejo_Alcohol").val() == "") {
                        tabs.notifyError({ title: 'Error', text: 'Seleccione fecha en la que lo dejó.', type: 'error' });
                        tabs.noError = false;
                        $(".fecha_dejo_Alcohol").focus();
                        return;
                    }
                    if ($("#cbAlcohol").val() == "alcoholico") {
                        if ($(".frecuencia_Alcohol").val() == "" || $(".duracion_Alcohol").val() == "" || accounting.parse($(".cantidad_Alcohol").val()) == 0 || $("#presentacion_alcohol").val() == "") {
                            tabs.notifyError({ title: 'Error', text: 'Los campos de Alcohol son requeridos.', type: 'error' });
                            tabs.noError = false;
                            return;
                        }
                    }
                }
                else if (tabs.active == 1 && $("#divPluripatologico [data-category-table='diagnosticos'] tbody tr").length == 0) {
                    tabs.notifyError({ title: 'Error', text: NO_DIAGNOSTICO_AGREGADO, type: 'error' });

                    //$("#divPluripatologico .common-alert")
                    //    .show()
                    //    .find(".error-message").text(NO_DIAGNOSTICO_AGREGADO);
                    tabs.noError = false;
                    return;
                }
                else if (tabs.active == 2) {
                    var sistolicaObj = $("#divPluripatologico [data-field='presion_sistolica']");
                    field = parseFloat(sistolicaObj.val()) || 0;

                    //if (!sistolicaObj.hasClass("has-placeholder") && (field < 80 || field > 250))
                    if (field < 80 || field > 250) {
                        tabs.notifyError({ title: 'Error', text: VALOR_LIMITE_SISTOLICO, type: 'error' });

                        //$("#divPluripatologico .common-alert").show()
                        //    .find(".error-message")
                        //    .html(VALOR_LIMITE_SISTOLICO);
                        tabs.noError = false;
                        sistolicaObj.focus();
                        return;
                    }

                    var perimetro_abdominalObj = $("#divPluripatologico [data-field='perimetro_abdominal']");
                    field = parseFloat(perimetro_abdominalObj.val()) || 0;


                    //no validar
                    //if (field == 0) {
                    //    tabs.notifyError({title: 'Error', text:VALOR_ABDOMINAL_LIMITE, type: 'error' });

                    //    tabs.noError = false;
                    //    perimetro_abdominalObj.focus();
                    //    return;
                    //}



                    var diastolicaObj = $("#divPluripatologico [data-field='presion_diastolica']");
                    var field = parseFloat(diastolicaObj.val()) || 0;

                    if (field < 40 || field > 200) {
                        tabs.notifyError({
                            title: 'Error',
                            text: VALOR_LIMITE_DIASTOLICO,
                            type: 'error'
                        });

                        //$("#divPluripatologico .common-alert").show()
                        //    .find(".error-message")
                        //    .html(VALOR_LIMITE_DIASTOLICO);
                        tabs.noError = false;
                        diastolicaObj.focus()
                        return;
                    }



                    var perimetroPesoObj = $("#divPluripatologico [data-field='peso_kg']");
                    var field = parseFloat(perimetroPesoObj.val()) || 0;

                    if (field < 40 || field > 1000) {
                        tabs.notifyError({
                            title: 'Error',
                            text: VALOR_PESO_LIMITE,
                            type: 'error'
                        });

                        //$("#divPluripatologico .common-alert").show()
                        //    .find(".error-message")
                        //    .html(VALOR_LIMITE_DIASTOLICO);
                        tabs.noError = false;
                        perimetroPesoObj.focus();
                        return;
                    }

                    var perimetroTallaObj = $("#divPluripatologico [data-field='pulgadas']");
                    var field = parseFloat(perimetroTallaObj.val()) || 0;

                    if (field < 3 || field > 9) {
                        tabs.notifyError({
                            title: 'Error',
                            text: VALOR_PERIMETRO_LIMITE,
                            type: 'error'
                        });

                        tabs.noError = false;
                        perimetroTallaObj.focus();
                        return;
                    }





                    var perimetro_abdominalObj = $("#divPluripatologico [data-field='perimetro_abdominal']");
                    var field = parseFloat(perimetro_abdominalObj.val()) || 0;

                    if (field < 10 && field != 0) {
                        tabs.notifyError({
                            title: 'Error',
                            text: 'Valor inválido dentro del campo <b>Perimetria Abdominal</b> (Minimo : 10).',
                            type: 'error'
                        });

                        tabs.noError = false;
                        perimetro_abdominalObj.focus()
                        return;
                    }

                    var perimetro_caderaObj = $("#divPluripatologico [data-field='perimetro_cadera']");
                    var field = parseFloat(perimetro_caderaObj.val()) || 0;
                    //if (field == 0) {
                    //    tabs.notifyError({
                    //        title: 'Error',
                    //        text: 'Valor inválido dentro del campo <b>Perimetria Cadera</b> (Minimo : 10).',
                    //        type: 'error'
                    //    });

                    //    tabs.noError = false;
                    //    perimetro_caderaObj.focus()
                    //    return;
                    //}


                    if (field < 10 && field != 0) {
                        tabs.notifyError({
                            title: 'Error',
                            text: 'Valor inválido dentro del campo <b>Perimetria Cadera</b> (Minimo : 10).',
                            type: 'error'
                        });

                        tabs.noError = false;
                        perimetro_caderaObj.focus()
                        return;
                    }

                    var diastolicaObj = $("#divPluripatologico [data-field='oximetria']");
                    var field = parseFloat(diastolicaObj.val()) || 0;


                    //if (field == 0) {
                    //    tabs.notifyError({title: 'Error', text: VALOR_OXIMETRIA_LIMITE, type: 'error' });

                    //    tabs.noError = false;
                    //    diastolicaObj.focus();
                    //    return;
                    //}

                    if (field > 0) {


                        if (field > 110 || field < 0) {
                            tabs.notifyError({
                                title: 'Error',
                                text: 'Valor inválido dentro del campo <b>Oximetria</b> (Minimo : 0 Máximo : 110).',
                                type: 'error'
                            });

                            //$("#divPluripatologico .common-alert").show()
                            //    .find(".error-message")
                            //    .html(VALOR_LIMITE_DIASTOLICO);
                            tabs.noError = false;
                            diastolicaObj.focus()
                            return;
                        }
                    }


                }
                else if (tabs.active == 3) {
                    console.log(tabs.active);
                    var error = false;
                    // debugger
                    $(".valida-resultados").each(function (i, obj) {
                        var field = $(obj);
                        if (accounting.parse(field.attr("max")) < accounting.parse(field.val())) {
                            tabs.notifyError({
                                title: 'Error',
                                text: 'Valor inválido dentro del campo <b>' + field.attr("data-content") + '</b> (Máximo : ' + accounting.parse(field.attr("max")) + ').',
                                type: 'error'
                            });


                            error = true;
                            field.focus();
                            return;
                        }
                    });
                    if (error) {
                        tabs.noError = false;
                        return;
                    }
                }

                if (tabs.active < tabs.maxTab)
                    tabs.active++;

                tabs.noError = false;
                $('#divPluripatologico .nav a[data-tab-id="' + tabs.active + '"]').tab('show');


                //if (tabs.active == tabs.maxTab) {
                //    $("#divPluripatologico .next-tab").prop("disabled", true);
                //    $("#divPluripatologico .last-tab-buttons").css("display", "");
                //}
            }

            tabs.PrevTab = function () {
                //$("#divPluripatologico .alert-danger").hide();

                tabs.active--;

                //if (tabs.active == 0)
                //    $(".prev-tab").prop("disabled", true);

                $('#divPluripatologico .nav a[data-tab-id="' + tabs.active + '"]').tab('show');

                //if (tabs.active < tabs.maxTab) {
                //    $("#divPluripatologico .next-tab").prop("disabled", false);
                //    $("#divPluripatologico .last-tab-buttons").css("display", "none");
                //}
            }

            tabs.goToTab = function (number) {
                tabs.active = number;
                if (tabs.active == 0)
                    $(".prev-tab").prop("disabled", true);

                $('#divPluripatologico .nav a[data-tab-id="' + number + '"]').tab('show');

                if (tabs.active == tabs.maxTab) {
                    $("#divPluripatologico .next-tab").prop("disabled", true);
                    $("#divPluripatologico .last-tab-buttons").css("display", "");
                }

                if (tabs.active < tabs.maxTab) {
                    $("#divPluripatologico .next-tab").prop("disabled", false);
                    $("#divPluripatologico .last-tab-buttons").css("display", "");
                }
            }

            //$("#divPluripatologico .medico-select").trigger("changed.bs.select");
            $("#divPluripatologico .diagnostico-select").trigger("changed.bs.select");
            $("#divPluripatologico .sentimiento-select").trigger("changed.bs.select");
            $("#divPluripatologico .SituacionesMedicas-select").trigger("changed.bs.select");

            var name = $(".wizard-title");

            if (name.length > 0)
                $("#divPluripatologico .afiliado-nombre").val(name.text()).prop("disabled", true);


            $(".e-categoria-med").trigger("changed.bs.select");;

        });

        $('a[data-toggle="tab"]').on('shown.bs.tab', function (e) {
            $("#divPluripatologico .invalid-mark").each(function () {
                this.value = "";
                $(this).removeClass("invalid-mark");
                $(this).attr("type", "number");
            });

            PNotify.removeAll();
            var target = $(e.target).attr("href") // activated tab

            if (tabs.noError == false) {
                $("#divPluripatologico .alert-danger").hide();
                tabs.noError = true;
            }

            tabs.active = $(e.target).attr("data-tab-id");

            if (tabs.active == 0)
                $("#divPluripatologico .prev-tab").prop("disabled", true);

            if (tabs.active > 0)
                $("#divPluripatologico .prev-tab").prop("disabled", false);

            //$('#divPluripatologico .nav a[data-tab-id="' + tabs.active + '"]').tab('show');

            if (tabs.active == tabs.maxTab) {
                $("#divPluripatologico .next-tab").prop("disabled", true);
                $("#divPluripatologico .last-tab-buttons").css("display", "");
            }

            if (tabs.active < tabs.maxTab) {
                $("#divPluripatologico .next-tab").prop("disabled", false);
                $("#divPluripatologico .last-tab-buttons").css("display", "");
            }
        });


        //$("#divPluripatologico [data-field='presion_sistolica']").blur(function (e) {
        //    if (e.target.value < 40)
        //        e.target.value = 40;
        //    else if (e.target.value > 200)
        //        e.target.value = 200;
        //});

        //$("#divPluripatologico [data-field='']").blur(function (e) {
        //    if (e.target.value < 80)
        //        e.target.value = 80;
        //    else if (e.target.value > 250)
        //        e.target.value = 250;
        //});


        $(".e-categoria-med").on("changed.bs.select", function (e) {
            var categoria = e.target.value;
            var nombre_select = $("select.e-nombre-med");

            nombre_select.prop("disabled", true);
            nombre_select.find("option").remove();
            nombre_select.selectpicker("refresh");

            $.ajax({
                url: urlaction + "/programas/DetallesMedicamento?categoria=" + categoria,
                success: function (response) {
                    $.each(response, function (i, obj) {
                        console.warn(obj);
                        var obj = $('<option value="' + obj.descripcion + '">' + obj.descripcion + '</option>');
                        nombre_select.append(obj);
                    });
                    nombre_select.prop("disabled", false);
                    nombre_select.selectpicker("refresh");

                }
            })

        });

        $("#btnAgregarReferido").click(function () {
            var table = $("#divPluripatologico .referimiento-table tbody");

            var contraReferimiento = $("#txtcontraReferimiento").val();
            var referimiento = $("#lstReferimiento").selectpicker("val");
            if (referimiento.length == 0) {
                tabs.notifyError({ title: 'Aviso', text: 'Debe seleccionar el referimiento.', type: 'warning' });
                return;
            }

            //var dosis = $(".e-dosis-med").val();
            //var Presentacion = $("#lstPresentacion").selectpicker("val");
            //var comentario = $("#txtMedComentario").val();
            ////var frecuencia = $("select.e-frecuencia-med").val();
            //var frecuencia = $(".e-frecuencia-med").val();

            //if (categoria.length == 0 || dosis.length == 0 || nombre.length == 0 || frecuencia.length == 0 || dosis == "000.00" || parseFloat(dosis) == 0 || parseFloat(frecuencia) == 0) {
            //    tabs.notifyError({title: 'Error', text: 'Uno o varios campos de medicamento prescrito se encuentra vacio, favor rellenar correctamente.', type: 'warning' });
            //    return;
            //}

            var rowObject = {


                referimiento: referimiento,
                contraReferimiento: contraReferimiento
            };

            AddItemTable(table, rowObject, "", referimiento);
        });


        $("#divPluripatologico .agregar-medicamento-prescrito-btn").click(function () {
            var table = $("#divPluripatologico .medicamentos-prescritos-table tbody");

            var categoria = $(".e-categoria-med").selectpicker("val");
            var nombre = $(".e-nombre-med").selectpicker("val");
            var dosis = $(".e-dosis-med").val();
            var Presentacion = $("#lstPresentacion").selectpicker("val");
            var comentario = $("#txtMedComentario").val();
            //var frecuencia = $("select.e-frecuencia-med").val();
            var frecuencia = $(".e-frecuencia-med").val();
            //debugger
            if (categoria.length == 0 || dosis.length == 0 || nombre.length == 0 || frecuencia.length == 0 || dosis == "000.00" || parseFloat(dosis) == 0 || parseFloat(frecuencia) == 0) {
                tabs.notifyError({ title: 'Error', text: 'Uno o varios campos de medicamento prescrito se encuentra vacio, favor rellenar correctamente.', type: 'warning' });
                return;
            }

            var rowObject = {
                diagnostico: {
                    value: categoria,
                    description: $("div.e-categoria-med button").attr("title")
                },
                nombre: nombre,
                comentario: comentario,
                dosis: dosis,
                Presentacion: Presentacion,
                frecuencia: {
                    value: frecuencia,
                    description: frecuencia//$("div.e-frecuencia-med button").attr("title")
                }
            };

            AddItemTable(table, rowObject, "", categoria);
        });

        $("#divPluripatologico .agregar-Situaciones-btn").click(function () {
            if ($(".selectpicker[name='ddlSituacionesMedicas2']").selectpicker("val").length == 0 || $(".selectpicker[name='ddlSituacionesMedicas2']").selectpicker("val") == "0") {
                $(".selectpicker[name='ddlSituacionesMedicas2']").focus();
                return;
            }


            var table = $("#divPluripatologico .Situaciones-table tbody");
            var select = $(".selectpicker[name='ddlSituacionesMedicas2']");

            var texto = $("button[data-id='ddlSituacionesMedicas2']").attr("title");
            var values = {
                codigo: select.selectpicker('val'),
                //descripcion: $("#divRegEncuentro .diagnostico-select").find("button[data-toggle='dropdown']").attr("title")
                descripcion: texto
                //,
                //fecha: $("#divRegEncuentro .diagnostico-fecha-input").val()
            };


            var valido = true;
            $('#divPluripatologico .Situaciones-table tbody tr').each(function () {
                var $tds = $(this).find('td');

                if ($tds.eq(0).text() == values.codigo) {
                    $(this).effect("highlight", { color: "#f1e38e" }, 2000);
                    valido = false;
                    return;
                }

            });

            if (valido) {
                AddItemTable(table, values, "", values.codigo);
            }







        });


        $("#divPluripatologico .agregar-alergia-btn").click(function () {
            var table = $("#divPluripatologico .alergia-historico-table tbody");

            var tipoalergia = $(".e-categoria-alergia").selectpicker("val");
            var fecha = $(".e-fecha-comienzo").selectpicker("val");
            var alergicoa = $(".e-alergico-a").val();

            if (tipoalergia.length == 0 || fecha.length == 0 || alergicoa.length == 0) {
                tabs.notifyError({ title: 'Error', text: 'Uno o varios campos de alergia se encuentra vacio, favor rellenar correctamente.', type: 'warning' });
                return;
            }

            var rowObject = {
                tipoalergia: {
                    value: tipoalergia,
                    description: $("div.e-categoria-alergia button").attr("title")
                },
                alergicoa: alergicoa,
                fecha: {
                    value: fecha,
                    description: $("div.e-fecha-comienzo button").attr("title")
                }
            };

            AddItemTable(table, rowObject, "", tipoalergia);
        });

        $("#divPluripatologico .agregar-familiar-btn").click(function () {
            var table = $("#divPluripatologico .familiar-historico-table tbody");

            var parentesco = $(".e-categoria-parentesco").selectpicker("val");
            var diagnostico = $("#ddlDiagnosticosFamiliar").selectpicker("val");
            var fallecido = $(".e-fallecido-parentesco").selectpicker("val");
            var causa = $(".e-causa-a").val();

            if (parentesco.length == 0 || diagnostico == '0' || fallecido.length == 0) {
                tabs.notifyError({ title: 'Error', text: 'Uno o varios campos de alergia se encuentra vacio, favor rellenar correctamente.', type: 'warning' });
                return;
            }
            else {
                if (fallecido == 'SI' && causa == "") {
                    tabs.notifyError({ title: 'Error', text: 'Debe indicar la causa de muerte.', type: 'warning' });
                    $(".e-causa-a").focus();
                    return;
                }

            }

            var rowObject = {
                parentesco: {
                    value: parentesco,
                    description: $("div.e-categoria-parentesco button").attr("title")
                },
                diagnostico: {
                    value: diagnostico,
                    description: $("#divPluripatologico .diagnostico-select-familar").find("button[data-toggle='dropdown']").attr("title")
                },
                fallecido: {
                    value: fallecido,
                    description: $("div.e-fallecido-parentesco button").attr("title")
                },
                causa: causa
            };

            AddItemTable(table, rowObject, "", parentesco);
        });



        $("#divPluripatologico .agregar-sentimiento-btn").click(function () {
            //$('.selectpicker').selectpicker();

            if ($("#divPluripatologico .sentimiento-select").selectpicker("val").length == 0 || $("#divPluripatologico .sentimiento-select").selectpicker("val") == "0") {
                $("#divPluripatologico .sentimiento-select").focus();
                return;
            }


            if ($("#divPluripatologico .sentimiento-valor-input").selectpicker("val") == "") {
                tabs.notifyError({ title: 'Aviso', text: 'Debe seleccionar el valor.', type: 'warning' });
                $("#divPluripatologico .sentimiento-valor-input").focus();
                return;
            }
            //debugger
            if ($("#divPluripatologico .sentimiento-valor-input").selectpicker("val") == "") {
                $("#divPluripatologico .sentimiento-valor-input").focus();
                return;
            }
            //if ($("#divPluripatologico .diagnostico-fecha-input").val().length == 0) {
            //    $("#divPluripatologico .diagnostico-fecha-input").focus();
            //    return;
            //}

            var table = $("#divPluripatologico .escalaEsas-table tbody");
            var select = $("#divPluripatologico .sentimiento-select");

            var values = {
                // codigo: select.selectpicker('val'),
                descripcion: $("#divPluripatologico .sentimiento-select").find("button[data-toggle='dropdown']").attr("title"),
                valor: $("#divPluripatologico .sentimiento-valor-input").selectpicker("val")
                // fecha: $("#divPluripatologico .diagnostico-fecha-input").val()
            };
            var valido = true;
            $('#divPluripatologico .escalaEsas-table tbody tr').each(function () {
                var $tds = $(this).find('td');

                if ($tds.eq(0).text() == values.descripcion) {
                    $(this).effect("highlight", { color: "#f1e38e" }, 2000);
                    valido = false;
                    return;
                }

            });

            if (valido) {
                AddItemTable(table, values, "", values.codigo);
            }



        });

        $("#divPluripatologico .agregar-diagnostico-btn").click(function () {
            //$('.selectpicker').selectpicker();

            if ($("#divPluripatologico .diagnostico-select").selectpicker("val").length == 0 || $("#divPluripatologico .diagnostico-select").selectpicker("val") == "0") {
                $("#divPluripatologico .diagnostico-select").focus();
                return;
            }


            if ($("#divPluripatologico .diagnostico-fecha-input").selectpicker("val") == 0) {
                tabs.notifyError({ title: 'Aviso', text: 'Debe seleccionar la fecha.', type: 'warning' });
                $("#divPluripatologico .diagnostico-fecha-input").focus();
                return;
            }
            //debugger
            if ($("#divPluripatologico .diagnostico-fecha-input").selectpicker("val") == 0) {
                $("#divPluripatologico .diagnostico-fecha-input").focus();
                return;
            }
            //if ($("#divPluripatologico .diagnostico-fecha-input").val().length == 0) {
            //    $("#divPluripatologico .diagnostico-fecha-input").focus();
            //    return;
            //}

            var table = $("#divPluripatologico .diagnostico-table tbody");
            var select = $("#divPluripatologico .diagnostico-select");

            var values = {
                codigo: select.selectpicker('val'),
                descripcion: $("#divPluripatologico .diagnostico-select").find("button[data-toggle='dropdown']").attr("title"),
                fecha: $("#divPluripatologico .diagnostico-fecha-input").selectpicker("val")
                // fecha: $("#divPluripatologico .diagnostico-fecha-input").val()
            };

            var valido = true;
            $('#divPluripatologico .diagnostico-table tbody tr').each(function () {
                var $tds = $(this).find('td');

                if ($tds.eq(0).text() == values.codigo) {
                    $(this).effect("highlight", { color: "#f1e38e" }, 2000);
                    valido = false;
                    return;
                }

            });

            if (valido) {
                AddItemTable(table, values, "", values.codigo);
            }


            //   AddItemTable(table, values, "", values.codigo);


        });
        $("#divPluripatologico .agregar-diagnosticoDefuncion-btn").click(function () {
            //$('.selectpicker').selectpicker();

            if ($("#divPluripatologico .diagnosticoDefuncion-select").selectpicker("val").length == 0 || $("#divPluripatologico .diagnosticoDefuncion-select").selectpicker("val") == "0") {
                $("#divPluripatologico .diagnosticoDefuncion-select").focus();
                return;
            }



            var table = $("#divPluripatologico .diagnosticoDefuncion-table tbody");
            var select = $("#divPluripatologico .diagnosticoDefuncion-select");

            var values = {
                codigo: select.selectpicker('val'),
                descripcion: $("#divPluripatologico .diagnosticoDefuncion-select").find("button[data-toggle='dropdown']").attr("title"),
                fecha: ""// $("#divPluripatologico .diagnostico-fecha-input").selectpicker("val")
                // fecha: $("#divPluripatologico .diagnostico-fecha-input").val()
            };


            AddItemTable(table, values, "", values.codigo);


        });
        //$("#divPluripatologico .agregar-medico-btn").click(function () {
        //    var fechaVisita = $("#divPluripatologico .medico-fecha-visita");

        //    if (new Date(fechaVisita.val()) < new Date()) {
        //        fechaVisita.val("");
        //        tabs.notifyError({ text: FECHA_VISITA_MAYOR_ACTUAL })
        //        return;
        //    }

        //    if ($("#divPluripatologico .medico-select").selectpicker("val").length == 0) {
        //        $("#divPluripatologico .medico-select").focus();
        //        return;
        //    }

        //    if (fechaVisita.prop("disabled") == false && fechaVisita.val().length == 0) {
        //        fechaVisita.focus();
        //        return;
        //    }

        //    var table = $("#divPluripatologico .medico-table tbody");
        //    var select = $("#divPluripatologico .medico-select");

        //    var values = {
        //        especialidad: select.find("button[data-toggle='dropdown']").attr("title"),
        //        fecha_visita: fechaVisita.val()
        //    };

        //    var type = select.find("option[value='" + select.selectpicker("val") + "']").attr("data-item-field");

        //    AddItemTable(table, values, type, select.selectpicker("val"), function (row, value, _types) {
        //        //var opt = new Option(row.tipo, value, false, false);

        //        //$(opt).attr("data-item-field", _types);

        //        //$(opt).insertAfter($("#divPluripatologico .medico-select").find("option").first());

        //        select.find("option[value='" + value + "']").css({ color: "black" }).prop("disabled", false);
        //        $("#divPluripatologico .medico-select").selectpicker("refresh");
        //    });
        //    $("#divPluripatologico .medico-fecha-visita").val("");
        //    select.find("option[value='" + select.selectpicker("val") + "']").css({ color : "red" }).prop("disabled", true); //.remove();
        //    select.selectpicker("val", "")
        //    select.selectpicker("refresh");

        //});


        $("#divPluripatologico input[data-field][data-datepicker]").on("change", function (e) {
            var picker = $(this);
            var today = new Date();
            today.setHours(0, 0, 0, 0);
            console.warn(picker.val(), today, new Date(picker.val()));
            //debugger
            if (picker.attr("data-ignore-date-limite") == "") {

            }
            else {
                if (new Date(picker.val()) > today) {

                    picker.datepicker("setDate", null);
                    picker.blur();
                    tabs.notifyError({ text: FECHA_MAYOR_ACTUAL })
                    return;
                };
                $(this).focus();
            }

            $(this).focus();
        }).on("click", function (e) {
            $(this).datepicker("show");
        });

        if ($("#txtsexo2").text() == "M") {
            $('#divPluripatologico [data-field="embarazo"]').parent().css("visibility", "hidden");
            $('#divPluripatologico [data-field="embarazo"]').prop("checked", false);
        };

        $("#divPluripatologico [data-field='pulgadas']").change(function (e) {
            $("#divPluripatologico .imc-number").val(0.00);
            if (e.target.value.length > 0) {
                var values = e.target.value.split(".");

                var pies = parseFloat(values[0]) * 0.3048;
                pulgadas = values[1] ? parseFloat(values[1]) * 0.0254 : 0;
                var metros = pies + pulgadas;
                $("#divPluripatologico .metros-number").val(metros.toFixed(2));

                var peso_kg = ($("#divPluripatologico .peso-number").val() / 2.2);
                var metros = $("#divPluripatologico .metros-number").val() * $("#divPluripatologico .metros-number").val();
                var imc = peso_kg / metros
                $("#divPluripatologico .imc-number").val(imc.toFixed(2));
            };

        })

        $("#divPluripatologico [data-field='perimetro_abdominal']").change(function (e) {
            $("#divPluripatologico .icc-number").val(0.00);
            if (e.target.value.length > 0) {
                var values = e.target.value.split(".");

                var icc = $("#divPluripatologico [data-field='perimetro_abdominal']").val() / $("#divPluripatologico [data-field='perimetro_cadera']").val();
                $("#divPluripatologico .icc-number").val(icc.toFixed(2));
            };


        })

        $("#divPluripatologico [data-field='perimetro_cadera']").change(function (e) {
            $("#divPluripatologico .icc-number").val(0.00);
            if (e.target.value.length > 0) {
                var values = e.target.value.split(".");
                //Perimetro Abdominal  / Perimetro_de_Cadera
                var icc = $("#divPluripatologico [data-field='perimetro_abdominal']").val() / $("#divPluripatologico [data-field='perimetro_cadera']").val();
                $("#divPluripatologico .icc-number").val(icc.toFixed(2));
            };


        })


        $("#divPluripatologico [data-field='peso_kg']").change(function (e) {
            $("#divPluripatologico .imc-number").val(0.00);
            $("#divPluripatologico .tfg").val(0.00);
            if (e.target.value.length > 0) {
                var values = e.target.value.split(".");
                var peso_kg = ($("#divPluripatologico .peso-number").val() / 2.2);

                var metros = $("#divPluripatologico .metros-number").val() * $("#divPluripatologico .metros-number").val();
                var imc = peso_kg / metros
                $("#divPluripatologico .imc-number").val(imc.toFixed(2));

                var peso_kg2 = ($("#divPluripatologico .peso-number").val() / 2.2);
                var Edad = $("#txttipo2").text();
                var sexo = $("#txtsexo2").text();
                var tfg = 0.00;
                if ($("#txtsexo2").text() == "F") {
                    tfg = ((((140 - Edad) * peso_kg2) / (72 * $("#divPluripatologico [data-field='creatinina']").val())) * 0.85);
                }
                else {
                    tfg = ((((140 - Edad) * peso_kg2) / (72 * $("#divPluripatologico [data-field='creatinina']").val())));
                }


                // $("#divPluripatologico [data-field='tfg']").val(tfg.toFixed(0));
                $("#divPluripatologico .tfg").val(tfg.toFixed(2));
            };

        })

        $("#divPluripatologico [data-field='creatinina']").change(function (e) {
            $("#divPluripatologico .tfg").val(0.00);
            if (e.target.value.length > 0) {
                var values = e.target.value.split(".");
                //Aclaramiento de Creatinina = ((((140 - Edad) * Peso en Kg) / (72 * Creatinina en mg / dl))* 0.85[si es mujer])

                var peso_kg = ($("#divPluripatologico .peso-number").val() / 2.2);
                var Edad = $("#txttipo2").text();
                var sexo = $("#txtsexo2").text();
                var tfg = 0.00;
                if ($("#txtsexo2").text() == "F") {
                    tfg = ((((140 - Edad) * peso_kg) / (72 * $("#divPluripatologico [data-field='creatinina']").val())) * 0.85);
                }
                else {
                    tfg = ((((140 - Edad) * peso_kg) / (72 * $("#divPluripatologico [data-field='creatinina']").val())));
                }


                // $("#divPluripatologico [data-field='tfg']").val(tfg.toFixed(0));
                $("#divPluripatologico .tfg").val(tfg.toFixed(2));
            };

        })


        $("#divPluripatologico #cbTabaquismo").change(function (e) {
            var obj = this;
            $("#divPluripatologico .Tabaquismo").prop("disabled", false);
            $("#divPluripatologico .Tabaquismo").val('');
            if (obj.value == "no_fuma") {
                $("#divPluripatologico .Tabaquismo").prop("disabled", true);
            }
            else if (obj.value == "ex_fumador") {
                $("#divPluripatologico .fuma").prop("disabled", true);

            }
            else if (obj.value == "fuma") {
                $("#divPluripatologico .exfuma").prop("disabled", true);
            }
            else {
                $("#divPluripatologico .Tabaquismo").prop("disabled", true);
            }
        });

        $("#divPluripatologico #cbAlcohol").change(function (e) {
            var obj = this;
            $("#divPluripatologico .Alcohol").prop("disabled", false);
            $("#divPluripatologico .Alcohol").val('');
            if (obj.value == "no_alcohol") {
                $("#divPluripatologico .Alcohol").prop("disabled", true);
            }
            else if (obj.value == "ex_alcohol") {
                $("#divPluripatologico .toma").prop("disabled", true);

            }
            else if (obj.value == "alcoholico") {
                $("#divPluripatologico .extoma").prop("disabled", true);
            }
            else {
                $("#divPluripatologico .Alcohol").prop("disabled", true);
            }
        });

        $("#divPluripatologico #cdFallecido").change(function (e) {
            var obj = this;
            //debugger
            if (obj.value == "SI") {
                $('.e-causa-a').prop('disabled', false);
                $('.e-causa-a').focus();
            }
            else {
                $('.e-causa-a').prop('disabled', true)
                $('.e-causa-a').val('');
            }

        });

        $("#divPluripatologico [type='number']").each(function () {
            var obj = this;
            //console.warn(obj);
            // $(obj).addClass("has-placeholder").attr("step", ".00001");

            var left = parseInt($(obj).attr("data-n-left") || 3);
            var right = parseInt($(obj).attr("data-n-right") || 2);
            var mask = "0".repeat(left) + (right && right > 0 ? "." + "0".repeat(right) : "");
            $(obj).val(mask);

            $(obj).focus(function () {
                var _obj = $(event.target);

                if (_obj.hasClass("has-placeholder")) {
                    _obj.removeClass("has-placeholder");
                    _obj.val("");
                }

                if (typeof $(_obj).attr("type") == "undefined") {
                    //event.target.value = "";
                    //$(event.target).removeClass("invalid-mark");
                    $(event.target).attr("type", "number");
                };
            });

            $(obj).blur(function (e) {
                var _obj = $(e.target);

                if (e.target.value.length == 0) {
                    _obj.addClass("has-placeholder");
                    _obj.val(mask);
                }

                if (_obj.attr("max") && parseFloat(_obj.val()) > parseFloat(_obj.attr("max"))) {
                    // _obj.val(_obj.attr("max")).valid();
                }
                // debugger
                if (_obj.hasClass("int")) {
                    _obj.val(parseInt(e.target.value)).valid();
                }

            });

            $(obj).keyup(function (event) {
                var parts = event.target.value.split(".");

                if (parts[0].length > left) {
                    $(event.target).removeAttr("type");

                    //tabs.notifyError({
                    //    text: "Favor, digitar un numero valido para este campo, formato valido :" + "0".repeat(left) + (right == "0" ? "" : "." + "0".repeat(right))
                    //})

                    event.target.value = parts[0].substring(0, left) + (parts[1] ? "." + parts[1] : "");
                    $(event.target).attr("type", "number");

                    //$(event.target).addClass("invalid-mark");
                    //event.target.value = "Formato Invalido";
                    //$(event.target).blur();
                }
                else if (parts.length > 1 && parts[1].length > right) {
                    event.target.value = parts[0].substring(0, left) + "." + parts[1].substring(0, right);
                    //event.target.value = parseFloat(event.target.value).toFixed(right);
                }
                else {
                    if (right == 0) {
                        // quitar y poner attributo type elimina el puntos final de los type=number.
                        // $(event.target).removeAttr("type");
                        //if (event.target.value.indexOf(".") >= 0) {
                        //    event.target.value = event.target.value.slice(0, event.target.value.length - 1);
                        //}
                        $(event.target).attr("type", "number");
                    }

                }
            });

        });


    })($, tabs);
}
function valideInputField(input, message) {
    var isValid = true;

    if (input.parsley().validate() !== true) {
        isValid = false;
        notifyError(message)
    }
    return isValid
}

function valideInputFieldWithoutMessage(input, isValid) {
    var isValid = true;

    if (input.parsley().validate() !== true) {
        isValid = false;
    }
    return isValid
}

function areAllValid(currentBoolValue) {
    return currentBoolValue === true;
}

