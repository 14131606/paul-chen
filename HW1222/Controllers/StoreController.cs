using Microsoft.AspNetCore.Mvc;
using HW1222.Models;

namespace HW1222.Controllers
{
    public class StoreController : Controller
    {
        public ActionResult Index()
        {
            var genres = new List<Genre> {
                new Genre{Name="專輯",EnglishName="Album",KoreanName="앨범" },
                new Genre{Name="手燈",EnglishName="Lightstick",KoreanName="응원봉" },
                new Genre{Name="小卡",EnglishName="Photocard",KoreanName="포토카드" },
                new Genre{Name="官方服飾",EnglishName="Apparel",KoreanName="공식 의류" },
                new Genre{Name="娃娃／吊飾",EnglishName="Doll / Keyring",KoreanName="인형 / 키링" }
            };
            return View(genres);
        }
        public ActionResult Browse(string genre)
        {
            var genreModel = new Genre { Name = genre };
            return View(genreModel);
        }
        public ActionResult Details(int id)
        {
            var album = new Album { Title = "Album" + id };
            return View(album);
        }
    }
}
