using CalculadoraExemplo;

namespace CalculadoraTestes
{
    public class CalculadoraTest
    {
        [Fact]
        public void Somar()
        {
            Assert.Equal(4, Calculadora.Somar(2, 2));
        }

        [Fact]
        public void Subtrair()
        {
            Assert.Equal(2, Calculadora.Subtrair(6, 4));
        }

        [Fact]
        public void Dividir()
        {
            Assert.Equal(2, Calculadora.Dividir(8, 4));
        }

        [Fact]
        public void Multiplicar ()
        {
            Assert.Equal(16, Calculadora.Multiplicar(8, 2));
        }
    }
}
