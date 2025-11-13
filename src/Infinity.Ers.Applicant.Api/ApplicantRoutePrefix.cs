using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infinity.Ers.Applicant.Api
{
    /// <summary>
    /// AdminRoutePrefix is a static class that contains all route information for applicant
    /// </summary>
    public static class ApplicantRoutePrefix
    {
        public const string ApplicantRoutePrefixBase = ApiRoutePrefix.RoutePrefixBase + "applicant/";
        /// <summary>
        /// Applicants is a route for navigating Applicant information
        /// </summary>
        public const string Applicants = ApplicantRoutePrefixBase + "applicants";

        /// <summary>
        /// Employments is a route for navigating Employments
        /// </summary>
        public const string Employments = ApplicantRoutePrefixBase + "employments";
        
        /// <summary>
        /// EducationalQualifications is a route for navigating EducationalQualification
        /// </summary>
        public const string EducationalQualifications = ApplicantRoutePrefixBase + "educational-qualifications";

        /// <summary>
        /// Memberships is a route for navigating Memberships
        /// </summary>
        public const string Memberships = ApplicantRoutePrefixBase + "memberships";

        /// <summary>
        /// Trainings is a route for navigating Training
        /// </summary>
        public const string Trainings = ApplicantRoutePrefixBase + "trainings";

        /// <summary>
        /// Applications is a route for navigating Application
        /// </summary>
        public const string Applications = ApplicantRoutePrefixBase + "applications";

        /// <summary>
        /// Dashboards is a route for navigating Applicant's Dashboard
        /// </summary>
        public const string Dashboards = ApplicantRoutePrefixBase + "dashboards";

        /// <summary>
        /// Downloads is a route for navigating Download resource for applicant
        /// </summary>
        public const string Downloads = ApplicantRoutePrefixBase + "downloads";

        /// <summary>
        /// Payments is a route for navigating Payments for applicant
        /// </summary>
        public const string Payments = ApplicantRoutePrefixBase + "payments";

        /// <summary>
        /// PaymentProviders is a route for navigating PaymentProviders
        /// </summary>
        public const string PaymentProviders = ApplicantRoutePrefixBase + "payment-providers";

        /// <summary>
        /// FeedBacks is a route for navigating Applicant's FeedBacks
        /// </summary>
        public const string FeedBacks = ApplicantRoutePrefixBase + "feed-backs";
       
    }
}
