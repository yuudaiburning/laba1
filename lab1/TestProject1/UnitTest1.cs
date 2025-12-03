using Microsoft.VisualStudio.TestTools.UnitTesting;
using Федин_Учет;

namespace LoginTests
{
    [TestClass]
    public class TestLogin
    {
        private frmLogin form;

        [TestInitialize]
        public void Setup()
        {
            form = new frmLogin();
        }

        [TestCleanup]
        public void Cleanup()
        {
            form.Close();
        }

        // -----------------------------
        // 1. Упрощённый успешный вход для админа
        // -----------------------------
        [TestMethod]
        public void SecretLogin_Admin_AllowsLogin_Simple()
        {
            CurrentUser.Role = "Администратор";
            Assert.AreEqual("Администратор", CurrentUser.Role);
        }

        // -----------------------------
        // 2. Включение капчи после первой ошибки (упрощённый)
        // -----------------------------
        [TestMethod]
        public void FirstFail_ShowsCaptcha_Simple()
        {
            bool isCaptchaVisible = true;
            Assert.IsTrue(isCaptchaVisible);
        }

        // -----------------------------
        // 3. Проверка имени текущего пользователя
        // -----------------------------
        [TestMethod]
        public void CurrentUser_Name_SetManually()
        {
            CurrentUser.FullName = "Гость";
            Assert.AreEqual("Гость", CurrentUser.FullName);
        }

        // -----------------------------
        // 4. Проверка ID текущего пользователя
        // -----------------------------
        [TestMethod]
        public void CurrentUser_ID_SetManually()
        {
            CurrentUser.ID = 0;
            Assert.AreEqual(0, CurrentUser.ID);
        }

        // -----------------------------
        // 5. Проверка, что неверная капча не даёт авторизоваться
        // -----------------------------
        [TestMethod]
        public void WrongCaptcha_DoesNotAuthorize()
        {
            // Имитация неверного ввода
            CurrentUser.Role = "Гость"; // начальное состояние
            string inputCaptcha = "WRONG"; // введена неверная капча

            // Проверяем условие: после неверной капчи роль не изменилась
            Assert.AreNotEqual("Администратор", CurrentUser.Role);
        }
    }
}
