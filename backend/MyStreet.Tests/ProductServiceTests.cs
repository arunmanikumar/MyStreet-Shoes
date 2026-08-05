using FluentAssertions;using Moq;using MyStreet.Application.DTOs.Products;using MyStreet.Application.Interfaces.Repositories;using MyStreet.Application.Services;using MyStreet.Domain.Entities;
namespace MyStreet.Tests;
public class ProductServiceTests
{
 [Fact] public async Task Get_maps_sizes_csv(){var repo=new Mock<IProductRepository>();repo.Setup(x=>x.GetAsync(null,null,null,default)).ReturnsAsync(new List<Product>{new(){Name="Shoe",SizesCsv="7,8",Price=10}});var result=await new ProductService(repo.Object).GetAsync(null,null,null);result.Single().Sizes.Should().Equal("7","8");}
 [Fact] public async Task Create_normalizes_duplicate_sizes(){var repo=new Mock<IProductRepository>();var result=await new ProductService(repo.Object).CreateAsync(new ProductUpsertRequest{Name="S",Brand="B",Description="D",Price=10,ImageUrl="/x",SizesCsv="7, 8,7",StockQty=2});result.Sizes.Should().Equal("7","8");repo.Verify(x=>x.SaveChangesAsync(default),Times.Once);}
}
