using System;
using System.Collections.Generic;
using System.Text;

namespace FinancasApp.Domain.Entities
{
    /// <summary>
    /// Modelo de entidade para categoria de movimentação
    /// </summary>
    public class Categoria
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Nome { get; set; } = string.Empty;

        #region Relacionamentos

        public List<Movimentacao>? Movimentacoes { get; set; }

        #endregion
    }
}
