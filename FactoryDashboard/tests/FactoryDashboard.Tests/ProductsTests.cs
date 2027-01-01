using FactoryDashboard.Factory;
using Microsoft.Extensions.Logging.Abstractions;

namespace FactoryDashboard.Tests;

public sealed class ProductsTests : IDisposable
{
    readonly string _root = Directory.CreateTempSubdirectory("products").FullName;

    [Fact]
    public void Remembers_the_products_and_the_last_one()
    {
        var (one, two) = (Install("one", "# Calculator"), Install("two", null));
        using (var products = Start())
        {
            Assert.Null(products.Add(one));
            Assert.Null(products.Add($"\"{two}\\\""));
            products.Remember(products.Find("one")!);
        }

        using var again = Start();
        Assert.Equal(["Calculator", "two"], again.All.Select(product => product.Name));
        Assert.Equal("one", again.Last!.Key);
    }

    [Fact]
    public void Refuses_a_folder_without_a_factory()
    {
        using var products = Start();
        Assert.Contains("no factory", products.Add(_root));
        Assert.Contains("does not exist", products.Add(Path.Combine(_root, "nothing")));
        Assert.Contains("does not exist", products.Add("one"));
        Assert.Empty(products.All);
    }

    [Fact]
    public void Refuses_the_same_product_twice()
    {
        var one = Install("one", null);
        using var products = Start();
        products.Add(one);
        Assert.Contains("already", products.Add(one));
    }

    [Fact]
    public void Taking_a_product_off_the_list_keeps_its_folder()
    {
        var one = Install("one", null);
        using var products = Start();
        products.Add(one);
        products.Remove(products.Last!);
        Assert.Null(products.Last);
        Assert.True(Product.HasFactory(one));
    }

    [Fact]
    public void Starts_with_the_products_of_the_settings()
    {
        Install("one", null);
        using var products = Start("one");
        Assert.Equal("one", products.Last!.Key);
    }

    Products Start(params string[] folders) =>
        new(new FactoryOptions { Folders = folders, ListFile = Path.Combine(_root, "list", "products.json") }, _root, NullLoggerFactory.Instance);

    string Install(string name, string? rules)
    {
        var folder = Path.Combine(_root, name);
        Directory.CreateDirectory(Path.Combine(folder, "factory"));
        File.WriteAllText(Path.Combine(folder, "factory", "job.cs"), "");
        if (rules is not null)
            File.WriteAllText(Path.Combine(folder, "CLAUDE.md"), rules);
        return folder;
    }

    public void Dispose() => Directory.Delete(_root, recursive: true);
}
