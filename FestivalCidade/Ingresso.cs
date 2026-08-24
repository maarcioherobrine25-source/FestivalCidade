namespace FestivalCidade
{
    public class Ingresso
    {
        public string NomeFa { get; set; }
        public int QuantidadeDias { get; set; }
        public string Cupom { get; set; }
        public int PontuacaoClube { get; set; }

        public double CalcularValorBruto(){
            return 15 + (QuantidadeDias * 120);
        }

        public double CalcularDesconto(){
            if (Cupom.ToUpper() == "ROCK10")
            {
                return CalcularValorBruto() * 0.10;
            }

            return 0;
        }

        public double CalcularValorFinal(){
            return CalcularValorBruto() - CalcularDesconto();
        }

        public bool AcessoLoungeVip(){
            return QuantidadeDias > 2 && PontuacaoClube >= 500;
        }
    }
}