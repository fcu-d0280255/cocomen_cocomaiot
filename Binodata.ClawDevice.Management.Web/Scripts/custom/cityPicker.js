//function cityPicker(),前兩個參數為select元件id,第三個為資料源(json格式),後面兩個為預設值(可為空)

(function ($) {

    function cityPicker(citys_id, towns_id, model, defaultTown, defaultCity) {

        function append($dom, value, defaultValue) {
            if (value == defaultValue)
                $("<option selected></option>").text(value).appendTo($dom);
            else
                $("<option></option>").text(value).appendTo($dom);
        }

        function InitTowns(city) {
            var towns = model[city];

            var $Towns = $(towns_id).html("");
            for (var index in towns)
                append($Towns, towns[index], defaultTown);
        }

        function InitCitys() {
            var $Citys = $(citys_id).html("");
            for (var city in model)
                append($Citys, city, defaultCity);

            $Citys.change(function () {

                InitTowns($(this).find(":selected").text());
            });

            return defaultCity ? defaultCity : Object.keys(model)[0];
        }

        InitTowns(InitCitys());
    }

    $.extend({
        cityPicker: cityPicker
    });

})(jQuery);

