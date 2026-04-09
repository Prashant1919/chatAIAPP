using chatAIAPP.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();


builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Your custom DI
builder.Services.AddChatAIApp();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
	// ✅ Swagger middleware
	app.UseSwagger();
	app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();

app.MapControllers();

app.Run();