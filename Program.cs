using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using TaxiAppAPI.Endpoints;
using TaxiAppAPI.Models;
using TaxiAppAPI.Services.Auth;
using TaxiAppAPI.Services.Uploads;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.Configure<JwtOptions>(builder.Configuration.GetSection("Jwt"));
builder.Services.AddScoped<IAuthService, AuthService>();

builder.Services.AddCors(o => o.AddDefaultPolicy(p =>
    p.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod()
));


builder.Services
  .AddAuthentication("Bearer")
  .AddJwtBearer(o =>
  {
      var jwt = builder.Configuration.GetSection("Jwt").Get<JwtOptions>()!;
      o.TokenValidationParameters = new()
      {
          ValidIssuer = jwt.Issuer,
          ValidAudience = jwt.Audience,
          IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Secret)),
          ValidateIssuer = true,
          ValidateAudience = true,
          ValidateIssuerSigningKey = true,
          ValidateLifetime = true
      };
  });

// GỌI 1 LẦN: đăng ký Upload service + options
builder.Services.AddUploads(builder.Configuration);

builder.Services.AddDbContext<AppDb>(o =>
    o.UseNpgsql(builder.Configuration.GetConnectionString("Pg")));


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Chỉ bật HSTS/HTTPS ở môi trường production
if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
    app.UseHttpsRedirection();
}

// BẬT static files cho /uploads + tạo thư mục nếu thiếu
app.UseUploadsStaticFiles();

// Chỉ bật HSTS/HTTPS ở môi trường production
// app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.UseCors();

app.MapAuthEndpoints();
app.MapControllers();

// GỌI 1 LẦN: map endpoint /upload
app.MapUploadEndpoints();

app.Run();
