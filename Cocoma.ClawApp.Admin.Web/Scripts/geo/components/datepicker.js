(function (geo) {
    "use strict";

    if (typeof geo === "undefined") {
        geo = {};
    }

    var exports = {
        props: {
            /*
            * 預設的日期時間
            */
            defaultValue: {
                type: String,
                default: '',
            },
            /*
            * 是否禁止使用者選擇，預設為 false
            */
            disabled: {
                type: Boolean,
                default: false,
            },
            /**
             * 是否為只為日期選擇器，預設為 true
             */
            isDateOnly: {
                type: Boolean,
                default: true,
            },
            /*
            * 是否為只為時間選擇器，預設為 false
            */
            isTimeOnly: {
                type: Boolean,
                default: false,
            },
            /*
            * 是否設置為當下時間，預設為 false
            */
            useCurrent: {
                type: Boolean,
                default: false,
            },
            /*
            * 是否使用者只能選取今天以前的日期，預設為 false
            */
            selectBeforeToday: {
                type: Boolean,
                default: false,
            },
            /*
            * 限制最小能選取的日期，預設為 false
            */
            minDate: {
                default: false,
            },
            /*
            * 限制最大能選取的日期，預設為 false
            */
            maxDate: {
                default: false,
            },
            /*
            * 限制無法選擇的日期陣列
            */
            disabledDates: {
                type: Array,
            },
            /*
            * 限制無法選擇的星期
            */
            daysOfWeekDisabled: {
                type: Number,
            },
        },
        data: function () {
            return {
                result: '',
                config: {},
            };
        },
        template: '<div class="form-group">'+
                '<div class="input-group date">' +
                    '<input type="text" class="form-control" v-bind:disabled="disabled" />' +
                    '<span class="input-group-addon btn">' +
                        '<span class="fa" :class="buttonIcon"></span>' +
                    '</span>' +
                '</div>' +
            '</div>',
        computed: {
            /*
            * 判斷是否為時間選擇器，切換對應的按鈕icon
            */
            buttonIcon: function() {
                return this.isTimeOnly ? 'fa-clock-o' : 'fa-calendar';
            },
        },
        mounted: function () {
            this.setDefaultToResult();
            this.initDatepicker();
            this.setUseCurrentToResult();
        },
        methods: {
            /*
            * 日期時間選擇器初始化
            */
            initDatepicker: function() {
                var vm = this;
                var format = vm.isTimeOnly ? 'LT' : 'YYYY-MM-DD';
                if (!vm.isDateOnly) format = 'YYYY-MM-DD LT';

                this.config = {
                    locale: 'zh-tw',
                    icons: {
                        time: 'fa fa-clock-o',
                        date: 'fa fa-calendar',
                        up: 'fa fa-arrow-up',
                        down: 'fa fa-arrow-down',
                    },
                    useCurrent: !vm.defaultValue ? vm.useCurrent : false,
                    defaultDate: vm.defaultValue,
                    disabledDates: vm.disabledDates,
                    daysOfWeekDisabled: [vm.daysOfWeekDisabled],
                    format,
                };
                if (!this.isTimeOnly) {
                    var maxDate = vm.maxDate ? vm.maxDate : false;
                    this.config.minDate = vm.minDate ? vm.minDate : false;
                    this.config.maxDate = vm.selectBeforeToday ? new Date() : maxDate;
                }

                $(this.$el.children[0]).datetimepicker(this.config).on('dp.change', function (e) {
                    var tmp = '';
                    if (e.date._d) {
                        tmp = e.date._d;
                        const tmpHours = tmp.getHours();
                        const tmpMinutes = tmp.getMinutes();
                        const tmpFullYear = tmp.getFullYear();
                        const tmpMonth = parseInt(tmp.getMonth() + 1, 10) < 10 ? (`0${parseInt(tmp.getMonth() + 1, 10)}`) : (parseInt(tmp.getMonth() + 1, 10));
                        const tmpDate = tmp.getDate() < 10 ? (`0${tmp.getDate()}`) : tmp.getDate();
                        let t = vm.isTimeOnly ? (`${tmpHours}:${tmpMinutes}`) : (`${tmpFullYear}-${tmpMonth}-${tmpDate}`);
                        if (!vm.isDateOnly) t = (`${tmpFullYear}-${tmpMonth}-${tmpDate} ${tmpHours}:${tmpMinutes}`);

                        tmp = t;
                    }

                    vm.result = tmp;
                    vm.$emit('changed', vm.result);
                });
            },
            /*
            * 預設日期初始化
            */
            setDefaultToResult: function () {
                if (this.defaultValue) {
                    this.result = this.isTimeOnly ? this.defaultValue.split(' ')[1] : this.defaultValue.split(' ')[0];
                    this.$emit('changed', this.result);
                }
            },
            /*
            * useCurrent日期初始化
            */
            setUseCurrentToResult: function () {
                if (this.useCurrent && !this.defaultValue) {
                    this.result = $(this.$el.children[0]).data('DateTimePicker').date() ? $(this.$el.children[0]).data('DateTimePicker').date()._i : '';
                    if (this.result) this.$emit('changed', this.result);
                }
            },
        },
        watch: {
            defaultValue: function () {
                var vm = this;
                this.setDefaultToResult();
                $(this.$el.children[0]).data('DateTimePicker').defaultDate(vm.defaultValue);
            },
            useCurrent: function () {
                this.setUseCurrentToResult();
            },
            minDate: function () {
                var vm = this;
                var minDate = vm.minDate ? vm.minDate : false;
                $(this.$el.children[0]).data('DateTimePicker').minDate(minDate);
            },
            maxDate: function () {
                var vm = this;
                var maxDate = vm.maxDate ? vm.maxDate : false;
                $(this.$el.children[0]).data('DateTimePicker').maxDate(maxDate);
            },
        },
    };

    geo.datepicker = exports;
})(geo);