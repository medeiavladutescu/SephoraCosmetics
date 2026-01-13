using Microsoft.ML.Data;

namespace SephoraApi.Models
{
    public class ModelInput
    {

        [ColumnName("brand"), LoadColumn(0)]
        public string Brand { get; set; }

        [ColumnName("category"), LoadColumn(1)]
        public string Category { get; set; }

        [ColumnName("name"), LoadColumn(3)]
        public string Name { get; set; }

        [ColumnName("rating"), LoadColumn(2)]
        public float Rating { get; set; }

        [ColumnName("number_of_reviews"), LoadColumn(3)]
        public float NumberOfReviews { get; set; }

        [ColumnName("price"), LoadColumn(4)]
        public float Price { get; set; }
    }

    public class ModelOutput
    {
        [ColumnName("Score")]
        public float PredictedPrice { get; set; }
    }
}