Vue.use(VueResource);
window.app = new Vue({
    el: '#app',
    data: {
        urls: {
            getMascotGiftPrize: window.appRoot.rel + 'Api/MascotGiftPrize/List/',
            getGiftRateAmount: window.appRoot.rel + 'Api/MascotGiftPrize/GetGiftRateAmount/',
        },
        params: {
            currentPage: 1,
            pageSize: 50,
            keyWord: '',
            sorting: 'Name',
            sortingDesc: true,
        },
        pagination: {
            currentPage: 1,
            pageSize: 50,
            total: 9,
            totalPages: 1,
        },
        querys: [],
        giftRateAmount: 0,
    },
    computed: {
        totalRate: function() {
            var rate = 0;
            this.querys.forEach(function(el) {
                rate += el.giftRate;
            });
            return rate + '%';
        },
    },
    created: function () {
    },
    mounted: function () {
        this.getGiftRateAmount();
        this.query();
    },
    methods: {
        query: function(page) {
            if (page) this.params.currentPage = page;
            this.$http.get(this.urls.getMascotGiftPrize, { params: this.params }).then(function(ret) {
                if (ret.ok) {
                    this.querys = ret.data.data;
                    this.pagination.currentPage = ret.data.currentPage;
                    this.pagination.pageSize = ret.data.pageSize;
                    this.pagination.total = ret.data.total;
                    this.pagination.totalPages = ret.data.totalPages;
                }
            }, this.errorHandler);
        },
        getGiftRateAmount: function() {
            this.$http.get(this.urls.getGiftRateAmount).then(function(ret) {
                if (ret.ok) {
                    this.giftRateAmount = ret.body;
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