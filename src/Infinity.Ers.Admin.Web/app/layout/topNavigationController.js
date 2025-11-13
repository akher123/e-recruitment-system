
(function () {
  "use strict";
  var controllerId = 'TopNavigationController';

  angular
    .module("app")
    .controller(controllerId, ['OidcManager', TopNavigationController]);

  function TopNavigationController(OidcManager) {
    var vm = this;

    vm.manager = OidcManager.OidcTokenManager();
    vm.userName = vm.manager.profile.given_name + ' ' + vm.manager.profile.family_name;
    vm.logOut = function () {
      vm.manager.removeToken();
      window.location = "/";
    }

    vm.logOutOfIdSrv = function () {
      vm.manager.redirectForLogout();
    }


  }

}());
