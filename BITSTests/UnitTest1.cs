using BITSEFClasses.Models;
using Microsoft.EntityFrameworkCore;

namespace BITSTests
{
    public class BatchTests
    {
        BitsContext dbContext = null!;

        [SetUp]
        public void Setup()
        {
            dbContext = new BitsContext();
        }

        [TearDown]
        public void TearDown()
        {
            dbContext.Dispose();
        }

        [Test]
        public void GetAllRecipesTest()
        {
            var recipes = dbContext.Recipes.ToList();
            Assert.That(recipes.Count, Is.GreaterThan(0));
        }

        [Test]
        public void GetRecipeWithIngredientsTest()
        {
            var recipe = dbContext.Recipes
                .Include(r => r.RecipeIngredients)
                .ThenInclude(ri => ri.Ingredient)
                .First();
            Assert.That(recipe.RecipeIngredients.Count, Is.GreaterThan(0));
        }

        [Test]
        public void StartBatchTest()
        {
            using var transaction = dbContext.Database.BeginTransaction();

            var recipe = dbContext.Recipes.First();
            var equipment = dbContext.Equipment.First();

            var batch = new Batch
            {
                RecipeId = recipe.RecipeId,
                EquipmentId = equipment.EquipmentId,
                Volume = 5,
                StartDate = DateTime.Now
            };
            dbContext.Batches.Add(batch);
            dbContext.SaveChanges();

            Assert.That(batch.BatchId, Is.GreaterThan(0));
            Assert.That(dbContext.Batches.Find(batch.BatchId), Is.Not.Null);

            transaction.Rollback();
        }
    }
}

