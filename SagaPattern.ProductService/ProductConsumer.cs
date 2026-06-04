using MassTransit;
using SagaPattern.Shared;

namespace SagaPattern.ProductService
{
	public sealed class ProductConsumer : IConsumer<ProductResult>
	{
		public async Task Consume(ConsumeContext<ProductResult> context)
		{

			var stockReservedEvent = new StockReserved
			{
				OrderId = context.Message.OrderId,
				ProductId = context.Message.ProductId,
				IsSuccess = true // Stok başarıyla düşüldü
			};

			await context.Publish(stockReservedEvent);
		}
	}
}
