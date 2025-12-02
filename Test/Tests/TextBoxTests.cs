using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System.Threading;

namespace SeleniumDemoQA.Tests
{
    public class TextBoxTests
    {
        IWebDriver driver;

        [SetUp]
        public void Setup()
        {
            driver = new ChromeDriver();
            driver.Manage().Window.Maximize();
        }

        [Test]
        public void FillTextBoxForm()
        {
            // 1. Abrir DemoQA
            driver.Navigate().GoToUrl("https://demoqa.com/text-box");

            // 2. Completar campos
            driver.FindElement(By.Id("userName")).SendKeys("Luis Emilio");
            driver.FindElement(By.Id("userEmail")).SendKeys("test@example.com");
            driver.FindElement(By.Id("currentAddress")).SendKeys("Direccion actual");
            driver.FindElement(By.Id("permanentAddress")).SendKeys("Direccion permanente");

            // 3. Clic en Submit
            driver.FindElement(By.Id("submit")).Click();

            // 4. Validacion
            Assert.That(
                driver.FindElement(By.Id("name")).Text,
                Does.Contain("Luis Emilio")
            );

            Thread.Sleep(3000); // para ver el resultado
        }

        [TearDown]
        public void Cleanup()
        {
            driver.Quit();
        }
    }
}
