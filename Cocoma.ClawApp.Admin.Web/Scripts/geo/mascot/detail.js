Vue.use(VueResource);
Vue.use(VeeValidate);
window.app = new Vue({
    el: '#app',
    data: {
        urls: {
            getDetail: window.appRoot.rel + 'Api/Mascot/Detail/',
            getStores: window.appRoot.rel + 'Api/StoreLocation/MascotList/',
            getStoreDetail: window.appRoot.rel + 'Api/StoreLocation/Detail/',
            getDays: window.appRoot.rel + 'Api/Mascot/DayList/',
            getGradeList: window.appRoot.rel + 'Api/Mascot/GradeList/',
            getInteractList: window.appRoot.rel + 'Api/Mascot/InteractList/',
            editSave: window.appRoot.rel + 'Api/Mascot/EditSave/',
            createSave: window.appRoot.rel + 'Api/Mascot/CreateSave/',
            detail: window.appRoot.rel + 'Mascot/Detail/',
        },
        mascotId: '',
        oriStores: [],
        stores: [],
        storeDetail: {
            address: '',
            cityName: '',
            townName: '',
        },
        oriDays: [],
        days: [],
        oriGrades: [],
        grades: [],
        oriInteracts: [],
        interacts: [],
        newData: {
            mascotId: '',
            isPublish: null,
            locationGuid: '',
            createdBy: '',
            createdDate: '',
            dayId: '',
            interactId:'',
            exp: null,
            gradeId: '',
            hits: null,
            hp: null,
            mascotGradeArea: [],
            name: '',
            photoId: '',
            updatedBy: '',
            updatedDate: '',
        },
        mascotGradeAreaPhotoArr: [],
        isFirstSelect: true,
    },
    computed: {
        title: function () {
            return this.mascotId ? '修改吉祥物' : '新增吉祥物';
        },
    },
    created: function () {
        this.mascotId = window.location.pathname.split('Detail/')[1];
        if (!this.mascotId) this.modifyMascotGradeArea(true);
    },
    mounted: function () {
        /**
         * get Store list
         */
        this.$http.get(this.urls.getStores + this.mascotId).then(function (ret) {
            if (ret.ok) {
                this.oriStores = ret.data;
                this.stores = this.oriStores.map(function (el) {
                    return {
                        code: el.locationGuid,
                        name: el.name,
                    };
                });
            }
        }, this.errorHandler);

        /**
         * get Day list
         */
        this.$http.get(this.urls.getDays).then(function (ret) {
            if (ret.ok) {
                this.oriDays = ret.data;
                this.days = this.oriDays.map(function (el) {
                    return {
                        code: el.pageId,
                        name: el.pageName,
                    };
                });
            }
        }, this.errorHandler);

        /**
         * get Grade List
         */
        this.$http.get(this.urls.getGradeList).then(function (ret) {
            if (ret.ok) {
                this.oriGrades = ret.data;
                this.grades = this.oriGrades.map(function (el) {
                    return {
                        code: el.pageId,
                        name: el.pageName,
                    };
                });
            }
        }, this.errorHandler);

        /**
         * get Interact List
         */
        this.$http.get(this.urls.getInteractList).then(function (ret) {
            if (ret.ok) {
                this.oriInteracts = ret.data;
                this.interacts = this.oriInteracts.map(function (el) {
                    return {
                        code: el.pageId,
                        name: el.pageName,
                    };
                });
            }
        }, this.errorHandler);

        if (this.mascotId) this.query();
    },
    methods: {
        query: function () {
            this.$http.get(this.urls.getDetail + this.mascotId).then(function (ret) {
                if (ret.ok) {
                    this.newData = ret.data;
                    this.mascotGradeAreaPhotoArr = this.newData.mascotGradeArea.map(function (el) {
                        return el.mascotGradeAreaPhoto;
                    });
                }
            }, this.errorHandler);
        },
        setLocationGuid: function (locationGuid) {
            this.newData.locationGuid = locationGuid ? locationGuid : '';
        },
        setDayId: function (dayId) {
            this.newData.dayId = dayId ? dayId : '';
        },
        setGradeId: function (gradeId) {
            this.newData.gradeId = gradeId ? gradeId : '';
        },
        setInteractId: function (interactId) {
            this.newData.interactId = interactId ? interactId : '';
        },
        getStoreDetail: function (storeId) {
            if (storeId) {
                // console.log(storeId);
                this.$http.get(this.urls.getStoreDetail + storeId).then(function (ret) {
                    if (ret.ok) {
                        this.storeDetail = ret.data;
                    }
                }, this.errorHandler);
            }
        },
        checkValidate: function () {
            this.isFirstSelect = false;

            if (!this.validateForm() || !this.newData.photoId) {
                alert('請填寫必填欄位！');
                return;
            }

            if (this.mascotId) {
                this.editSave();
            } else {
                this.createSave();
            }
        },
        editSave: function () {
            this.setMascotGradeArea();
            
            this.$http.post(this.urls.editSave, this.newData).then(function (ret) {
                if (ret.ok && ret.data.success) {
                    alert('儲存成功！');
                } else {
                    alert(ret.data.message);
                }
            }, this.errorHandler);
        },
        createSave: function () {
            this.setMascotGradeArea();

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
        'newData.locationGuid': function (val) {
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