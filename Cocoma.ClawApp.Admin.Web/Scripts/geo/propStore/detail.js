Vue.use(VueResource);
Vue.use(VeeValidate);
window.app = new Vue({
    el: '#app',
    data: {
        urls: {
            getDetail: window.appRoot.rel + 'Api/PropStore/Detail/',
            editSave: window.appRoot.rel + 'Api/PropStore/EditSave/',
            createSave: window.appRoot.rel + 'Api/PropStore/CreateSave/',
            detail: window.appRoot.rel + 'PropStore/Detail/',
        },
        //params: {
        //    currentPage: 1,
        //    pageSize: 9999,
        //    keyWord: '',
        //    sorting: 'Name',
        //    sortingDesc: true,
        //},
        propId: '',
        newData: {
            propId: '',
            name: '',
            photoId: '',
            isPublish: null,
            createdBy: '',
            createdDate: '',
            updatedBy: '',
            updatedDate: '',
            description: '',
            currencyValue: null,
            contributionValue: null,
            hpValue: null,
            expValue: null,
        },
        // querys: [],
        isFirstSelect: true,
    },
    computed: {
        title: function () {
            var str = this.propId ? '修改' : '新增';
            str += '商城道具';
            return str;
        },
    },
    created: function () {
        this.propId = window.location.pathname.split('Detail/')[1];
    },
    mounted: function () {
        if (this.propId) this.query();
    },
    methods: {
        query: function () {
            this.$http.get(this.urls.getDetail + this.propId).then(function (ret) {
                if (ret.ok) {
                    this.newData = ret.data;
                    //this.newData.dueDateTime = ret.data.dueDateTime ? ret.data.dueDateTime.substr(0, 10) : '';
                }
            }, this.errorHandler);
        },
        checkValidate: function () {
            this.isFirstSelect = false;

            if (!this.validateForm() || !this.newData.photoId) {
                alert('請填寫必填欄位！');
                return;
            }

            if (this.propId) {
                this.editSave();
            } else {
                this.createSave();
            }
        },
        editSave: function () {
            var vm = this;
            this.$http.post(this.urls.editSave, this.newData).then(function (ret) {
                if (ret.ok && ret.data.success) {
                    alert('儲存成功！');
                } else {
                    alert(ret.data.message);
                }
            }, this.errorHandler);
        },
        createSave: function () {
            var vm = this;
            this.$http.post(this.urls.createSave, this.newData).then(function (ret) {
                if (ret.ok && ret.data.success) {
                    alert('新增成功！');
                    window.location.href = this.urls.detail + ret.data.id;
                } else {
                    alert(ret.data.message);
                }
            }, this.errorHandler);
        },
        /*
         * 傳給component圖片Array
         */
        getPhotoArr: function (oriArr, typeId) {
            // debugger;
            if (typeId) {
                var newArr = oriArr.map(function (el) {
                    if (el.typeId === typeId) return el.photoId;
                    return false;
                });

                return newArr.filter(function (el) { return el; });
            }
            return oriArr ? [oriArr] : [];
        },
        setMascotGradeArea: function () {
            var vm = this;
            this.newData.mascotGradeArea = this.mascotGradeAreaPhotoArr.map(function (el, idx) {
                return {
                    startNumber: vm.newData.mascotGradeArea[idx].startNumber,
                    endNumber: vm.newData.mascotGradeArea[idx].endNumber,
                    mascotGradeAreaPhoto: el,
                };
            });
        },
        getModifyPhotos: function (photos, typeId, areaIdx) {
            // debugger;
            var vm = this;

            if (areaIdx !== undefined && typeId !== 0) {
                var target = this.mascotGradeAreaPhotoArr[areaIdx];
                target = target.filter(function (el) {
                    return el.typeId !== typeId;
                });

                photos.forEach(function (el) {
                    target.push({
                        photoId: el,
                        typeId: typeId,
                    });
                });

                this.mascotGradeAreaPhotoArr.splice(areaIdx, 1, target);
            } else {
                this.newData.photoId = photos.length ? photos[0] : '';
            }        
        },
        modifyMascotGradeArea: function (isAdd, idx) {
            if (isAdd) {
                this.newData.mascotGradeArea.push({
                    startNumber: 0,
                    endNumber: 0,
                    mascotGradeAreaPhoto: [],
                });

                this.mascotGradeAreaPhotoArr.push([]);
            } else {
                this.newData.mascotGradeArea.splice(idx, 1);
                this.mascotGradeAreaPhotoArr.splice(idx, 1);
            }
        },
    },
    components: {
        'geo-multi-select2': geo.multiSelect2,
        'geo-photo-upload': geo.photoUpload,
    },
    mixins: [geo.mixinMethod],
    watch: {
        //'newData.locationGuid': function (val) {
        //    if (val) {
        //        this.getStoreDetail(val);
        //    } else {
        //        this.storeDetail.address = '';
        //        this.storeDetail.cityName = '';
        //        this.storeDetail.townName = '';
        //    }
        //},
        // 'newData.giftRate': function(val) {
        //     console.log(val);
        //     this.changeTotalRate();
        // },
    },
});