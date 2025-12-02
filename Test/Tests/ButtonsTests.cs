using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Interactions;
using System.Threading;

namespace SeleniumDemoQA.Tests
{
    public class ButtonsTests
    {
        IWebDriver driver;
        Actions actions;

        [SetUp]
        public void Setup()
        {
            driver = new ChromeDriver();
            driver.Manage().Window.Maximize();
            actions = new Actions(driver);
        }

        [Test]
        public void ClickButtons()
        {
            driver.Navigate().GoToUrl("https://demoqa.com/buttons");

            // 👇 Botón de doble clic
            var doubleClickBtn = driver.FindElement(By.Id("doubleClickBtn"));
            actions.DoubleClick(doubleClickBtn).Perform();

            Assert.That(
                driver.FindElement(By.Id("doubleClickMessage")).Text,
                Does.Contain("double click")
            );

            //👇 Botón clic derecho
            var rightClickBtn = driver.FindElement(By.Id("rightClickBtn"));
            actions.ContextClick(rightClickBtn).Perform();

            Assert.That(
                driver.FindElement(By.Id("rightClickMessage")).Text,
                Does.Contain("right click")
            );

            //👇 Botón clic simple
            var clickMeBtn = driver.FindElement(By.XPath("//button[text()='Click Me']"));
            clickMeBtn.Click();

            Assert.That(
                driver.FindElement(By.Id("dynamicClickMessage")).Text,
                Does.Contain("dynamic click")
            );

            Thread.Sleep(3000);
        }

        [TearDown]
        public void Cleanup()
        {
            driver.Quit();
        }
    }
}
