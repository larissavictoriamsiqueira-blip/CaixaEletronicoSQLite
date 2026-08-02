namespace CaixaEletronicoSQLite.Models 
    
{
    public class Conta 
        
    {
        public int Numero { get; set; } 
        

        public string Titular { get; set; } = string.Empty;
        

        public decimal Saldo { get; set; }
        
    }
}

