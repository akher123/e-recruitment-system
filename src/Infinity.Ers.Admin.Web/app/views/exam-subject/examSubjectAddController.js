(function () {
    'use strict';
    var controllerId = 'examSubjectAddController';
    angular.module('app').controller(controllerId, examSubjectAddController);
    examSubjectAddController.$inject = ['$routeParams', '$scope', 'dataConstants', 'examSubjectService', 'notificationService', '$location'];

    function examSubjectAddController(routeParams, $scope, dataConstants, examSubjectService, notificationService, location) {
        var vm = this;
        vm.examSubjectId = 0;
        vm.examSubject = {};
        vm.examCategories = [];
        vm.examCategoryId = 0;
        vm.title = 'Examination Subject Add';
        vm.saveButtonText = 'Save';
        vm.save = save;
        vm.close = close;
        vm.examSubjectForm = {};
        vm.examinations = [];
        vm.selected = {};
        vm.getExaminationByExamCategory = getExaminationByExamCategory;
        vm.remoteUrl = dataConstants.POST_SUBJECT_URL + 'filter-subjects?searchStr=';

        if (routeParams.examSubjectId !== undefined && routeParams.examSubjectId !== '') {
            vm.examSubjectId = routeParams.examSubjectId;
            vm.saveButtonText = 'Update';
            vm.title = 'Examination Subject Update';
        }

        Init();
        function Init() {
            examSubjectService.getExamSubject(vm.examSubjectId).then(function (data) {
                vm.examSubject = data.result.examSubject;
                vm.examCategories = data.result.examCategories;
                vm.examinations = data.result.examinations;
                changeInputValue();
                setExamCategoryId();
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        };

        function save() {
            vm.examSubject.subjectId = vm.selected.originalObject.value;
            if (vm.examSubjectId > 0) {
                updateExamSubject();
            } else {
                insertExamSubject();
            }
        }

        function insertExamSubject() {
            examSubjectService.saveExamSubject(vm.examSubject).then(function (data) {
                close();
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }
        function updateExamSubject() {
            examSubjectService.updateExamSubject(vm.examSubjectId, vm.examSubject).then(function (data) {
                close();
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }
        function getExaminationByExamCategory(examCategoryId) {
           
            examSubjectService.getExaminationsByExamCategory(examCategoryId).then(function (data) {
                vm.examinations = data.result;
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }
        function close() {
            var url = "/exam-subjects";
            location.path(url);
        }

        function clearInputValue() {
            $scope.$broadcast('angucomplete-alt:clearInput');
        }
        function changeInputValue() {
            if (vm.examSubjectId > 0) {
             var obj = { value: vm.examSubject.subject.subjectId, text: vm.examSubject.subject.name + " [" + vm.examSubject.subject.subjectCode + "] " };
             $scope.$broadcast('angucomplete-alt:changeInput', 'subjectId', obj);
            }
        }
        function setExamCategoryId() {
            if (vm.examSubjectId > 0) {
                vm.examCategoryId = vm.examSubject.examination.examCategoryId;
            }
        }
    }
})();
