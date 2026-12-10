Vue.use(VueResource);
Vue.use(VeeValidate);
window.app = new Vue({
    el: '#app',
    data: {
        urls: {
            getDetail: window.appRoot.rel + 'Api/Beacon/Detail/',
            getStores: window.appRoot.rel + 'Api/StoreLocation/List/',
            getStoreDetail: window.appRoot.rel + 'Api/StoreLocation/Detail/',
            createSave: window.appRoot.rel + 'Api/Beacon/CreateSave/',
            editSave: window.appRoot.rel + 'Api/Beacon/EditSave/',
            detail: window.appRoot.rel + 'Beacon/Detail/',
        },
        beaconId: '',
        oriStores: [],
        stores: [],
        storeDetail: {
            address: '',
            cityName: '',
            townName: '',
        },
        newData: {
            beaconId: '',
            isPublish: null,
            locationGuid: '',
            major: '',
            minor: '',
            name: '',
            updatedBy: '',
            updatedDate: '',
            createdBy: '',
            createdDate: '',
        },
        isFirstSelect: true,
    },
    computed: {
        title: function () {
            return this.beaconId ? '修改Beacon' : '新增Beacon';
        },
    },
    created: function () {
        this.beaconId = window.location.pathname.split('Detail/')[1];
    },
    mounted: function () {
        /**
         * get Store list
         */
        this.$http.get(this.urls.getStores).then(function(ret) {
            if (ret.ok) {
                this.oriStores = ret.data;
                this.stores = this.oriStores.map(function(el) {
                    return {
                        code: el.locationGuid,
                        name: el.name,
                    };
                });
            }
        }, this.errorHandler);

        if (this.beaconId) this.query();
    },
    methods: {
        query: function() {
            this.$http.get(this.urls.getDetail + this.beaconId).then(function(ret) {
                if (ret.ok) {
                    this.newData = ret.data;
                }
            }, this.errorHandler);
        },
        setLocationGuid: function(locationGuid) {
            this.newData.locationGuid = locationGuid ? locationGuid : '';
        },
        getStoreDetail: function(storeId) {
            if (storeId) {
                // console.log(storeId);
                this.$http.get(this.urls.getStoreDetail + storeId).then(function(ret) {
                    if (ret.ok) {
                        this.storeDetail = ret.data;
                    }
                }, this.errorHandler);
            }
        },
        checkValidate: function() {
            this.isFirstSelect = false;

            if (!this.validateForm()) {
                alert('請填寫必填欄位！');
                return;
            }

            if (this.beaconId) {
                this.editSave();
            } else {
                this.createSave();
            }
        },
        editSave: function () {
            this.$http.post(this.urls.editSave, this.newData).then(function (ret) {
                if (ret.ok && ret.data.success) {
                    alert('儲存成功！');
                } else {
                    alert(ret.data.message);
                }
            }, this.errorHandler);
        },
        createSave: function () {
            this.$http.post(this.urls.createSave, this.newData).then(function (ret) {
                if (ret.ok && ret.data.success) {
                    alert('新增成功！');
                    window.location.href = this.urls.detail + ret.data.id;
                } else {
                    alert(ret.data.message);
                }
            }, this.errorHandler);
        },
    },
    components: {
        'geo-multi-select2': geo.multiSelect2,
    },
    mixins: [geo.mixinMethod],
    watch: {
        'newData.locationGuid': function(val) {
            if (val) {
                this.getStoreDetail(val);
            } else {
                this.storeDetail.address = '';
                this.storeDetail.cityName = '';
                this.storeDetail.townName = '';
            }
        },
    },
});