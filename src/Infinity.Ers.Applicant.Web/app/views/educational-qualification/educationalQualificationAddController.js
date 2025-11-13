(function () {

    'use strict';

    var controllerId = 'educationalQualificationAddController';

    angular.module('app').controller(controllerId, educationalQualificationAddController);
    educationalQualificationAddController.$inject = ['$routeParams', 'bpscDataConstants', 'educationalQualificationService', 'notificationService', '$location'];

    function educationalQualificationAddController(routeParams, bpscDataConstants, educationalQualificationService, notificationService, location) {
        var vm = this;
        vm.educationQualificationId = 0;
        vm.educationQualification = {};
        vm.examCategory = {};
        vm.examCategories = [];
        vm.examinations = [];
        vm.boards = [];
        vm.years = [];
        vm.courseDurations = [];
        vm.subjects = [];
        vm.results = [];
        vm.getSubjectsByExamination = getSubjectsByExamination;
        vm.title = 'Educational Qualification Add';
        vm.getExaminationByExamCategory = getExaminationByExamCategory;

        vm.saveButtonText = 'Save';
        vm.save = save;
        vm.close = close;
        vm.educationalQualificationForm = {};

        vm.isShowGPA = true;
        vm.showGPA = showGPA;
        function showGPA(resultId) {
            var gpaCodes = bpscDataConstants.gpaCodes;
            var gpaResult = vm.results.find(m => m.value == resultId);
            if (gpaCodes.includes(gpaResult.code)) {
                vm.isShowGPA = true;
            } else {
                vm.isShowGPA = false;
                vm.educationQualification.gpa = 0;
            }
        }

        vm.dateOptions = {
            maxDate: new Date(2020, 5, 22),
            minDate: new Date(),
            startingDay: 1,
            formatYear: 'yy'
        };
        function resultPublishDateDisabled(data) {
            var date = data.date,
                mode = data.mode;
            return mode === 'day' && (date.getDay() === 0 || date.getDay() === 6);
        }
        vm.resultPublishDatePopUp = {
            opened: false
        };
        vm.resultPublishDateOpen = function () {
            vm.resultPublishDatePopUp.opened = true;
        };
        function convertDate(date) {
            if (date != undefined && date != null) {
                var convertedDate = new Date(date);

                return convertedDate;

            }
        }


        if (routeParams.educationQualificationId !== undefined && routeParams.educationQualificationId !== '') {
            vm.educationQualificationId = routeParams.educationQualificationId;
            vm.saveButtonText = 'Update';
            vm.title = 'Educational Qualification Update';
        }


        Init();
        function Init() {
            educationalQualificationService.getEducationQualification(vm.educationQualificationId).then(function (data) {
                vm.educationQualification = data.result.educationQualification;
                vm.educationQualification.resultPublishDate = convertDate(vm.educationQualification.resultPublishDate);
                if (vm.educationQualificationId <= 0) {
                    vm.educationQualification.examCategoryId = '';
                    vm.educationQualification.examinationId = '';
                    vm.educationQualification.boardId = '';
                    vm.educationQualification.subjectid = '';
                    vm.educationQualification.resultId = '';
                }
                vm.examCategories = data.result.examCategories;
                vm.examinations = data.result.examinations;
                vm.boards = data.result.boards;
                vm.results = data.result.results;
                vm.subjects = data.result.subjects;
                vm.years = data.result.years;
                vm.courseDurations = data.result.courseDurations;
                vm.isShowDuration = true;
                showGPA(vm.educationQualification.resultId);
                if (vm.educationQualification.examCategory.examCategoryCode == '1' || vm.educationQualification.examCategory.examCategoryCode == '2') {
                    vm.isShowDuration = false;
                }


            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        };

        function save() {
            if (vm.educationQualificationId !== 0 && vm.educationQualificationId !== '') {
                updateEducationQualification();
            } else {
                insertEducationQualification();
            }
        }

        function insertEducationQualification() {
            educationalQualificationService.saveEducationQualification(vm.educationQualification).then(function (data) {
                close();
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }
        function updateEducationQualification() {
            educationalQualificationService.updateEducationQualification(vm.educationQualificationId, vm.educationQualification).then(function (data) {
                close();
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }

        function close() {
            var url = "/educational-qualifications";
            location.path(url);
        }

        function getExaminationByExamCategory(examCategoryId) {
            if (examCategoryId != undefined) {
                educationalQualificationService.getExaminationsByExamCategory(examCategoryId).then(function (data) {
                    vm.examinations = data.result.examinations;
                    vm.boards = data.result.boards;
                    vm.results = data.result.results;
                    vm.subjects = data.result.subjects;
                    vm.examCategory = data.result.examCategory;

                    if (vm.examCategory.examCategoryCode == '1' || vm.examCategory.examCategoryCode == '2') {
                        vm.isShowDuration = false;
                    }
                    else {
                        vm.isShowDuration = true;
                    }

                },
                    function (errorMessage) {
                        notificationService.displayError(errorMessage.message);
                    });
            } else {
                vm.examinations = [];
                vm.boards = [];
                vm.results = [];
                vm.subjects = [];
                vm.examCategory = {};

            }


        }

        function getSubjectsByExamination(examinationId) {
            if (examinationId > 0 && examinationId != 'undefined') {
                educationalQualificationService.getSubjectsByExamination(examinationId).then(function (data) {
                    vm.subjects = data.result;
                },
                    function (errorMessage) {
                        notificationService.displayError(errorMessage.message);
                    });
            }

        }

    }
})();
