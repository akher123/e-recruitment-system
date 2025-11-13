(function () {

    'use strict';
    var controllerId = 'noticeGroupsController';
    angular.module('app').controller(controllerId, noticeGroupsController);
    noticeGroupsController.$inject = ['$routeParams', 'noticeGroupService', 'notificationService', '$location'];

    function noticeGroupsController($routeParams, noticeGroupService, notificationService, location) {

        /* jshint validthis:true */
        var vm = this;
        vm.noticeGroups = [];
        vm.addNoticeGroup = addNoticeGroup;
        vm.updateNoticeGroup = updateNoticeGroup;
        vm.deleteNoticeGroup = deleteNoticeGroup;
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
            noticeGroupService.getNoticeGroups(vm.pageSize, vm.pageNumber, vm.searchText).then(function (data) {
                vm.noticeGroups = data.result;
                vm.total = data.total;
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }

        function addNoticeGroup() {
            var url = "/notice-group-create";
            location.path(url);
        }

        function updateNoticeGroup(noticeGroup) {
            var url = location.url('/notice-group-modify/' + noticeGroup.noticeGroupId);
            location.path(url.$$url);
        }

        function deleteNoticeGroup(noticeGroup) {
            noticeGroupService.deleteNoticeGroup(noticeGroup.noticeGroupId).then(function (data) {
                init();
            });
        }

        function pageChanged() {
            var url = location.url('/notice-groups');
            location.path(url.$$url).search('pn', vm.pageNumber).search('ps', vm.pageSize).search('q', vm.searchText);
        }

        function onSearch() {
            vm.pageNumber = 1;
            pageChanged();
        }
    }

})();
