(function () {
    'use strict';
	angular.module('app').service('ethnicGroupService', ['dataConstants', 'apiHttpService', ethnicGroupService]);

	function ethnicGroupService(dataConstants, apiHttpService) {
        var service = {
			getEthnicGroups: getEthnicGroups,
			getEthnicGroup: getEthnicGroup,
			saveEthnicGroup: saveEthnicGroup,
			deleteEthnicGroup: deleteEthnicGroup,
			updateEthnicGroup: updateEthnicGroup
        };

        return service;
		function getEthnicGroups(pageSize, pageNumber,searchText) {
			var url = dataConstants.ETHNIC_GROUP_URL + 'get-ethnic-groups?ps=' + pageSize + "&pn=" + pageNumber + "&qs=" + searchText;
            return apiHttpService.GET(url);
        }

		function getEthnicGroup(ethnicGroupId) {
			var url = dataConstants.ETHNIC_GROUP_URL + 'get-ethnic-group?ethnicGroupId=' + ethnicGroupId;
            return apiHttpService.GET(url);
        }

		function saveEthnicGroup(data) {
			var url = dataConstants.ETHNIC_GROUP_URL + 'save-ethnic-group';
            return apiHttpService.POST(url, data);
        }

		function deleteEthnicGroup(ethnicGroupId) {
			var url = dataConstants.ETHNIC_GROUP_URL + 'delete-ethnic-group/' + ethnicGroupId;
            return apiHttpService.DELETE(url);
        }
		function updateEthnicGroup(ethnicGroupId, data) {
			var url = dataConstants.ETHNIC_GROUP_URL + 'update-ethnic-group/' + ethnicGroupId;
            return apiHttpService.PUT(url, data);
        }

    }
})();