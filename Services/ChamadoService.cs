using System.Collections.Generic;
using System.Linq;
using PIMIV.Data;
using PIMIV.Models;

namespace PIMIV.Services
{
    public class ChamadoService : IChamadoService
    {
        private readonly ApplicationDbContext _context;

        public ChamadoService(ApplicationDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Chamado> Listar()
        {
            return _context.Chamados.ToList();
        }

        public void Criar(Chamado chamado)
        {
            _context.Chamados.Add(chamado);
            _context.SaveChanges();
        }
    }
}