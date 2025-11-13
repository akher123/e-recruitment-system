(function () {

    'use strict';

    var controllerId = 'postGroupsController';
    angular.module('app').controller(controllerId, postGroupsController);
    postGroupsController.$inject = ['$routeParams', 'postGroupService', 'notificationService', '$location'];

    function postGroupsController($routeParams, postGroupService, notificationService, location) {

        /* jshint validthis:true */
      var vm = this;
        vm.postGroups = [];
        vm.addPostGroup = addPostGroup;
        vm.updatePostGroup = updatePostGroup;
        vm.deletePostGroup = deletePostGroup;
        vm.pageChanged = pageChanged;
        vm.searchText = "";
        vm.onSearch = onSearch;
        vm.pageSize =10;
        vm.pageNumber = 1;
        vm.total = 0;

        if (location.search().ps !== undefined && location.search().ps != null && location.search().ps != '') {
          vm.pageSize = location.search().ps;
        }

        if (location.search().pn !== undefined && location.search().pn != null && location.search().pn != '') {
          vm.pageNumber = location.search().pn;
        }
        if (location.search().q !== undefined && location.search().q != null && location.search().q != '') {
            vm.searchText = location.search().q;
        }
        init();
        function init() {
            postGroupService.getPostGroups(vm.pageSize, vm.pageNumber, vm.searchText).then(function (data) {
                vm.postGroups = data.result;
                vm.total = data.total;
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }

        function addPostGroup() {
            var url = "/post-group-create";
            location.path(url);
        }

        function updatePostGroup(postGroup) {
            var url = location.url('/post-group-modify/' + postGroup.postGroupId);
          location.path(url.$$url);
        }

        function deletePostGroup(postGroup) {
            postGroupService.deletePostGroup(postGroup.postGroupId).then(function (data) {
                init();
            });
        }

        function pageChanged() {
          var url = location.url('/post-groups');
          location.path(url.$$url).search('pn', vm.pageNumber).search('ps', vm.pageSize).search('q', vm.searchText);
        }

        function onSearch() {
          vm.pageNumber = 1;
          pageChanged();
        }
    }

})();
