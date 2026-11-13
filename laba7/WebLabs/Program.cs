var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.UseDefaultFiles(new DefaultFilesOptions { DefaultFileNames = ["html-demo.html"] });
app.UseStaticFiles();
app.MapPost("/html-demo.html", () => Results.Redirect("/html-demo.html?submitted=1#demo-form"));

app.Run();
