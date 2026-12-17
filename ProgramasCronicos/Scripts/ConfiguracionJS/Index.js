

$(document).ready(function () {
    var dobleAuth = $("#dobule_auth").val();
    var ind_doble_aut = $("#ind_doble_aut").attr("value");
    var email = $("#e_mail").attr("value");
    console.log(dobleAuth);
    console.log(ind_doble_aut);
    console.log(email);
    if (dobleAuth == "False") {
        $("#mensajeDobleAuth").modal("show");
    }
    if (dobleAuth == "True" && ind_doble_aut == "S" && email != "") {
        $("#ValidarToken").modal("show");
    }

});

function soloNumeros(e) {
    var key = e.which || e.keyCode;

    // Permitir backspace, tab, enter y delete
    if (key == 8 || key == 9 || key == 13 || key == 46)
        return true;

    // Permitir solo números
    return key >= 48 && key <= 57;
}
function ValidarToken() {
    var token = $("#txtToken").val();
    var usuario = $("#Email").val();
    console.log('ValidaToken');
    console.log(token);
    console.log(usuario);
    if (token == "") {
        alert('Aviso, Introduzca el token');
        return;
    }
    $.ajax({
        type: "GET",
        url: urlaction + "/Account/ValidaToken?token=" + token + "&usuario=" + usuario,
        //data: dataToSend,
        async: false,
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (msg) {
            console.log(msg);
            if (msg.esValido) {
                window.location.href = urlaction + "/Home/Index";
            }
            else
                alert('Aviso, ' + msg.mensaje);
        },
        error: function (xhr, status, error) {
            if (xhr.statusText != 'OK') {
                alert('Error: ' + error);
            } else {

            }
            alert('Error: ' + error);
            return;
        }
    });
}

function update() {
    var prestador = $("#ddlPRESTADORES").val();
    // debugger
    $.ajax({
        type: "POST",
        url: urlaction + "/Configuracion/UpdateUsuarioPrestador?NuevoPrestador=" + prestador,
        //data: dataToSend,
        async: false,
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (msg) {
            if (msg) {
                window.location.href = urlaction + "/Home/Index";
            }
            else
                alert('Error, no se a podido actulizar los cambios.');
        },
        error: function (xhr, status, error) {
            if (xhr.statusText != 'OK') {
                alert('Error: ' + error);
            } else {

            }
            alert('Error: ' + error);
            return;
        }
    });
}

function updateCredenciales() {

    var dataToSend = JSON.stringify({ 'passActual': $("#txtContrasenaActual").val(), 'passNuevo': $("#txtContrasenaNueva").val(), 'passRepetir': $("#txtContrasenaValidar").val() });
    console.log(dataToSend);
    $.ajax({
        type: "POST",
        url: urlaction + "/Configuracion/CambioContrasena",
        data: dataToSend,
        async: false,
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (msg) {
            if (msg == "OK") {
                alert("Credenciales Actualizadas");
                window.location.href = urlaction + "/Configuracion/Index";
            }
            else
                new PNotify({
                    title: '¡Aviso!',
                    text: msg,
                    type: 'warning'
                });
            //alert(msg);//
        },
        error: function (xhr, status, error) {
            if (xhr.statusText != 'OK') {
                new PNotify({
                    title: '¡Aviso!',
                    text: error,
                    type: 'warning'
                });
                //  alert('Error: ' + error);
            } else {

            }
            new PNotify({
                title: '¡Aviso!',
                text: error,
                type: 'warning'
            });
            //alert('Error: ' + error);
            return;
        }
    });
}


function olvidoCredenciales() {

    var dataToSend = JSON.stringify({ 'usuario': $("#txtUsuario").val(), 'passNuevo': $("#txtContrasenaNueva").val(), 'passRepetir': $("#txtContrasenaValidar").val() });

    $.ajax({
        type: "POST",
        url: urlaction + "/Account/OlvidoContrasena",
        data: dataToSend,
        async: false,
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (msg) {
            if (msg == "OK") {
                //   alert("Credenciales Actualizadas");
                new PNotify({
                    title: '¡Aviso!',
                    text: "Credenciales Actualizadas",
                    type: 'success'
                });
                $("#txtUsuario").val('');
                $("#txtContrasenaNueva").val('');
                $("#txtContrasenaValidar").val('');
                $('#exampleModalCenter').modal('hide');
                //  window.location.href = urlaction + "/Configuracion/Index";
            }
            else
                new PNotify({
                    title: '¡Aviso!',
                    text: msg,
                    type: 'warning'
                });
            //alert(msg);//
        },
        error: function (xhr, status, error) {
            if (xhr.statusText != 'OK') {
                new PNotify({
                    title: '¡Aviso!',
                    text: error,
                    type: 'warning'
                });
                //  alert('Error: ' + error);
            } else {

            }
            new PNotify({
                title: '¡Aviso!',
                text: error,
                type: 'warning'
            });
            //alert('Error: ' + error);
            return;
        }
    });
}