using MassTransit;
using SagaPattern.ProductService;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

builder.Services.AddMassTransit(x =>
{
	x.AddConsumer<ProductConsumer>();
	x.UsingRabbitMq((context, cfg) =>
	{
		cfg.Host("localhost", "/", h => { });
		cfg.ReceiveEndpoint("product-result", e =>
		{
			e.ConfigureConsumer<ProductConsumer>(context);
		});
	});
});

var app = builder.Build();

app.MapDefaultEndpoints();

app.Run();
