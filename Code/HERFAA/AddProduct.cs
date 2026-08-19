using HERFAA;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Text;


namespace HERFAA
{
    [TestClass]
    public class AddProducts
    {
        public static void TestAddProducts()
        {
           
            IWebElement CategoryBtn = TestSetup.driver.FindElement(By.XPath("/html/body/header/div/div/div/div[2]/nav/ul/li[2]/a"));
            TestSetup.HighlightElements(CategoryBtn);
            System.Threading.Thread.Sleep(2000);
            CategoryBtn.Click();
            System.Threading.Thread.Sleep(2000);


            IWebElement Add1Btn = TestSetup.driver.FindElement(By.XPath("/html/body/div[1]/div[2]/div/div/div[1]/div/div[2]/div[1]/form/button/p/i"));
            TestSetup.HighlightElements(Add1Btn);
            System.Threading.Thread.Sleep(2000);
            Add1Btn.Click();
            System.Threading.Thread.Sleep(2000);

            IWebElement Add2Btn = TestSetup.driver.FindElement(By.XPath("/html/body/div[1]/div[2]/div/div/div[2]/div/div[2]/div[1]/form/button/p/i"));
            TestSetup.HighlightElements(Add2Btn);
            System.Threading.Thread.Sleep(2000);
            Add2Btn.Click();
            System.Threading.Thread.Sleep(2000);

            IWebElement card = TestSetup.driver.FindElement(By.XPath("/html/body/header/div/div/div/div[3]/ul/li/a/i"));
            TestSetup.HighlightElements(card);
            System.Threading.Thread.Sleep(2000);
            card.Click();
            System.Threading.Thread.Sleep(2000);

            IWebElement Checkout = TestSetup.driver.FindElement(By.XPath("//*[@id=\"ShoppingCarttt\"]/div/div[2]/div[3]/a[2]"));
            TestSetup.HighlightElements(Checkout);
            System.Threading.Thread.Sleep(2000);
            Checkout.SendKeys(Keys.Enter);
            System.Threading.Thread.Sleep(5000);

        }
      
    }
}
