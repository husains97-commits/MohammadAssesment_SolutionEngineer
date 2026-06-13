# MohammadAssesment
# Solution Engineer Assessment - Selenium NUnit Test Project (.NET 8)
# LambdaTest Cloud Integration

This project has been updated to run Selenium tests on the **LambdaTest cloud grid** instead of a local browser.  
LambdaTest provides cross-browser testing on 3000+ browsers and operating systems.

## Setup

 **Get Credentials**
   - Sign up at [LambdaTest](https://www.lambdatest.com).
   - Copy your **Username** and **Access Key** from the dashboard.
  
This project is a **UI test automation framework** built with:
- [.NET 8](https://dotnet.microsoft.com/)
- [NUnit](https://nunit.org/) for test execution
- [Selenium WebDriver](https://www.selenium.dev/) for browser automation
- ChromeDriver for running tests in Google Chrome

---

## Features
- Automated UI tests for Amazon product flows (iPhone & Galaxy phones).
- NUnit test framework with parallel test execution enabled.
- Page Object Model (POM) for maintainable locators.
- Reusable helper methods for waits and interactions.

---

##  Dependencies

The project uses the following NuGet packages:

- `Microsoft.NET.Test.Sdk` (17.10.0)  
- `NUnit` (4.6.1)  
- `NUnit3TestAdapter` (6.2.0)  
- `Selenium.Support` (4.44.0)  
- `Selenium.WebDriver` (4.44.0)  
- `Selenium.WebDriver.ChromeDriver` (149.0.7827.5500)  

---
SolutionEngineerAssesment/
│── bin/                        # Build output files
│── obj/                        # Intermediate build files
│── Drivers/                    # WebDriver setup (WebDriverFactory)
│── Helper/                     # Utilities (PageObject, ReusableMethod)
│── Test/                       # NUnit test classes (IphoneTest, GalaxyTest)
│── nunit.runsettings           # NUnit configuration
│── README.md                   # Documentation
│── SolutionEngineerAssesment.csproj  # Project configuration
│── SolutionEngineerAssesment.slnx    # Visual Studio solution file

  
https://github.com/husains97-commits/MohammadAssesment_SolutionEngineer.git
