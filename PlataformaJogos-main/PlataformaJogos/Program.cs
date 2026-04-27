using PlataformaJogos.Components;
using PlataformaJogos.Services;

var builder = WebApplication.CreateBuilder(args);

// Adiciona serviços do Blazor
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Registra os serviços da aplicação
builder.Services.AddSingleton<JogoService>();   // Serviço de jogos
builder.Services.AddSingleton<CartService>();  // Serviço de carrinho

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery(); // Necessário para componentes interativos

// Mapeia os componentes principais
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
