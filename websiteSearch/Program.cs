using System;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

class Website
{
    static void Main(string[] args)
    {
        EAWebsiteTest();
    }

    public static void EAWebsiteTest()
    {
        // 1. create instance of webdriver
        IWebDriver driver = new ChromeDriver();

        // 2. navigate to url
        driver.Navigate().GoToUrl("http://eaapp.somee.com/");

        // 3. find and click login link
         driver.FindElement(By.Id("loginLink")).Click();

        // 5. Find the username text box 
        driver.FindElement(By.Name("UserName")).SendKeys("Arya");

        //7. Find the password box 
       driver.FindElement(By.Name("Password")).SendKeys("wrongpass");


        //9. Finding Login submit button 
        driver.FindElement(By.Id("loginIn")).Click();

    
        System.Threading.Thread.Sleep(2000);

        //11. Assertion - verifying unauthorized users

        if (driver.PageSource.Contains("Invalid"))
        {
            Console.WriteLine("✅ PASS — Unregistered user cannot login");
        }
        else
        {
          Console.WriteLine("❌ FAIL — Unexpected login behavior");
        }
         
    }
}
