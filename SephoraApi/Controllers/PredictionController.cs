using Microsoft.AspNetCore.Mvc;
using Microsoft.ML;
using SephoraApi.Models;

namespace SephoraApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PredictionController : ControllerBase
    {
        private readonly string _modelPath;
        private readonly MLContext _mlContext;
        private readonly ITransformer _model;

        public PredictionController(IHostEnvironment env)
        {
            _mlContext = new MLContext();

            _modelPath = Path.Combine(env.ContentRootPath, "PricePrediction.mlnet");

            if (System.IO.File.Exists(_modelPath))
            {
                _model = _mlContext.Model.Load(_modelPath, out var schema);
            }
        }

        [HttpPost]
        public ActionResult<float> Predict([FromBody] ModelInput input)
        {
            if (_model == null)
                return BadRequest($"Modelul nu a fost găsit la calea: {_modelPath}. Verifică Properties -> Copy to Output Directory!");

            var predictionEngine = _mlContext.Model.CreatePredictionEngine<ModelInput, ModelOutput>(_model);

            var result = predictionEngine.Predict(input);

            return Ok(result.PredictedPrice);
        }
    }
}