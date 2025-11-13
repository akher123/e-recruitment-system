(function () {

    'use strict';
    var controllerId = 'faqsController';
    angular.module('app').controller(controllerId, faqsController);
    faqsController.$inject = ['$routeParams', 'applicantService', 'notificationService', '$location'];

    function faqsController($routeParams, applicantService, notificationService, location) {

        /* jshint validthis:true */
        var vm = this;
        vm.questions = [];
        vm.answers = [];
        vm.getFaqAnswerByQuestion = getFaqAnswerByQuestion;
        init();
        function init() {
            applicantService.getFaqQuestions().then(function (data) {
                vm.questions = data.result;
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }

        function getFaqAnswerByQuestion(faqQuestionId) {
            applicantService.getFaqAnswerByQuestion(faqQuestionId).then(function (data) {
                vm.answers = data.result;
                console.log(vm.answers);
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }

    }
})();
