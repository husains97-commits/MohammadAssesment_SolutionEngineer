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
        public static string AddToCartButton = "(//input[@id='add-to-cart-button' and @name='submit.add-to-cart'])[2]";
        public static string GalaxyAddToCartButton = "(//input[@id='add-to-cart-button' and @name='submit.add-to-cart'])[2]";
        public static string ItemSearchBox = "//input[@id='twotabsearchtextbox']";
        public static string NavigateToSearchButton = "//input[@id='nav-search-submit-button']";
        public static string Iphone16 = "//div[@data-component-type='s-search-result']//h2//span[text()='iPhone 16 Plus 256 GB: 5G Mobile Phone with Camera Control, A18 Chip and a Big Boost in Battery Life. Works with AirPods; White']";
        public static string IPrice = "//*[@id=\"corePriceDisplay_desktop_feature_div\"]/div[1]/span[3]/span[2]/span[2]";
        public static string IphoneModel = "iPhone 16 Plus 256 GB: 5G Mobile Phone with Camera Control, A18 Chip and a Big Boost in Battery Life. Works with AirPods; White";
        public static string GalaxyModel = "Samsung Galaxy S26 Ultra 5G (White, 12GB RAM, 256GB Storage) with Built-in Privacy Display, AI Phone, Photo Assist, Creative Studio, 200MP Camera, 5000mAh Battery and Snapdragon 8 Elite Gen 5";
        public static string Galaxy26Ultra = "//div[@data-component-type='s-search-result']//h2[1]//span[text()='Galaxy S26 Ultra 5G (Cobalt Violet, 12GB RAM, 256GB Storage) with Built-in Privacy Display, AI Phone, Photo Assist, Creative Studio, 200MP Camera, 5000mAh Battery and Snapdragon 8 Elite Gen 5']";
        public static string Gprice = "//*[@id=\"corePriceDisplay_desktop_feature_div\"]/div[1]/span[3]/span[2]/span[2]";
    }
}
