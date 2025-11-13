(function () {

    'use strict';

    var controllerId = 'postSubGroupsController';
    angular.module('app').controller(controllerId, postSubGroupsController);
    postSubGroupsController.$inject = ['$routeParams', 'postSubGroupService', 'notificationService', '$location'];

    function postSubGroupsController($routeParams, postSubGroupService, notificationService, location) {

        /* jshint validthis:true */
      var vm = this;
        vm.postSubGroups = [];
        vm.addPostSubGroup = addPostSubGroup;
        vm.updatePostSubGroup = updatePostSubGroup;
        vm.deletePostSubGroup = deletePostSubGroup;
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
            postSubGroupService.getPostSubGroups(vm.pageSize, vm.pageNumber, vm.searchText).then(function (data) {
                vm.postSubGroups = data.result;
                vm.total = data.total;
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }

        function addPostSubGroup() {
            var url = "/post-sub-group-create";
            location.path(url);
        }

        function updatePostSubGroup(postSubGroup) {
            var url = location.url('/post-sub-group-modify/' + postSubGroup.postSubGroupId);
          location.path(url.$$url);
        }

        function deletePostSubGroup(postSubGroup) {
            postSubGroupService.deletePostSubGroup(postSubGroup.postSubGroupId).then(function (data) {
                init();
            });
        }

        function pageChanged() {
          var url = location.url('/post-sub-groups');
          location.path(url.$$url).search('pn', vm.pageNumber).search('ps', vm.pageSize).search('q', vm.searchText);
        }

        function onSearch() {
          vm.pageNumber = 1;
          pageChanged();
        }
    }

})();
