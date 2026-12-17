
    $(function () {
        $("#Descripcion").focus();
    var msg = $("#msg").val();
    var errormsg = $("#Mensaje").val();


    if (msg != '') {
        new PNotify({
            title: 'Perfecto!',
            text: msg,
            type: 'success'
        });
        }

    if (errormsg != '' & errormsg != null) {
        new PNotify({
            title: 'Oh No!',
            text: errormsg,
            type: 'error'
        });
        }
    });

    $(document).ready(function () {
        $("#Tema").focus();

    $('#FechaActividad').daterangepicker({
        singleDatePicker: true,
    singleClasses: "picker_1"
        }, function (start, end, label) {
        console.log(start.toISOString(), end.toISOString(), label);
        });

    $("#ProgramaId").change(function () {
             var self = $(this);
    var items = "";
    $("#CharlaId").html('');
        $.getJSON(urlaction +"/Charlas/GetCharlas/"+self.val(),
    function(data){
        $.each(data, function (index, item) {
            items += "<option value='" + item.Value + "'>" + item.Text + "</option>";
        });

    $("#CharlaId").html(items);
                                                                 });
    });


        var date = new Date();
        date.setDate(date.getDate() - 30);
        var dateString = date.toISOString().split('T')[0];
        $('#FechaActividad').daterangepicker({
            singleDatePicker: true,
            singleClasses: "picker_1",
            minDate: date.setDate(date.getDate() - 30)
        }, function (start, end, label) {
            //console.log(start.toISOString(), end.toISOString(), dateString, $('#FechaActividad').val(), );
            //if (Date(start) < date.setDate(date.getDate() - 30)) {
            //    new PNotify({
            //        title: 'Aviso!',
            //        text: 'La fecha no debe ser menor a ' +dateString,
            //        type: 'warning'
            //    });
            //}
        });


        $("#FechaActividad").change(function () {
            //debugger
            var val = $("#FechaActividad").val();
            console.log(val);
            var fechalimite = new Date();
            fechalimite.setDate(dateString);

            if (Date.parse(val) < Date.parse(dateString)) {

                var date = new Date(dateString);

                ;
                var fecha = dateString.split("-");
                //var dateParts = dateString.split("-");

                //// month is 0-based, that's why we need dataParts[1] - 1
                //var dateObject = new Date(+dateParts[2], dateParts[1] - 1, +dateParts[0]);
                new PNotify({
                    title: 'Aviso!',
                    text: 'La fecha no debe ser menor a ' + fecha[1] + "/" + fecha[2] + "/" + fecha[0] + " (mm/dd/aaaa)",
                    type: 'warning'
                });

                $("#btsubmit").prop("disabled", true);

            }
            else {
                $("#btsubmit").prop("disabled", false);
            }
            if (Date.parse(val) > Date.parse(new Date())) {
                new PNotify({
                    title: 'Aviso!',
                    text: 'La fecha no debe ser mayor a la fecha actual ',
                    type: 'warning'
                });

                $("#btsubmit").prop("disabled", true);

            }

        });
    });



