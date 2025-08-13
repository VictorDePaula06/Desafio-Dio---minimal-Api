using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using minimal_api.Dominio.Entidades;

namespace Test.Domain.Entidades
{
    [TestClass]
    public class VeiculoTest
    {
        [TestMethod]
        public void VeiculoTeste()
        {
            //arrange
            var carro = new Veiculo();

            //act

            carro.Id = 0;
            carro.Nome = "Yaris";
            carro.Marca = "Toyota";
            carro.Ano = 2020;

            //assert

            Assert.AreEqual(0, carro.Id);
            Assert.AreEqual("Yaris", carro.Nome);
            Assert.AreEqual("Toyota", carro.Marca);
            Assert.AreEqual(2020, carro.Ano);
        }
    }
}