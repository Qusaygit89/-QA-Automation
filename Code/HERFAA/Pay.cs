using HERFAA;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Text;


namespace HERFAA
{
    [TestClass]
    public class Pay
    {
        public static void TestPay(string name,string number,string cv, DateTime date)
        {
           

            IWebElement cardholdersname = TestSetup.driver.FindElement(By.Name("cardholderame"));
            TestSetup.HighlightElements(cardholdersname);
            cardholdersname.SendKeys(name);
            System.Threading.Thread.Sleep(2000);

            IWebElement cardnumber = TestSetup.driver.FindElement(By.Name("cardNumber"));
            TestSetup.HighlightElements(cardnumber);
            cardnumber.SendKeys(number);
            System.Threading.Thread.Sleep(2000);


            IWebElement cvv = TestSetup.driver.FindElement(By.Name("cvv"));
            TestSetup.HighlightElements(cvv);
            cvv.SendKeys(cv);
            System.Threading.Thread.Sleep(2000);


            IWebElement expire = TestSetup.driver.FindElement(By.Name("expire"));
            TestSetup.HighlightElements(expire);
            expire.SendKeys(date.ToString("MM"));
            expire.SendKeys(Keys.Tab);
            expire.SendKeys(date.ToString("yyyy"));

            System.Threading.Thread.Sleep(2000);


            IWebElement pay = TestSetup.driver.FindElement(By.XPath("/html/body/div[1]/section[2]/div/div/div/div/form/button"));
            TestSetup.HighlightElements(pay);
             pay.Click();
            System.Threading.Thread.Sleep(2000);
        }
    }
}
