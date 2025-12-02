using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System.Threading;

namespace SeleniumDemoQA.Tests
{
    public class WebTablesTests
    {
        IWebDriver driver;

        [SetUp]
        public void Setup()
        {
            driver = new ChromeDriver();
            driver.Manage().Window.Maximize();
        }

        [Test]
        public void CreateEditDeleteRecord()
        {
            driver.Navigate().GoToUrl("https://demoqa.com/webtables");

            // =======================
            // 1) CREAR NUEVO REGISTRO
            // =======================

            driver.FindElement(By.Id("addNewRecordButton")).Click();
            driver.FindElement(By.Id("firstName")).SendKeys("Luis");
            driver.FindElement(By.Id("lastName")).SendKeys("Gomez");
            driver.FindElement(By.Id("userEmail")).SendKeys("lgomez@example.com");
            driver.FindElement(By.Id("age")).SendKeys("22");
            driver.FindElement(By.Id("salary")).SendKeys("50000");
            driver.FindElement(By.Id("department")).SendKeys("QA");
            driver.FindElement(By.Id("submit")).Click();

            // Validación: comprobar que aparece en la tabla
            Assert.That(
                driver.FindElement(By.XPath("//div[contains(text(),'Luis')]")).Text,
                Does.Contain("Luis")
            );

            // =======================
            // 2) EDITAR REGISTRO
            // =======================

            driver.FindElement(By.XPath("//span[@title='Edit']")).Click();
            var departmentInput = driver.FindElement(By.Id("department"));
            departmentInput.Clear();
            departmentInput.SendKeys("Automation");
            driver.FindElement(By.Id("submit")).Click();

            // Validación
            Assert.That(
                driver.FindElement(By.XPath("//div[contains(text(),'Automation')]")).Text,
                Does.Contain("Automation")
            );

            // =======================
            // 3) ELIMINAR REGISTRO
            // =======================

            driver.FindElement(By.XPath("//span[@title='Delete']")).Click();

            Thread.Sleep(2000);

            // Validación (Luis ya no existe)
            var rows = driver.FindElements(By.XPath("//div[@class='rt-tr-group']"));
            bool foundLuis = false;

            foreach (var row in rows)
            {
                if (row.Text.Contains("Luis"))
                    foundLuis = true;
            }

            Assert.IsFalse(foundLuis);

            Thread.Sleep(2000);
        }

        [TearDown]
        public void Cleanup()
        {
            driver.Quit();
        }
    }
}
