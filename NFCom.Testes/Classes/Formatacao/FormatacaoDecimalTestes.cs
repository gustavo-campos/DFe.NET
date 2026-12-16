/********************************************************************************/
/* Projeto: Biblioteca ZeusNFe                                                  */
/* Biblioteca C# para emissão de Nota Fiscal Eletrônica - NFe e Nota Fiscal de  */
/* Consumidor Eletrônica - NFC-e (http://www.nfe.fazenda.gov.br)                */
/*                                                                              */
/* Direitos Autorais Reservados (c) 2014 Adenilton Batista da Silva             */
/*                                       Zeusdev Tecnologia LTDA ME             */
/*                                                                              */
/*  Você pode obter a última versão desse arquivo no GitHub                     */
/* localizado em https://github.com/adeniltonbs/Zeus.Net.NFe.NFCe               */
/*                                                                              */
/*                                                                              */
/*  Esta biblioteca é software livre; você pode redistribuí-la e/ou modificá-la */
/* sob os termos da Licença Pública Geral Menor do GNU conforme publicada pela  */
/* Free Software Foundation; tanto a versão 2.1 da Licença, ou (a seu critério) */
/* qualquer versão posterior.                                                   */
/*                                                                              */
/*  Esta biblioteca é distribuída na expectativa de que seja útil, porém, SEM   */
/* NENHUMA GARANTIA; nem mesmo a garantia implícita de COMERCIABILIDADE OU      */
/* ADEQUAÇÃO A UMA FINALIDADE ESPECÍFICA. Consulte a Licença Pública Geral Menor*/
/* do GNU para mais detalhes. (Arquivo LICENÇA.TXT ou LICENSE.TXT)              */
/*                                                                              */
/*  Você deve ter recebido uma cópia da Licença Pública Geral Menor do GNU junto*/
/* com esta biblioteca; se não, escreva para a Free Software Foundation, Inc.,  */
/* no endereço 59 Temple Street, Suite 330, Boston, MA 02111-1307 USA.          */
/* Você também pode obter uma copia da licença em:                              */
/* http://www.opensource.org/licenses/lgpl-license.php                          */
/*                                                                              */
/* Zeusdev Tecnologia LTDA ME - adenilton@zeusautomacao.com.br                  */
/* http://www.zeusautomacao.com.br/                                             */
/* Rua Comendador Francisco josé da Cunha, 111 - Itabaiana - SE - 49500-000     */
/********************************************************************************/

using System;
using System.Globalization;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NFCom.Classes.Formatacao;

namespace NFCom.Testes.Classes.Formatacao;

/// <summary>
/// Testes de <see cref="FormatacaoDecimal"/>: casas mínimas e máximas dos tipos TDec do leiaute, ausência de
/// arredondamento, campos opcionais, leitura e independência da cultura corrente.
/// </summary>
[TestClass]
public class FormatacaoDecimalTestes
{
    [TestMethod("Dado um valor com menos casas que o mínimo, quando formatado, então completa com zeros à direita")]
    [DataRow("1.5", 2, 2, "1.50")]
    [DataRow("100", 2, 2, "100.00")]
    [DataRow("0", 2, 4, "0.00")]
    [DataRow("1", 2, 8, "1.00")]
    public void DadoValorComMenosCasasQueOMinimoQuandoFormatadoEntaoCompletaComZeros(string valor, int minimas, int maximas, string esperado)
    {
        // Arrange
        var numero = decimal.Parse(valor, CultureInfo.InvariantCulture);

        // Act
        var resultado = FormatacaoDecimal.Formatar(numero, minimas, maximas, "vProd");

        // Assert
        Assert.AreEqual(esperado, resultado);
    }

    [TestMethod("Dado um valor entre o mínimo e o máximo de casas, quando formatado, então mantém as casas informadas sem arredondar")]
    [DataRow("1.123", 2, 4, "1.123")]
    [DataRow("1.1234", 2, 4, "1.1234")]
    [DataRow("90.12345678", 2, 8, "90.12345678")]
    [DataRow("0.65", 2, 4, "0.65")]
    public void DadoValorEntreMinimoEMaximoQuandoFormatadoEntaoMantemCasas(string valor, int minimas, int maximas, string esperado)
    {
        // Arrange
        var numero = decimal.Parse(valor, CultureInfo.InvariantCulture);

        // Act
        var resultado = FormatacaoDecimal.Formatar(numero, minimas, maximas, "vItem");

        // Assert
        Assert.AreEqual(esperado, resultado);
    }

    [TestMethod("Dado um tipo sem casas decimais, quando formatado um inteiro, então não escreve o separador")]
    public void DadoTipoSemCasasQuandoFormatadoInteiroEntaoNaoEscreveSeparador()
    {
        // Arrange
        const decimal valor = 100m;

        // Act
        var resultado = FormatacaoDecimal.Formatar(valor, 0, 0, "qtd");

        // Assert
        Assert.AreEqual("100", resultado);
    }

    [TestMethod("Dado um valor com zeros à direita além do máximo, quando formatado, então os zeros não contam como casas")]
    public void DadoValorComZerosADireitaQuandoFormatadoEntaoZerosNaoContam()
    {
        // Arrange
        const decimal valor = 1.2000000m;

        // Act
        var resultado = FormatacaoDecimal.Formatar(valor, 2, 2, "vProd");

        // Assert
        Assert.AreEqual("1.20", resultado);
    }

    [TestMethod("Dado um valor com mais casas que o máximo, quando formatado, então lança exceção sem arredondar")]
    [DataRow("1.234", 2, 2)]
    [DataRow("0.001", 2, 2)]
    [DataRow("1.123456789", 2, 8)]
    [DataRow("1.5", 0, 0)]
    public void DadoValorComMaisCasasQueOMaximoQuandoFormatadoEntaoLancaExcecao(string valor, int minimas, int maximas)
    {
        // Arrange
        var numero = decimal.Parse(valor, CultureInfo.InvariantCulture);

        // Act
        var excecao = Assert.ThrowsException<InvalidOperationException>(() => FormatacaoDecimal.Formatar(numero, minimas, maximas, "vProd"));

        // Assert
        StringAssert.Contains(excecao.Message, "vProd");
        StringAssert.Contains(excecao.Message, valor);
    }

    [TestMethod("Dada uma faixa de casas inválida, quando formatado, então lança ArgumentOutOfRangeException")]
    [DataRow(-1, 2)]
    [DataRow(3, 2)]
    public void DadaFaixaDeCasasInvalidaQuandoFormatadoEntaoLancaArgumentOutOfRange(int minimas, int maximas)
    {
        // Arrange
        const decimal valor = 1m;

        // Act / Assert
        Assert.ThrowsException<ArgumentOutOfRangeException>(() => FormatacaoDecimal.Formatar(valor, minimas, maximas, "vProd"));
    }

    [TestMethod("Dado um valor opcional nulo, quando formatado, então devolve null para omitir a tag")]
    public void DadoValorOpcionalNuloQuandoFormatadoEntaoDevolveNull()
    {
        // Arrange
        decimal? valor = null;

        // Act
        var resultado = FormatacaoDecimal.Formatar(valor, 2, 2, "vDesc");

        // Assert
        Assert.IsNull(resultado);
    }

    [TestMethod("Dado um valor opcional preenchido, quando formatado, então aplica as mesmas regras do obrigatório")]
    public void DadoValorOpcionalPreenchidoQuandoFormatadoEntaoAplicaRegras()
    {
        // Arrange
        decimal? valor = 1.5m;
        decimal? valorInvalido = 1.555m;

        // Act
        var resultado = FormatacaoDecimal.Formatar(valor, 2, 2, "vDesc");

        // Assert
        Assert.AreEqual("1.50", resultado);
        Assert.ThrowsException<InvalidOperationException>(() => FormatacaoDecimal.Formatar(valorInvalido, 2, 2, "vDesc"));
    }

    [TestMethod("Dado o texto de uma tag decimal, quando lido, então converte com ponto como separador")]
    [DataRow("1234.56", "1234.56")]
    [DataRow("0.12345678", "0.12345678")]
    [DataRow("100", "100")]
    [DataRow("-1.5", "-1.5")]
    public void DadoTextoDeTagDecimalQuandoLidoEntaoConverte(string texto, string esperado)
    {
        // Arrange
        var valorEsperado = decimal.Parse(esperado, CultureInfo.InvariantCulture);

        // Act
        var resultado = FormatacaoDecimal.Ler(texto);

        // Assert
        Assert.AreEqual(valorEsperado, resultado);
    }

    [TestMethod("Dado um texto que não é número, quando lido, então lança FormatException")]
    public void DadoTextoQueNaoENumeroQuandoLidoEntaoLancaFormatException()
    {
        // Arrange
        const string texto = "abc";

        // Act / Assert
        Assert.ThrowsException<FormatException>(() => FormatacaoDecimal.Ler(texto));
    }

    [TestMethod("Dado um texto opcional nulo ou vazio, quando lido, então devolve null")]
    [DataRow(null)]
    [DataRow("")]
    [DataRow("   ")]
    public void DadoTextoOpcionalVazioQuandoLidoEntaoDevolveNull(string? texto)
    {
        // Arrange / Act
        var resultado = FormatacaoDecimal.LerOpcional(texto!);

        // Assert
        Assert.IsNull(resultado);
    }

    [TestMethod("Dado um texto opcional preenchido, quando lido, então devolve o valor")]
    public void DadoTextoOpcionalPreenchidoQuandoLidoEntaoDevolveValor()
    {
        // Arrange
        const string texto = "25.00";

        // Act
        var resultado = FormatacaoDecimal.LerOpcional(texto);

        // Assert
        Assert.AreEqual(25m, resultado);
    }

    [TestMethod("Dada a cultura pt-BR como corrente, quando formatado e lido, então usa ponto e não usa separador de milhar")]
    public void DadaCulturaPtBrQuandoFormatadoELidoEntaoUsaCulturaInvariante()
    {
        // Arrange
        var culturaOriginal = CultureInfo.CurrentCulture;
        CultureInfo.CurrentCulture = new CultureInfo("pt-BR");
        try
        {
            // Act
            var formatado = FormatacaoDecimal.Formatar(1234567.5m, 2, 2, "vNF");
            var lido = FormatacaoDecimal.Ler("1234.56");
            var excecao = Assert.ThrowsException<InvalidOperationException>(() => FormatacaoDecimal.Formatar(1.234m, 2, 2, "vNF"));

            // Assert
            Assert.AreEqual("1234567.50", formatado);
            Assert.AreEqual(1234.56m, lido);
            StringAssert.Contains(excecao.Message, "1.234");
        }
        finally
        {
            CultureInfo.CurrentCulture = culturaOriginal;
        }
    }

    [TestMethod("Dado um valor, quando contadas as casas decimais, então ignora os zeros à direita")]
    [DataRow("1", 0)]
    [DataRow("1.10", 1)]
    [DataRow("1.12345678", 8)]
    [DataRow("0.000", 0)]
    public void DadoValorQuandoContadasCasasEntaoIgnoraZerosADireita(string valor, int esperado)
    {
        // Arrange
        var numero = decimal.Parse(valor, CultureInfo.InvariantCulture);

        // Act
        var casas = FormatacaoDecimal.ContarCasasDecimais(numero);

        // Assert
        Assert.AreEqual(esperado, casas);
    }
}
