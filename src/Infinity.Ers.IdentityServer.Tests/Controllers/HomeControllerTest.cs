using System.Web.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Infinity.Ers.IdentityServer;
using Infinity.Ers.IdentityServer.Controllers;

namespace Infinity.Ers.IdentityServer.Tests.Controllers
{
    [TestClass]
    public class HomeControllerTest
    {
        [TestMethod]
        public void Index()
        {
            // Arrange
            HomeController controller = new HomeController();

            // Act
            ViewResult result = controller.Index() as ViewResult;

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual("Home Page", result.ViewBag.Title);
        }
    }
}
