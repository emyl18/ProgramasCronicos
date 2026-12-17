$.fn.extend({
    applyNumberMask: function () {
        this.each(function () {
            var obj = this;
            //console.warn(obj);
            $(obj).addClass("has-placeholder").attr("step", ".00001");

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
                        $(event.target).removeAttr("type");
                        //if (event.target.value.indexOf(".") >= 0) {
                        //    event.target.value = event.target.value.slice(0, event.target.value.length - 1);
                        //}
                        $(event.target).attr("type", "number");
                    }

                }
            });

        });

    }
});

