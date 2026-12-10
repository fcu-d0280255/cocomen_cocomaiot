Vue.use(VueResource);
window.app = new Vue({
    el: '#app',
    data: {
        urls: {
            getMascotProductLog: window.appRoot.rel + 'Api/MascotProductLog/List/',
            getCurrencyCodeList: window.appRoot.rel + 'Api/MascotProductLog/CurrencyCodeList/',
            createSave: window.appRoot.rel + 'Api/MascotProductLog/CreateSave/',
            getPayStatusList: window.appRoot.rel + 'Api/MascotProductLog/PayStatusList/',
        },
        params: {
            currentPage: 1,
            pageSize: 50,
            keyWord: '',
            sorting: 'OrderDate',
            sortingDesc: true,
            payStatus: '',
            currencyCode: '',
            appCode: '',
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
        payStatus: [],
        currencyCodeList: [],
        appCodeList: [],
        targetList: [],
        checkAll: false,
        targetPayStatus: '',
    },
    computed: {
    },
    created: function () {
        this.$http.get(this.urls.getCurrencyCodeList).then(function (ret) {
            if (ret.ok) {
                this.currencyCodeList = ret.data.map(function (item) {
                    return { code: item, name: item };
                });
            };
        }, this.errorHandler);

        this.$http.get(this.urls.getPayStatusList).then(function (ret) {
            if (ret.ok) {
                this.payStatus = ret.data.map(function (item) {
                    return { code: item.payStatusId, name: item.name };
                });
            };
        }, this.errorHandler);
    },
    mounted: function () {
        this.appCodeList = [
            {
                code: 'GooglePlay',
                name: 'Google Play',
            },
            {
                code: 'AppStore',
                name: 'App Store',
            },
        ];
        if (window.location.search) {
            console.log(window.location.search);
            var search = window.location.search.toLowerCase().split('membername=')[1];
            this.params.keyWord = window.decodeURIComponent(search);
        }
        this.query();
    },
    methods: {
        query: function(page) {
            if (page) this.params.currentPage = page;
            this.$http.get(this.urls.getMascotProductLog, { params: this.params }).then(function(ret) {
                if (ret.ok) {
                    this.querys = ret.data.data;
                    this.pagination.currentPage = ret.data.currentPage;
                    this.pagination.pageSize = ret.data.pageSize;
                    this.pagination.total = ret.data.total;
                    this.pagination.totalPages = ret.data.totalPages;
                    this.targetList = this.querys.map(function (item) {
                        return { logId: item.logId, checked: false };
                    });
                    this.checkAll = false;
                }
            }, this.errorHandler);
        },
        // 取得預修改付款狀態的清單
        getTargetList: function (evt) {
            this.targetPayStatus = '';
            if (evt.target) {
                this.targetList.forEach(function (item) {
                    item.checked = evt.target.checked;
                });
            }
            this.checkAll = this.isCheckAll();
        },
        // 確認是否購選全選
        isCheckAll: function () {
            return this.targetList.every(function (item) {
                return item.checked === true;
            });
        },
        // 付款狀態修改Handler
        payStatusHandler: function (evt) {
            if (evt.target.value) {
                var vm = this;
                var targetList = this.targetList.filter(function (item) {
                    return item.checked === true;
                });
                if (targetList.length) {
                    var isConfirm = confirm('確定要修改付款狀態？');
                    var promiselist = [];
                    if (!isConfirm) {
                        vm.targetPayStatus = '';
                        return;
                    }
                    targetList.forEach(function (item) {
                        var params = {
                            logId: item.logId,
                            payStatus: evt.target.value,
                        };
                        promiselist.push(vm.$http.post(vm.urls.createSave, params).then(function (ret) {
                            if (ret.ok) {
                                console.log('修改完成！');
                            }
                        }, vm.errorHandler));
                    });

                    Promise.all(promiselist).then(function (ret) {
                        vm.query();
                    }, vm.errorHandler);
                    
                }
            }
        },
        getPayStatusName: function (statusId) {
            return this.payStatus.filter(function (item) {
                return item.code == statusId;
            })[0].name;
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
        setPayStatus: function (payStatus) {
            this.params.payStatus = payStatus ? payStatus : '';
        },
        setCurrencyCode: function (currencyCode) {
            this.params.currencyCode = currencyCode ? currencyCode : '';
        },
        setAppCode: function (appCode) {
            this.params.appCode = appCode ? appCode : '';
        },
        setStartOrderDate: function (startOrderDate) {
            this.params.startOrderDate = startOrderDate ? startOrderDate : '';
        },
        setEndOrderDate: function (endOrderDate) {
            this.params.endOrderDate = endOrderDate ? endOrderDate : '';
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