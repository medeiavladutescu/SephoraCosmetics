using Grpc.Core;
using SephoraGrpc; 

namespace SephoraGrpc.Services
{
    public class DiscountService : Discountor.DiscountorBase
    {
        private readonly ILogger<DiscountService> _logger;

        public DiscountService(ILogger<DiscountService> logger)
        {
            _logger = logger;
        }

        public override Task<DiscountResponse> GetDiscount(DiscountRequest request, ServerCallContext context)
        {
            double finalPrice = request.Price;
            string msg = "Nu s-a aplicat nicio reducere.";

           
            if (request.DiscountCode.ToUpper() == "SEPHORA10")
            {
                finalPrice = request.Price * 0.90; 
                msg = "Reducere de 10% aplicată!";
            }
            else if (request.DiscountCode.ToUpper() == "SPRING20")
            {
                finalPrice = request.Price * 0.80; 
                msg = "Reducere de 20% aplicată!";
            }
            else
            {
                msg = "Cod invalid sau expirat.";
            }

            return Task.FromResult(new DiscountResponse
            {
                FinalPrice = finalPrice,
                Message = msg
            });
        }
    }
}