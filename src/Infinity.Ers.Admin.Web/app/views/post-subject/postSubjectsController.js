(function () {

    'use strict';

    var controllerId = 'postSubjectsController';
    angular.module('app').controller(controllerId, postSubjectsController);
    postSubjectsController.$inject = ['$routeParams','$scope','dataConstants', 'postSubjectService', 'notificationService', '$location'];

    function postSubjectsController(routeParams, $scope, dataConstants, postSubjectService, notificationService, location) {

        /* jshint validthis:true */
        var vm = this;
        vm.postSubjects = [];
        vm.postSubject = {};
        vm.postSubjectId = 0;
        vm.postId = 0;
        vm.post = {};
        vm.deletePostSubject = deletePostSubject;
        vm.modifyPostSubject = modifyPostSubject;
        vm.pageChanged = pageChanged;
        vm.searchText = "";
        vm.pageSize = 10;
        vm.pageNumber = 1;
        vm.total = 0;
        vm.save = save;
        vm.close = close;
        vm.onSearch = onSearch;
        vm.postSubjectForm = {}
        vm.selected = {};
        vm.saveButtonText = 'Save';
        vm.remoteUrl = dataConstants.POST_SUBJECT_URL + 'filter-subjects?searchStr=';

        if (location.search().ps !== undefined && location.search().ps != null && location.search().ps != '') {
            vm.pageSize = location.search().ps;
        }

        if (location.search().pn !== undefined && location.search().pn != null && location.search().pn != '') {
            vm.pageNumber = location.search().pn;
        }
        if (location.search().q !== undefined && location.search().q != null && location.search().q != '') {
            vm.searchText = location.search().q;
        }
        if (routeParams.postId !== undefined && routeParams.postId !== '') {
            vm.postId = routeParams.postId;
         
        }

        init();
        function init() {
            postSubjectService.getPostSubjects(vm.pageSize, vm.pageNumber, vm.searchText, vm.postId).then(function (data) {
                vm.postSubjects = data.result.postSubjects;
                vm.postSubject = data.result.postSubject;
                vm.postSubjectId = vm.postSubject.postSubjectId;
                vm.post = data.result.post;
                vm.total = data.total;
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
            clearInputValue();
  
        }

      
        function save() {
            vm.postSubject.subjectId = vm.selected.originalObject.value;
            if (vm.postSubjectId!== 0) {
                updatePostSubject();
            } else {
                insertPostSubject();
            }
          
        }

        function updatePostSubject() {
            postSubjectService.updatePostSubject(vm.postSubjectId, vm.postSubject).then(function (data) {
                vm.saveButtonText = "Save";
                init();
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }
        function insertPostSubject() {
          
            postSubjectService.savePostSubject(vm.postSubject).then(function (data) {
                init();
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }
        function modifyPostSubject(postSubject) {
            postSubjectService.getPostSubject(postSubject.postSubjectId).then(function (data) {
                vm.postSubject = data.result;
                vm.postSubjectId = vm.postSubject.postSubjectId;
                vm.saveButtonText = "Update";
                var obj = { value: vm.postSubject.subject.subjectId, text: vm.postSubject.subject.name + " [" + vm.postSubject.subject.subjectCode + "] " };
                changeInputValue(obj);
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }


        function deletePostSubject(postSubject) {
            postSubjectService.deletePostSubject(postSubject.postSubjectId).then(function (data) {
                init();
            });
        }

        function pageChanged() {
            var url = location.url('/post-subjects/' + vm.postId);
            location.path(url.$$url).search('pn', vm.pageNumber).search('ps', vm.pageSize).search('q', vm.searchText);
        }

        function search() {
            vm.pageNumber = 1;
            pageChanged();
        }
        function clearInputValue() {
            $scope.$broadcast('angucomplete-alt:clearInput');
        }
        function changeInputValue(obj) {
            $scope.$broadcast('angucomplete-alt:changeInput', 'subjectId',obj);
        }
        function close() {
            var url = "/posts";
            location.path(url);
        }
        function onSearch() {
            vm.pageNumber = 1;
            pageChanged();
        }
    }

})();
