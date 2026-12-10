(function (geo) {
    "use strict";

    if (typeof geo === "undefined") {
        geo = {};
    }

    var exports = {
        props: {
            params: {
                type: Object,
                required: true,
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
        template: '<div class="row dataTables_wrapper">' +
            '<div class="col-sm-6">' +
                '<div class="dataTables_length">' +
                    '<label>' +
                        'Show' +
                        '<select class="form-control input-sm" v-model="params.pageSize">' +
                            '<option v-bind:value="50">50</option>' +
                            '<option v-bind:value="100">100</option>' +
                            '<option v-bind:value="150">150</option>' +
                        '</select> entries' +
                    '</label>' +
                '</div>' +
            '</div>' +
            '<div class="col-sm-6">' +
                '<div class="dataTables_filter">' +
                    '<label>' +
                        'Search:' +
                        '<input type="search" class="form-control input-sm" v-model="params.keyWord" v-on:keyup.13="search()">' +
                    '</label>' +
                '</div>' +
            '</div>' +
        '</div>',
        mounted: function () {
        },
        watch: {
            'params.pageSize': function(val) {
                if (val) this.search();
            },
        },
        methods: {
            search: function () {
                this.$emit('triggerquery');
            },
        },
        computed: {
        },
        mixins: [geo.mixinMethod],
    };

    geo.pageInfo = exports;
})(geo);