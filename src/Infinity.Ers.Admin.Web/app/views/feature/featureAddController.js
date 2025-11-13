

(function () {

  'use strict';

  var controllerId = 'featureAddController';

  angular.module('app').controller(controllerId, featureAddController);
  featureAddController.$inject = ['$routeParams', 'featureService', 'notificationService', '$location'];

  function featureAddController(routeParams, featureService, notificationService, location) {
    var vm = this;
    vm.featureId = 0;
    vm.title = 'Feature Add';
    vm.feature = {};
    vm.modules = [];
    vm.saveButtonText = 'Save';
    vm.save = save;
    vm.close = close;
    vm.featureForm = {};

    if (routeParams.featureId !== undefined && routeParams.featureId !== '') {
      vm.featureId = routeParams.featureId;
      vm.saveButtonText = 'Update';
      vm.title = 'Feature Update';
    }

    Init();
    function Init() {
      featureService.getFeature(vm.featureId).then(function (data) {
        vm.feature = data.result.feature;
        vm.modules = data.result.modules;
      },
        function (errorMessage) {
          notificationService.displayError(errorMessage.message);
        });
    };

    function save() {
      if (vm.featureId !== 0) {
        updateFeature();
      } else {
        insertFeature();
      }
    }

    function insertFeature() {
      featureService.saveFeature(vm.feature).then(function (data) {
        close();
      },
        function (errorMessage) {
          notificationService.displayError(errorMessage.message);
        });
    }
    function updateFeature() {
      featureService.updateFeature(vm.featureId, vm.feature).then(function (data) {
        close();
      },
        function (errorMessage) {
          notificationService.displayError(errorMessage.message);
        });
    }

    function close() {
      var url = "/features";
      location.path(url);
    }

  }
})();
