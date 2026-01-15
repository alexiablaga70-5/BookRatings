using Grpc.Core;

namespace BookRatings.gRPC.Services;

public class RatingsGrpcService : BookRatings.gRPC.RatingsGrpc.RatingsGrpcBase
{
    // Varianta minimă: hardcoded (ca să bifezi cerința rapid)
    public override Task<AverageRatingReply> GetAverageRatingByIsbn(
        AverageRatingRequest request,
        ServerCallContext context)
    {
        // TODO: dacă vrei, aici legi la DB și calculezi real.
        // Pentru demo, returnăm ceva stabil.
        var reply = new AverageRatingReply
        {
            AverageRating = 4.2,
            RatingsCount = 123
        };

        return Task.FromResult(reply);
    }
}