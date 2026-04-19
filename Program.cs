using Microsoft.EntityFrameworkCore;
using DocumentProcessor.Data;
using DocumentProcessor.Services;
//using Microsoft.EntityFrameworkCore;
//using DocumentProcessor.Data;
//using DocumentProcessor.Services;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseSqlServer(builder.Configuration.GetConnectionString("Default")));
//builder.Services.AddDbContext<AppDbContext>(opt =>
//opt.UseSqlServer(builder.Configuration.GetConnectionString("Default")));
//builder.Services.AddDbContext<AppDbContext>(opt =>
//    opt.UseSqlite("Data Source=documents.db"));
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSingleton<BlobService>();
builder.Services.AddSingleton<AIExtractionService>();

builder.Services.AddCors();
var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseStaticFiles();
app.UseCors(x => x.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
 
app.UseHttpsRedirection();
app.MapControllers();
app.UseStaticFiles();
app.Run();
