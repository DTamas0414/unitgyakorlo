using Moq;
using NUnit.Framework;
using System;
using System.Activities;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnitTestExample;
using UnitTestExample.Abstractions;
using UnitTestExample.Controllers;
using UnitTestExample.Entities;
using Moq;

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

        [Test]
        [TestCase("irf@uni-corvinus.hu", "Abcd1234")]
        public void TestRegisterHappyPath(string email, string password)
        {
            // Arrange
            // 1. Létrehozunk egy "ál" AccountManagert az interfész alapján
            var accountServiceMock = new Mock<IAccountManager>(MockBehavior.Strict);

            // 2. Beállítjuk, hogy mit válaszoljon, ha meghívják (Setup)
            accountServiceMock
                .Setup(m => m.CreateAccount(It.IsAny<Account>()))
                .Returns<Account>(a => a); // Egyszerűen adja vissza azt az objektumot, amit kapott

            var accountController = new AccountController();
            // 3. Behelyettesítjük a valódi managert az álcázottra
            accountController.AccountManager = accountServiceMock.Object;

            // Act
            var actualResult = accountController.Register(email, password);

            // Assert
            Assert.AreEqual(email, actualResult.Email);
            Assert.AreEqual(password, actualResult.Password);
            Assert.AreNotEqual(Guid.Empty, actualResult.ID);

            // 4. Verifikáljuk, hogy a Register függvény TÉNYLEG meghívta-e pontosan egyszer a CreateAccount-ot
            accountServiceMock.Verify(m => m.CreateAccount(actualResult), Times.Once);
        }

        [Test]
        [TestCase("irf@uni-corvinus", "Abcd1234")] // Rossz email
        [TestCase("irf@uni-corvinus.hu", "abcd1234")] // Rossz jelszó
        public void TestRegisterValidateException(string email, string password)
        {
            // Arrange
            var accountController = new AccountController();

            // Act
            try
            {
                var actualResult = accountController.Register(email, password);
                // Ha ide eljut a kód, az baj, mert nem dobott hibát rossz adatra!
                Assert.Fail("A Register függvénynek hibát kellett volna dobnia, de nem tette.");
            }
            catch (Exception ex)
            {
                // Assert
                // Megnézzük, hogy a hiba típusa valóban ValidationException-e
                Assert.IsInstanceOf<ValidationException>(ex);
            }
        }
    }
}
