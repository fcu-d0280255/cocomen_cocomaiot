Vue.use(VueResource);
window.app = new Vue({
    el: '#app',
    data: {
        urls: {
            getMascotIInteractLog: window.appRoot.rel + 'Api/MascotInteractLog/List/',
        },
        params: {
            currentPage: 1,
            pageSize: 50,
            keyWord: '',
            sorting: 'CreatedDate',
            sortingDesc: true,
        },
        pagination: {
            currentPage: 1,
            pageSize: 50,
            total: 9,
            totalPages: 1,
        },
        querys: [],
    },
    computed: {
    },
    created: function () {
    },
    mounted: function () {
        this.query();
    },
    methods: {
        query: function(page) {
            if (page) this.params.currentPage = page;
            this.$http.get(this.urls.getMascotIInteractLog, { params: this.params }).then(function(ret) {
                if (ret.ok) {
                    this.querys = ret.data.data;
                    this.pagination.currentPage = ret.data.currentPage;
                    this.pagination.pageSize = ret.data.pageSize;
                    this.pagination.total = ret.data.total;
                    this.pagination.totalPages = ret.data.totalPages;
                }
            }, this.errorHandler);
        },
        getSortClass: function (tName) {
            if (this.params.sorting !== tName) {
                return 'sorting';
            }

            if (this.params.sortingDesc) {
                return 'sorting_desc';
            }

            return 'sorting_asc';
        },
        sorting: function (tName) {
            if (this.params.sorting === tName) {
                this.params.sortingDesc = !this.params.sortingDesc;
            } else {
                this.params.sorting = tName;
            }
            this.query();
        },
    },
    components: {
        'geo-pagination': geo.pagination,
        'geo-page-info': geo.pageInfo,
    },
    mixins: [geo.mixinMethod],
});