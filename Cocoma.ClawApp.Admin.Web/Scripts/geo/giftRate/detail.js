Vue.use(VueResource);
Vue.use(VeeValidate);
window.app = new Vue({
    el: '#app',
    data: {
        urls: {
            getDetail: window.appRoot.rel + 'Api/GiftRate/Detail/',
            createSave: window.appRoot.rel + 'Api/GiftRate/CreateSave/',
            editSave: window.appRoot.rel + 'Api/GiftRate/EditSave/',
            detail: window.appRoot.rel + 'GiftRate/Detail/',
        },
        interactId: '',
        querys: [],
        isFirstSelect: true,
    },
    computed: {
        title: function () {
            return this.beaconId ? '修改獎品獲得率' : '新增獎品獲得率';
        },
    },
    created: function () {
        var splitArray = window.location.pathname.split('Detail/');
        if (splitArray.length > 1) {
            this.interactId = window.location.pathname.split('Detail/')[1];
        }
    },
    mounted: function () {
        this.query();
    },
    methods: {
        query: function () {
            this.$http.get(this.urls.getDetail + this.interactId).then(function (ret) {
                if (ret.ok) {
                    this.querys = ret.data;
                }
            }, this.errorHandler);
        },
        getInt: function(n) {
            if (!n) return 0;
            return parseInt(n, 10);
        },
        getTotalRate: function (itemName) {
            var target = '';
            var t;
            if (itemName) {
                target = this.querys.detailList.filter(function (el) {
                    return el.itemName === itemName;
                })[0];
    
                t = this.getInt(target.getRandomPrizeRate) + this.getInt(target.getCoinRate) + this.getInt(target.getTimesRate) + this.getInt(target.getNoneRate);
            }
            return t;
        },
        checkValidate: function () {
            this.isFirstSelect = false;

            if (!this.validateForm()) {
                alert('請填寫必填欄位！');
                return;
            }

            if (this.interactId) {
                this.editSave();
            } else {
                this.createSave();
            }
        },
        editSave: function () {            
            this.$http.post(this.urls.editSave, this.querys).then(function (ret) {
                if (ret.ok && ret.data.success) {
                    alert('儲存成功！');
                } else {
                    alert(ret.data.message);
                }
            }, this.errorHandler);
        },
        createSave: function () {
            this.$http.post(this.urls.createSave, this.querys).then(function (ret) {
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
    },
    mixins: [geo.mixinMethod],
    watch: {
    },
});