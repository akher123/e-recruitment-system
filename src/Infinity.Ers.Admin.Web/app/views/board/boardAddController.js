(function () {

    'use strict';

    var controllerId = 'boardAddController';

    angular.module('app').controller(controllerId, boardAddController);
    boardAddController.$inject = ['$routeParams', 'boardService', 'notificationService', '$location'];

    function boardAddController(routeParams, boardService, notificationService, location) {
        var vm = this;
        vm.boardId = 0;
        vm.title = 'Board Add';
        vm.board = {};
        vm.boardTypes = [{ text: "Board", value: 1 }, {text:"University",value:2}]
        vm.saveButtonText = 'Save';
        vm.save = save;
        vm.close = close;
        vm.boardForm = {};

        if (routeParams.boardId !== undefined && routeParams.boardId !== '') {
            vm.boardId = routeParams.boardId;
            vm.saveButtonText = 'Update';
            vm.title = 'Board Update';
        }

        Init();
        function Init() {
            boardService.getBoard(vm.boardId).then(function (data) {
                vm.board = data.result;
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        };

        function save() {

            if (vm.boardId !== 0 && vm.boardId !== '') {
                updateBoard();
            } else {
                insertBoard();
            }
        }

        function insertBoard() {
            boardService.saveBoard(vm.board).then(function (data) {
                close();
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }
        function updateBoard() {
            boardService.updateBoard(vm.boardId, vm.board).then(function (data) {
                close();
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }

        function close() {
            var url = "/boards";
            location.path(url);
        }

    }
})();
