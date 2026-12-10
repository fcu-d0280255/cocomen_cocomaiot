Vue.use(VueResource);
Vue.use(VeeValidate);
window.app = new Vue({
    el: '#app',
    data: {
        urls: {
            // getMascotGiftPrize: window.appRoot.rel + 'Api/MascotGiftPrize/List/',
            getGiftRateAmount: window.appRoot.rel + 'Api/MascotGiftPrize/GetGiftRateAmount/',
            getDetail: window.appRoot.rel + 'Api/MascotGiftPrize/Detail/',
            getVirtualDetail: window.appRoot.rel + 'Api/MascotGiftPrize/VirtualDetail/',
            editSave: window.appRoot.rel + 'Api/MascotGiftPrize/EditSave/',
            virtualEditSave: window.appRoot.rel + 'Api/MascotGiftPrize/VirtualEditSave/',
            createSave: window.appRoot.rel + 'Api/MascotGiftPrize/CreateSave/',
            virtualCreateSave: window.appRoot.rel + 'Api/MascotGiftPrize/VirtualCreateSave/',
            detail: window.appRoot.rel + 'Gift/Detail/',
            getClients: window.appRoot.rel + 'Api/Client/List/',
        },
        //params: {
        //    currentPage: 1,
        //    pageSize: 9999,
        //    keyWord: '',
        //    sorting: 'Name',
        //    sortingDesc: true,
        //},
        oriClients: [],
        clients: [],
        shippingTypeList: [],
        isVirtual: false,
        giftPrizeId: '',
        newData: {
            giftPrizeId: '',
            name: '',
            inventory: null,
            keepDays: null,
            shippingType: null,
            giftRate: null,
            photoId: '',
            isPublish: null,
            createdBy: '',
            createdDate: '',
            updatedBy: '',
            updatedDate: '',
            clientGUID: '',
            dueDateTime: ''
        },
        // querys: [],
        giftRateAmount: 0,
        isFirstSelect: true,
    },
    computed: {
        title: function () {
            var str = this.giftPrizeId ? '修改' : '新增';
            str += this.isVirtual ? '虛擬' : '實體';
            str += '隨機贈品';
            return str;
        },
    },
    created: function () {
        this.giftPrizeId = window.location.pathname.split('Detail/')[1];
        this.isVirtual = window.location.search.toLowerCase().split('isvirtual=')[1] === 'true' ? true : false;
        // this.queryAllGift();
        this.getGiftRateAmount();
    },
    mounted: function () {
        /**
         * get clients list
         */
        this.$http.get(this.urls.getClients, { params: { pageSize: 9999999 }}).then(function (ret) {
            if (ret.ok) {
                this.oriClients = ret.data.data;
                this.clients = this.oriClients.map(function (el) {
                    return {
                        code: el.clientGUID,
                        name: el.name,
                    };
                });
            }
        }, this.errorHandler);

        this.shippingTypeList = [
            {
                code: 0,
                name: '宅配'
            },
            {
                code: 1,
                name: '自取'
            },
            {
                code: 4,
                name: '都可'
            },
            {
                code: 5,
                name: '序號'
            }
        ];

        if (this.giftPrizeId) this.query();
    },
    methods: {
        query: function () {
            var url = this.isVirtual ? this.urls.getVirtualDetail : this.urls.getDetail;
            this.$http.get(url + this.giftPrizeId).then(function (ret) {
                if (ret.ok) {
                    this.newData = ret.data;
                    this.newData.dueDateTime = ret.data.dueDateTime ? ret.data.dueDateTime.substr(0, 10) : '';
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
        setClientGUID: function (clientGUID) {
            this.newData.clientGUID = clientGUID ? clientGUID : '';
        },
        setShippingType: function (shippingType) {
            this.newData.shippingType = shippingType ? shippingType : null;
        },
        // queryAllGift: function() {
        //     this.$http.get(this.urls.getMascotGiftPrize, { params: this.params }).then(function(ret) {
        //         if (ret.ok) {
        //             this.querys = ret.data.data;
        //         }
        //     }, this.errorHandler);
        // },
        // changeTotalRate: function() {
        //     var vm = this;
        //     this.querys.forEach(function(el) {
        //         if (el.giftPrizeId === vm.giftPrizeId) {
        //             if (!vm.newData.giftRate) {
        //                 el.giftRate = 0;
        //                 return;
        //             }
        //             el.giftRate = parseInt(vm.newData.giftRate, 10);
        //         }
        //     });
        // },
        checkValidate: function () {
            this.isFirstSelect = false;

            if (!this.validateForm() || !this.newData.photoId) {
                alert('請填寫必填欄位！');
                return;
            }

            if (this.giftPrizeId) {
                this.editSave();
            } else {
                this.createSave();
            }
        },
        editSave: function () {
            var vm = this;
            var url = this.isVirtual ? this.urls.virtualEditSave : this.urls.editSave;
            this.$http.post(url, this.newData).then(function (ret) {
                if (ret.ok && ret.data.success) {
                    alert('儲存成功！');
                    vm.getGiftRateAmount();
                } else {
                    alert(ret.data.message);
                }
            }, this.errorHandler);
        },
        createSave: function () {
            var vm = this;
            var url = this.isVirtual ? this.urls.virtualCreateSave : this.urls.createSave;
            this.$http.post(url, this.newData).then(function (ret) {
                if (ret.ok && ret.data.success) {
                    alert('新增成功！');
                    window.location.href = this.urls.detail + ret.data.id + '?isVirtual=' + vm.isVirtual;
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