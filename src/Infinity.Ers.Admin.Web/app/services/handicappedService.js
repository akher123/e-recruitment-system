	(function () {
		'use strict';
		angular.module('app').service('handicappedService', ['dataConstants', 'apiHttpService', handicappedService]);

		function handicappedService(dataConstants, apiHttpService) {
			var service = {
				getHandicappeds: getHandicappeds,
				getHandicapped: getHandicapped,
				saveHandicapped: saveHandicapped,
				deleteHandicapped: deleteHandicapped,
				updateHandicapped: updateHandicapped
			};

			return service;
			function getHandicappeds(pageSize, pageNumber,searchText) {
				var url = dataConstants.HANDICAPPED_URL + 'get-handicappeds?ps=' + pageSize + "&pn=" + pageNumber + "&qs=" + searchText;
				return apiHttpService.GET(url);
			}

			function getHandicapped(handicappedId) {
				var url = dataConstants.HANDICAPPED_URL + 'get-handicapped?handicappedId=' + handicappedId;
				return apiHttpService.GET(url);
			}

			function saveHandicapped(data) {
				var url = dataConstants.HANDICAPPED_URL + 'save-handicapped';
				return apiHttpService.POST(url, data);
			}

			function deleteHandicapped(handicappedId) {
				var url = dataConstants.HANDICAPPED_URL + 'delete-handicapped/' + handicappedId;
				return apiHttpService.DELETE(url);
			}
			function updateHandicapped(handicappedId, data) {
				var url = dataConstants.HANDICAPPED_URL + 'update-handicapped/' + handicappedId;
				return apiHttpService.PUT(url, data);
			}

		}
	})();