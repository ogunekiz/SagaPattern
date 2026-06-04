var builder = DistributedApplication.CreateBuilder(args);

builder.AddProject<Projects.SagaPattern_OrderService>("sagapattern-orderservice");

builder.AddProject<Projects.SagaPattern_PaymentService>("sagapattern-paymentservice");

builder.AddProject<Projects.SagaPattern_ProductService>("sagapattern-productservice");

builder.Build().Run();
