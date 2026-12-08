var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => Results.File(Path.Combine(app.Environment.ContentRootPath, "index.html"), "text/html; charset=utf-8"));

app.MapGet("/check", (string? z) =>
{
    z ??= "";
    string v = "АВЕКМНОРСТУХ";

    if ((z.Length == 9 || z.Length == 10) &&
        v.Contains(z[0]) &&
        char.IsDigit(z[1]) && char.IsDigit(z[2]) && char.IsDigit(z[3]) &&
        v.Contains(z[4]) &&
        v.Contains(z[5]) &&
        z[6] == '_' &&
        char.IsDigit(z[7]) && char.IsDigit(z[8]))
    {
        if (z.Length == 10 && !char.IsDigit(z[9]))
        {
            return Results.Text("NO");
        }
        else
        {
            return Results.Text("YES");
        }
    }
    else
    {
        return Results.Text("NO");
    }
});

app.Run();
