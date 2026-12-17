
if ($ && $.fn) {

    $('#modalDentagrama').data("dentagramas", []);

    var dentagramaApp = angular.module("InternalInstance", []);

    var ctrl = dentagramaApp.controller("DentagramaController", DentagramaController, ['$scope', '$http', '$window', '$timeout']);

    function GuardarDentagramas(reclamacion) {
        var action = urlaction + '/Autorizaciones/GuardarDentagrama?reclamacion=' + reclamacion;
        var dataset = [];
        var obj = $('#modalDentagrama').data("dentagramas");

        for (var x in obj) {
            dataset.push(obj[x]);
        }

        if (dataset.length > 0) {
            $.ajax({
                url: action,
                contentType: "application/json",
                method: "POST",
                data: JSON.stringify(dataset),
                success: function (response) {
                }
            });
        }
    }


    $('#modalDentagrama').on('show.bs.modal', function (e) {
        var $ctrlScope = $("#dentagrama-controller-modal").scope();
        debugger
        $ctrlScope.coberturaSelecionada = $('#modalDentagrama').data('coberturaSeleccionada');
        $ctrlScope.SetConfiguracionDentagrama($('#modalDentagrama').data('color-diente'), $('#modalDentagrama').data('tipo-seleccion'));
        $ctrlScope.setModoEdicion();
        $ctrlScope.BuildViewModel();
        $ctrlScope.$apply();
    });

    $('#modalDentagrama').on('hidden.bs.modal', function (e) {
        var $ctrlScope = $("#dentagrama-controller-modal").scope();
        $ctrlScope.cancelarModoEdicion();
        $ctrlScope.$apply();
    })

    function DentagramaController($scope, $http, $window, $timeout) {
        //$scope.dienteColor = 'gold';
        //$scope.tipoSeleccionCobertura = null;
        $scope.coberturaSelecionada = 0;
        $scope.DentagramaViewModel = {};
        $scope.ResultViewModel = [];
        $scope.cuadranteView = {};
        $scope.dienteColor = null;
        $scope.tipoSeleccionCobertura = null;
        $scope.dentagramas = $('#modalDentagrama').data("dentagramas");
        $scope.dentagramaEdicion = null;
        $scope.loadingEdit = false;

        var obj = angular.element("div[ng-controller='DentagramaController'");
        //console.warn(obj[0]);

        $scope.setModoEdicion = function () {
            $scope.dentagramaEdicion = $("#modalDentagrama").data("dentagramaEdit");
            if ($scope.dentagramaEdicion) {
                console.warn("modo edicion");
            }
        }

        $scope.cancelarModoEdicion = function () {
            $scope.dentagramaEdicion = null;
            $("#modalDentagrama").data("dentagramaEdit", null);

            if ($("#modalDentagrama").data("dentagramaEdit") == null) {
                console.warn("modo edicion inactivo");
            }

        }

        $scope.SetConfiguracionDentagrama = function (color, seleccion) {
            $scope.dienteColor = "#" + color;
            $scope.tipoSeleccionCobertura = seleccion;

        }

        $scope.AgregarDentagrama = function () {
            var save = angular.copy($scope.ResultViewModel);

            $scope.BuildViewModel();
            //$('#modalDentagrama').on('hide.bs.modal', function (e) {
            //    $scope.BuildViewModel();
            //    $scope.$apply();
            //})

            var afiliado = $('#modalDentagrama').data("numeroafiliado");
            var dentagramas = $('#modalDentagrama').data("dentagramas");
            var data = $('#modalDentagrama').data('coberturaSeleccionada');


            if ($scope.dentagramaEdicion) {
                for (var i in dentagramas) {
                    if (dentagramas[i].cobertura == data.cobertura) {
                        dentagramas[i].dientes = angular.copy(save);
                        console.warn(save);
                        console.warn(dentagramas[i]);
                        $('#modalDentagrama').data("dentagramas", dentagramas);
                        break;
                    }
                }

                $('#modalDentagrama').modal('hide');
                return;
            }

            var resultCall = null;

            if (detallecoberturas)
                resultCall = detallecoberturas(data.tip_cob, data.cobertura, data.descripcion, null, null, null, $scope.dienteColor, $scope.tipoSeleccionCobertura);

            if (resultCall) {
                //console.warn(resultCall);
                debugger

                if (dentagramas.push)
                    dentagramas.push({
                        afiliado: afiliado,
                        cobertura: data.cobertura,
                        dientes: save,
                    });
                //resultCall.success(function (apiResult) {
                //    //console.warn(apiResult.errCode);

                //    if (apiResult.errCode == "0") {
                //        if (dentagramas.push)
                //            dentagramas.push({
                //                afiliado: afiliado,
                //                cobertura: data.cobertura,
                //                dientes: save,
                //            });
                //    }
                //});
            }

            $('#modalDentagrama').modal('hide');


        }

        //$scope.printResult = function () {
        //    console.warn($scope.ResultViewModel);
        //}

        $scope.toggle = function (object, key, event) {
            //console.warn($scope.ResultViewModel);
            console.warn(object, key)
            //console.warn(object);
            if (object.existe) {
                if ($scope.tipoSeleccionCobertura == 1) {
                    for (var i in object) {

                        if (i !== 'existe' && i !== 'numDiente') {
                            object[i] = !object[i];

                            //console.warn($('div[data-num-diente="' + object.numDiente + '"]').find('.diente-top , .diente-left, .diente-center, .diente-right, .diente-bottom'));

                            //$('div[data-num-diente="' + object.numDiente +'"]').find('.diente-top , .diente-left, .diente-center, .diente-right, .diente-bottom').css({
                            //    backgroundColor: object[i] ? $scope.dienteColor : '#fcfcfc'
                            //});

                        }
                    }

                    //console.warn($scope.dienteColor, object[i])

                }
                else if ($scope.tipoSeleccionCobertura == 2) {
                    //console.warn("changed", key, "to", !object[key]);

                    object[key] = !object[key];

                    //var e = $(event.target).css({
                    //    backgroundColor: object[key] ? $scope.dienteColor : '#fcfcfc'
                    //});
                }
                else if ($scope.tipoSeleccionCobertura == 3) {
                    var cuadranteDOM = null;
                    var cuadranteArray = [];
                    var cuadrante = null;
                    //console.warn(object);
                    if (object.numDiente <= 16) {

                        if (object.numDiente <= 8) {
                            for (var i in $scope.ResultViewModel) {
                                var elem = $scope.ResultViewModel[i];

                                if (elem.numDiente <= 8) cuadranteArray.push(elem);
                            }

                            cuadrante = $scope.cuadranteView['parteArriba']['left'];
                            $scope.cuadranteView['parteArriba']['left'] = !cuadrante;


                            cuadranteDOM = $('div[data-parte-boca="parteArriba"] div[data-cuadrante="left"]').find('.diente-top , .diente-left, .diente-center, .diente-right, .diente-bottom');
                        }
                        if (object.numDiente >= 9) {
                            for (var i in $scope.ResultViewModel) {
                                var elem = $scope.ResultViewModel[i];

                                if (elem.numDiente >= 9 && elem.numDiente < 17) cuadranteArray.push(elem);
                            }

                            cuadrante = $scope.cuadranteView['parteArriba']['right'];
                            $scope.cuadranteView['parteArriba']['right'] = !cuadrante;

                            cuadranteDOM = $('div[data-parte-boca="parteArriba"] div[data-cuadrante="right"]').find('.diente-top , .diente-left, .diente-center, .diente-right, .diente-bottom');

                        }
                    }
                    else {
                        if (object.numDiente <= 24) {
                            for (var i in $scope.ResultViewModel) {
                                var elem = $scope.ResultViewModel[i];

                                if (elem.numDiente <= 24 && elem.numDiente > 16) cuadranteArray.push(elem);
                            }

                            cuadrante = $scope.cuadranteView['parteAbajo']['left'];
                            $scope.cuadranteView['parteAbajo']['left'] = !cuadrante;

                            cuadranteDOM = $('div[data-parte-boca="parteAbajo"] div[data-cuadrante="left"]').find('.diente-top , .diente-left, .diente-center, .diente-right, .diente-bottom');
                        }

                        if (object.numDiente >= 25) {
                            for (var i in $scope.ResultViewModel) {
                                var elem = $scope.ResultViewModel[i];

                                if (elem.numDiente >= 25) cuadranteArray.push(elem);
                            }

                            cuadrante = $scope.cuadranteView['parteAbajo']['right'];
                            $scope.cuadranteView['parteAbajo']['right'] = !cuadrante;


                            cuadranteDOM = $('div[data-parte-boca="parteAbajo"] div[data-cuadrante="right"]').find('.diente-top, .diente-left, .diente-center, .diente-right, .diente-bottom');
                        }

                    }
                    //console.warn(cuadrante);

                    //cuadranteDOM.css({
                    //    backgroundColor: !cuadrante ? $scope.dienteColor : '#fcfcfc'
                    //});

                    for (var elem in cuadranteArray) {
                        for (var i in cuadranteArray[elem]) {
                            if (i !== 'existe' && i !== 'numDiente') {
                                cuadranteArray[elem][i] = !cuadranteArray[elem][i];
                            }
                        }
                    }

                }
            }
            else {
                //console.warn("changed", key, "to", false);
                object[key] = false;
            }
        }

        $scope.transformViewModel = function (createEmpty) {
            createEmpty = createEmpty || false;

            var parteArriba = [];
            var parteAbajo = [];


            var origin = {
                parteArriba: $scope.DentagramaViewModel.bocaArriba,
                parteAbajo: $scope.DentagramaViewModel.bocaAbajo,
            }

            var result = [];

            for (var i in origin) {

                result.push(origin[i].primeraFila.primero);
                result.push(origin[i].primeraFila.segundo);
                result.push(origin[i].primeraFila.tercero);
                result.push(origin[i].primeraFila.cuarto);

                for (var ctd in origin[i].filas) {
                    result.push(origin[i].filas[ctd].dienteLeft);
                    result.push(origin[i].filas[ctd].dienteRight);
                }
            }

            $scope.ResultViewModel = result

            $scope.ResultViewModel.sort(function (a, b) {
                if (a.numDiente > b.numDiente) {
                    return 1;
                }
                if (a.numDiente < b.numDiente) {
                    return -1;
                }

                return 0;
            });

            if (!createEmpty) {
                $scope.loadingEdit = true;
                var dentagrama = $scope.dentagramaEdicion;

                $timeout(function () {
                    var dentagrama = $scope.dentagramaEdicion;
                    //var dentagrama = $scope.dentagramaEdicion;
                    //console.warn($scope.dentagramaEdicion)
                    if (dentagrama != null) {
                        for (var i in dentagrama) {
                            for (var total in $scope.ResultViewModel) {
                        if ($scope.ResultViewModel[total].numDiente == dentagrama[i].numDiente) {
                            $scope.ResultViewModel[total].existe = dentagrama[i].existe;
                            $scope.ResultViewModel[total].parteArriba = dentagrama[i].parteArriba;
                            $scope.ResultViewModel[total].parteIzquierda = dentagrama[i].parteIzquierda;
                            $scope.ResultViewModel[total].parteCentral = dentagrama[i].parteCentral;
                            $scope.ResultViewModel[total].parteDerecha = dentagrama[i].parteDerecha;
                            $scope.ResultViewModel[total].parteAbajo = dentagrama[i].parteAbajo;
                            }
                            }
                          
                        }

                    }

                    $scope.loadingEdit = false;

                });

                //setTimeout(function () {
                //var dentagrama = $scope.dentagramaEdicion;
                ////var dentagrama = $scope.dentagramaEdicion;
                ////console.warn($scope.dentagramaEdicion)
                //if (dentagrama != null) {
                //    for (var i in dentagrama) {
                //        $scope.ResultViewModel[i].existe = dentagrama[i].existe;
                //        $scope.ResultViewModel[i].parteArriba = dentagrama[i].parteArriba;
                //        $scope.ResultViewModel[i].parteIzquierda = dentagrama[i].parteIzquierda;
                //        $scope.ResultViewModel[i].parteCentral = dentagrama[i].parteCentral;
                //        $scope.ResultViewModel[i].parteDerecha = dentagrama[i].parteDerecha;
                //        $scope.ResultViewModel[i].parteAbajo = dentagrama[i].parteAbajo;
                //    }
                //}

                //$scope.loadingEdit = false;
                //}, 700);
            }
        }

        $scope.BuildViewModel = function (createEmpty) {
            $scope.cuadranteView = {
                parteArriba: {
                    left: false,
                    right: false
                },
                parteAbajo: {
                    left: false,
                    right: false
                }

            };

            $(".diente-top, .diente-left, .diente-center, .diente-right, .diente-bottom").css({
                backgroundColor: '#fcfcfc'
            });

            $scope.DentagramaViewModel = {
                bocaArriba: {
                    titulo: "Parte Arriba",
                    // izquierda a derecha
                    primeraFila: {
                        primero: DienteModel(23),
                        segundo: DienteModel(24),
                        tercero: DienteModel(25),
                        cuarto: DienteModel(26)
                    },
                    filas: []
                },
                bocaAbajo: {
                    titulo: "Parte Abajo",
                    // izquierda a derecha
                    primeraFila: {
                        primero: DienteModel(7),
                        segundo: DienteModel(8),
                        tercero: DienteModel(9),
                        cuarto: DienteModel(10)
                    },
                    filas: []
                }
            }

            $scope.partesBoca = {
                parteArriba: $scope.DentagramaViewModel.bocaArriba,
                parteAbajo: $scope.DentagramaViewModel.bocaAbajo
            }

            for (var i in $scope.partesBoca) {
                var ctd = 6;
                var marginFactor = 17;
                console.warn(i);
                var NumLeft = i != 'parteArriba' ? 6 : 22;
                var NumRight = i != 'parteArriba' ? 11 : 27;
                while (ctd != 0) {
                    $scope.partesBoca[i].filas.push({
                        dienteLeft: DienteModel(NumLeft),
                        dienteRight: DienteModel(NumRight),
                        marginLine: (marginFactor > 0 ? marginFactor : 0) + "px",
                    });
                    ctd--;
                    if (marginFactor > 0) {
                        marginFactor = marginFactor - 15;
                    }

                    NumLeft--;
                    NumRight++;
                }
            }

            $scope.transformViewModel(createEmpty);
        }

        $scope.BuildViewModel();

        function DienteModel(numDiente, existe, pTop, pLeft, pCenter, pRight, pBottom) {
            return {
                numDiente: numDiente,
                existe: typeof (existe) == "boolean" ? existe : true,
                parteArriba: pTop || false,
                parteIzquierda: pLeft || false,
                parteCentral: pCenter || false,
                parteDerecha: pRight || false,
                parteAbajo: pBottom || false,
            };


            //this.numDiente = numDiente;
            //this.existe = typeof (existe) == "boolean" ? existe : true;
            //this.parteArriba = pTop || false;
            //this.parteIzquierda = pLeft || false;
            //this.parteCentral = pCenter || false;
            //this.parteDerecha = pRight || false;
            //this.parteAbajo = pBottom || false;
        }

    }

}