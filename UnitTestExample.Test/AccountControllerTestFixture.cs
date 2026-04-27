using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnitTestExample;
using UnitTestExample.Controllers;
using System.Activities;

namespace UnitTestExample.Test
{
    public class AccountControllerTestFixture
    {
        [Test]
        [TestCase("abcd1234", false)]              // Nincs @ jel és domain
        [TestCase("irf@uni-corvinus", false)]      // Hiányzik a domain vége (.hu)
        [TestCase("irf.uni-corvinus.hu", false)]   // Hiányzik a @ jel
        [TestCase("irf@uni-corvinus.hu", true)]    // Ez egy szabályos e-mail cím
        public void TestValidateEmail(string email, bool expectedResult)
        {
            // 1. Arrange
            var accountController = new AccountController();

            // 2. Act
            var actualResult = accountController.ValidateEmail(email);

            // 3. Assert
            Assert.AreEqual(expectedResult, actualResult);
        }

        [Test]
        [TestCase("Abcd123", false)]   // Túl rövid (min. 8 karakter kell)
        [TestCase("abcd1234", false)]  // Nincs benne nagybetű
        [TestCase("ABCD1234", false)]  // Nincs benne kisbetű
        [TestCase("Abcdabcd", false)]  // Nincs benne szám
        [TestCase("Abcd1234", true)]   // Megfelelő jelszó
        public void TestValidatePassword(string password, bool expectedResult)
        {
            // Arrange
            var accountController = new AccountController();

            // Act
            var actualResult = accountController.ValidatePassword(password);

            // Assert
            Assert.AreEqual(expectedResult, actualResult);
        }

    }
}
