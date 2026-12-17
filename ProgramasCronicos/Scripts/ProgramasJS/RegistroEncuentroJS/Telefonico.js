

$.prototype.datepicker = function (a) {

    if (a = "setDate") {
        $(this).val("");
    }

    $(this).each(function () {
        $(this).attr("type", "date");
    })
}

if (formularios) {

    formularios.divRegEncuentro = {};
    (function ($, tabs) {


        $("#divRegEncuentro .tab-content #settings input").parsley();

        //$(".tab-content").css("height", screen.height - 368);
        //$(".tab-pane-content").css("height", screen.height - 378);

        function DisplayCurrentTime() {
            var date = new Date();
            var hours = date.getHours() > 12 ? date.getHours() - 12 : date.getHours();
            var am_pm = date.getHours() >= 12 ? "PM" : "AM";
            hours = hours < 10 ? "0" + hours : hours;
            var minutes = date.getMinutes() < 10 ? "0" + date.getMinutes() : date.getMinutes();
            time = hours + ":" + minutes + " " + am_pm;
            return time;
        };

        var NO_DIAGNOSTICO_AGREGADO = "Se requiere al menos una actividad fisica dentro del registro de encuentro.";
        var NO_ALIMENTOS = "Se requiere al menos una alimentación o dieta dentro del registro de encuentro.";
        var NO_SITUACION = "Se requiere al menos una Situación médica dentro del registro de encuentro.";

        var NO_ETAPA_CONDICION = "Debe seleccionar un valor para el campo desplegable Etapa Condición.";
        var VALOR_LIMITE_DIASTOLICO = "Valor inválido dentro del campo <b>Presión Diastólica</b> (Mínimo : 40, Máximo : 200).";
        var VALOR_LIMITE_SISTOLICO = "Valor inválido dentro del campo <b>Presión Sistólica</b> (Mínimo : 80, Máximo : 250).";
        var VALOR_PERIMETRO_LIMITE = "Valor inválido dentro del campo <b>Perímetro Abdominal</b> (Máximo : 200).";
        var FECHA_VISITA_MAYOR_ACTUAL = "Favor de seleccionar una fecha mayor a la actual en caso de querer agregar un valor.";
        var FECHA_MAYOR_ACTUAL = "Favor de seleccionar una fecha menor o igual a la actual dentro de este campo.";
        var CAMPO_REQUERIDO = "Favor completar este campo.";
        var VALOR_OXIMETRIA_LIMITE = "Valor inválido dentro del campo <b>Oximetria</b> (Minimo : 1 Máximo : 110).";
        var VALOR_CADERA_LIMITE = "Valor inválido dentro del campo <b>Perimetro Cadera</b> (Min : 1, Máximo : 110).";
        var VALOR_ABDOMINAL_LIMITE = "Valor inválido dentro del campo <b>Perimetro Abdominal</b> (Min : 10).";


        var cedula = $("#txtcedula2[data-cedula]").text();
        var afiliado = $("#lbafiliado").text();

        var date = new Date();
        var year = date.getFullYear();

        var month = (1 + date.getMonth()).toString();
        month = month.length > 1 ? month : '0' + month;

        var day = date.getDate().toString();
        day = day.length > 1 ? day : '0' + day;

        var fechaActual = month + '/' + day + '/' + year;

        // debugger
        $("#divRegEncuentro *[data-datepicker]").datepicker({
            locale: {
                format: 'DD/MM/YYYY'
            }
        });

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

                td.append(items[i]);

                if (typeof items[i] == "string")
                    td.attr("data-keyname", i);

                td.addClass("table-row-reg");

                elem.append(td);
            }
            tableBody.append(elem);
            $(elem).hide();
            $(elem).fadeIn();
        }


        formularios.divRegEncuentro.Guardar = function () {

            tabs.active = 2;
            tabs.NextTab();
            tabs.active = tabs.maxTab;
            tabs.NextTab();
            if (tabs.noError == true) {
                return;
            }
            $("#divRegEncuentro .alert-danger").hide();

            var tipoRegistro = $("#divRegEncuentro").attr("data-tipo-registro");
            var result = {};
            var ptr = result;
            // get all Categories with data-fields.
            $("#divRegEncuentro div[data-category]").each(function (i, obj) {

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


            result.cedula = cedula;
            result.afiliado = afiliado;

            result.periodo = $("#divRegEncuentro").attr("data-month") + $(".years-encuentro").val();
            result.especialidad = $("#divRegEncuentro").attr("data-especialidad");
            // debugger
            var mes0 = new Date().getMonth() + 1;
            if (mes0 < 10) {
                mes0 = '0' + mes0;
            }
            var y = pad(new Date().getFullYear(), 4) + accounting.parse(mes0);
            var mes2 = accounting.parse(mes0);
            var mes = $("#divRegEncuentro").attr("data-month");
            if (mes2 < 10) {
                mes2 = "0" + mes2.toString();//string(mes2);
                y = pad(new Date().getFullYear(), 4) + mes2;//$(".years-encuentro").val() + mes2;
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
            // debugger
            if ($("#divRegEncuentro").attr("data-registro-id")) {
                idRegistroValidar = parseInt($("#divRegEncuentro").attr("data-registro-id")) || 0;
            }
            else {
                idRegistroValidar = 0;
            }
            if ((y - x) > 1 ) {
                tabs.noError = false;
                tabs.notifyError({ title: 'Error', text: "Este registro no puede ser modificado.", type: 'notice' });
                return;
            }

            result.tipo_registro = tipoRegistro;

            if ($("#divRegEncuentro").attr("data-registro-id")) {
                result.Id = parseInt($("#divRegEncuentro").attr("data-registro-id")) || 0;
            }

            // mapping tablas diagnostico y medicina.
            var tables = $("#divRegEncuentro table[data-category-table]");
            tables.each(function (i, table) {
                var propName = $(table).attr("data-category-table");
                var ptr = result[propName] = [];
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

            //tables.each(function (i, table) {
            //    var propName = $(table).attr("data-category-table");
            //    var ptr = result[propName] = [];
            //    $(table).find("tbody").find("tr").each(function (i, row) {
            //        var item = { };
            //        $(row).find("td").each(function (i, cell) {
            //            var _cell = $(cell);
            //            var attr = _cell.attr("data-keyname");
            //            if (attr) {

            //                if (attr == "especialidad")
            //                    item[_cell.attr("data-keyname")] = $(row).attr("data-value");
            //                else
            //                    item[_cell.attr("data-keyname")] = _cell.text();
            //            }
            //        });
            //        ptr.push(item);
            //    });
            //});

            var invalid = false;
            var firstInvalidTab = null;

            $("#divRegEncuentro input[data-required-field], select[data-required-field]").each(function () {
                if ($(this).val().length == 0 || $(this).hasClass("has-placeholder")) {

                    if (firstInvalidTab == null) {
                        var id = $(this).closest(".tab-pane").attr("id");
                        firstInvalidTab = $("#divRegEncuentro .nav li a[href='#" + id + "']").attr("data-tab-id");
                    }

                    invalid = true;
                    $(this).addClass("required-warning");
                }
            });

            if (tipoRegistro == "Hipertension_Arterial_Diabetes" & 1 == 2) {
                var fechaTiempo = $("#divRegEncuentro .fecha-servicio-lbl").text().split("-.-");
                result.fecha_servicio = $("[data-field='fecha_servicio']").val();//fechaTiempo[0].trim();
                //result.fecha_servicio = result.fecha_servicio.slice(6, 10) + "-" + result.fecha_servicio.slice(0, 2) + "-" + result.fecha_servicio.slice(3, 5);
                result.tiempo_servicio = $("[data-field='tiempo_servicio']").val()//fechaTiempo[1].trim();
            }
            else {
                var fechaTiempo = $("#divRegEncuentro .fecha-servicio-lbl").text().split("-.-");
                result.fecha_servicio = fechaTiempo[0].trim();
                result.tiempo_servicio = fechaTiempo[1].trim();
            };

            if (result.diagnosticos.length == 0) {
                tabs.goToTab(1)
                tabs.noError = false;
                tabs.notifyError({ title: 'Error', text: NO_DIAGNOSTICO_AGREGADO, type: 'error' });
                return;
            }
            if (result.alimentos.length == 0) {
                tabs.goToTab(1)
                tabs.noError = false;
                tabs.notifyError({ title: 'Error', text: NO_ALIMENTOS, type: 'error' });
                return;
            }

            if (result.Situaciones.length == 0) {
                tabs.goToTab(1)
                tabs.noError = false;
                tabs.notifyError({ title: 'Error', text: NO_SITUACION, type: 'error' });
                return;
            }

            if ($("#ddlMedicamentos").val() == 0) {
                tabs.goToTab(1)
                tabs.noError = false;
                tabs.notifyError({ title: 'Error', text: "Debe seleccionar el medicamento", type: 'error' });
                return;
            }

            //if (result.presion_sistolica < 80 || result.presion_sistolica > 250) {
            //    tabs.goToTab(3)
            //    tabs.noError = false;
            //    tabs.notifyError({title: 'Error', text: VALOR_LIMITE_SISTOLICO, type: 'error' });
            //    return;
            //}

            //if (result.presion_diastolica < 40 || result.presion_diastolica > 200) {
            //    tabs.goToTab(3)
            //    tabs.noError = false;
            //    tabs.notifyError({title: 'Error', text: VALOR_LIMITE_DIASTOLICO, type: 'error' });
            //    return;
            //}

            if (result.perimetro_abdominal > 200) {
                tabs.goToTab(3)
                tabs.noError = false;
                tabs.notifyError({ title: 'Error', text: VALOR_PERIMETRO_LIMITE, type: 'error' });
                return;
            }

            result.otros_estudios = $("#otrosestudios").val()
            result.otros_comentarios = $("#comentarios").val()
            result.Medicamentos = $("#comentarios").val()
            result.tfg = $(".tfg").val();
            debugger
            result.Medicamento = $("#ddlMedicamentos :selected").text();
            result.num_autorizacion = $("#divRegEncuentro").attr("data-auto")
            var error = false;
            // debugger
            $("#divRegEncuentro .valida-resultados-RE").each(function (i, obj) {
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

            if (invalid) {
                tabs.goToTab(firstInvalidTab);
                tabs.noError = false;
                tabs.notifyError({ title: 'Error', text: "Algunos campos requeridos se encuentran vacios, favor rellenarlos.", type: 'notice' });
            }


            else {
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
                    },
                    error: function (err) {
                        tabs.notifyError({ title: 'Error', text: 'Ocurrio un error al momento de intentar crear el seguimiento telefónico!', type: 'error' });
                    }
                });
            }
        }


        $("#divRegEncuentro .last-tab-buttons").css("display", "");
        // debugger
        $("#divRegEncuentro *[data-datepicker]").datepicker({
            locale: {
                format: 'DD/MM/YYYY'
            }
        });
        $("#divRegEncuentro *[data-timepicker]").timepicker({
            showPeriod: true,
            hourText: 'Horas',
            minuteText: 'Minutos',
            myPosition: 'right top',
            atPosition: 'right bottom',
        });

        $("#divRegEncuentro fecha-envio").html("01/01/0101");

        $("#divRegEncuentro .diagnostico-select").on("changed.bs.select", function () {


            //$(this).selectpicker("val");
            //$(#foo).find("option:selected").val();
            var val = $(".selectpicker[name='ddlDiagnosticosRegEncuentro']").selectpicker("val")




            if (val.length == 0 || val == "0")
                $("#divRegEncuentro .agregar-diagnostico-btn").prop("disabled", true);
            else {
                $("#divRegEncuentro .agregar-diagnostico-btn").prop("disabled", false);
            }


        });

        $("#divRegEncuentro .alimentos-select").on("changed.bs.select", function () {


            //$(this).selectpicker("val");
            //$(#foo).find("option:selected").val();
            var val = $(".selectpicker[name='ddlAlimentos']").selectpicker("val")




            if (val.length == 0 || val == "0")
                $("#divRegEncuentro .agregar-alimentos-btn").prop("disabled", true);
            else {
                $("#divRegEncuentro .agregar-alimentos-btn").prop("disabled", false);
            }


        });

        //SituacionesMedicas-select
        $("#divRegEncuentro .SituacionesMedicas-select").on("changed.bs.select", function () {


            //$(this).selectpicker("val");
            //$(#foo).find("option:selected").val();
            var val = $(".selectpicker[name='ddlSituacionesMedicas']").selectpicker("val")




            if (val.length == 0 || val == "0")
                $("#divRegEncuentro .agregar-Situaciones-btn").prop("disabled", true);
            else {
                $("#divRegEncuentro .agregar-Situaciones-btn").prop("disabled", false);
            }


        });


        $("#divRegEncuentro input[data-required-field], select[data-required-field]").blur(function () {
            if ($(this).hasClass("required-warning") && $(this).val().length > 0) {
                $(this).removeClass("required-warning");
            }
        });

        $("#divRegEncuentro").on("hidden.bs.modal", function (e) {
            $("#divRegEncuentro .invalid-mark").each(function () {
                this.value = "";
                $(this).removeClass("invalid-mark");
                $(this).attr("type", "number");
            });

            tabs.active = 0;
            PNotify.removeAll();

            $("#divRegEncuentro").removeAttr("data-registro-id");

            $("#divRegEncuentro .alert-danger").hide();
            //$("#divRegEncuentro .medico-select").selectpicker("val", "");
            $("#divRegEncuentro .diagnostico-select").selectpicker("val", "");
            $("#divRegEncuentro .alimentos-select").selectpicker("val", "");
            $("#divRegEncuentro .SituacionesMedicas-select").selectpicker("val", "");

            $("#divRegEncuentro").removeAttr("data-tipo-registro");

            $("#divRegEncuentro div[data-category]").each(function (i, obj) {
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

            $("#divRegEncuentro input[data-required-field], select[data-required-field]").each(function () {
                $(this).removeClass("required-warning");
            });

            var tables = $("#divRegEncuentro table[data-category-table]").each(function () {
                var cat = $(this);
                cat.find("tbody").find("tr").remove();

            });
            $('#divRegEncuentro .nav a[data-tab-id="' + 0 + '"]').tab('show');
            $("#divRegEncuentro .next-tab").prop("disabled", false);
            $("#divRegEncuentro .last-tab-buttons").css("display", "");
            //$("#divRegEncuentro .medico-select").find("*[data-item-field]").show();
        });

        $("#divRegEncuentro").on('show.bs.modal', function (e) {
            var modalInstance = $("#divRegEncuentro");
            //$("#divRegEncuentro .reg-encuentro-loading").show();
            DisplayProgressMessage();
            $("#divRegEncuentro .reg-encuentro-content").hide();

            var tipoRegistro = modalInstance.attr("data-tipo-registro");

            var campos = $("#divRegEncuentro *[data-tipo-field]");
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
            $("#divRegEncuentro *[data-category-container]").each(function () {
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
            //$("#divRegEncuentro .medico-select").find("*[data-item-field]").each(function () {
            //    var tipo = $(this).attr("data-item-field");
            //    var found = false;
            //    if (tipo.indexOf(",") > 0)
            //        tipo = tipo.split(",");
            //    else
            //        tipo = [tipo];


            //    for (var i in tipo) {
            //        var iter = tipo[i];

            //        if (iter.trim() == tipoRegistro) {
            //            found = true;
            //            break;
            //        }
            //    }

            //    if (found) $(this).show();
            //    else $(this).hide();

            //});
            //$("#divRegEncuentro .medico-select").selectpicker("refresh");

            $('[data-field="etapa_condicion"] option').each(function (e) {

                if ($(this).attr("data-reg-etapa")) {
                    var tipoRegEtapa = $(this).attr("data-reg-etapa")

                    if (tipoRegEtapa != tipoRegistro) {

                        $(this).hide()
                        // $(this).prop("hidden", false);
                    }
                    else {

                        // $(this).prop("hidden", true);
                    }
                }
            });
            //   debugger
            $("#DivFumadorActivo").removeClass("ocultar");
            $("#DivDiscapacidad").removeClass("ocultar");
            $("#DivEmbarazo").removeClass("ocultar");
            $("#DivFramingham").removeClass("ocultar");
            $("#DivVigenciaCondicionDM").removeClass("ocultar");
            $("#DivVigenciaCondicionHTA").removeClass("ocultar");
            $("#DivGlucosa").removeClass("ocultar");
            $("#DivD3").removeClass("ocultar");

            $("#DivBun").removeClass("ocultar");
            $("#DivFechaAlbumina").removeClass("ocultar");
            $("#DivAcidoUrico").removeClass("ocultar");
            $("#DivAlbumina").removeClass("ocultar");
            $("#DivMineral").removeClass("ocultar");

            if (tipoRegistro == "Hipertension_Arterial_Diabetes") {
                $("#DivFumadorActivo").addClass("ocultar");
                $("#DivDiscapacidad").addClass("ocultar");
                $("#DivEmbarazo").addClass("ocultar");
                $("#DivFramingham").addClass("ocultar");
                $("#DivVigenciaCondicionDM").addClass("ocultar");
                $("#DivVigenciaCondicionHTA").addClass("ocultar");
                $("#DivGlucosa").addClass("ocultar");
                $("#DivD3").addClass("ocultar");

                $("#DivBun").addClass("ocultar");
                $("#DivFechaAlbumina").addClass("ocultar");
                $("#DivAcidoUrico").addClass("ocultar");
                $("#DivAlbumina").addClass("ocultar");
                $("#DivMineral").addClass("ocultar");
            }
            else if (tipoRegistro == "Hipertension_Arterial") {
                $("#DivFumadorActivo").addClass("ocultar");
                $("#DivDiscapacidad").addClass("ocultar");

                $("#DivFramingham").addClass("ocultar");
                $("#DivVigenciaCondicionDM").addClass("ocultar");
                $("#DivVigenciaCondicionHTA").addClass("ocultar");
                $("#DivGlucosa").addClass("ocultar");
                $("#DivD3").addClass("ocultar");

                $("#DivBun").addClass("ocultar");
                $("#DivFechaAlbumina").addClass("ocultar");
                $("#DivAcidoUrico").addClass("ocultar");
                $("#DivAlbumina").addClass("ocultar");

                $("#DivMineral").addClass("ocultar");
            }
            else if (tipoRegistro == "Diabetes_Mellitus") {

                $("#DivFumadorActivo").addClass("ocultar");
                $("#DivDiscapacidad").addClass("ocultar");

                $("#DivFramingham").addClass("ocultar");



                $("#DivFechaAlbumina").addClass("ocultar");

                $("#DivAlbumina").addClass("ocultar");

                $("#DivMineral").addClass("ocultar");
            }
            else if (tipoRegistro == "Enfermedad_Renal") {
                $("#DivFumadorActivo").addClass("ocultar");
                $("#DivDiscapacidad").addClass("ocultar");
                $("#DivFramingham").addClass("ocultar");
            }
            else if (tipoRegistro == "Enfermadad_Renal_en_Diálisis") {
                $("#DivMineral").removeClass("ocultar");
                $("#DivAcidoUrico").removeClass("ocultar");
                $("#DivBun").removeClass("ocultar");
                $("#DivAlbumina").removeClass("ocultar");
                $("#DivFumadorActivo").addClass("ocultar");
                $("#DivDiscapacidad").addClass("ocultar");
                $("#DivFramingham").addClass("ocultar");
            }

        });
        var idRegistroValidar = 0;
        $("#divRegEncuentro").on('shown.bs.modal', function (e) {
            var modalInstance = $("#divRegEncuentro");

            $("#tabsRegistroEncuentro").hide();

            // idregistroValidar = 0;
            //debugger
            var idRegistro = modalInstance.attr("data-registro-id");
            //if (idRegistro && idRegistro.length > 0) {
            //    idregistroValidar = idRegistro;
            //}
            $("#divRegEncuentro [type='number']").each(function () {
                var obj = this;

                var left = parseInt($(obj).attr("data-n-left") || 3);
                var right = parseInt($(obj).attr("data-n-right") || 2);
                var mask = "0".repeat(left) + (right && right > 0 ? "." + "0".repeat(right) : "");

                //console.warn(obj);
                //console.warn($(obj).attr("data-field"), $(obj).hasClass("has-placeholder"), $(obj).val(), mask);

                if (!$(obj).hasClass("has-placeholder")) {
                    $(obj).addClass("has-placeholder");
                }
                //console.warn(mask);
                $(obj).val(mask);
            });

            if (idRegistro && idRegistro.length > 0 && idRegistro != 0) {
                var urlAction = urlaction + "/programas/ConsultaSeguimentoTelefonico?idRegistro=" + idRegistro;
                //  debugger
                idregistroValidar = idRegistro;
                $.ajax({
                    url: urlAction,
                    method: "POST",
                    success: function (response) {
                        //$("#divRegEncuentro .reg-encuentro-loading").hide();
                        RemoveProgressMessage();
                        $("#divRegEncuentro .reg-encuentro-content").show();
                        debugger

                        for (var i in response) {
                            var val = response[i];
                            if (i == "Medicamento" && val && val.length > 0) {



                                //$("#ddlMedicamentos option").each(function () {


                                //    if ($(this).val() == 0) {
                                //        $(this).removeAttr('selected');
                                //    }
                                //    if ($(this).text() == val) {
                                //        $("#ddlMedicamentos").val($(this).val());
                                //        $(this).attr('selected', 'selected');
                                //        $(this).text(val);




                                //    }
                                //});

                                var valor = "0";

                                $("#ddlMedicamentos option").each(function () {

                                    if ($(this).text().trim() == val.trim()) {



                                        //   $("#ddlMedicamentos").val($(this).val());
                                        valor = $(this).val();
                                        //$(this).attr('selected', 'selected');
                                        //$(this).val(val);
                                        $("#ddlMedicamentos").val(valor);
                                        // $("#ddlMedicamentos :selected").text(val);
                                        $("#ddlMedicamentos :selected").val(valor);

                                    }
                                });


                            }

                            if (i == "diagnosticos" && val && val.length > 0) {
                                var table = $("#divRegEncuentro .diagnostico-table tbody");

                                for (var x in val) {
                                    var iter = val[x];
                                    AddItemTable(table, iter, iter.codigo);
                                }
                            }
                            else if (i == "alimentos" && val && val.length > 0) {
                                var table = $("#divRegEncuentro .alimentos-table tbody");

                                for (var x in val) {
                                    var iter = val[x];
                                    AddItemTable(table, iter, iter.codigo);
                                }
                            }
                            else if (i == "Situaciones" && val && val.length > 0) {
                                var table = $("#divRegEncuentro .Situaciones-table tbody");

                                for (var x in val) {
                                    var iter = val[x];
                                    AddItemTable(table, iter, iter.codigo);
                                }
                            }

                            else {
                                if (typeof (val) == "boolean") {
                                    var _field = $("#divRegEncuentro *[data-field='" + i + "']");
                                    _field.prop("checked", val);
                                }
                                else if (typeof (val) == "string") {
                                    if (val && val.length > 0) {
                                        var _field = $("#divRegEncuentro *[data-field='" + i + "']");
                                        _field.val(val);

                                    }
                                }
                                else if (typeof (val) == "number") {
                                    if (val && val > 0) {
                                        var _field = $("#divRegEncuentro *[data-field='" + i + "']");
                                        _field.removeClass("has-placeholder");
                                        _field.val(val);
                                    }
                                }

                            }
                        }


                        $("#divRegEncuentro [data-field='pulgadas']").change();

                        var _fecTiempo = (response.fecha_servicio || "") + " -.- " + (response.tiempo_servicio || "");
                        console.warn(_fecTiempo);
                        $("#divRegEncuentro .fecha-servicio-lbl").text(_fecTiempo);
                        if (_fecTiempo.trim() == "-.-") {

                            debugger
                            $("#divRegEncuentro .fecha-servicio-lbl").text(fechaActual + " -.- " + DisplayCurrentTime());
                            var d = new Date(fechaActual).getMonth() + 1;
                            var a = new Date(fechaActual).getFullYear();
                            // alert(d + " " + $("#divRegEncuentro").attr("data-month") + " anio " + a + " anio2" + $(".years-encuentro").val());

                            if (a == $(".years-encuentro").val() && $("#divRegEncuentro").attr("data-month") == d) {

                            }
                            else {
                                var mifecha = $("#divRegEncuentro").attr("data-month") + "/01" + "/" + $(".years-encuentro").val() + " -.- " + DisplayCurrentTime();

                                $("#divRegEncuentro .fecha-servicio-lbl").text(mifecha);
                            }


                        }
                        var icc = $("#divRegEncuentro [data-field='perimetro_abdominal']").val() / $("#divRegEncuentro [data-field='perimetro_cadera']").val();
                        $("#divRegEncuentro .icc-number").val(icc.toFixed(2));

                    }
                });
            }
            else {
                var urlAction = urlaction + "/programas/CONSULTA_SEG_Telefonico_ULT?cedula=" + $("#txtcedula2[data-cedula]").text();
                $.ajax({
                    url: urlAction,
                    method: "POST",
                    success: function (response) {
                        //$("#divRegEncuentro .reg-encuentro-loading").hide();
                        RemoveProgressMessage();
                        $("#divRegEncuentro .reg-encuentro-content").show();

                        for (var i in response) {
                            var val = response[i];
                            if (i == "Medicamento" && val && val.length > 0) {
                                //$("#ddlMedicamentos option").each(function () {
                                //    if ($(this).val() == 0) {
                                //        $(this).removeAttr('selected');
                                //    }
                                //    if ($(this).text() == val) {
                                //        $("#ddlMedicamentos").val($(this).val());
                                //        $(this).attr('selected', 'selected');


                                //    }
                                //});

                            }
                            if (i == "diagnosticos" && val && val.length > 0) {
                                var table = $("#divRegEncuentro .diagnostico-table tbody");

                                for (var x in val) {
                                    var iter = val[x];
                                    AddItemTable(table, iter, iter.codigo);
                                }
                            }
                            else if (i == "alimentos" && val && val.length > 0) {
                                var table = $("#divRegEncuentro .alimentos-table tbody");

                                for (var x in val) {
                                    var iter = val[x];
                                    AddItemTable(table, iter, iter.codigo);
                                }
                            }
                            else if (i == "Situaciones" && val && val.length > 0) {
                                var table = $("#divRegEncuentro .Situaciones-table tbody");

                                for (var x in val) {
                                    var iter = val[x];
                                    AddItemTable(table, iter, iter.codigo);
                                }
                            }
                            else {
                                if (typeof (val) == "boolean") {
                                    var _field = $("#divRegEncuentro *[data-field='" + i + "']");
                                    _field.prop("checked", val);
                                }
                                else if (typeof (val) == "string") {
                                    if (val && val.length > 0) {
                                        var _field = $("#divRegEncuentro *[data-field='" + i + "']");
                                        _field.val(val);

                                    }
                                }
                                else if (typeof (val) == "number") {
                                    if (val && val > 0) {
                                        var _field = $("#divRegEncuentro *[data-field='" + i + "']");
                                        _field.removeClass("has-placeholder");
                                        _field.val(val);
                                    }
                                }

                            }
                        }


                        $("#divRegEncuentro [data-field='pulgadas']").change();
                        debugger
                        $("#divRegEncuentro .fecha-servicio-lbl").text(fechaActual + " -.- " + DisplayCurrentTime());
                        var d = new Date(fechaActual).getMonth() + 1;
                        var a = new Date(fechaActual).getFullYear();
                        // alert(d + " " + $("#divRegEncuentro").attr("data-month") + " anio " + a + " anio2" + $(".years-encuentro").val());

                        if (a == $(".years-encuentro").val() && $("#divRegEncuentro").attr("data-month") == d) {

                        }
                        else {

                            debugger
                            var mifecha = $("#divRegEncuentro").attr("data-month") + "/01" + "/" + $(".years-encuentro").val() + " -.- " + DisplayCurrentTime();

                            $("#divRegEncuentro .fecha-servicio-lbl").text(mifecha);
                        }

                        //$("#divRegEncuentro .fecha-servicio-lbl").text(fechaActual + " -.- " + DisplayCurrentTime());
                        //$("#divPluripatologico .fecha-servicio-lbl").text(fechaActual + " -.- " + DisplayCurrentTime());
                    }
                });
                debugger
                $("#divRegEncuentro .fecha-servicio-lbl").text(fechaActual + " -.- " + DisplayCurrentTime());

                //$("#divRegEncuentro .reg-encuentro-loading").hide();
                RemoveProgressMessage();
                $("#divRegEncuentro .reg-encuentro-content").show();
                $("#divRegEncuentro .metros-number").val("");
                $("#divRegEncuentro .imc-number").val("");
                $("#divRegEncuentro .icc-number").val("");
            }

            tabs.activeNotif = 0;
            tabs.pNotifyStack = {
                'dir1': 'down',
                'dir2': 'left',
                "context": $("#divRegEncuentro .modal-content"),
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
                        "context": $("#divRegEncuentro .modal-content"),
                        'modal': true,
                        'overlayClose': true
                    }
                });
            }

            tabs.notifyError = function (obj) {
                console.log('error ' + tabs.active);
                if (tabs.active == 2 || tabs.activeNotif == 2) {
                    PNotify.removeAll();
                    tabs.activeNotif = 0;
                }

                //tabs.activeNotif++;

                notifyError(obj.text)
                //tabs.activeNotif--

                //new PNotify({
                //    title: "Error",
                //    text: obj.text,
                //    type: "notice",
                //    stack: tabs.pNotifyStack,
                //    after_close: function (notice, timer_hide) {
                //        tabs.activeNotif--;
                //    }
                //});
            }

            tabs.active = 0;
            tabs.maxTab = $("#tabsRegistroEncuentro  li[role='presentation']").length - 1;
            tabs.noError = true;
            tabs.NextTab = function () {

                event.preventDefault();

                switch (tabs.active) {

                    case 0:
                        var isValid = true;
                        isValid = valideInputField($("#divRegEncuentro [data-field='etapa_condicion']"), NO_ETAPA_CONDICION, isValid)
                        if (isValid === false) return

                        isValid = valideInputField($("#divRegEncuentro [data-field='tipo_visita']"), 'Campos Requeridos', isValid)
                        if (isValid === false) return
                        break;
                    default:
                }
                if (tabs.active == 1 && $("#divRegEncuentro [data-category-table='diagnosticos'] tbody tr").length == 0) {
                    tabs.notifyError({ title: 'Error', text: NO_DIAGNOSTICO_AGREGADO, type: 'error' });
                    tabs.noError = false;
                    return;
                }
                else if (tabs.active == 1 && $("#divRegEncuentro [data-category-table='alimentos'] tbody tr").length == 0) {
                    tabs.notifyError({ title: 'Error', text: NO_DIAGNOSTICO_AGREGADO, type: 'error' });
                    tabs.noError = false;
                    return;
                }

                else if (tabs.active == 1 && $("#divRegEncuentro [data-category-table='Situaciones'] tbody tr").length == 0) {
                    tabs.notifyError({ title: 'Error', text: NO_DIAGNOSTICO_AGREGADO, type: 'error' });
                    tabs.noError = false;
                    return;
                }
                else if (tabs.active == 2) {

                    var arrayValidatedFiels = [4];
                    arrayValidatedFiels[0] = valideInputField($("#divRegEncuentro [data-field='presion_sistolica']"), VALOR_LIMITE_SISTOLICO)
                    arrayValidatedFiels[1] = valideInputField($("#divRegEncuentro [data-field='presion_diastolica']"), VALOR_LIMITE_DIASTOLICO)
                    arrayValidatedFiels[2] = valideInputFieldWithoutMessage($("#divRegEncuentro [data-field='peso_kg']"), isValid)
                    arrayValidatedFiels[3] = valideInputFieldWithoutMessage($("#divRegEncuentro [data-field='pulgadas']"), isValid)



                    //arrayValidatedFiels[4] = valideInputField2($("#divRegEncuentro [data-field='perimetro_abdominal']"), isValid)

                    if (arrayValidatedFiels.every(areAllValid) === false) return

                    //var diastolicaObj = $("#divRegEncuentro [data-field='oximetria']");
                    //var field = parseFloat(diastolicaObj.val()) || 0;

                    //if (field > 110 || field < 10) {
                    //    tabs.notifyError({
                    //        title: 'Error',
                    //        text: 'Valor inválido dentro del campo <b>Oximetria</b> (Minimo : 10 Máximo : 110).',
                    //        type: 'error'
                    //    });

                    //    tabs.noError = false;
                    //    diastolicaObj.focus()
                    //    return;
                    //}

                    var perimetro_abdominalObj = $("#divRegEncuentro [data-field='perimetro_abdominal']");
                    var field = parseFloat(perimetro_abdominalObj.val()) || 0;
                    //if (field == 0) {
                    //    tabs.notifyError({
                    //        title: 'Error',
                    //        text: 'Valor inválido dentro del campo <b>Perimetria Abdominal</b> (Minimo : 10).',
                    //        type: 'error'
                    //    });

                    //    tabs.noError = false;
                    //    perimetro_abdominalObj.focus()
                    //    return;
                    //}

                    // debugger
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

                    var perimetro_caderaObj = $("#divRegEncuentro [data-field='perimetro_cadera']");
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

                    var diastolicaObj = $("#divRegEncuentro [data-field='oximetria']");
                    var field = parseFloat(diastolicaObj.val()) || 0;


                    if (field > 0) {


                        if (field > 110 || field < 0) {
                            tabs.notifyError({
                                title: 'Error',
                                text: 'Valor inválido dentro del campo <b>Oximetria</b> (Minimo : 1 Máximo : 110).',
                                type: 'error'
                            });


                            tabs.noError = false;
                            diastolicaObj.focus()
                            return;
                        }
                    }


                }
                else if (tabs.active == 3) {
                    console.log(tabs.active);

                }

                if (tabs.active < tabs.maxTab)
                    tabs.active++;

                tabs.noError = false;
                $('#divRegEncuentro .nav a[data-tab-id="' + tabs.active + '"]').tab('show');
            }

            tabs.PrevTab = function () {
                tabs.active--;
                $('#divRegEncuentro .nav a[data-tab-id="' + tabs.active + '"]').tab('show');
            }

            tabs.goToTab = function (number) {
                tabs.active = number;
                if (tabs.active == 0)
                    $("#divRegEncuentro .prev-tab").prop("disabled", true);

                $('#divRegEncuentro .nav a[data-tab-id="' + number + '"]').tab('show');

                console.log(tabs.maxTab)
                if (tabs.active == tabs.maxTab) {
                    $("#divRegEncuentro .next-tab").prop("disabled", true);
                    $("#divRegEncuentro .last-tab-buttons").css("display", "");
                }

                if (tabs.active < tabs.maxTab) {
                    $("#divRegEncuentro .next-tab").prop("disabled", false);
                    $("#divRegEncuentro .last-tab-buttons").css("display", "");
                }
            }

            //$("#divRegEncuentro .medico-select").trigger("changed.bs.select");
            $("#divRegEncuentro .diagnostico-select").trigger("changed.bs.select");
            $("#divRegEncuentro .alimentos-select").trigger("changed.bs.select");
            $("#divRegEncuentro .SituacionesMedicas-select").trigger("changed.bs.select");


            var name = $(".wizard-title");

            if (name.length > 0)
                $("#divRegEncuentro .afiliado-nombre").val(name.text()).prop("disabled", true);
        });

        $('#divRegEncuentro a[data-toggle="tab"]').on('shown.bs.tab', function (e) {
            $("#divRegEncuentro .invalid-mark").each(function () {
                this.value = "";
                $(this).removeClass("invalid-mark");
                $(this).attr("type", "number");
            });

            PNotify.removeAll();
            var target = $(e.target).attr("href") // activated tab

            if (tabs.noError == false) {
                $("#divRegEncuentro .alert-danger").hide();
                tabs.noError = true;
            }

            tabs.active = $(e.target).attr("data-tab-id");

            if (tabs.active == 0)
                $("#divRegEncuentro .prev-tab").prop("disabled", true);

            if (tabs.active > 0)
                $("#divRegEncuentro .prev-tab").prop("disabled", false);

            if (tabs.active == tabs.maxTab) {
                $("#divRegEncuentro .next-tab").prop("disabled", true);
                $("#divRegEncuentro .last-tab-buttons").css("display", "");
            }

            if (tabs.active < tabs.maxTab) {
                $("#divRegEncuentro .next-tab").prop("disabled", false);
                $("#divRegEncuentro .last-tab-buttons").css("display", "");
            }
        });


        $("#divRegEncuentro .agregar-diagnostico-btn").click(function () {
            if ($(".selectpicker[name='ddlDiagnosticosRegEncuentro']").selectpicker("val").length == 0 || $(".selectpicker[name='ddlDiagnosticosRegEncuentro']").selectpicker("val") == "0") {
                $(".selectpicker[name='ddlDiagnosticosRegEncuentro']").focus();
                return;
            }
            if ($("#divRegEncuentro .diagnostico-fecha-input").selectpicker("val") == 0) {
                tabs.notifyError({
                    title: 'Aviso',
                    text: 'Debe seleccionar la frecuencia.',
                    type: 'waring'
                });
                $("#divRegEncuentro .diagnostico-fecha-input").focus();
                return;
            }

            var table = $("#divRegEncuentro .diagnostico-table tbody");
            var select = $(".selectpicker[name='ddlDiagnosticosRegEncuentro']");
            var texto = $("button[data-id='ddlDiagnosticosRegEncuentro']").attr("title");
            var values = {
                codigo: select.selectpicker('val'),
                //descripcion: $("#divRegEncuentro .diagnostico-select").find("button[data-toggle='dropdown']").attr("title")
                descripcion: texto,
                fecha: $("#divRegEncuentro .diagnostico-fecha-input").selectpicker("val")
            };


            AddItemTable(table, values, "", values.codigo);


        });


        $("#divRegEncuentro .agregar-alimentos-btn").click(function () {
            if ($(".selectpicker[name='ddlAlimentos']").selectpicker("val").length == 0 || $(".selectpicker[name='ddlAlimentos']").selectpicker("val") == "0") {
                $(".selectpicker[name='ddlAlimentos']").focus();
                return;
            }


            var table = $("#divRegEncuentro .alimentos-table tbody");
            var select = $(".selectpicker[name='ddlAlimentos']");
            var texto = $("button[data-id='ddlAlimentos']").attr("title");
            var values = {
                codigo: select.selectpicker('val'),
                //descripcion: $("#divRegEncuentro .diagnostico-select").find("button[data-toggle='dropdown']").attr("title")
                descripcion: texto
                //,
                //fecha: $("#divRegEncuentro .diagnostico-fecha-input").val()
            };


            AddItemTable(table, values, "", values.codigo);


        });

        $("#divRegEncuentro .agregar-Situaciones-btn").click(function () {
            if ($(".selectpicker[name='ddlSituacionesMedicas']").selectpicker("val").length == 0 || $(".selectpicker[name='ddlSituacionesMedicas']").selectpicker("val") == "0") {
                $(".selectpicker[name='ddlSituacionesMedicas']").focus();
                return;
            }


            var table = $("#divRegEncuentro .Situaciones-table tbody");
            var select = $(".selectpicker[name='ddlSituacionesMedicas']");
            var texto = $("button[data-id='ddlSituacionesMedicas']").attr("title");
            var values = {
                codigo: select.selectpicker('val'),
                //descripcion: $("#divRegEncuentro .diagnostico-select").find("button[data-toggle='dropdown']").attr("title")
                descripcion: texto
                //,
                //fecha: $("#divRegEncuentro .diagnostico-fecha-input").val()
            };


            AddItemTable(table, values, "", values.codigo);


        });


        $("#divRegEncuentro input[data-field][data-datepicker]").on("change", function (e) {
            var picker = $(this);
            var today = new Date();
            today.setHours(0, 0, 0, 0);
            console.warn(picker.val(), today, new Date(picker.val()));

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

        }).on("click", function (e) {
            $(this).datepicker("show");
        });

        if ($("#txtsexo2").text() == "M") {
            $('#divRegEncuentro [data-field="embarazo"]').parent().css("visibility", "hidden");
            $('#divRegEncuentro [data-field="embarazo"]').prop("checked", false);
        };

        $("#divRegEncuentro [data-field='pulgadas']").change(function (e) {
            $("#divRegEncuentro .imc-number").val(0.00);
            if (e.target.value.length > 0) {
                var values = e.target.value.split(".");

                var pies = parseFloat(values[0]) * 0.3048;
                pulgadas = values[1] ? parseFloat(values[1]) * 0.0254 : 0;
                var metros = pies + pulgadas;
                $(".metros-number").val(metros.toFixed(2));
                var peso_kg = ($("#divRegEncuentro .peso-number").val() / 2.2);
                var metros = $("#divRegEncuentro .metros-number").val() * $("#divRegEncuentro .metros-number").val();
                var imc = peso_kg / metros
                $("#divRegEncuentro .imc-number").val(imc.toFixed(2));
            };


        })

        $("#divRegEncuentro [data-field='perimetro_abdominal']").change(function (e) {
            $("#divRegEncuentro .icc-number").val(0.00);
            if (e.target.value.length > 0) {
                var values = e.target.value.split(".");

                var icc = $("#divRegEncuentro [data-field='perimetro_abdominal']").val() / $("#divRegEncuentro [data-field='perimetro_cadera']").val();
                $("#divRegEncuentro .icc-number").val(icc.toFixed(2));
            };


        })

        $("#divRegEncuentro [data-field='perimetro_cadera']").change(function (e) {
            $("#divRegEncuentro .icc-number").val(0.00);
            if (e.target.value.length > 0) {
                var values = e.target.value.split(".");
                //Perimetro Abdominal  / Perimetro_de_Cadera
                var icc = $("#divRegEncuentro [data-field='perimetro_abdominal']").val() / $("#divRegEncuentro [data-field='perimetro_cadera']").val();
                $("#divRegEncuentro .icc-number").val(icc.toFixed(2));
            };


        })




        $("#divRegEncuentro [data-field='peso_kg']").change(function (e) {
            $("#divRegEncuentro .tfg").val(0.00);
            $("#divRegEncuentro .imc-number").val(0.00);
            if (e.target.value.length > 0) {
                var values = e.target.value.split(".");
                var peso_kg = ($("#divRegEncuentro .peso-number").val() / 2.2);

                var metros = $("#divRegEncuentro .metros-number").val() * $("#divRegEncuentro .metros-number").val();
                var imc = peso_kg / metros
                $("#divRegEncuentro .imc-number").val(imc.toFixed(2));



                //  debugger
                var peso_kg2 = ($("#divRegEncuentro .peso-number").val() / 2.2);
                var Edad = $("#txttipo2").text();
                var sexo = $("#txtsexo2").text();
                var tfg = 0.00;
                if ($("#txtsexo2").text() == "F") {
                    tfg = ((((140 - Edad) * peso_kg2) / (72 * $("#divRegEncuentro [data-field='creatinina']").val())) * 0.85);
                }
                else {
                    tfg = ((((140 - Edad) * peso_kg2) / (72 * $("#divRegEncuentro [data-field='creatinina']").val())));
                }


                // $("#divPluripatologico [data-field='tfg']").val(tfg.toFixed(0));
                $("#divRegEncuentro .tfg").val(tfg.toFixed(2));
            };


        })

        $("#divRegEncuentro [data-field='creatinina']").change(function (e) {
            $("#divRegEncuentro .tfg").val(0.00);
            if (e.target.value.length > 0) {
                var values = e.target.value.split(".");
                //Aclaramiento de Creatinina = ((((140 - Edad) * Peso en Kg) / (72 * Creatinina en mg / dl))* 0.85[si es mujer])
                // debugger
                var peso_kg = ($("#divRegEncuentro .peso-number").val() / 2.2);
                var Edad = $("#txttipo2").text();
                var sexo = $("#txtsexo2").text();
                var tfg = 0.00;
                if ($("#txtsexo2").text() == "F") {
                    tfg = ((((140 - Edad) * peso_kg) / (72 * $("#divRegEncuentro [data-field='creatinina']").val())) * 0.85);
                }
                else {
                    tfg = ((((140 - Edad) * peso_kg) / (72 * $("#divRegEncuentro [data-field='creatinina']").val())));
                }


                // $("#divPluripatologico [data-field='tfg']").val(tfg.toFixed(0));
                $("#divRegEncuentro .tfg").val(tfg.toFixed(2));
            };

        })

        $("#divRegEncuentro [type='number']").each(function () {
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
                    //  _obj.val(_obj.attr("max")).valid();
                }


            });

            $(obj).keyup(function (event) {
                //  debugger
                var parts = event.target.value.split(".");

                if (parts[0].length > left) {
                    $(event.target).removeAttr("type");
                    event.target.value = parts[0].substring(0, left) + (parts[1] ? "." + parts[1] : "");
                    $(event.target).attr("type", "number");
                }
                else if (parts.length > 1 && parts[1].length > right) {
                    event.target.value = parts[0].substring(0, left) + "." + parts[1].substring(0, right);
                }
                else {
                    if (right == 0) {
                        //     quitar y poner attributo type elimina el puntos final de los type=number.
                        //    $(event.target).removeAttr("type");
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
function valideInputField2(input, message) {
    var isValid = true;
    console.log(input.val());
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
function validarDatos() {

    var NO_DIAGNOSTICO_AGREGADO = "Se requiere al menos un diagnóstico dentro del registro de encuentro.";
    var NO_ETAPA_CONDICION = "Debe seleccionar un valor para el campo desplegable Etapa Condición.";
    var VALOR_LIMITE_DIASTOLICO = "Valor inválido dentro del campo <b>Presión Diastólica</b> (Mínimo : 40, Máximo : 200).";
    var VALOR_LIMITE_SISTOLICO = "Valor inválido dentro del campo <b>Presión Sistólica</b> (Mínimo : 80, Máximo : 250).";
    var VALOR_PERIMETRO_LIMITE = "Valor inválido dentro del campo <b>Perímetro Abdominal</b> (Máximo : 200).";
    var FECHA_VISITA_MAYOR_ACTUAL = "Favor de seleccionar una fecha mayor a la actual en caso de querer agregar un valor.";
    var FECHA_MAYOR_ACTUAL = "Favor de seleccionar una fecha menor o igual a la actual dentro de este campo.";
    var CAMPO_REQUERIDO = "Favor completar este campo.";
    var VALOR_OXIMETRIA_LIMITE = "Valor inválido dentro del campo <b>Oximetria</b> (Minimo : 1 Máximo : 110).";
    var VALOR_CADERA_LIMITE = "Valor inválido dentro del campo <b>Perimetro Cadera</b> (Min : 1, Máximo : 110).";
    var VALOR_ABDOMINAL_LIMITE = "Valor inválido dentro del campo <b>Perimetro Abdominal</b> (Min : 10).";


    //var arrayValidatedFiels = [4];
    //arrayValidatedFiels[0] = valideInputField($("#divRegEncuentro [data-field='presion_sistolica']"), VALOR_LIMITE_SISTOLICO)
    //arrayValidatedFiels[1] = valideInputField($("#divRegEncuentro [data-field='presion_diastolica']"), VALOR_LIMITE_DIASTOLICO)
    //arrayValidatedFiels[2] = valideInputFieldWithoutMessage($("#divRegEncuentro [data-field='peso_kg']"), isValid)
    //arrayValidatedFiels[3] = valideInputFieldWithoutMessage($("#divRegEncuentro [data-field='pulgadas']"), isValid)
    ////arrayValidatedFiels[4] = valideInputField2($("#divRegEncuentro [data-field='perimetro_abdominal']"), isValid)

    //if (arrayValidatedFiels.every(areAllValid) === false) return false

    //var diastolicaObj = $("#divRegEncuentro [data-field='oximetria']");
    //var field = parseFloat(diastolicaObj.val()) || 0;

    //if (field > 110 || field < 10) {
    //    tabs.notifyError({
    //        title: 'Error',
    //        text: 'Valor inválido dentro del campo <b>Oximetria</b> (Minimo : 10 Máximo : 110).',
    //        type: 'error'
    //    });

    //    tabs.noError = false;
    //    diastolicaObj.focus()
    //    return;
    //}

    var perimetro_abdominalObj = $("#divRegEncuentro [data-field='perimetro_abdominal']");
    var field = parseFloat(perimetro_abdominalObj.val()) || 0;
    //if (field == 0) {
    //    tabs.notifyError({
    //        title: 'Error',
    //        text: 'Valor inválido dentro del campo <b>Perimetria Abdominal</b> (Minimo : 10).',
    //        type: 'error'
    //    });

    //    tabs.noError = false;
    //    perimetro_abdominalObj.focus()
    //    return;
    //}

    // debugger
    if (field < 10 && field != 0) {
        tabs.notifyError({
            title: 'Error',
            text: 'Valor inválido dentro del campo <b>Perimetria Abdominal</b> (Minimo : 10).',
            type: 'error'
        });

        // tabs.noError = false;
        perimetro_abdominalObj.focus()
        return;
    }

    var perimetro_caderaObj = $("#divRegEncuentro [data-field='perimetro_cadera']");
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

        //  tabs.noError = false;
        perimetro_caderaObj.focus()
        return;
    }

    var diastolicaObj = $("#divRegEncuentro [data-field='oximetria']");
    var field = parseFloat(diastolicaObj.val()) || 0;


    if (field > 0) {


        if (field > 110 || field < 0) {
            tabs.notifyError({
                title: 'Error',
                text: 'Valor inválido dentro del campo <b>Oximetria</b> (Minimo : 1 Máximo : 110).',
                type: 'error'
            });


            //tabs.noError = false;
            diastolicaObj.focus()
            return;
        }
    }






}


