Vue.use(VueResource);
window.app = new Vue({
    el: '#app',
    data: {
        urls: {
            getListByUser: window.appRoot.rel + 'Api/MascotProductLog/ListByUser/',
            goMascotProductLog: window.appRoot.rel + 'MascotProductLog/Index/?memberName=',
        },
        params: {
            currentPage: 1,
            pageSize: 50,
            keyWord: '',
            sorting: 'OrderDate',
            sortingDesc: true,
            startOrderDate: '',
            endOrderDate: '',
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
            this.$http.get(this.urls.getListByUser, { params: this.params }).then(function(ret) {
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
        setStartOrderDate: function (startOrderDate) {
            this.params.startOrderDate = startOrderDate ? startOrderDate : '';
        },
        setEndOrderDate: function (endOrderDate) {
            this.params.endOrderDate = endOrderDate ? endOrderDate : '';
        },
        moneyAmountHandler: function (item) {
            if (item.moneyAmount) {
                return this.moneyFormat(item.moneyAmount);
            }
            return '<a href="' + this.urls.goMascotProductLog + item.memberAccount +'">其他</a>';
        },
    },
    components: {
        'geo-pagination': geo.pagination,
        'geo-page-info': geo.pageInfo,
        'geo-multi-select2': geo.multiSelect2,
        'geo-datepicker': geo.datepicker,
    },
    mixins: [geo.mixinMethod],
});