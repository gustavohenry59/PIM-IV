using System.Collections.Generic;
using PIMIV.Models;

namespace PIMIV.Services
{
    public interface IChamadoService
    {
        IEnumerable<Chamado> Listar();
        void Criar(Chamado chamado);
    }
}