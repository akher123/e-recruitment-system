(function () {
    'use strict';
    var controllerId = 'noticeSubGroupsController';
    angular.module('app').controller(controllerId, noticeSubGroupsController);
    noticeSubGroupsController.$inject = ['$routeParams', 'noticeSubGroupService', 'notificationService', '$location'];

    function noticeSubGroupsController($routeParams, noticeSubGroupService, notificationService, location) {

        /* jshint validthis:true */
        var vm = this;
        vm.noticeSubGroups = [];
        vm.addNoticeSubGroup = addNoticeSubGroup;
        vm.updateNoticeSubGroup = updateNoticeSubGroup;
        vm.deleteNoticeSubGroup = deleteNoticeSubGroup;
        vm.getNoticeDetailByNoticeSubGroup = getNoticeDetailByNoticeSubGroup;
        vm.pageChanged = pageChanged;
        vm.searchText = "";
        vm.onSearch = onSearch;
        vm.pageSize = 10;
        vm.pageNumber = 1;
        vm.total = 0;

        if (location.search().ps !== undefined && location.search().ps !== null && location.search().ps !== '') {
            vm.pageSize = location.search().ps;
        }

        if (location.search().pn !== undefined && location.search().pn !== null && location.search().pn !== '') {
            vm.pageNumber = location.search().pn;
        }
        if (location.search().q !== undefined && location.search().q !== null && location.search().q !== '') {
            vm.searchText = location.search().q;
        }
        init();
        function init() {
            noticeSubGroupService.getNoticeSubGroups(vm.pageSize, vm.pageNumber, vm.searchText).then(function (data) {
                vm.noticeSubGroups = data.result;
                vm.total = data.total;
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }

        function addNoticeSubGroup() {
            var url = "/notice-sub-group-create";
            location.path(url);
        }

        function updateNoticeSubGroup(noticeSubGroup) {
            var url = location.url('/notice-sub-group-modify/' + noticeSubGroup.noticeSubGroupId);
            location.path(url.$$url);
        }

        function deleteNoticeSubGroup(noticeSubGroup) {
            noticeSubGroupService.deleteNoticeSubGroup(noticeSubGroup.noticeSubGroupId).then(function (data) {
                init();
            });
        }

        function pageChanged() {
            var url = location.url('/notice-sub-groups');
            location.path(url.$$url).search('pn', vm.pageNumber).search('ps', vm.pageSize).search('q', vm.searchText);
        }
        function getNoticeDetailByNoticeSubGroup(noticeSubGroup) {

            var url = location.url('/notice-details/' + noticeSubGroup.noticeSubGroupId + '/' + noticeSubGroup.noticeGroupId);
            location.path(url.$$url);
        }
        function onSearch() {
            vm.pageNumber = 1;
            pageChanged();
        }
    }

})();
