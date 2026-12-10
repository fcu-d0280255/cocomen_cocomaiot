(function (geo) {
    "use strict";

    if (typeof geo === "undefined") {
        geo = {};
    }

    var exports = {
        props: {
            pagination: {
                type: Object,
                required: true,
            },
        },
        data: function () {
            return {
            }
        },
        template: '<div class="row dataTables_wrapper">' +
            '<div class="col-sm-5">' +
                '<div class="dataTables_info">Showing {{1 + (pagination.currentPage - 1) * pagination.pageSize}} to {{pagination.total > pagination.currentPage * pagination.pageSize ? pagination.currentPage * pagination.pageSize : pagination.total}} of {{pagination.total}} entries</div>' +
            '</div>' +
            '<div class="col-sm-7">' +
                '<div class="dataTables_paginate paging_simple_numbers">' +
                    '<ul class="pagination">' +
                        '<li class="paginate_button previous" v-bind:class="{ \'disabled\': pagination.currentPage === 1 }">' +
                            '<a href="#" tabindex="0" v-on:click.prevent="setPage(pagination.currentPage - 1)">Previous</a>' +
                        '</li>' +
                        '<li v-bind:id="\'paginate_button\' + p" class="paginate_button" v-bind:class="getPaginateClass(p)" v-for="p in pagination.totalPages">' +
                            '<a href="#" tabindex="0" v-text="p" v-on:click.prevent="setPage(p)"></a>' +
                        '</li>' +
                        '<li class="paginate_button next" v-bind:class="{ \'disabled\': pagination.currentPage === pagination.totalPages }">' +
                            '<a href="#" tabindex="0" v-on:click.prevent="setPage(pagination.currentPage + 1)">Next</a>' +
                        '</li>' +
                    '</ul>' +
                '</div>' +
            '</div>' +
        '</div>',
        mounted: function () {
            
        },
        updated: function() {
            var vm = this;
            if (vm.pagination.currentPage === 1 && vm.pagination.totalPages > 6) {
                if (!$('#paginate_button_more_n').length) {
                    $('#paginate_button' + vm.pagination.totalPages).before('<li id="paginate_button_more_n" class="paginate_button disabled"><a href="#" tabindex="0">…</a></li>');
                }
            }
        },
        watch: {
            'pagination.currentPage': function(val) {
                var $pageBtnFirst = $('#paginate_button1');
                var $pageBtnMoreP = $('#paginate_button_more_p');
                var $pageBtnMoreN = $('#paginate_button_more_n');
                var $pageBtnLast = $('#paginate_button' + this.pagination.totalPages);

                if (val > 3 && !$pageBtnMoreP.length) {
                    $pageBtnFirst.after('<li id="paginate_button_more_p" class="paginate_button disabled"><a href="#" tabindex="0">…</a></li>');
                }

                if (val <= 3 && $pageBtnMoreP.length) {
                    $pageBtnMoreP.remove();
                }

                if (val <= 16 && !$pageBtnMoreN.length) {
                    $pageBtnLast.before('<li id="paginate_button_more_n" class="paginate_button disabled"><a href="#" tabindex="0">…</a></li>');
                } if(val > 16 && $pageBtnMoreN.length) {
                    $pageBtnMoreN.remove();
                }
            }
        },
        methods: {
            setPage: function (p) {
                this.$emit('changepage', p);
            },
            getPaginateClass: function(p) {
                var c = '';
                if (p === this.pagination.currentPage) {
                    c += 'active ';
                }
                if (p !== this.pagination.totalPages && p !== 1) {
                    switch (this.pagination.currentPage) {
                        case 1:
                            if (p > this.pagination.currentPage + 4) c += 'hide';
                            break;
                        case 2:
                            if (p > this.pagination.currentPage + 3) c += 'hide';
                            break;
                        case 3:
                            if (p > this.pagination.currentPage + 2) c += 'hide';
                            break;
                        case this.pagination.totalPages - 2:
                            if (p < this.pagination.currentPage - 2) c += 'hide';
                            break;
                        case this.pagination.totalPages - 1:
                            if (p < this.pagination.currentPage - 3) c += 'hide';
                            break;
                        case this.pagination.totalPages:
                            if (p < this.pagination.currentPage - 4) c += 'hide';
                            break;
                        default:
                            if (p > this.pagination.currentPage + 1 || p < this.pagination.currentPage - 1) {
                                c += 'hide';
                            }
                            break;
                    }
                }
                
                return c;
            },
        },
        computed: {
        },
        mixins: [geo.mixinMethod],
    };

    geo.pagination = exports;
})(geo);