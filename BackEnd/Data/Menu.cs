using BackEnd.Models;

namespace BackEnd.Repository
{
    public class Menu
    {
        public static List<MenuItem> MenuItems = new()
        {
            // 🍕 PIZZAS
            new() { ItemId=1, RestaurantId=1001, Title="Margherita Pizza", Price=199, Description="Classic cheese pizza", Image="margherita.jpg"},
            new() { ItemId=2, RestaurantId=1001, Title="Farmhouse Pizza", Price=299, Description="Loaded with veggies", Image="farmhouse.jpg"},
            new() { ItemId=3, RestaurantId=1001, Title="Pepperoni Pizza", Price=349, Description="Pepperoni & cheese", Image="pepperoni.jpg"},
            new() { ItemId=4, RestaurantId=1001, Title="Paneer Tikka Pizza", Price=319, Description="Paneer topping pizza", Image="paneer.jpg"},
            new() { ItemId=5, RestaurantId=1001, Title="BBQ Chicken Pizza", Price=369, Description="BBQ chicken pizza", Image="bbq.jpg"},
            new() { ItemId=6, RestaurantId=1001, Title="Cheese Burst Pizza", Price=349, Description="Extra cheese loaded", Image="cheeseburst.jpg"},

            // 🍔 BURGERS
            new() { ItemId=7, RestaurantId=1002, Title="Veg Burger", Price=129, Description="Veg patty burger", Image="veg_burger.jpg"},
            new() { ItemId=8, RestaurantId=1002, Title="Cheese Burger", Price=159, Description="Cheese filled burger", Image="cheese_burger.jpg"},
            new() { ItemId=9, RestaurantId=1002, Title="Chicken Burger", Price=179, Description="Grilled chicken burger", Image="chicken_burger.jpg"},
            new() { ItemId=10, RestaurantId=1002, Title="Double Patty Burger", Price=219, Description="Double patty burger", Image="double_burger.jpg"},
            new() { ItemId=11, RestaurantId=1002, Title="Mexican Burger", Price=189, Description="Spicy mexican burger", Image="mexican.jpg"},
            new() { ItemId=12, RestaurantId=1002, Title="BBQ Burger", Price=199, Description="BBQ flavored burger", Image="bbq_burger.jpg"},

            // 🍟 SIDES
            new() { ItemId=13, RestaurantId=1003, Title="French Fries", Price=99, Description="Crispy fries", Image="fries.jpg"},
            new() { ItemId=14, RestaurantId=1003, Title="Peri Peri Fries", Price=129, Description="Spicy fries", Image="peri_fries.jpg"},
            new() { ItemId=15, RestaurantId=1003, Title="Cheesy Fries", Price=149, Description="Cheese fries", Image="cheesy_fries.jpg"},
            new() { ItemId=16, RestaurantId=1003, Title="Garlic Bread", Price=139, Description="Garlic bread", Image="garlic.jpg"},
            new() { ItemId=17, RestaurantId=1003, Title="Cheese Garlic Bread", Price=159, Description="Cheesy garlic bread", Image="cheese_garlic.jpg"},

            // 🥤 SHAKES & DRINKS
            new() { ItemId=18, RestaurantId=1004, Title="Chocolate Shake", Price=149, Description="Chocolate shake", Image="choco.jpg"},
            new() { ItemId=19, RestaurantId=1004, Title="Strawberry Shake", Price=139, Description="Strawberry shake", Image="strawberry.jpg"},
            new() { ItemId=21, RestaurantId=1004, Title="Oreo Shake", Price=169, Description="Oreo shake", Image="oreo.jpg"},
            new() { ItemId=22, RestaurantId=1004, Title="Cold Coffee", Price=159, Description="Cold coffee", Image="coffee.jpg"},

            // 🍜 EXTRA
            new() { ItemId=28, RestaurantId=1006, Title="Hakka Noodles", Price=179, Description="Veg noodles", Image="noodles.jpg"},
            new() { ItemId=29, RestaurantId=1006, Title="Fried Rice", Price=169, Description="Veg fried rice", Image="rice.jpg"},
            new() { ItemId=30, RestaurantId=1006, Title="Manchurian", Price=189, Description="Veg manchurian", Image="manchurian.jpg"},
        };

        public static List<MenuItem> NewAdditions =>
            MenuItems.Where(x =>
                x.ItemId == 3 ||
                x.ItemId == 6 ||
                x.ItemId == 12 ||
                x.ItemId == 18 ||
                x.ItemId == 28
            ).ToList();

        public static List<MenuItem> Combos = new()
        {
            new() { ItemId=201, RestaurantId=3001, Title="Burger + Fries + Coke", Price=249, Description="Classic combo", Image="combo1.jpg"},
            new() { ItemId=202, RestaurantId=3001, Title="Pizza + Garlic Bread", Price=329, Description="Pizza combo", Image="combo2.jpg"},
            new() { ItemId=203, RestaurantId=3001, Title="Chicken Burger + Nuggets + Fries", Price=299, Description="Chicken combo", Image="combo3.jpg"},
            new() { ItemId=204, RestaurantId=3001, Title="Veg Burger + Shake", Price=239, Description="Veg delight combo", Image="combo4.jpg"},
            new() { ItemId=205, RestaurantId=3001, Title="Paneer Pizza + Drink", Price=349, Description="Paneer combo", Image="combo5.jpg"},

            new() { ItemId=206, RestaurantId=3001, Title="Fries + Shake", Price=279, Description="Wrap combo", Image="combo6.jpg"},
            new() { ItemId=207, RestaurantId=3001, Title="2 Burgers + Fries", Price=299, Description="Double burger combo", Image="combo7.jpg"},
            new() { ItemId=208, RestaurantId=3001, Title="Pizza + Wings + Coke", Price=399, Description="Party combo", Image="combo8.jpg"},
            new() { ItemId=209, RestaurantId=3001, Title="Nuggets + Shake + Fries", Price=259, Description="Snack combo", Image="combo9.jpg"},
            new() { ItemId=210, RestaurantId=3001, Title="Family Pizza Combo", Price=499, Description="Large pizza + sides", Image="combo10.jpg"},
        };



    }
}
