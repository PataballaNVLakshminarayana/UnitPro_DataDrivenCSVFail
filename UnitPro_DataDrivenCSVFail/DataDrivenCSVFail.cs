using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System.IO;
using System.Collections.Generic;
using NUnit.Framework;
using System.Reflection.Metadata;

namespace UnitPro_DataDrivenCSVFail
{
    [TestClass]
    public class DataDrivenCSVFail
    {
        private IWebDriver _driver;
        [TestInitialize]
        public void DriverInit()
        {
            _driver = new ChromeDriver();
            _driver.Navigate().GoToUrl("https://adactinhotelapp.com/");
            _driver.Manage().Window.Maximize();
        }
        [TestCleanup]
        public void DriverClose()
        {
            if(_driver!=null)
            {
                _driver.Quit();
                _driver = null;
            }
        }
        public static IEnumerable<object[]> GetTestData()
        {
            string _filepath = @"C:\My Directory\Automation Scripts\DataSets\User_Activity_Data.csv";
            var _testData = File.ReadAllLines(_filepath);

            // If file has no data or only header, yield break immediately.
            for (int i = 1; i < _testData.Length; i++)
            {
                
                if (string.IsNullOrWhiteSpace(_testData[i]))
                    continue;

                var _records = _testData[i].Split(',');
                if (_records.Length < 2)
                    continue;

                string _username = _records[0].Trim();
                string _password = _records[1].Trim();

                yield return new object[] { _username, _password };
            }
        }
        [TestMethod]
        [DynamicData(nameof(GetTestData),DynamicDataSourceType.Method)                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                              ]
        public void TC_DataDrivenFail(string username,string password)
        {
            _driver.FindElement(By.Id("username")).SendKeys(username);
            _driver.FindElement(By.Id("password")).SendKeys(password);
            _driver.FindElement(By.Id("login")).Click();
            string _welcometext = _driver.FindElement(By.ClassName("welcome_menu")).Text;
            Microsoft.VisualStudio.TestTools.UnitTesting.Assert.AreEqual("Welcome to Adactin Group of Hotels", _welcometext);
        }
    }
}
