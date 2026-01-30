using BackEnd.Models;

namespace BackEnd.Repository
{
    public interface IMenuRepository
    {
        List<MenuItem> GetMenu();
        List<MenuItem> GetLatest();
        List<MenuItem> GetCombos();
        List<MenuItem> SearchMenu(string query);
    }
}
