(function (geo) {
    "use strict";

    if (typeof geo === "undefined") {
        geo = {};
    }

    var exports = {
        props: {
            id: {
                type: String,
                default: 'PhotoInputFile',
            },
            oriPhotos: {
                type: Array,
                default: function () {
                    return [];
                },
            },
            photoCount: {
                type: Number,
                required: true,
            },
            /*
             * 上傳圖片種類 1: 正常狀態, 2: 互動後, 0: 背景
             */
            typeId: {
                type: Number,
            },
            /*
             * 上傳圖片等級區塊 index
             */ 
            areaIdx: {
                type: Number,
            },
            controllerName: {
                type: String,
            },
        },
        data: function () {
            return {
                urls: {
                    photoUpload: window.appRoot.rel + 'MascotPhoto/Upload/',
                    photoUrl: window.appRoot.rel + 'MascotPhoto/Detail/',
                },
                photos: [],
                //photo: null,
                file: null,
                isUploading: false,
                isLoaded: false,
            }
        },
        template: '<div>'+
            '<input type="file" v-bind:id="id" class="photo-input-file" v-on:change="getFile" />'+
                '<button type="button" class="btn btn-info" v-on:click="triggerFile">瀏覽</button>'+
                '<ul class="img-list">'+
                    '<li v-for="(p, pIdx) in photos">'+
                        '<div class="img-wrapper">'+
                            '<img v-bind:src="urls.photoUrl + p" alt="" />'+
                        '</div>'+
                        '<button type="button" class="btn btn-danger btn-circle btn-delete" v-on:click="removePhoto(pIdx)">'+
                            '<i class="fa fa-trash"></i>'+
                        '</button>'+
                    '</li>'+
                '</ul>'+
            '</div>',
        computed: {
        },
        mounted: function () {
        },
        methods: {
            triggerFile: function() {
                $('#' + this.id).trigger('click');
            },
            /**
             * 上傳照片
             */
            uploadPhoto: function() {
                var vm = this;
                // this.setMask('open');

                var bodyFormData = new FormData();
                var n = this.controllerName ? this.controllerName : 'Mascot';
                bodyFormData.append('controllerName', n);
                bodyFormData.append('file', vm.file);

                this.$http.post(vm.urls.photoUpload, bodyFormData, { headers: { 'Content-Type': 'multipart/form-data' } }).then(function(el) {
                    // debugger;
                    var arr = vm.photos;
                    if (arr.length >= vm.photoCount) {
                        alert('最多上傳' + vm.photoCount + '張喔！');
                        return;
                    }
                    arr.push(el.data.Id);
                    document.querySelector('#' + vm.id).value = '';
                    vm.file = null;
                    vm.isUploading = false;
                }, this.errorHandler);
            },
            /**
             * 刪除該圖片
             * @param {照片Idx} pIdx
             */
            removePhoto: function(pIdx) {
                // debugger;
                this.photos.splice(pIdx, 1);
            },
            /**
             * 取得圖片檔案
             * @param {event} e Object
             */
            getFile: function(e) {
                var files = e.target.files || e.dataTransfer.files;
                if (!files.length) return;
                this.isUploading = true;
                this.file = files[0];
            },
        },
        watch: {
            /**
             * 取得File就上傳圖片
             * @param {File} val
             */
            file: function(val) {
                if (val) this.uploadPhoto();
            },
            oriPhotos: function (val) {
                // debugger;
                if (val.length) {
                    this.photos = val;
                    this.isLoaded = true;
                }
            },
            photos: function (val) {
                // debugger;
                this.$emit('getmodifyphotos', val, this.typeId, this.areaIdx);
            },
        },
        mixins: [geo.mixinMethod],
    };

    geo.photoUpload = exports;
})(geo);