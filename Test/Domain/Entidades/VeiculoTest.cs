using MinimalApi.Api.Dominio.Entidades;

namespace Test.Domain.Entidades;

[TestClass]
public class VeiculosTest
{
    [TestMethod]
    public void TestarGetSetPropriedades()
    {
        //Arrange
        var veiculo = new Veiculo();

        //Act
        veiculo.Id = 1;
        veiculo.Nome = "Mustang Gt";
        veiculo.Marca = "Ford";
        veiculo.Ano = 2024;

        //Assert
        Assert.AreEqual(1, veiculo.Id);
        Assert.AreEqual("Mustang Gt", veiculo.Nome);
        Assert.AreEqual("Ford", veiculo.Marca);
        Assert.AreEqual(2024, veiculo.Ano);
    }
}
