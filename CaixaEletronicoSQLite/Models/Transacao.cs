using System.Globalization;

namespace CaixaEletronicoSQLite.Models
{
    public class Transacao
    {
        public int ID { get; set; }

        public string Tipo { get; set; } = string.Empty;

        public decimal Valor { get; set; }

        public DateTime Datahora { get; set; }

        public int ContaOrigem { get; set; }

        public int? ContaDestino {  get; set; }
    }
}
