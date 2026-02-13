using System;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

class Program
{
    static void Main(string[] args)
    {
        //create chrome browser instance
        IWebDriver driver= new ChromeDriver();

        // go to website 
        driver.Navigate().GoToUrl("https://www.google.com");

        //print page title
        Console.WriteLine("Page Title is: " + driver.Title);

        //wait for 10 secs so you can see browser
            System.Threading.Thread.Sleep(10000);

        // close browser 
        driver.Quit();    
    }
}
