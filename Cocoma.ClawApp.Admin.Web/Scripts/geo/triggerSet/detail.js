Vue.use(VueResource);
Vue.use(VeeValidate);
window.app = new Vue({
    el: '#app',
    data: {
        urls: {
            getDetail: window.appRoot.rel + 'Api/MascotDay/Detail/',
            editSave: window.appRoot.rel + 'Api/MascotDay/EditSave/',
            createSave: window.appRoot.rel + 'Api/MascotDay/CreateSave/',
            detail: window.appRoot.rel + 'TriggerSet/Detail/',
        },
        dayId: '',
        newData: {
            dayId: '',
            isPublish: null,
            name: '',
            createdBy: '',
            createdDate: '',
            dayTrigger: null,
            dayNumber: null,
            dayRate: null,
            updatedBy: '',
            updatedDate: '',
        },
        mascotGradeAreaPhotoArr: [],
        isFirstSelect: true,
    },
    computed: {
        title: function () {
            return this.dayId ? '修改模組' : '新增模組';
        },
    },
    created: function () {
        this.dayId = window.location.pathname.split('Detail/')[1];
    },
    mounted: function () {
        if (this.dayId) this.query();
    },
    methods: {
        query: function () {
            this.$http.get(this.urls.getDetail + this.dayId).then(function (ret) {
                if (ret.ok) {
                    this.newData = ret.data;
                }
            }, this.errorHandler);
        },
        checkValidate: function () {
            this.isFirstSelect = false;

            if (!this.validateForm()) {
                alert('請填寫必填欄位！');
                return;
            }

            if (this.dayId) {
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
    },
    mixins: [geo.mixinMethod],
    watch: {
    },
});