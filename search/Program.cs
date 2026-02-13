using System;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

class Searching
{
    static void Main(string[] args)
    {
        IWebDriver driver = new ChromeDriver();

        driver.Navigate().GoToUrl("https://duckduckgo.com");

        System.Threading.Thread.Sleep(2000);

        IWebElement searchBox = driver.FindElement(By.Name("q"));
        searchBox.SendKeys("Pune");

        searchBox.SendKeys(Keys.Enter);

        System.Threading.Thread.Sleep(10000);

        driver.Quit();
    }
}
