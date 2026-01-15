using BookRatings.gRPC.Services;

var builder = WebApplication.CreateBuilder(args);

// Add gRPC services
builder.Services.AddGrpc();

var app = builder.Build();

// Map gRPC service
app.MapGrpcService<RatingsGrpcService>();

app.MapGet("/", () =>
    "This server hosts gRPC services. Use a gRPC client.");

app.Run();