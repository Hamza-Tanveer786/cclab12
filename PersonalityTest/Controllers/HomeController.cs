using System.Collections.Generic;
using System.Web.Mvc;
using PersonalityTest.Models;

namespace PersonalityTest.Controllers
{
    public class HomeController : Controller
    {
        private static readonly Dictionary<string, PersonalityResult> PersonalityMap =
            new Dictionary<string, PersonalityResult>
        {
            {
    "lion", new PersonalityResult
    {
        SelectedImage = "lion",
        PersonalityType = "The Leader",
        Description = "You are confident, courageous, and natural-born leader. You protect those you love and face challenges head-on.",
        Traits = "Brave|Confident|Loyal|Strong",
        ColorCode = "#d4a373"
    }
},
{
    "jaguar", new PersonalityResult
    {
        SelectedImage = "jaguar",
        PersonalityType = "The Guardian",
        Description = "You are mysterious, powerful, and fiercely protective. You move with purpose and strike with precision.",
        Traits = "Powerful|Mysterious|Protective|Strategic",
        ColorCode = "#e9c46a"
    }
},
{
    "elephant", new PersonalityResult
    {
        SelectedImage = "elephant",
        PersonalityType = "The Sage",
        Description = "You are wise, patient, and deeply connected to family and community. You never forget what truly matters.",
        Traits = "Wise|Patient|Loyal|Nurturing",
        ColorCode = "#6c757d"
    }
},
{
    "panther", new PersonalityResult
    {
        SelectedImage = "panther",
        PersonalityType = "The Shadow",
        Description = "You are graceful, elusive, and comfortable in the darkness. You see what others miss.",
        Traits = "Graceful|Mysterious|Independent|Calm",
        ColorCode = "#212529"
    }
},
{
    "leopard", new PersonalityResult
    {
        SelectedImage = "leopard",
        PersonalityType = "The Adaptor",
        Description = "You are versatile, resourceful, and thrive in any environment. You know when to blend in and when to stand out.",
        Traits = "Adaptable|Resourceful|Agile|Clever",
        ColorCode = "#e76f51"
    }
},
{
    "cheetah", new PersonalityResult
    {
        SelectedImage = "cheetah",
        PersonalityType = "The Sprinter",
        Description = "You are fast-paced, ambitious, and chase your goals with unmatched intensity. You live life in the fast lane.",
        Traits = "Fast|Ambitious|Focused|Energetic",
        ColorCode = "#e9c46a"
    }
}
        };

        public ActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public ActionResult GetResult(string selectedImage)
        {
            if (string.IsNullOrEmpty(selectedImage) || !PersonalityMap.ContainsKey(selectedImage))
            {
                ViewBag.Error = "Please select an image to reveal your personality!";
                return View("Index");
            }

            PersonalityResult result = PersonalityMap[selectedImage];
            return View("Result", result);
        }
    }
}