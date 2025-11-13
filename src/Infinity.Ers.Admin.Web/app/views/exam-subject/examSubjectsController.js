(function () {
    'use strict';
    var controllerId = 'examSubjectsController';
    angular.module('app').controller(controllerId, examSubjectsController);
    examSubjectsController.$inject = ['$routeParams', 'examSubjectService', 'notificationService', '$location'];

    function examSubjectsController($routeParams, examSubjectService, notificationService, location) {

        /* jshint validthis:true */
        var vm = this;
        vm.examSubjects = [];
        vm.addExamSubject = addExamSubject;
        vm.updateExamSubject = updateExamSubject;
        vm.deleteExamSubject = deleteExamSubject;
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
            examSubjectService.getExamSubjects(vm.pageSize, vm.pageNumber, vm.searchText).then(function (data) {
                vm.examSubjects = data.result;
                vm.total = data.total;
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }

        function addExamSubject() {
            var url = "/exam-subject-create";
            location.path(url);
        }

        function updateExamSubject(examSubject) {
            var url = location.url('/exam-subject-modify/' + examSubject.examSubjectId);
            location.path(url.$$url);
        }

        function deleteExamSubject(examSubject) {
            examSubjectService.deleteExamSubject(examSubject.examSubjectId).then(function (data) {
                init();
            });
        }

        function pageChanged() {
            var url = location.url('/exam-subjects');
            location.path(url.$$url).search('pn', vm.pageNumber).search('ps', vm.pageSize).search('q', vm.searchText);
        }

        function onSearch() {
            vm.pageNumber = 1;
            pageChanged();
        }

    }

})();
