using HERFAA;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Text;

namespace HERFAA 
{
    [TestClass]
    public class LOGINASCUSTOMER
    {
        public static void TestLogin(string email, String pass)
        {
            TestSetup.NavigateToUrl();
            IWebElement LoginBtn = TestSetup.driver.FindElement(By.XPath("//div//a[.='Login']"));
            TestSetup.HighlightElements(LoginBtn);
            System.Threading.Thread.Sleep(2000);
            LoginBtn.Click();
            System.Threading.Thread.Sleep(2000);

            IWebElement Email = TestSetup.driver.FindElement(By.XPath("//*[@id=\"Email\"]"));
            TestSetup.HighlightElements(Email);
            Email.SendKeys(email);
            System.Threading.Thread.Sleep(2000);

            IWebElement Password = TestSetup.driver.FindElement(By.XPath("//*[@id=\"myPass1\"]"));
            TestSetup.HighlightElements(Password);
            Password.SendKeys("Qusay@077");
            System.Threading.Thread.Sleep(2000);


            IWebElement LoginBtnn = TestSetup.driver.FindElement(By.XPath("/html/body/section/div/div/div[2]/form/div[6]/button"));
            TestSetup.HighlightElements(LoginBtnn);
            System.Threading.Thread.Sleep(2000);
            LoginBtnn.Click();
            System.Threading.Thread.Sleep(4000);
        }
        
    }
}
