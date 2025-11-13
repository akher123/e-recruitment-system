
(function () {
  "use strict";
  var controllerId = 'TopNavigationController';
  angular.module("app").controller(controllerId, [TopNavigationController]);

  function TopNavigationController() {
      var vm = this;
      vm.login = function () {
        // window.location = applicantWebUrl;  
         window.open(applicantWebUrl, '_blank');
      }
  }

}());
