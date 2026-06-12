using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SolutionEngineerAssesment.Helper
{
    public class PageObject
    {
        public static string URL = "https://www.amazon.in/";
        public static string AddToCartButton = "/html/body/div[1]/div[1]/div/div[10]/div[9]/div/div[1]/div/div[1]/div/div/div[2]/div/div[2]/div/form/div/div/div[17]/div[1]/span/span/span/input";
        public static string GalaxyAddToCartButton = "/html/body/div[1]/div[1]/div[2]/div[5]/div[1]/div[7]/div/div[1]/div/div[1]/div/div/div[2]/div/div[2]/div/form/div/div/div[17]/div[1]/span/span/span/input";
        public static string ItemSearchBox = "//input[@id='twotabsearchtextbox']";
        public static string NavigateToSearchButton = "//input[@id='nav-search-submit-button']";
        public static string Iphone16 = "//div[@data-component-type='s-search-result']//h2//span[text()='iPhone 16 Plus 256 GB: 5G Mobile Phone with Camera Control, A18 Chip and a Big Boost in Battery Life. Works with AirPods; Black']";
        public static string IPrice = "//*[@id=\"corePriceDisplay_desktop_feature_div\"]/div[1]/span[2]/span[2]/span[2]";
        public static string IphoneModel = "iPhone 16 Plus 256 GB: 5G Mobile Phone with Camera Control, A18 Chip and a Big Boost in Battery Life. Works with AirPods; Black";
        public static string GalaxyModel = "Samsung Galaxy S26 Ultra 5G (White, 12GB RAM, 256GB Storage) with Built-in Privacy Display, AI Phone, Photo Assist, Creative Studio, 200MP Camera, 5000mAh Battery and Snapdragon 8 Elite Gen 5";
        public static string Galaxy26Ultra = "//div[@data-component-type='s-search-result']//h2[1]//span[text()='Galaxy S26 Ultra 5G (Cobalt Violet, 12GB RAM, 256GB Storage) with Built-in Privacy Display, AI Phone, Photo Assist, Creative Studio, 200MP Camera, 5000mAh Battery and Snapdragon 8 Elite Gen 5']";
        public static string Gprice = "//*[@id=\"corePriceDisplay_desktop_feature_div\"]/div[1]/span[3]/span[2]/span[2]";
    }
}
////*[@id="66146120-ce2a-4178-8799-643d9a5b9cca"]/div/div/div/div/span/div/div/div/div[2]/div/div/div[1]/a/h2/span/text()
