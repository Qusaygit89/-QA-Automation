using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using System.IO;
using System.Security.Cryptography;
using static System.Net.Mime.MediaTypeNames;

namespace HERFAA 
{
    public class TestSetup
    {
        public static IWebDriver driver = new ChromeDriver();// instance from web driver
        public static string url = "https://localhost:44349/";// url of project

        public static void NavigateToUrl()
        {
            //driver.Manage().Timeouts().PageLoad = TimeSpan.FromSeconds(180);
            driver.Navigate().GoToUrl(url);// navigate to sent url
            //driver.Manage().Timeouts().PageLoad = TimeSpan.FromSeconds(180);
            driver.Manage().Window.Size = new Size(1500, 800);// to see the run of scripts
            
        }
        public static void HighlightElements(IWebElement element)
        {
            IJavaScriptExecutor executor = (IJavaScriptExecutor)driver;
            executor.ExecuteScript("arguments[0].setAttribute('style','background:blue !important')", element);
            System.Threading.Thread.Sleep(2000);
            executor.ExecuteScript("arguments[0].setAttribute('style','border:solid 1px white !important')", element);
        }


        public static int imageid = 0;
        public static string takescreenshoot()
        {
            ITakesScreenshot ts = (ITakesScreenshot)driver;
            Screenshot screenshot = ts.GetScreenshot();
            string path = @"D:\Qusai\Qusay screenShot";
            string fullPath = Path.Combine(path + "/Image" + imageid + ".png");
            screenshot.SaveAsFile(fullPath, ScreenshotImageFormat.Png);
            imageid++;
            return fullPath;
        }
        public static string EncodeToHash(string input)
        {
            string passHash = string.Empty;
            MD5 hash = MD5.Create();
            byte[] data = hash.ComputeHash(Encoding.Default.GetBytes(input));
            StringBuilder sb = new StringBuilder();
            foreach (byte b in data) { sb.Append(b.ToString()); }
            passHash = sb.ToString();
            return passHash;
        }
        public static void Logout()
        {
            IWebElement PrfBtn = TestSetup.driver.FindElement(By.XPath("//*[@id=\"dropdownMenuButton\"]/a"));
            TestSetup.HighlightElements(PrfBtn);
            PrfBtn.Click();

            IWebElement LgtBtn = TestSetup.driver.FindElement(By.XPath("//*[@id=\"dropdownaa\"]/div/a[3]"));
            TestSetup.HighlightElements(LgtBtn);
            LgtBtn.Click();
        }

        public static void BkPgCtgry()
        {
            IWebElement CslBtn = TestSetup.driver.FindElement(By.XPath("//*[@id=\"myModal\"]/div/div/div[3]/button"));
            TestSetup.HighlightElements(CslBtn);
            System.Threading.Thread.Sleep(3000);
            CslBtn.Click();
            System.Threading.Thread.Sleep(5000);

            IWebElement BkBtn = TestSetup.driver.FindElement(By.CssSelector("#ShoppingCarttt > div > div.card-body > div.float-right > a"));
            TestSetup.HighlightElements(BkBtn);
            System.Threading.Thread.Sleep(2000);
            BkBtn.SendKeys(Keys.Enter);
            System.Threading.Thread.Sleep(2000);
        }
    }
}