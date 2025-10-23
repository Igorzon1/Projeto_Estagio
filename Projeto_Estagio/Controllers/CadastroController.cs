using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Projeto_Estagio.Data;
using Projeto_Estagio.Models;
using System.IO;

namespace Projeto_Estagio.Controllers
{
    public class CadastroController : Controller
    {
        private readonly BancoContext _context;
        private readonly IWebHostEnvironment _env;

        public CadastroController(BancoContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // GET: Fornecedores
        public async Task<IActionResult> Index()
        {
            var lista = await _context.Fornecedores
                .Where(f => !f.Excluido)
                .ToListAsync();
            return View(lista);
        }

        // GET: Fornecedores/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var fornecedor = await _context.Fornecedores.FirstOrDefaultAsync(f => f.Id == id);
            if (fornecedor == null) return NotFound();

            return View(fornecedor);
        }

        // GET: Fornecedores/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Fornecedores/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Fornecedor fornecedor, IFormFile? imagem)
        {
            if (ModelState.IsValid)
            {
                if (imagem != null && imagem.Length > 0)
                {
                    var uploads = Path.Combine(_env.WebRootPath, "images", "fornecedores");
                    if (!Directory.Exists(uploads)) Directory.CreateDirectory(uploads);

                    var fileName = $"{Guid.NewGuid()}{Path.GetExtension(imagem.FileName)}";
                    var filePath = Path.Combine(uploads, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await imagem.CopyToAsync(stream);
                    }

                    fornecedor.ImagemFileName = fileName;
                }

                _context.Add(fornecedor);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(fornecedor);
        }

        // GET: Fornecedores/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var fornecedor = await _context.Fornecedores.FindAsync(id);
            if (fornecedor == null) return NotFound();

            return View(fornecedor);
        }

        // POST: Fornecedores/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Fornecedor fornecedor, IFormFile? novaImagem)
        {
            if (id != fornecedor.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    var fornecedorDb = await _context.Fornecedores.FindAsync(id);
                    if (fornecedorDb == null) return NotFound();

                    // atualizar campos
                    fornecedorDb.Nome = fornecedor.Nome;
                    fornecedorDb.Cnpj = fornecedor.Cnpj;
                    fornecedorDb.Segemento = fornecedor.Segemento; // ou Segmento se renomeou
                    fornecedorDb.CEP = fornecedor.CEP;
                    fornecedorDb.Endereco = fornecedor.Endereco;
                    // Excluido mantem

                    if (novaImagem != null && novaImagem.Length > 0)
                    {
                        var uploads = Path.Combine(_env.WebRootPath, "images", "fornecedores");
                        if (!Directory.Exists(uploads)) Directory.CreateDirectory(uploads);

                        // opcional: apagar imagem antiga
                        if (!string.IsNullOrEmpty(fornecedorDb.ImagemFileName))
                        {
                            var oldPath = Path.Combine(uploads, fornecedorDb.ImagemFileName);
                            if (System.IO.File.Exists(oldPath)) System.IO.File.Delete(oldPath);
                        }

                        var fileName = $"{Guid.NewGuid()}{Path.GetExtension(novaImagem.FileName)}";
                        var filePath = Path.Combine(uploads, fileName);
                        using (var stream = new FileStream(filePath, FileMode.Create))
                        {
                            await novaImagem.CopyToAsync(stream);
                        }
                        fornecedorDb.ImagemFileName = fileName;
                    }

                    _context.Update(fornecedorDb);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!FornecedorExists(fornecedor.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(fornecedor);
        }

        // GET: Fornecedores/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var fornecedor = await _context.Fornecedores.FirstOrDefaultAsync(f => f.Id == id);
            if (fornecedor == null) return NotFound();

            return View(fornecedor);
        }

        // POST: Fornecedores/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var fornecedor = await _context.Fornecedores.FindAsync(id);
            if (fornecedor == null) return NotFound();

            // soft delete
            fornecedor.Excluido = true;
            _context.Update(fornecedor);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        private bool FornecedorExists(int id)
        {
            return _context.Fornecedores.Any(e => e.Id == id);
        }
    }
}
