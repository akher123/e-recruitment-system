(function () {

    'use strict';
    var controllerId = 'applicantAddController';
    angular.module('app').controller(controllerId, applicantAddController);
    applicantAddController.$inject = ['$routeParams', 'bpscDataConstants', 'applicantService', 'notificationService', '$location'];

    function applicantAddController(routeParams, bpscDataConstants, applicantService, notificationService, location) {
        var vm = this;
        vm.applicantId = '';
        vm.bloodGroups = [];
        vm.spouseName = "";
        vm.title = "Applicant's Details"
      
        vm.disablities = [];
        vm.religions = [];
        vm.ethnicMinorities = [];
        vm.freedomFighters = [];
        vm.maritalTypes = [];
        vm.countries = [];
        vm.genders = [];
        vm.applicant = {},
        vm.isShowSpouseName = false;
        vm.isShowPerOtherUpazila = false;
        vm.isShowPreOtherUpazila = false;
        vm.showPreOtherUpazila = showPreOtherUpazila;
        vm.showPerOtherUpazila = showPerOtherUpazila;

        vm.showSpouseName = showSpouseName;
        vm.onChangeToSameAsPresentAddress = onChangeToSameAsPresentAddress;
        vm.permanentDistricts = [];
        vm.presentDistricts = [];

        vm.getPerUpazilaByDistrict = getPerUpazilaByDistrict;
        vm.getPreUpazilaByDistrict = getPreUpazilaByDistrict;
        vm.perUpazilas = [];
        vm.preUpazilas = [];


        vm.saveButtonText = 'Save';
        vm.save = save;
        vm.close = close;
        vm.applicantForm = {};
        vm.dateOfBirthOptions = {
            dateDisabled: DoBDisabled,
            formatYear: 'yy',
            maxDate: new Date(2020, 5, 22),
            minDate: new Date(1970, 1, 1),
            startingDay: 0,

            // showWeeks: true,
        };
        function DoBDisabled(data) {
            var date = data.date,
                mode = data.mode;
            return mode === 'day' && (date.getDay() === 0 || date.getDay() === 6);
        }

        vm.dateOfBirthPopUp = {
            opened: false
        };


        vm.dateOfBirthOpen = function () {
            vm.dateOfBirthPopUp.opened = true;
        };
        function convertDate(date) {
            if (date != undefined && date != null) {
                var convertedDate = new Date(date);
                return convertedDate;
            }

        }

        Init();
        function Init() {
            applicantService.getApplicant().then(function (data) {
        
                vm.applicant = data.result.applicant;
                vm.applicant.dateOfBirth = convertDate(vm.applicant.dateOfBirth);

                if (vm.applicant.address.addressId <=0) {
                    vm.applicant.genderId = '';
                    vm.applicant.maritailTypeId = '';
                    vm.applicant.ethnicGroupId = '';
                    vm.applicant.freedomFighterId = '';
                    vm.applicant.handicappedId = '';
                    vm.applicant.countryId = '';
                    vm.applicant.bloodGroupId = '';
                    vm.applicant.religionId = '';
                    vm.applicant.religionId = '';
                    vm.applicant.religionId = '';
                    vm.applicant.religionId = '';
                    vm.applicant.address.districtId = '';
                    vm.applicant.address.upazillaId = '';
                    vm.applicant.address1.districtId = '';
                    vm.applicant.address1.upazillaId ='';
                }
                vm.bloodGroups = data.result.bloodGroups;
                vm.disablities = data.result.disablities;
                vm.religions = data.result.religions;
                vm.ethnicMinorities = data.result.ethnicMinorities;
                vm.freedomFighters = data.result.freedomFighters;
                vm.genders = data.result.genders;
                vm.maritalTypes = data.result.maritalTypes;
                vm.countries = data.result.countries;
                vm.permanentDistricts = data.result.districts;
                vm.presentDistricts = data.result.districts;
                vm.perUpazilas = data.result.perUpazilas;
                vm.preUpazilas = data.result.preUpazilas
                changButtonText();
                showSpouseName(vm.applicant.maritailTypeId);
                showPreOtherUpazila(vm.applicant.address1.upazillaId);
                showPerOtherUpazila(vm.applicant.address.upazillaId);
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        };
        function showPreOtherUpazila(id) {
            const upazilaCode = bpscDataConstants.otherUpazilaCode;
            var upz = vm.preUpazilas.find(m => m.value == id);
            if (upz.code == upazilaCode) {
                vm.isShowPreOtherUpazila = true
            } else {
                vm.isShowPreOtherUpazila = false;
                vm.applicant.address1.OtherUpazilla = "";
            }
        }
        function showPerOtherUpazila(id) {
            const upazilaCode = bpscDataConstants.otherUpazilaCode;

            var upz = vm.perUpazilas.find(m => m.value == id);
            if (upz.code == upazilaCode) {
                vm.isShowPerOtherUpazila = true

            } else {
                vm.isShowPerOtherUpazila = false;

                vm.applicant.address.OtherUpazilla = "";
            }
        }

        function showSpouseName(id) {
            const marriedCode = bpscDataConstants.marriedCode;
            var ms = vm.maritalTypes.find(m => m.value == id);
            if (ms.code == marriedCode) {
                vm.isShowSpouseName = true
            } else {
                vm.isShowSpouseName = false;
                vm.applicant.spouseName = "";
            }
        }

        function getPerUpazilaByDistrict(districtId) {
            applicantService.getUpazilaByDistrict(districtId).then(function (data) {
                vm.perUpazilas = data.result;
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }

        function changButtonText() {
            if (vm.applicant.applicantId.length > 0) {
                vm.saveButtonText = "Update"
            }
        }

        function getPreUpazilaByDistrict(districtId) {
            applicantService.getUpazilaByDistrict(districtId).then(function (data) {
                vm.preUpazilas = data.result;
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }

        function save() {
            if (vm.applicantId !== '' && vm.applicantId !== null) {
                updateApplicant();
            } else {
                insertApplicant();
            }
        }

        function insertApplicant() {
            applicantService.saveApplicant(vm.applicant).then(function (data) {
                close()
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }
        function updateApplicant() {
            applicantService.updateApplicant(vm.applicantId, vm.applicant).then(function (data) {
                close();
            },
                function (errorMessage) {
                    notificationService.displayError(errorMessage.message);
                });
        }

        function onChangeToSameAsPresentAddress() {
          
            if (vm.applicant.isSameAddress) {
                vm.applicant.address1.careOf = vm.applicant.address.careOf;
                vm.applicant.address1.addressDetail = vm.applicant.address.addressDetail;
                vm.applicant.address1.districtId = vm.applicant.address.districtId;
                vm.applicant.address1.upazillaId = vm.applicant.address.upazillaId;
                vm.applicant.address1.otherUpazilla = vm.applicant.address.otherUpazilla;
                vm.applicant.address1.postOfficeName = vm.applicant.address.postOfficeName;
                vm.applicant.address1.postCode = vm.applicant.address.postCode;
                vm.presentDistricts = vm.permanentDistricts;
                vm.preUpazilas = vm.perUpazilas;
                vm.isShowPreOtherUpazila = vm.isShowPerOtherUpazila;
            }
        }
        function close() {
            var url = "/applicants";
            location.path(url);
        }

        $(function () {
            $('.avro-bangla').avro({ 'bangla': true });
        })
    }
})();
