
(function () {
    "use strict";
    var controllerId = 'TopNavigationController';

    angular
        .module("app")
        .controller(controllerId, ['dashboardService','applicantService', 'OidcManager','$rootScope', TopNavigationController]);

    function TopNavigationController(dashboardService, applicantService, OidcManager, $rootScope) {
       
        var vm = this;
        vm.applicantDashboard = {};
        vm.circularTotal = 0;
        vm.manager = OidcManager.OidcTokenManager();
        ////vm.userName = vm.manager.profile.given_name + ' ' + vm.manager.profile.family_name;
        vm.userName = vm.manager.profile.given_name;
        vm.logOut = function () {
            vm.manager.removeToken();
            window.location = vm.manager._settings.post_logout_redirect_uri;
          //alert(vm.manager._settings.post_logout_redirect_uri);
        }

        vm.logOutOfIdSrv = function () {
            vm.manager.redirectForLogout();
        }

        if (!OidcManager.OidcTokenManager().expired) {
            init();
        }

        function init() {
            dashboardService.getDashboardData().then(function (data) {
                $rootScope.applicantDashboard = data.result;
               
            })
            applicantService.getApplicantDetail().then(function (data) {
                vm.applicant = data.result;

                if (vm.applicant.applicantName == null) {
                    vm.applicant.applicantName = "Applicant User";
                }
  
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }

    }

}());
