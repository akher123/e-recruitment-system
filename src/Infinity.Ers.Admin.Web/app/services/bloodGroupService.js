(function () {
	'use strict';
	angular.module('app').service('bloodGroupService', ['dataConstants', 'apiHttpService', bloodGroupService]);

	function bloodGroupService(dataConstants, apiHttpService) {
		var service = {
			getBloodGroups: getBloodGroups,
			getBloodGroup: getBloodGroup,
			saveBloodGroup: saveBloodGroup,
			deleteBloodGroup: deleteBloodGroup,
			updateBloodGroup: updateBloodGroup
		};

		return service;
		function getBloodGroups(pageSize, pageNumber, searchText) {
			var url = dataConstants.BLOODGROUP_URL + 'get-blood-groups?ps=' + pageSize + "&pn=" + pageNumber + "&qs=" + searchText;
			return apiHttpService.GET(url);
		}

		function getBloodGroup(bloodGroupId) {
			var url = dataConstants.BLOODGROUP_URL + 'get-blood-group?bloodGroupId=' + bloodGroupId;
			return apiHttpService.GET(url);
		}

		function saveBloodGroup(data) {
			var url = dataConstants.BLOODGROUP_URL + 'save-blood-group';
			return apiHttpService.POST(url, data);
		}

		function deleteBloodGroup(bloodGroupId) {
			var url = dataConstants.BLOODGROUP_URL + 'delete-blood-group/' + bloodGroupId;
			return apiHttpService.DELETE(url);
		}
		function updateBloodGroup(bloodGroupId, data) {
			var url = dataConstants.BLOODGROUP_URL + 'update-blood-group/' + bloodGroupId;
			return apiHttpService.PUT(url, data);
		}

	}
})();