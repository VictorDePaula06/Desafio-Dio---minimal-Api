using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using minimal_api.Dominio.Entidades;

namespace Test.Domain.Entidades
{
    [TestClass]
    public class AdministradorTest
    {
        [TestMethod]
        public void TestGetSetPropriedades()
        {
            //arrange
            var adm = new Administrador();

            //act

            adm.Id = 0;
            adm.Email = "teste@test.com";
            adm.Senha = "123456";
            adm.Perfil = "Adm";

            //assert

            Assert.AreEqual(0, adm.Id);
            Assert.AreEqual("teste@test.com", adm.Email);
            Assert.AreEqual("123456", adm.Senha);
            Assert.AreEqual("Adm", adm.Perfil);


        }
    }
}