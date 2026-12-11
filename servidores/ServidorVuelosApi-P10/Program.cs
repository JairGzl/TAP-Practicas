using Siga.Servidor;

var app = WebApplication.CreateBuilder(args).Build();
app.MapVuelos();
app.Run();
