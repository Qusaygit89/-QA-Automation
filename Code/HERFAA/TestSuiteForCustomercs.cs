using AventStack.ExtentReports.Reporter;
using AventStack.ExtentReports;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Text;
using OpenQA.Selenium;
using System.Collections.ObjectModel;
using HERFAA.Models;
using System.Linq;
using HERFAA;

namespace HERFAA
{
    [TestClass]
    public class TestSuiteForCustomercs 
    {
        public static ExtentHtmlReporter reporter;
        public static ExtentReports extent;

        [ClassInitialize()]
        public static void Setup(TestContext context)
        {
            reporter = new ExtentHtmlReporter(@"D:\Qusai\Report for customer\");
            extent = new ExtentReports();
            extent.AttachReporter(reporter);
        }
        [ClassCleanup()]
        public static void CleanUp()
        {
            extent.Flush();
        }
        [TestMethod]
        public void positivelogin()
        {
            ModelContext model = new ModelContext();
            var userobj = model.LoginFps.Where(y=>y.Roleid==3).ToList();// retreiving all users from database
            Random random = new Random();
            var randomUser = userobj[random.Next(0, userobj.Count)];// select one user randomly
            randomUser.Password =TestSetup.EncodeToHash("Qusay@077");
            model.Update(randomUser);
            model.SaveChanges();

            var test = extent.CreateTest("Positive Login");
            try
            {
                
                LOGINASCUSTOMER.TestLogin(randomUser.Email,randomUser.Password);
               
                IWebElement contactBtn = TestSetup.driver.FindElement(By.XPath("/html/body/header/div/div/div/div[2]/nav/ul/li[4]/a"));
                string contactText = contactBtn.GetAttribute("innerText");
                Assert.AreEqual(contactText, "CONTACT");
              
            }
            catch (Exception e)
            {
                test.Fail("there is a problem with login process");
                string path = TestSetup.takescreenshoot();
                test.AddScreenCaptureFromPath(path);
                test.Log(Status.Error, e.Message);
            }
            TestAdd();
        }


       
        public void TestAdd()
        {
            var test = extent.CreateTest("Add of the Products");

            try
            {
                AddProducts.TestAddProducts();
                    

                    test.Pass("the products have been added to cart successfully ");
                
            }
            catch (Exception e)
            {
                test.Fail("there is a problem with add of the products");
                string path = TestSetup.takescreenshoot();
                test.AddScreenCaptureFromPath(path);
                test.Log(Status.Error, e.Message);
            }
            TestpayWithBalanceSufficient();
        }


        
        public void TestpayWithBalanceSufficient()
        {
            ModelContext model = new ModelContext();
            var cardobj = model.BankvisaFps.Where(x => x.Availablebalance > 2000).ToList();// retreiving all users from database
            Random random = new Random();
            var randomcard = cardobj[random.Next(0, cardobj.Count)];

            //randomcard.Availablebalance = 10000;
            //model.Update(randomcard);
            //model.SaveChanges();

            var test = extent.CreateTest("positive pay if the balance sufficient");
            try
            {

                Pay.TestPay(randomcard.Cardholdername, randomcard.Cardnumber, randomcard.Cvv, randomcard.Expirationdate);
               


                IWebElement Payresult = TestSetup.driver.FindElement(By.CssSelector("#myModal > div > div > div.modal-body > h5"));
                string Successtext = Payresult.GetAttribute("innerText");
                if (Successtext == "The operation was performed successfully")
                {
                    test.Pass("the payment process done successfully");
                }
                else
                {
                    throw new Exception("Pay doesn't work!!");
                }
            }
            catch (Exception e)
            {
                test.Fail("there is a problem with pay for the products");
                string path = TestSetup.takescreenshoot();
                test.AddScreenCaptureFromPath(path);
                test.Log(Status.Error, e.Message);
            }
            TestSetup.BkPgCtgry();
            AddProducts.TestAddProducts();
            TestpayWithBalanceInsufficient();
        }

        
        public void TestpayWithBalanceInsufficient()
        {
            ModelContext model = new ModelContext();
            var cardobj = model.BankvisaFps.Where(x => x.Availablebalance < 10).ToList();
            Random random = new Random();
            var randomcard = cardobj[random.Next(0, cardobj.Count)];
            
            //randomcard.Availablebalance = 000;
            //model.Update(randomcard);
            //model.SaveChanges();
            var test = extent.CreateTest("negative pay if the balance insufficient");
            try
            {
                

                Pay.TestPay(randomcard.Cardholdername, randomcard.Cardnumber, randomcard.Cvv, randomcard.Expirationdate);
                

                IWebElement Payresult = TestSetup.driver.FindElement(By.XPath("/html/body/div[1]/section[2]/div/div/div/div/form/span/div/ul/li"));
                string Balancetext = Payresult.GetAttribute("innerText");
                if (Balancetext == "Transaction rejected, insufficient balance")
                {
                    
                    test.Pass("the payment process cann't work correctly with balance insufficient");
                }
                else
                {
                    throw new Exception("Pay function works successfully!!");
                }
            }
            catch (Exception e)
            {
                test.Fail("there is no a problem with pay for the products");
                string path = TestSetup.takescreenshoot();
                test.AddScreenCaptureFromPath(path);
                test.Log(Status.Error, e.Message);
            }
           
            TestpayWithIncorrectCardHolderName();
        }


        
        public  void TestpayWithIncorrectCardHolderName()
        {
            ModelContext model = new ModelContext();
            var cardobj = model.BankvisaFps.ToList();
            Random random = new Random();
            var randomcard = cardobj[random.Next(0, cardobj.Count)];
           
            randomcard.Cardholdername ="qusay#@@";
            //model.Update(randomcard);
            //model.SaveChanges();

             var test = extent.CreateTest("negative pay if the cardholdername was incorrect");
            try
            {
                //IWebElement BkBtn = TestSetup.driver.FindElement(By.XPath("/html/body/div[1]/section[2]/div/div/div/div/form/a"));
                //TestSetup.HighlightElements(BkBtn);
                //System.Threading.Thread.Sleep(3000);
                //BkBtn.Click();
                //System.Threading.Thread.Sleep(5000);

                //IWebElement ChkBtn = TestSetup.driver.FindElement(By.XPath("//*[@id=\"ShoppingCarttt\"]/div/div[2]/div[3]/a[2]"));
                //TestSetup.HighlightElements(ChkBtn);
                //System.Threading.Thread.Sleep(2000);
                //ChkBtn.SendKeys(Keys.Enter);
                //System.Threading.Thread.Sleep(2000);

                Pay.TestPay(randomcard.Cardholdername, randomcard.Cardnumber, randomcard.Cvv, randomcard.Expirationdate);
                

                IWebElement Namecard = TestSetup.driver.FindElement(By.XPath("/html/body/div[1]/section[2]/div/div/div/div/form/span/div/ul/li"));
                string Namecardtext = Namecard.GetAttribute("innerText");
                if (Namecardtext == "Card info is incorrect")
                {
                    test.Pass("the payment process cann't work correctly with incorrect cardholdername");
                }
                else
                {
                    throw new Exception("Pay function works successfully!!");
                }
            }
            catch (Exception e)
            {
                test.Fail("there is no a problem with pay for the products");
                string path = TestSetup.takescreenshoot();
                test.AddScreenCaptureFromPath(path);
                test.Log(Status.Error, e.Message);
            }
            TestpayWithEmptyCardHolderName();
        }
        
        public void TestpayWithEmptyCardHolderName()
        {
            ModelContext model = new ModelContext();
            var cardobj = model.BankvisaFps.ToList();
            Random random = new Random();
            var randomcard = cardobj[random.Next(0, cardobj.Count)];
           
            randomcard.Cardholdername = "";
            //model.Update(randomcard);
            //model.SaveChanges();

            var test = extent.CreateTest("negative pay if the cardholdername was empty");
            try
            {

                Pay.TestPay(randomcard.Cardholdername, randomcard.Cardnumber, randomcard.Cvv, randomcard.Expirationdate);


                IWebElement Paybtn = TestSetup.driver.FindElement(By.XPath("/html/body/div[1]/section[2]/div/div/div/div/form/span/div/ul/li"));
                string Paytext = Paybtn.GetAttribute("innerText");
                if (Paytext == "Card info is incorrect")
                {
                    test.Pass("the payment process cann't work correctly with empty cardholdername");
                }
                else
                {
                    throw new Exception("Pay function works successfully  with empty cardholdername!!");
                }
            }
            catch (Exception e)
            {
                test.Fail("there is no a problem with pay for the products");
                string path = TestSetup.takescreenshoot();
                test.AddScreenCaptureFromPath(path);
                test.Log(Status.Error, e.Message);
            }
            TestpayWithIncorrectCardNumber();
        }

        
        public void TestpayWithIncorrectCardNumber()
        {
            ModelContext model = new ModelContext();
            var cardobj = model.BankvisaFps.ToList();// retreiving all users from database
            Random random = new Random();
            var randomcard = cardobj[random.Next(0, cardobj.Count)];// select one user randomly
            randomcard.Cardnumber = "5555666677778333";
            //model.Update(randomcard);
            //model.SaveChanges();
            var test = extent.CreateTest("negative pay if the cardnumber was incorrect");
            try
            {

                Pay.TestPay(randomcard.Cardholdername, randomcard.Cardnumber, randomcard.Cvv, randomcard.Expirationdate);


                IWebElement Cardnumber = TestSetup.driver.FindElement(By.XPath("/html/body/div[1]/section[2]/div/div/div/div/form/span/div/ul/li"));
                string Cardnumbertext = Cardnumber.GetAttribute("innerText");
                if (Cardnumbertext == "Card info is incorrect")
                {
                    test.Pass("the payment process cann't work correctly with incorrect cardnumber");
                }
                else
                {
                    throw new Exception("Pay function works successfully!!");
                }
            }
            catch (Exception e)
            {
                test.Fail("there is no a problem with pay for the products");
                string path = TestSetup.takescreenshoot();
                test.AddScreenCaptureFromPath(path);
                test.Log(Status.Error, e.Message);
            }
            TestpayWithIncorrectCvv();
        }
        //[TestMethod]
        //public  void TestpayWithEmptyCardNumber()
        //{
        //    ModelContext model = new ModelContext();
        //    var cardobj = model.BankvisaFps.ToList();// retreiving all users from database
        //    Random random = new Random();
        //    var randomcard = cardobj[random.Next(0, cardobj.Count)];// select one user randomly
        //    string date = randomcard.Expirationdate.ToString();
        //    randomcard.Cardnumber = "";
        //    model.Update(randomcard);
        //    model.SaveChanges();
        //    var test = extent.CreateTest("negative pay if the cardnumber was empty");
        //    try
        //    {

        //        Pay.TestPay(randomcard.Cardholdername, randomcard.Cardnumber, randomcard.Cvv, date);


        //        IWebElement Paybtn = TestSetup.driver.FindElement(By.XPath("/html/body/div[1]/section[2]/div/div/div/div/form/button"));
        //        string Paytext = Paybtn.GetAttribute("innerText");
        //        if (Paytext == "Pay")
        //        {
        //            Console.WriteLine("Pay doesn't work with empty cardnumber!!");
        //            test.Pass("the payment process cann't work correctly with empty cardnumber");
        //        }
        //        else
        //        {
        //            throw new Exception("Pay function works successfully!!");
        //        }
        //    }
        //    catch (Exception e)
        //    {
        //        test.Fail("there is no a problem with pay for the products");
        //        // string path = TestSetup.TakeScreenshoot();
        //        //test.AddScreenCaptureFromPath(path);
        //        test.Log(Status.Error, e.Message);
        //    }
        //}
       
        public void TestpayWithIncorrectCvv()
        {
            ModelContext model = new ModelContext();
            var cardobj = model.BankvisaFps.ToList();// retreiving all users from database
            Random random = new Random();
            var randomcard = cardobj[random.Next(0, cardobj.Count)];// select one user randomly
            randomcard.Cvv = "109";
            //model.Update(randomcard);
            //model.SaveChanges();
            var test = extent.CreateTest("negative pay if the cvv was incorrect");
            try
            {

                Pay.TestPay(randomcard.Cardholdername, randomcard.Cardnumber, randomcard.Cvv, randomcard.Expirationdate);


                IWebElement Cvvnumber = TestSetup.driver.FindElement(By.XPath("/html/body/div[1]/section[2]/div/div/div/div/form/span/div/ul/li"));
                string Cvvnumbertext = Cvvnumber.GetAttribute("innerText");
                if (Cvvnumbertext == "Card info is incorrect")
                {
                    
                    test.Pass("the payment process cann't work correctly with incorrect cvv");
                }
                else
                {
                    throw new Exception("Pay function works successfully!!");
                }
            }
            catch (Exception e)
            {
                test.Fail("there is no a problem with pay for the products");
                string path = TestSetup.takescreenshoot();
                test.AddScreenCaptureFromPath(path);
                test.Log(Status.Error, e.Message);
            }
            LgtBtn();
        }
        public void LgtBtn()
        {
            var test = extent.CreateTest("Log Out");

            try
            {
                TestSetup.Logout();
                IWebElement homePage = TestSetup.driver.FindElement(By.XPath("/html/body/header/div/div/div/div[2]/nav/ul/li[3]/a"));
                string text = homePage.GetAttribute("innerText");
                Assert.AreEqual(text, "ABOUT");

                test.Pass("Logout work correctly");
            }
            catch (Exception e)
            {

                test.Fail("Logout not working correctly");
                string path = TestSetup.takescreenshoot();
                test.AddScreenCaptureFromPath(path);
                test.Log(Status.Error, e.Message);
            }
        }
            //[TestMethod]
            //public  void TestpayWithEmptyCvv()
            //{
            //    ModelContext model = new ModelContext();
            //    var cardobj = model.BankvisaFps.ToList();// retreiving all users from database
            //    Random random = new Random();
            //    var randomcard = cardobj[random.Next(0, cardobj.Count)];// select one user randomly
            //    string date = randomcard.Expirationdate.ToString();
            //    randomcard.Cvv = "";
            //    model.Update(randomcard);
            //    model.SaveChanges();
            //    var test = extent.CreateTest("negative pay if the cvv was empty");
            //    try
            //    {

            //        Pay.TestPay(randomcard.Cardholdername, randomcard.Cardnumber, randomcard.Cvv, date);


            //        IWebElement Cvvnumber = TestSetup.driver.FindElement(By.XPath("/html/body/div[1]/section[2]/div/div/div/div/form/button"));
            //        string Cvvnumbertext = Cvvnumber.GetAttribute("innerText");
            //        if (Cvvnumbertext == "Pay")
            //        {
            //            Console.WriteLine("Pay doesn't work with empty cvv!!");
            //            test.Pass("the payment process cann't work correctly with empty cvv");
            //        }
            //        else
            //        {
            //            throw new Exception("Pay function works successfully!!");
            //        }
            //    }
            //    catch (Exception e)
            //    {
            //        test.Fail("there is no a problem with pay for the products");
            //        // string path = TestSetup.TakeScreenshoot();
            //        //test.AddScreenCaptureFromPath(path);
            //        test.Log(Status.Error, e.Message);
            //    }
            //}

            //[TestMethod]
            //public  void TestpayWithIncorrectExpire()
            //{
            //    ModelContext model = new ModelContext();
            //    var cardobj = model.BankvisaFps.ToList();// retreiving all users from database
            //    Random random = new Random();
            //    var randomcard = cardobj[random.Next(0, cardobj.Count)];// select one user randomly
            //    string date = randomcard.Expirationdate.ToString();
            //   date ="feb - 4444";
            //    model.Update(randomcard);
            //    model.SaveChanges();
            //    var test = extent.CreateTest("negative pay if the expire was incorrect");
            //    try
            //    {

            //        Pay.TestPay(randomcard.Cardholdername, randomcard.Cardnumber, randomcard.Cvv,date);


            //        IWebElement Expire = TestSetup.driver.FindElement(By.XPath("/html/body/div[1]/section[2]/div/div/div/div/form/span/div/ul/li"));
            //        string Expiretext = Expire.GetAttribute("innerText");
            //        if (Expiretext == "Card info is incorrect")
            //        {
            //            Console.WriteLine("Pay doesn't work!!");
            //            test.Pass("the payment process cann't work correctly with incorrect expire");
            //        }
            //        else
            //        {
            //            throw new Exception("Pay function works successfully!!");
            //        }
            //    }
            //    catch (Exception e)
            //    {
            //        test.Fail("there is no a problem with pay for the products");
            //        // string path = TestSetup.TakeScreenshoot();
            //        //test.AddScreenCaptureFromPath(path);
            //        test.Log(Status.Error, e.Message);
            //    }
            //}

            //public void TestpayWithEmptyExpire()
            //{
            //    ModelContext model = new ModelContext();
            //    var cardobj = model.BankvisaFps.ToList();// retreiving all users from database
            //    Random random = new Random();
            //    var randomcard = cardobj[random.Next(0, cardobj.Count)];// select one user randomly

            //    var date = randomcard.Expirationdate = "";
            //    //model.Update(randomcard);
            //    //model.SaveChanges();
            //    var test = extent.CreateTest("negative pay if the expire was empty");
            //    try
            //    {

            //        Pay.TestPay(randomcard.Cardholdername, randomcard.Cardnumber, randomcard.Cvv, randomcard.Expirationdate);


            //        IWebElement Paybtn = TestSetup.driver.FindElement(By.XPath("/html/body/div[1]/section[2]/div/div/div/div/form/span/div/ul/li"));
            //        string Paytext = Paybtn.GetAttribute("innerText");
            //        if (Paytext == "Card info is incorrect")
            //        {
            //            test.Pass("the payment process cann't work correctly with empty expire");
            //        }
            //        else
            //        {
            //            throw new Exception("Pay function works successfully!!");
            //        }
            //    }
            //    catch (Exception e)
            //    {
            //        test.Fail("there is no a problem with pay for the products");
            //        string path = TestSetup.takescreenshoot();
            //        test.AddScreenCaptureFromPath(path);
            //        test.Log(Status.Error, e.Message);
            //    }
            //}
        }
}
 