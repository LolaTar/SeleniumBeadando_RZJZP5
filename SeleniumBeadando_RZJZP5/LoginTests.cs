using System;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;


namespace SeleniumTests_RZJZP5
{
    [TestFixture]
    public class LoginAndActionsTests
    {
        private IWebDriver driver;

        [SetUp]
        public void Setup()
        {
            
            driver = new ChromeDriver();
            driver.Manage().Window.Maximize();

         
            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(10);
        }

        [Test]
        public void TestSuccessfulLoginAndLogout()
        {
            
            Console.WriteLine("Teszt futtatása. Neptun-kód: RZJZP5");

            
            driver.Navigate().GoToUrl("https://the-internet.herokuapp.com/login");

            
            IWebElement usernameField = driver.FindElement(By.Id("username"));
            usernameField.SendKeys("tomsmith");

            
            IWebElement passwordField = driver.FindElement(By.Name("password"));
            passwordField.SendKeys("SuperSecretPassword!");

           
            
            IWebElement loginButton = driver.FindElement(By.XPath("//button[@type='submit']"));
            loginButton.Click();

           
            
            IWebElement successMessage = driver.FindElement(By.ClassName("success"));
            Assert.IsTrue(successMessage.Text.Contains("You logged into a secure area!"),
                "Hiba: A bejelentkezés nem sikerült, a siker-üzenet nem jelent meg.");

            
            IWebElement logoutButton = driver.FindElement(By.XPath("//a[contains(@class, 'button') and contains(@href, '/logout')]"));
            logoutButton.Click();

            IWebElement loginForm = driver.FindElement(By.Id("login"));
            Assert.IsNotNull(loginForm, "Hiba: A kijelentkezés után a bejelentkezõ form nem található.");
        }

        [TearDown]
        public void TearDown()
        {
            
            if (driver != null)
            {
                driver.Quit();
                driver.Dispose();
            }
        }
    }
}