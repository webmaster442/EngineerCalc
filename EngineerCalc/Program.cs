using DynamicEvaluator;
using DynamicEvaluator.Commands;
using DynamicEvaluator.TypeSystem;

using EngineerCalc;

using Microsoft.Extensions.Caching.Memory;

var builder = WebApplication.CreateSlimBuilder(args);

//builder.Services.ConfigureHttpJsonOptions(options =>
//{
//    options.SerializerOptions.TypeInfoResolverChain.Insert(0, AppJsonSerializerContext.Default);
//});

builder.Services.AddOpenApi();
builder.Services.RegisterCommands();
builder.Services.AddMemoryCache();
builder.Services.AddSingleton<CommandRunner>();
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton<ITimePointProvider, NtpBasedTimeProvider>();
builder.Services.AddSingleton<ExpressionFactory>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

FrontendRouteHandler frontend = new();
LogicRouteHanlder logic = new(app.Services.GetRequiredService<CommandRunner>(),
                              app.Services.GetRequiredService<ExpressionFactory>(),
                              app.Services.GetRequiredService<IMemoryCache>(),
                              app.Services.GetRequiredService<ILoggerFactory>());

frontend.Map(app);
logic.Map(app);

app.Run();
