$('#DiagnosticoModalCenter').on('shown.bs.modal', function () {
    $('#numeroafiliado').focus();
})
$('#DiagnosticoModalCenter2').on('shown.bs.modal', function () {
    $('#numeroafiliado3').focus();
})
$('#DiagnosticoModalCenter3').on('shown.bs.modal', function () {
    $('#numeroafiliado4').focus();
})
  //var urlaction = window.location.origin + "/" + window.location.pathname.split("/")[1] ;
  //      var ruta = window.location.origin + "/" ;
     
      
function comprobarDerecho() {
    var urlaction = window.location.origin + "/" + window.location.pathname.split("/")[1] + "/";

    if ($('#numeroafiliado').val() != "") {
        DisplayProgressMessage();
        window.location.href = urlaction +"/Programas/ComprobacionDerecho?plastico=" + $('#numeroafiliado').val();
    }
}
function registroEncuentro() {
    if ($('#numeroafiliado3').val() != "") {
        DisplayProgressMessage();
        window.location.href = urlaction +"/Programas/RegistroEncuentro?plastico=" + $('#numeroafiliado3').val();
    }
}
function seguimientoTelefonico() {
    if ($('#numeroafiliado4').val() != "") {
        DisplayProgressMessage();
        window.location.href = urlaction +"/Programas/Telefonico?plastico=" + $('#numeroafiliado4').val();
    }
}
function Receta() {
    if ($('#numeroafiliadoReceta').val() != "") {
        DisplayProgressMessage();
        window.location.href = urlaction +"/Programas/RecetaProgramas?plastico=" + $('#numeroafiliadoReceta').val() + "&v=8";
    }
}


$('#AutorizarModalCenter').on('shown.bs.modal', function () {
    $('#numeroafiliado2').focus();
})

function Autorizar() {
    if ($('#numeroafiliado2').val() != "") {
        //  $('#exampleModalCenter2').modal('show');
        var existe = "False";
        var plastico = $('#numeroafiliado2').val();
        var actionUrl = urlaction +'/Programas/BuscarPrestadorPadre?plastico=' + plastico;

        var row = 0;

        $.ajax({
            url: actionUrl,
            method: "GET",
            // dataType: "json",
            success: function (data) {
                // var data = JSON.parse(response);
                console.log(data.length);
                $.each(data, function (key, value) {
                    //  console.log("key: " + key + " valor: " + value)
                    $("#ddlPRESTADORES").append(new Option(value.Prestador, value.Id));
                    if (data.length == 1) {
                        debugger
                        var prestador = value.Id;
                        DisplayProgressMessage();
                        window.location.href = urlaction +"/Programas/AutorizarProgramasPadre?plastico=" + $('#numeroafiliado2').val() + "&prestador=" + prestador;
                    }
                    if (data.length > 1) {
                        existe = "True"
                    }
                    row = data.length;

                });



                if (existe === "True") {
                    //mostrar la lista

                    $('#exampleModalCenter2').modal('show');
                   
                }
                else {
                    console.log(existe);

                    //seguir fuljo normal
                    if (row == 0) {
                        DisplayProgressMessage();
                        window.location.href = urlaction +"/Programas/AutorizarProgramas?plastico=" + $('#numeroafiliado2').val();

                    }

                }

            }
        });


    }
}

function update() {
    var prestador = $("#ddlPRESTADORES").val();
    DisplayProgressMessage();
    window.location.href = urlaction +"/Programas/AutorizarProgramasPadre?plastico=" + $('#numeroafiliado2').val() + "&prestador=" + prestador;
}

$(document).ready(function () {


    $("#numeroafiliado").keyup(function (e) {
        if (e.keyCode == 13) {
            DisplayProgressMessage();
            return comprobarDerecho();
        }
    });

    $("#numeroafiliado2").keyup(function (e) {
        if (e.keyCode == 13) {
            DisplayProgressMessage();
            return Autorizar();
        }
    });

    var m = $("#msg").val();
    console.log(m);
    if (m != "") {
        new PNotify({
            title: '¡Alerta!',
            text: m,
            type: 'error',
        });
    }
});