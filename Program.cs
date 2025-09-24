using Prometheus;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();
app.Urls.Add("http://0.0.0.0:8080");

// Prometheus first
app.UseMetricServer(); // expõe /metrics
app.UseHttpMetrics();  // habilita http_requests_total

// Middlewares normais
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Remover ou comentar HTTPS dentro do container
// app.UseHttpsRedirection();

app.UseAuthorization();
app.MapControllers();

app.Run();
