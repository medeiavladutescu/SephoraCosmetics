using Microsoft.EntityFrameworkCore;
using SephoraCosmetics.Models;
using System.Globalization;

namespace SephoraCosmetics.Data
{
    public static class SeedData
    {
        public static void Initialize(IServiceProvider serviceProvider)
        {
            using (var context = new AppDbContext(
                serviceProvider.GetRequiredService<DbContextOptions<AppDbContext>>()))
            {
                if (context.Products.Any())
                {
                    return;
                }

              
                string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "sephora_website_dataset.csv");

                if (!File.Exists(path))
                {
                    path = Path.Combine(Directory.GetCurrentDirectory(), "sephora_website_dataset.csv");
                }

                if (File.Exists(path))
                {
                    var products = new List<Product>();
                    var lines = File.ReadAllLines(path);

                    foreach (var line in lines.Skip(1))
                    {
                        try
                        {
                            var data = line.Split(',');

                           
                            if (data.Length < 9) continue;

                            string brand = data[1].Trim();
                            string category = data[2].Trim();
                            string name = data[3].Trim();

                            if (decimal.TryParse(data[8], NumberStyles.Any, CultureInfo.InvariantCulture, out decimal price))
                            {
                                products.Add(new Product
                                {
                                    Name = name.Length > 100 ? name.Substring(0, 97) + "..." : name,
                                    Brand = new Brand { Name = brand },
                                    Category = new Category { Name = category },
                                    Price = price,
                                    Rating = 0 
                                });
                            }
                        }
                        catch
                        {
                            continue;
                        }
                    }

                    if (products.Count > 0)
                    {
                        
                        var randomProducts = products
                                             .OrderBy(x => Guid.NewGuid())
                                             .Take(300)
                                             .ToList();

                        context.Products.AddRange(randomProducts);
                        context.SaveChanges();
                    }
                }
            }
        }
    }
}