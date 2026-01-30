using BackEnd.Repository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BackEnd.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MenuController : ControllerBase
    {
        private readonly IMenuRepository _menuRepository;

        public MenuController(IMenuRepository menuRepository)
        {
            _menuRepository = menuRepository;
        }

        [HttpGet]
        public IActionResult GetMenu()
        {
            var menuData = _menuRepository.GetMenu();
            return Ok(menuData);
        }

        [HttpGet("getCombo")]
        public IActionResult GetCombos()
        {
            var comboData = _menuRepository.GetCombos();
            return Ok(comboData);
        }

        [HttpGet("getLatest")]
        public IActionResult GetItems()
        {
            var latestItems = _menuRepository.GetLatest();
            return Ok(latestItems);
        }

        [HttpGet("search")]
        public IActionResult Search(string query)
        {
            var results = _menuRepository.SearchMenu(query);
            if (results.Count == 0)
            {
                return NotFound();
            }

            return Ok(results);
        }
    }
}
