(function () {
    'use strict';
    var controllerId = 'subjectsController';
    angular.module('app').controller(controllerId, subjectsController);
    subjectsController.$inject = ['$routeParams', 'subjectService', 'notificationService', '$location'];

    function subjectsController($routeParams, subjectService, notificationService, location) {

        /* jshint validthis:true */
        var vm = this;
        vm.subjects = [];
        vm.addSubject = addSubject;
        vm.updateSubject = updateSubject;
        vm.deleteSubject = deleteSubject;
        vm.pageChanged = pageChanged;
        vm.searchText = "";
        vm.onSearch = onSearch;
        vm.pageSize = 10;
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
            subjectService.getSubjects(vm.pageSize, vm.pageNumber, vm.searchText).then(function (data) {
                vm.subjects = data.result;
                vm.total = data.total;
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }

        function addSubject() {
            var url = "/subject-create";
            location.path(url);
        }

        function updateSubject(subject) {
            var url = location.url('/subject-modify/' + subject.subjectId);
            location.path(url.$$url);
        }

        function deleteSubject(subject) {
            subjectService.deleteSubject(subject.subjectId).then(function (data) {
                init();
            });
        }

        function pageChanged() {
            var url = location.url('/subjects');
            location.path(url.$$url).search('pn', vm.pageNumber).search('ps', vm.pageSize).search('q', vm.searchText);
        }

        function onSearch() {
            vm.pageNumber = 1;
            pageChanged();
        }

    }

})();
