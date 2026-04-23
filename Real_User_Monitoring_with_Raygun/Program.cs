using Mindscape.Raygun4Net.AspNetCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRaygun(builder.Configuration);

// Add services to the container.
builder.Services.AddRazorPages();

var app = builder.Build();


// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseRaygun();
app.MapGet("/throw", (Func<string>)(() => throw new Exception("Exception in request pipeline")));
app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapRazorPages();

app.Run();


