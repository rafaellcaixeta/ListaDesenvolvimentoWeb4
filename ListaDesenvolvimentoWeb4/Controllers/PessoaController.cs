using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ListaDesenvolvimentoWeb4.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PessoaController : ControllerBase
    {
        private static List<Models.Dados> pessoas = new List<Models.Dados>();

        [HttpPost("adicionar")]
        public IActionResult AdicionarPessoa([FromBody] Models.Dados novaPessoa)
        {
            if (novaPessoa == null || string.IsNullOrWhiteSpace(novaPessoa.nome) || string.IsNullOrWhiteSpace(novaPessoa.CPF) || novaPessoa.Peso <= 0 || novaPessoa.Altura <= 0)
            {
                return BadRequest("Dados inválidos. Preencha todos os campos.");
            }

            pessoas.Add(novaPessoa);
            return Ok(novaPessoa);
        }

        [HttpPut("Atualizar")]
        public IActionResult AtualizarPessoa([FromBody] Models.Dados pessoaAtualizar)
        {
            if (pessoaAtualizar == null || string.IsNullOrWhiteSpace(pessoaAtualizar.nome) || string.IsNullOrWhiteSpace(pessoaAtualizar.CPF) || pessoaAtualizar.Peso <= 0 || pessoaAtualizar.Altura <= 0)
            {
                return BadRequest("Dados inválidos. Preencha todos os campos.");
            }

            var pessoaExistente = pessoas.FirstOrDefault(p => p.CPF == pessoaAtualizar.CPF);
            if (pessoaExistente == null)
            {
                return NotFound("Pessoa não encontrada.");
            }

            pessoaExistente.nome = pessoaAtualizar.nome;
            pessoaExistente.Peso = pessoaAtualizar.Peso;
            pessoaExistente.Altura = pessoaAtualizar.Altura;

            return Ok(pessoaExistente);
        }

        [HttpDelete("Remover/{cpf}")]
        public IActionResult RemoverPessoa(string cpf)
        {
            var pessoaExistente = pessoas.FirstOrDefault(p => p.CPF == cpf);
            if (pessoaExistente == null)
            {
                return NotFound("Pessoa não encontrada.");
            }
            pessoas.Remove(pessoaExistente);
            return Ok("Pessoa removida com sucesso.");
        }

        [HttpGet("BuscarTodasPessoa")]
        public IActionResult ListarTodas()
        {
            return Ok(pessoas);
        }

        [HttpGet("BuscarPessoa{cpf}")]
        public IActionResult BuscarPessoa(string cpf)
        {
            var pessoa = pessoas.FirstOrDefault(p => p.CPF == cpf);
            if (pessoa == null)
            {
                return NotFound("Pessoa não encontrada.");
            }
            return Ok(pessoa);
        }

        [HttpGet("imcBom")]
        public IActionResult BuscarComImcBom()
        {
            var pessoasComImcBom = pessoas
                .Where(p =>
                {
                    double imc = p.Peso / (p.Altura * p.Altura);
                    return imc >= 18 && imc <= 24;
                })
                .ToList();

            return Ok(pessoasComImcBom);
        }

        [HttpGet("ListarPorNome/{nome}")]
        public IActionResult BuscarPorNome(string nome)
        {
            var pessoasComMesmoNome = pessoas
                .Where(p => p.nome.Equals(nome, StringComparison.OrdinalIgnoreCase))
                .ToList();

            if (!pessoasComMesmoNome.Any())
                return NotFound("Nenhuma pessoa encontrada com esse nome.");

            return Ok(pessoasComMesmoNome);
        }
    }
}
