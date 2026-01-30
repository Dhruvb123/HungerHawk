using BackEnd.Models;

namespace BackEnd.Repository
{
    public class MenuRepository : IMenuRepository
    {
        public List<MenuItem> GetMenu() => Menu.MenuItems;

        public List<MenuItem> GetLatest() => Menu.NewAdditions;

        public List<MenuItem> GetCombos() => Menu.Combos;

        public List<MenuItem> SearchMenu(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
                return new List<MenuItem>();

            query = query.ToLower().Trim();

            var allItems = Menu.MenuItems.Concat(Menu.Combos);

            return allItems
                .Where(x => x.Title.ToLower().Split(' ',StringSplitOptions.RemoveEmptyEntries).Any(word =>word.Contains(query)) ||
                            x.Description.ToLower().Split(' ', StringSplitOptions.RemoveEmptyEntries).Any(word => word.Contains(query)))
                .ToList();
        }
    }
}
