(function () {

    'use strict';

    var controllerId = 'faqAnswerAddController';

    angular.module('app').controller(controllerId, faqAnswerAddController);
    faqAnswerAddController.$inject = ['$routeParams', 'faqAnswerService', 'notificationService', '$location'];

    function faqAnswerAddController(routeParams, faqAnswerService, notificationService, location) {
        var vm = this;
        vm.faqAnswerId = 0;
        vm.title = 'Answer Add';
        vm.faqAnswer = {};
        vm.questions = [];
        vm.saveButtonText = 'Save';
        vm.save = save;
        vm.close = close;
        vm.faqAnswerForm = {};

        if (routeParams.faqAnswerId !== undefined && routeParams.faqAnswerId !== '') {
            vm.faqAnswerId = routeParams.faqAnswerId;
            vm.saveButtonText = 'Update';
            vm.title = 'Answer Update';
        }

        Init();
        function Init() {
            faqAnswerService.getFaqAnswer(vm.faqAnswerId).then(function (data) {
                vm.faqAnswer = data.result.faqAnswer;
                vm.questions = data.result.questions;
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        };

        function save() {

            if (vm.faqAnswerId !== 0 && vm.faqAnswerId !== '') {
                updateFaqAnswer();
            } else {  
                insertFaqAnswer();
            }
        }

        function insertFaqAnswer() {
            faqAnswerService.saveFaqAnswer(vm.faqAnswer).then(function (data) {
                close();
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }
        function updateFaqAnswer() {
            faqAnswerService.updateFaqAnswer(vm.faqAnswerId, vm.faqAnswer).then(function (data) {
                close();
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }

        function close() {
            var url = "/faq-answers";
            location.path(url);
        }

    }
})();
