
using Infinity.Ers.Configuration.Models;
namespace Infinity.Ers.Configuration.Data
{
    public class CompanyConfiguration
    {
        public IHttpRequiest HttpRequiest
        {
            get; set;
        }

        public ILoggedInUser LoggedInUser
        {
            get; set;
        }
        public string SignatureUploadFolder
        {
            get
            {
                return string.Format("{0}/{1}", PortalConfig.BaseImageUploadFolder, "Signature");
            }
        }
        public string PictureUploadFolder
        {
            get
            {
                return string.Format("{0}/{1}", PortalConfig.BaseImageUploadFolder, "Picture");
            }
        }
        public string CircularUploadFolder
        {
            get
            {
                return string.Format("{0}/{1}", PortalConfig.BaseImageUploadFolder, "Circular");
            }
        }
        public string ResultUploadFolder
        {
            get
            {
                return string.Format("{0}/{1}", PortalConfig.BaseImageUploadFolder, "Result");
            }
        }

    }
}