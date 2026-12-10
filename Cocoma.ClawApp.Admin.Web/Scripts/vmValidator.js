(function ($) {

    function addValidator(type, validator) {

        $.validator.unobtrusive.adapters.addBool(type);
        $.validator.addMethod( type, function (value, element, param) {

            return validator(value);
        });
    }

    $.extend({

        addValidator: addValidator
    });

})(jQuery);