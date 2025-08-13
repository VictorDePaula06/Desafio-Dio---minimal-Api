using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using minimal_api.Dominio.Entidades;
using minimal_api.Dominio.Servicos;
using minimal_api.infraestrutura.Db;

namespace Test.Domain.Servicos
{
    [TestClass]
    public class AdministradorServicoTest
    {
        private DbContexto CriarContextoDeTeste()
        {
            var options = new DbContextOptionsBuilder<DbContexto>()
                .UseInMemoryDatabase(databaseName: "TestDatabase")
                .Options;

            var context = new DbContexto(options);

            // A inicialização do banco de dados em memória, se necessário, pode ser feita aqui.
            // context.Database.EnsureCreated();

            return context;
        }
        [TestMethod]
        public void TestandoSalvarAdministrador()
        {

            // Arrange
            var context = CriarContextoDeTeste();

            var adm = new Administrador();
            adm.Email = "teste@test.com";
            adm.Senha = "123456";
            adm.Perfil = "Adm";

            var administradorServico = new AdministradorServico(context);

            // Act
            administradorServico.Incluir(adm);

            // Assert
            var administradores = administradorServico.Todos(1);
            Assert.AreEqual(1, administradores.Count());
            Assert.AreEqual("teste@test.com", administradores.First().Email);

        }

        [TestMethod]
        public void TestandoBuscaPorId()
        {
            // Arrange
            var context = CriarContextoDeTeste();
            var administradorServico = new AdministradorServico(context);

            var adm = new Administrador();
            adm.Email = "teste@teste.com";
            adm.Senha = "teste";
            adm.Perfil = "Adm";

            administradorServico.Incluir(adm);
            context.SaveChanges(); // Salva as alterações para que o item esteja no banco de dados

            // Act
            var admDoBanco = administradorServico.BuscaPorId(adm.Id);

            // Assert
            Assert.IsNotNull(admDoBanco); // Verifica se o objeto foi encontrado
            Assert.AreEqual(adm.Id, admDoBanco.Id); // Verifica se o ID é o mesmo
            Assert.AreEqual(adm.Email, admDoBanco.Email); // Verifica se o e-mail é o mesmo
        }

    }
}