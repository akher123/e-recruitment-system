(function () {
    'use strict';
    angular.module('app').service('membershipService', ['dataConstants', 'apiHttpService', membershipService]);

    function membershipService(dataConstants, apiHttpService) {
        var service = {
            getMemberships: getMemberships,
            getMembership: getMembership,
            saveMembership: saveMembership,
            updateMembership: updateMembership,
            deleteMembership: deleteMembership
        };

        return service;
        function getMemberships(pageSize, pageNumber, searchText) {
          
            var url = dataConstants.MEMBERSHIP_URL + 'get-memberships?ps=' + pageSize + "&pn=" + pageNumber + "&qs=" + searchText;
            return apiHttpService.GET(url);
        }

        function getMembership(membershipId) {

            var url = dataConstants.MEMBERSHIP_URL + 'get-membership?membershipId=' + membershipId;
            return apiHttpService.GET(url);
        }

        function saveMembership(data) {
            
            var url = dataConstants.MEMBERSHIP_URL + 'save-membership';
            //alert(url);
            return apiHttpService.POST(url, data);
        }

        function updateMembership(membershipId, data) {
            var url = dataConstants.MEMBERSHIP_URL + 'update-membership/' + membershipId;
            return apiHttpService.PUT(url, data);
        }

        function deleteMembership(membershipId) {
            var url = dataConstants.MEMBERSHIP_URL + 'delete-membership/' + membershipId;
            return apiHttpService.DELETE(url);
        }


    }
})();