using LojaDeVeiculos.Data;
using LojaDeVeiculos.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace LojaDeVeiculos.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class VeiculosController : ControllerBase
    {
        private readonly LojaContext _context;

        public VeiculosController(LojaContext context)
        {
            _context = context;
        }


        // Endpoint para inserir um veiculo no banco de dados
        [HttpPost]
        public ActionResult Criar(Veiculo veiculo)
        {
            _context.Add(veiculo);
            _context.SaveChanges();

            return CreatedAtAction(
                nameof(GetPorId), // Método Get por ID
                new { id = veiculo.Id }, // Rota
                veiculo); // Corpo da Resposta
        }

        // Endpoint para listar todos os veiculos no banco de dados
        [HttpGet]
        public ActionResult<List<Veiculo>> ListarVeiculos()
        {
            var lista = _context.Veiculos.ToList();

            return Ok(lista);
        }

        // Endpoint para buscar um veiculos no banco de dados
        [HttpGet("{id}")]
        public ActionResult GetPorId(int id)
        {
            var veiculo = _context.Veiculos.FirstOrDefault(x => x.Id == id);

            if (veiculo == null)
            {
                return NotFound($"Veiculo com ID {id} não encontrado.");
            }

            return Ok(veiculo);
        }

        // Endpoint para Atualizar um veiculo no banco de dados
        [HttpPut("{id}")]
        public ActionResult Atualizar(int id, Veiculo veiculoAtualizado)
        {
            var veiculo = _context.Veiculos.FirstOrDefault(x => x.Id == id);

            if (veiculo == null)
            {
                return NotFound($"Veiculo com {id} não encontrado.");
            }

            veiculo.Marca = veiculoAtualizado.Marca;
            veiculo.Modelo = veiculoAtualizado.Modelo;
            veiculo.Ano = veiculoAtualizado.Ano;
            veiculo.Cor = veiculoAtualizado.Cor;
            veiculo.Preco = veiculoAtualizado.Preco;

            _context.SaveChanges();
            return Ok(veiculo);
        }

        // Endipoint para Deletar um veiculo do Banco de dados
        [HttpDelete("{id}")]
        public ActionResult Deletar(int id)
        {
            var veiculo = _context.Veiculos.FirstOrDefault(x => x.Id == id);

            if (veiculo == null)
            {
                return NotFound($"Veiculo com ID {id} não encontrado.");
            }

            _context.Veiculos.Remove(veiculo);
            _context.SaveChanges();
            return NoContent();
        }
    }
}
