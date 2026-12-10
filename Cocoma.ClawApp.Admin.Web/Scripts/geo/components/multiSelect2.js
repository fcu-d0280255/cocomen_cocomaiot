(function (geo) {
    "use strict";

    if (typeof geo === "undefined") {
        geo = {};
    }

    var exports = {
        props: {
            multiple: {
                type: Boolean,
                default: true
            },
            options: {
                type: Array,
                required: true
            },
            //預設選中的Item
            defaultValues: {
                type: Array
            },
            placeholder: {
                type: String,
                required:false
            },
            icon: {
                type: String
            },
        },
        data: function () {
            return {
                result: [],
                select2: null,
                dataSource: [],
                icons:[],
            }
        },
        template: '<select class="select2_multiple form-control" :multiple="multiple"></select>',
        mounted: function () {
            
        },
        watch: {
            defaultValues: function () {

                this.initDefaultValues();                
            },
            options: function () {
                //debugger;
                var vm = this;
                vm.dataSource = [];
                this.options.map(function (option) {
                    var op = { id: option.code, text: option.name };
                    if (vm.turnOnIcon) {
                        var icon = { photoId: option.photoId, text: option.name, id: option.code }
                        vm.icons.push(icon);
                    }

                    vm.dataSource.push(op);
                });

                this.initOption();
            }
        },
        methods: {
            formatState: function (state) {
                var id = state.id;
                var q = this.icons.filter(function (x) { return x.id == id });

                var img = "";
                if (q[0] != undefined && q[0].photoId!=null) {
                    var photoUrl = this.getPhotoUrl(q[0].photoId, "ori");

                    img = (this.turnOnIcon)
                        ? '<img style="width:25px" src="' +
                        photoUrl +
                        '" class="img-flag" />'
                        : "";
                }
                return $(
                        '<span> ' +
                        img +
                        state.text +
                        '</span>'
                    );
                
            },
            initOption: function () {
                // debugger;
                var vm = this;                                
                if(this.select2) $(this.$el).empty();
                this.select2 = $(this.$el).select2({
                    placeholder: vm.placeholder === undefined ? '請選擇...' : vm.placeholder,
                    data: this.dataSource,
                    allowClear: true,
                    templateResult: vm.formatState,
                    templateSelection: vm.formatState
                }).on("change", function (evt) {
                    vm.result = vm.select2.val();
                    vm.$emit("changed", vm.result);
                });
                vm.initDefaultValues();                
            },
            initDefaultValues: function () {
                if (this.select2 == null) {
                    return;
                }
                this.select2.val(this.defaultValues).trigger("change");
            },
            clear: function () {
                this.result = [];

                var ss = $(this.$el).select2();

                console.log(ss);
                ss.val(null).trigger("change");;
            }
        },
        computed: {
            turnOnIcon: function () {
                if (this.icon === "true" || this.icon === "True" || this.icon === true) {
                    return true;
                }

                return false;
            }
        },
        mixins: [geo.mixinMethod],
    };

    geo.multiSelect2 = exports;
})(geo);