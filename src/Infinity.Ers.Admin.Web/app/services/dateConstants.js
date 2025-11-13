(function () {
    "use strict";

    angular.module("app").constant("dateConstants", {
        MIN_DATE: new Date('1980-01-01'),
        MAX_DATE: function () {
            var d = new Date();
            var year = d.getFullYear();
            var month = d.getMonth();
            var day = d.getDate();
            return new Date(year + 5, month, day)
        }

       
    });
})();