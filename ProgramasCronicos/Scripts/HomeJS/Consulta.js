$('#DiagnosticoModalCenter').on('shown.bs.modal', function () {
    $('#numeroafiliado').focus();
})
$('#DiagnosticoModalCenter2').on('shown.bs.modal', function () {
    $('#numeroafiliado3').focus();
})
//var urlaction = window.location.origin + "/" + window.location.pathname.split("/")[1];
//var ruta = window.location.origin + "/"

function comprobarDerecho() {
    if ($('#numeroafiliado').val() != "") {
        DisplayProgressMessage();
        window.location.href = urlaction + "/Programas/ComprobacionDerecho?plastico=" + $('#numeroafiliado').val();
    }
}
function registroEncuentro() {
    if ($('#numeroafiliado3').val() != "") {
        DisplayProgressMessage();
        window.location.href = urlaction + "/Programas/RegistroEncuentro?plastico=" + $('#numeroafiliado3').val();
    }
}


$('#AutorizarModalCenter').on('shown.bs.modal', function () {
    $('#numeroafiliado2').focus();
})

function Autorizar() {
    if ($('#numeroafiliado2').val() != "") {
        DisplayProgressMessage();
        window.location.href = urlaction + "/Programas/AutorizarProgramas?plastico=" + $('#numeroafiliado2').val();
    }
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