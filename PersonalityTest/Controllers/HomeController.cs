using System.Collections.Generic;
using System.Web.Mvc;
using PersonalityTest.Models;

namespace PersonalityTest.Controllers
{
    public class HomeController : Controller
    {
        // Maps each image choice to a personality profile
        private static readonly Dictionary<string, PersonalityResult> PersonalityMap =
            new Dictionary<string, PersonalityResult>
        {
            {
                "forest", new PersonalityResult
                {
                    SelectedImage  = "forest",
                    PersonalityType = "The Explorer",
                    Description    = "You are naturally curious, adventurous, and love discovering new things. "
                                   + "You thrive in open environments and are always seeking growth.",
                    Traits         = "Curious | Adventurous | Open-minded | Independent",
                    ColorCode      = "#2d6a4f"
                }
            },
            {
                "ocean", new PersonalityResult
                {
                    SelectedImage  = "ocean",
                    PersonalityType = "The Dreamer",
                    Description    = "You are imaginative, calm, and deeply intuitive. "
                                   + "You often see beyond the surface and feel emotions deeply.",
                    Traits         = "Creative | Empathetic | Intuitive | Reflective",
                    ColorCode      = "#1a6e8e"
                }
            },
            {
                "city", new PersonalityResult
                {
                    SelectedImage  = "city",
                    PersonalityType = "The Achiever",
                    Description    = "You are driven, ambitious, and thrive in fast-paced environments. "
                                   + "You are goal-oriented and excel at turning ideas into reality.",
                    Traits         = "Ambitious | Strategic | Energetic | Leader",
                    ColorCode      = "#e76f51"
                }
            },
            {
                "mountains", new PersonalityResult
                {
                    SelectedImage  = "mountains",
                    PersonalityType = "The Stoic",
                    Description    = "You are resilient, grounded, and patient. "
                                   + "You face challenges with quiet strength and deep determination.",
                    Traits         = "Resilient | Calm | Focused | Dependable",
                    ColorCode      = "#6d6875"
                }
                },
            

                {
    "desert", new PersonalityResult
    {
        SelectedImage  = "desert",
        PersonalityType = "The Survivor",
        Description    = "You are fiercely independent, resourceful, and thrive under pressure. "
                       + "You find strength in solitude and adapt to any challenge life throws at you.",
        Traits         = "Independent | Resourceful | Tough | Adaptable",
        ColorCode      = "#e9c46a"
    }
},
{
    "galaxy", new PersonalityResult
    {
        SelectedImage  = "galaxy",
        PersonalityType = "The Visionary",
        Description    = "You are a big-picture thinker who sees beyond the ordinary. "
                       + "You are fascinated by the unknown and driven by limitless imagination.",
        Traits         = "Visionary | Imaginative | Bold | Philosophical",
        ColorCode      = "#9b5de5"
    }
}
        };

        // GET: Home/Index
        public ActionResult Index()
        {
            return View();
        }

        // POST: Home/GetResult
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