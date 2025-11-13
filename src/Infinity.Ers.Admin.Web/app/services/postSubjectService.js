(function () {
    'use strict';
    angular.module('app').service('postSubjectService', ['dataConstants', 'apiHttpService', postSubjectService]);
    function postSubjectService(dataConstants, apiHttpService) {
        var service = {
            getPostSubjects: getPostSubjects,
            getPostSubject: getPostSubject,
            savePostSubject: savePostSubject,
            updatePostSubject: updatePostSubject,
            deletePostSubject: deletePostSubject,
        };

        return service;
        function getPostSubjects(ps, pn, qs, postId) {
           
            var url = dataConstants.POST_SUBJECT_URL + 'get-post-subjects?ps=' + ps + "&pn=" + pn+"&postId=" + postId + "&qs=" + qs ;
            return apiHttpService.GET(url);
        }

        function getPostSubject(postSubjectId) {
            var url = dataConstants.POST_SUBJECT_URL + 'get-post-subject?postSubjectId=' + postSubjectId;
            return apiHttpService.GET(url);
        }

        function savePostSubject(data) {
            var url = dataConstants.POST_SUBJECT_URL + 'save-post-subject';
            return apiHttpService.POST(url, data);
        }

        function updatePostSubject(postSubjectId, data) {
            var url = dataConstants.POST_SUBJECT_URL + 'update-post-subject/' + postSubjectId;
            return apiHttpService.PUT(url, data);
        }

        function deletePostSubject(postSubjectId) {
            var url = dataConstants.POST_SUBJECT_URL + 'delete-post-subject/' + postSubjectId;
            return apiHttpService.DELETE(url);
        }

     
    }
})();