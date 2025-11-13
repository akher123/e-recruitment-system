using System;
using System.Configuration;

namespace Infinity.Ers.IdentityServer
{
    public class IdentityConfig
    {
        public static string Authority
        {
            get { return ConfigurationManager.AppSettings["Authority"]; }
        }

        public static string IssuerUri
        {
            get { return ConfigurationManager.AppSettings["IssuerUri"]; }
        }

        public static string PublicOrigin
        {
            get { return ConfigurationManager.AppSettings["PublicOrigin"]; }
        }

        public static bool IsMemoryUse
        {
            get { return Convert.ToBoolean(ConfigurationManager.AppSettings["IsMemoryUse"]); }
        }
        public static string ApplicantUri
        {
            get { return Convert.ToString(ConfigurationManager.AppSettings["ApplicantUri"]); }
        }
        public static bool IsEnableTwoFactor
        {
            get { return Convert.ToBoolean(ConfigurationManager.AppSettings["IsEnableTwoFactor"]); }
        }
        public static bool IsEnableRegFee
        {
            get { return Convert.ToBoolean(ConfigurationManager.AppSettings["IsEnableRegFee"]); }
        }

    }
}