(function () {

    'use strict';

    var controllerId = 'noticeDetailAddController';

    angular.module('app').controller(controllerId, noticeDetailAddController);
    noticeDetailAddController.$inject = ['$scope', '$routeParams', 'noticeDetailService', 'notificationService', '$location', 'OidcManager', 'FileUploader'];

    function noticeDetailAddController($scope, $routeParams, noticeDetailService, notificationService, location, OidcManager, FileUploader) {
        var vm = this;
        vm.noticeId = 0;
        vm.noticeGroupId = 0;
        vm.noticeSubGroupId = 0;
        vm.title = 'Notice Detail Add';
        vm.manager = OidcManager.OidcTokenManager();
        vm.fileModel = {};
        vm.noticeDetail = {};
        vm.noticeSubGroup = {};
        vm.saveButtonText = 'Save';
        vm.save = save;
        vm.close = close;
        vm.noticeDetailForm = {};

        function convertDate(date) {
            if (date != undefined && date != null) {
                var convertedDate = new Date(date);
                return convertedDate;
            }
        }

        if ($routeParams.noticeId !== undefined && $routeParams.noticeId !== '') {
            vm.noticeId = $routeParams.noticeId;
            vm.saveButtonText = 'Update';
            vm.title = 'Notice Detail Update';
        }

        if ($routeParams.noticeSubGroupId !== undefined && $routeParams.noticeSubGroupId !== '') {
            vm.noticeSubGroupId = $routeParams.noticeSubGroupId;
        }

        if ($routeParams.noticeGroupId !== undefined && $routeParams.noticeGroupId !== '') {
            vm.noticeGroupId = $routeParams.noticeGroupId;
        }

        Init();
        function Init() {
            noticeDetailService.getNoticeDetail(vm.noticeId, vm.noticeSubGroupId, vm.noticeGroupId).then(function (data) {
                vm.noticeDetail = data.result.noticeDetail;
                vm.noticeDetail.startDate = convertDate(vm.noticeDetail.startDate);
                vm.noticeDetail.expireDate = convertDate(vm.noticeDetail.expireDate);
                vm.noticeSubGroup = data.result.noticeSubGroup;
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        };

        function save() {
            if (vm.noticeId !== 0 && vm.noticeId !== '') {
                updateNoticeDetail();
            } else {
                insertNoticeDetail();
            }
        }

        function insertNoticeDetail() {
            vm.noticeDetail.noticeSubGroupId = vm.noticeSubGroupId;
            vm.noticeDetail.noticeGroupId = vm.noticeGroupId;
            noticeDetailService.saveNoticeDetail(vm.noticeDetail).then(function (data) {
                close();
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }
        function updateNoticeDetail() {
            noticeDetailService.updateNoticeDetail(vm.noticeId, vm.noticeDetail).then(function (data) {
                close();
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }
        function close() {
            var url = "/notice-details/" + vm.noticeSubGroupId + '/' + vm.noticeGroupId;
            location.path(url);
        }


        //------------------------------------------------------------------------------------------------------------
        var uploader = $scope.uploader = new FileUploader({
            url: noticeDetailService.uplaodFileUrl(),
            queueLimit: 1,
            withCredentials: true,
            queueLimit: 1,
            headers: {
                'Authorization': 'Bearer ' + vm.manager.access_token,
                'Access-Control-Allow-Credentials': true
            }
        });

        // FILTERS

        uploader.filters.push({
            name: 'fileFilter',
            fn: function (item) {
                var type = '|' + item.type.slice(item.type.lastIndexOf('/') + 1) + '|';
                return '|pdf|'.indexOf(type) !== -1;
            }
        });
        uploader.filters.push({
            name: 'enforceMaxFileSize',
            fn: function (item) {
                return item.size <= 10485760000; // 10 MiB to bytes
            }
        });


        uploader.onWhenAddingFileFailed = function (item /*{File|FileLikeObject}*/, filter, options) {

            if (filter.name === 'fileFilter') {
                notificationService.displayError('Only pdf file is allowed');
            }

            if (filter.name === 'queueLimit') {
                notificationService.displayError('Only 1(one) file allowed to upload');
            }
            if (filter.name === 'enforceMaxFileSize') {
                notificationService.displayError('File size is ' + item.size + ' ' + 'byts');
            }
        };


        uploader.onCompleteItem = function (fileItem, response, status, headers) {
            if (response.isError) {
                notificationService.displayError(response.message);
                return;
            } else {
                vm.fileModel = response.result;
                vm.noticeDetail.fileName = vm.fileModel.fileName;
                notificationService.displaySuccess('File uploaded successfully');
            }
        };
        console.info('uploader', uploader);
    }
})();
