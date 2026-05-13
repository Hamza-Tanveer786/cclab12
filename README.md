# PersonalityTest — ASP.NET MVC Web Application

A visual personality test built with **ASP.NET MVC (.NET Framework 4.8)** for Cloud Computing Lab 12.

## How It Works
1. User lands on the home page and sees 4 images (Forest, Ocean, City, Mountains).
2. They click the image they noticed first and submit.
3. The app maps the choice to a personality profile and displays the result.

## Project Structure
```
PersonalityTest/
├── Controllers/
│   └── HomeController.cs       ← Routing + personality mapping logic
├── Models/
│   └── PersonalityResult.cs    ← Result data model
├── Views/
│   ├── Home/
│   │   ├── Index.cshtml        ← Image selection page
│   │   └── Result.cshtml       ← Personality result page
│   └── Shared/
│       └── _Layout.cshtml      ← Shared layout
├── App_Start/
│   ├── RouteConfig.cs
│   ├── FilterConfig.cs
│   └── BundleConfig.cs
├── Content/Site.css
├── Global.asax / Global.asax.cs
├── Web.config
└── PersonalityTest.csproj
```

## Running the Project
1. Open `PersonalityTest.sln` in **Visual Studio 2019/2022**.
2. Right-click the solution → **Restore NuGet Packages**.
3. Press **F5** to run.

## Lab Tasks
- [x] Task a: ASP.NET MVC app + Git initialized + pushed to GitHub
- [ ] Task b: Create branch `add-more-images`, add new images, push
- [ ] Task c: Open Pull Request on GitHub and merge into main
- [ ] Task d: Deploy via Azure App Services with continuous deployment
